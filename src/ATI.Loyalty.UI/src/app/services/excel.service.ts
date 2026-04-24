import { EventEmitter, Injectable } from '@angular/core';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';
import { BulkOperationService } from './bulk-operation.service';
import { BehaviorSubject, lastValueFrom } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import * as Excel from 'exceljs';
import * as FileSaver from 'file-saver';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { ExcelDataValidationHelper } from '../helpers/ExcelDataValidationHelper';
import { Sheetfactory } from '../models/sheetfactory';
import { Sheet } from '../abstraction/sheet';
import { ErrorMapEntity } from '../models/error-map-entity';
import { SnackbarService } from '@aristocrat/components/services/snackbar';

@Injectable({
  providedIn: 'root'
})
export class ExcelService {
  autoConfigErrorSnackbarConfig: any = {};
  autoConfigSuccessSnackbarConfig: any = {};
  autoConfigWarningSnackbarConfig: any = {};
  isFileUploading = new BehaviorSubject(false);
  getIsFileUploading = this.isFileUploading.asObservable();
  confgiList: any = jsonConfigListData;
  bulkRequestInstance: BulkRequest = new BulkRequest();
  bulkOperationRequest: BulkOperationRequest[] = [];
  showloader: boolean = false;
  IsErrorExist: boolean = false;
  intervalid: NodeJS.Timeout;
  errorList: ErrorMapEntity[] = [];
  importdataCache: any=[];
  exhelper: ExcelDataValidationHelper = new ExcelDataValidationHelper();
  sheetclass: Sheetfactory = new Sheetfactory();
  refreshUploader: EventEmitter<boolean> = new EventEmitter(false);
  constructor(private bulkOperationService: BulkOperationService, private snackbar: SnackbarService, private _snackBar: MatSnackBar) {
    this.autoConfigErrorSnackbarConfig = this.getSnabarConfig("error", "Error occured!", Configuiconstant.SNACKBARDEFAULTDURATION);
    this.autoConfigSuccessSnackbarConfig = this.getSnabarConfig("success", "Save Successfully", Configuiconstant.SNACKBARDEFAULTDURATION);
    this.autoConfigWarningSnackbarConfig = this.getSnabarConfig("warning", "Saved successfully with error!", Configuiconstant.SNACKBARDEFAULTDURATION);
  }

  openErrorSnackbar(message: string = "Error Occured!") {
    this.autoConfigErrorSnackbarConfig.message = message;
    this.snackbar.openSnackBar(this.autoConfigErrorSnackbarConfig);
  }

  openSuccessSnackbar() {
    this.snackbar.openSnackBar(this.autoConfigSuccessSnackbarConfig);
  }

  openWarningSnackbar() {
    this.snackbar.openSnackBar(this.autoConfigWarningSnackbarConfig);
  }


  getSnabarConfig(type: string, messageshow: string, hideafterValue: number) {
    let snackBarConfig = {
      type: type,
      message: messageshow,
      buttonText: '',
      hideAfter: hideafterValue,
      horizontalPosition: "middle",
      verticalPosition: "top",
      autoDismiss: true,
      closeable: true

    }
    return snackBarConfig;
  }

  ExportExcelUsingLib(dataJson: any[], iserror: boolean,excelName:string=Configuiconstant.VALIDEXCELNAME) {
    dataJson = this.SortExcelDataByOrderThenSheetName(dataJson);
    const workbook = new Excel.Workbook();
    let sheetinstance: Sheet;
    for (let index = 0; index < dataJson.length; index++) {
      const element = dataJson[index].Data;
      let worksheet: Excel.Worksheet;
      if (iserror && element.find((x: any) => x.Error != undefined && x.Error != '')) {
        worksheet = workbook.addWorksheet(dataJson[index].SheetName + '(E)', { properties: { showGridLines: false, tabColor: { argb: 'FFC0000' } } });
      }
      else {
        worksheet = workbook.addWorksheet(dataJson[index].SheetName);
      }
      sheetinstance = this.sheetclass.CresteSheetInstance(dataJson[index].SheetName);
      // Add the data to the worksheet
      sheetinstance.AddColumnInSheet(iserror, worksheet, this.confgiList, dataJson[index].SheetName);
      sheetinstance.AddBlankRow(worksheet, element)
      sheetinstance.ApplyValidation(worksheet);
      this.exhelper.ApplyCommonFunctionaltyInSheet(worksheet, iserror, element);
    }

   
    const filename: string = iserror ? Configuiconstant.ERROREXCELNAME : excelName;
    workbook.xlsx.writeBuffer()
      .then(buffer => FileSaver.saveAs(new Blob([buffer]), filename))
      .catch(err => console.log('Error writing excel export', err));
  }
  BulkOperationProcess(bulkData: any[]) {
    this.errorList = [];
    this.IsErrorExist = false;
    this.importdataCache=[];
    this.importdataCache = bulkData;
    this.bulkOperationRequest = [];
    this.bulkRequestInstance.Requests = this.bulkOperationRequest;

    //Order bulk data
    bulkData.sort((a, b) => a.Order - b.Order);

    if (bulkData.filter((x: any) => x.Order == Configuiconstant.FIRSTORDER).length > 0)//Process order 1 data
    {
      this.ProcessFirstOrderData(bulkData);
    }
    else if (bulkData.filter((x: any) => x.Order == Configuiconstant.SECONDORDER).length > 0)//Process order 2 data
    {
      this.ProcessSecondOrderData(bulkData);
    }
    else if (bulkData.filter((x: any) => x.Order == Configuiconstant.THIRDORDER).length > 0)//Process order 3 data
    {
      this.ProcessThirdOrderData(bulkData);
    }
    else if (bulkData.filter((x: any) => x.Order == Configuiconstant.FOURTHORDER).length > 0)//Process order 4 data
    {
      this.ProcessFourthOrderData(bulkData);
    }
    else if (bulkData.filter((x: any) => x.Order == Configuiconstant.FIFTHORDER).length > 0)//Process order 5 data
    {
      this.ProcessFifthOrderData(bulkData);
    } else {
      this.showloader = false;
      this.openErrorSnackbar("Please choose valid file to import!");
    }
  }
  ExportErrorExcel() {
    let jsonData: ErrorMapEntity[] = this.errorList;
    for (let index = 0; index < jsonData.length; index++) {
      let a1: any = jsonData[index].requestcorelationid;
      for (let index2 = 0; index2 < this.importdataCache.length; index2++) {
        let element = this.importdataCache[index2].Data;
        for (let index3 = 0; index3 < element.length; index3++) {
          let element2 = element[index3];
          if (element2.CorrelationId != undefined && element2.CorrelationId == a1) {
            this.importdataCache[index2].Data[index3][Configuiconstant.EXCELERRORCOLUMN] = jsonData[index].errormessge
          }
        }
      }
    }
    this.importdataCache.forEach((element: any) => {
      element.Data.forEach((a1: any) => { if (a1.CorrelationId != undefined) { delete a1.CorrelationId } })
    });
    if (this.importdataCache.length > 0) {
      this.ExportExcelUsingLib(this.importdataCache, true);
    }
  }
  private async ProcessFirstOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequestInstance.Requests = [];
    let sheetinstance: Sheet;
    let filterOrderFirstData = bulkData.filter((x: any) => x.Order == Configuiconstant.FIRSTORDER);
    if (filterOrderFirstData.length > 0) {
      for (let index = 0; index < filterOrderFirstData.length; index++) {
        sheetinstance = this.sheetclass.CresteSheetInstance(filterOrderFirstData[index].SheetName);
        sheetinstance.ProcessData(filterOrderFirstData, index, bulkData, this.importdataCache, this.bulkRequestInstance);
      }
    }
    if (this.bulkRequestInstance.Requests.length > 0) {
      const bulkProcessDataResponse = this.bulkOperationService.BulkOperationProcess(this.bulkRequestInstance);
      const bulkResult = await lastValueFrom(bulkProcessDataResponse).catch((error: HttpErrorResponse) => {
        this.showloader = false;
        this.openErrorSnackbar();
      });
      if (bulkResult != undefined) {
        let bulkidprocess: string = bulkResult.result.single.responses[0].body.bulkId;
        this.intervalid = setInterval((x: any) => {
          this.CheckFirstOrderDataProgress(bulkidprocess, bulkData);
        }, 5000);
      }
    }
    else {
      this.ProcessSecondOrderData(bulkData);
    }
  }
  private async CheckFirstOrderDataProgress(bulkidprocess: string, data: any) {
    const getBulkOpDetail = this.bulkOperationService.GetBulkOperationDetail(bulkidprocess);
    const bulkOpDetailResult = await lastValueFrom(getBulkOpDetail).catch((error: HttpErrorResponse) => {
      this.showloader = false;
      this.openErrorSnackbar();
    })
    if (bulkOpDetailResult != undefined && bulkOpDetailResult.result.single.responses[0].body.BulkStatus == 'Done') {
      clearInterval(this.intervalid);
      this.SeedErrorData(bulkOpDetailResult);
      if (data.find((x: any) => x.Order == Configuiconstant.SECONDORDER) != undefined) {
        this.ProcessSecondOrderData(data)
      }
      else if (data.find((x: any) => x.Order == Configuiconstant.THIRDORDER) != undefined) {
        this.ProcessThirdOrderData(data)
      }
      else if (data.find((x: any) => x.Order == Configuiconstant.FOURTHORDER) != undefined) {
        this.ProcessFourthOrderData(data)
      }
      else if (data.find((x: any) => x.Order == Configuiconstant.FIFTHORDER) != undefined) {
        this.ProcessFifthOrderData(data)
      }
      else {
        this.showloader = false;
        if (this.errorList.length > 0) {
          this.IsErrorExist = true;
          this.openWarningSnackbar();
        }
        else {
          this.refreshUploader.emit(true);
          this.openSuccessSnackbar();
        }
      }
    }
  }
  private async ProcessSecondOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequestInstance.Requests = [];
    let filterSecondOrderData = bulkData.filter((x: any) => x.Order == Configuiconstant.SECONDORDER);
    let sheetinstance: Sheet;
    if (filterSecondOrderData.length > 0) {
      for (let index = 0; index < filterSecondOrderData.length; index++) {
        let result = filterSecondOrderData[index].SheetName;
        sheetinstance = this.sheetclass.CresteSheetInstance(result);
        sheetinstance.ProcessData(filterSecondOrderData, index, bulkData, this.importdataCache, this.bulkRequestInstance);
      }
    }

    if (this.bulkRequestInstance.Requests.length != undefined && this.bulkRequestInstance.Requests.length > 0) {
      const bulkProcessDataResponse = this.bulkOperationService.BulkOperationProcess(this.bulkRequestInstance);
      const bulkResult = await lastValueFrom(bulkProcessDataResponse).catch((error: HttpErrorResponse) => {
        this.showloader = false;
        this.openErrorSnackbar();
      });
      if (bulkResult != undefined) {
        let bulkidprocess: string = bulkResult.result.single.responses[0].body.bulkId;
        this.intervalid = setInterval((x: any) => {
          this.CheckSecondOrderDataProgress(bulkidprocess, bulkData);
        }, 5000);
      }
    }
    else {
      this.ProcessThirdOrderData(bulkData);
    }
  }
  private async ProcessThirdOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequestInstance.Requests = [];
    let sheetinstance: Sheet;
    let filterThirdOrderData = bulkData.filter((x: any) => x.Order == Configuiconstant.THIRDORDER);
    if (filterThirdOrderData.length > 0) {
      for (let index = 0; index < filterThirdOrderData.length; index++) {
        sheetinstance = this.sheetclass.CresteSheetInstance(filterThirdOrderData[index].SheetName);
        sheetinstance.ProcessData(filterThirdOrderData, index, bulkData, this.importdataCache, this.bulkRequestInstance);
      }
    }

    if (this.bulkRequestInstance.Requests.length != undefined && this.bulkRequestInstance.Requests.length > 0) {
      const bulkProcessDataResponse = this.bulkOperationService.BulkOperationProcess(this.bulkRequestInstance);
      const bulkResult = await lastValueFrom(bulkProcessDataResponse).catch((error: HttpErrorResponse) => {
        this.showloader = false;
        this.openErrorSnackbar();
      });
      if (bulkResult != undefined) {
        let bulkidprocess: string = bulkResult.result.single.responses[0].body.bulkId;
        this.intervalid = setInterval((x: any) => {
          this.CheckThirdOrderDataProgress(bulkidprocess, bulkData);
        }, 5000);
      }
    }
    else {
      this.ProcessFourthOrderData(bulkData);
    }
  }
  private async CheckThirdOrderDataProgress(bulkidprocess: string, data: any[]) {
    const getBulkOpDetail = this.bulkOperationService.GetBulkOperationDetail(bulkidprocess);
    const bulkOpDetailResult = await lastValueFrom(getBulkOpDetail).catch((error: HttpErrorResponse) => {
      this.showloader = false;
      this.openErrorSnackbar();
    });;
    if (bulkOpDetailResult != undefined && bulkOpDetailResult.result.single.responses[0].body.BulkStatus == 'Done') {
      clearInterval(this.intervalid);
      this.SeedErrorData(bulkOpDetailResult);
      if (data.find((x: any) => x.Order == Configuiconstant.FOURTHORDER) != undefined) {
        this.ProcessFourthOrderData(data)
      }
      else if (data.find((x: any) => x.Order == Configuiconstant.FIFTHORDER) != undefined) {
        this.ProcessFifthOrderData(data)
      }
      else {
        this.showloader = false;
        if (this.errorList.length > 0) {
          this.IsErrorExist = true;
          this.openWarningSnackbar();
        }
        else {
          this.refreshUploader.emit(true);
          this.openSuccessSnackbar();
        }
      }
    }
  }
  private async CheckSecondOrderDataProgress(bulkidprocess: string, data: any[]) {
    const getBulkOpDetail = this.bulkOperationService.GetBulkOperationDetail(bulkidprocess);
    const bulkOpDetailResult = await lastValueFrom(getBulkOpDetail).catch((error: HttpErrorResponse) => {
      this.showloader = false;
      this.openErrorSnackbar();
    });;
    if (bulkOpDetailResult != undefined && bulkOpDetailResult.result.single.responses[0].body.BulkStatus == 'Done') {
      clearInterval(this.intervalid);
      this.SeedErrorData(bulkOpDetailResult);
      if (data.find((x: any) => x.Order == Configuiconstant.THIRDORDER) != undefined) {
        this.ProcessThirdOrderData(data)
      }
      else if (data.find((x: any) => x.Order == Configuiconstant.FOURTHORDER) != undefined) {
        this.ProcessFourthOrderData(data)
      }
      else if (data.find((x: any) => x.Order == Configuiconstant.FIFTHORDER) != undefined) {
        this.ProcessFifthOrderData(data)
      }
      else {
        this.showloader = false;
        if (this.errorList.length > 0) {
          this.IsErrorExist = true;
          this.openWarningSnackbar();
        }
        else {
          this.refreshUploader.emit(true);
          this.openSuccessSnackbar();
        }
      }
    }
  }
  private async ProcessFourthOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequestInstance.Requests = [];
    let sheetinstance: Sheet;
    let filterOrderFourthData = bulkData.filter((x: any) => x.Order == Configuiconstant.FOURTHORDER);
    if (filterOrderFourthData.length > 0) {
      for (let index = 0; index < filterOrderFourthData.length; index++) {
        sheetinstance = this.sheetclass.CresteSheetInstance(filterOrderFourthData[index].SheetName);
        sheetinstance.ProcessData(filterOrderFourthData, index, bulkData, this.importdataCache, this.bulkRequestInstance);
      }
    }
    if (this.bulkRequestInstance.Requests.length != undefined && this.bulkRequestInstance.Requests.length > 0) {
      const bulkProcessDataResponse = this.bulkOperationService.BulkOperationProcess(this.bulkRequestInstance);
      const bulkResult = await lastValueFrom(bulkProcessDataResponse).catch((error: HttpErrorResponse) => {
        this.showloader = false;
        this.openErrorSnackbar();
      });
      if (bulkResult != undefined) {
        let bulkidprocess: string = bulkResult.result.single.responses[0].body.bulkId;
        this.intervalid = setInterval((x: any) => {
          this.CheckFourthOrderDataProgress(bulkidprocess, bulkData);
        }, 5000);
      }
    }
    else {
      this.ProcessFifthOrderData(bulkData);
    }
  }
  private async CheckFourthOrderDataProgress(bulkidprocess: string, bulkData: any[]) {
    const getBulkOpDetail = this.bulkOperationService.GetBulkOperationDetail(bulkidprocess);
    const bulkOpDetailResult = await lastValueFrom(getBulkOpDetail).catch((error: HttpErrorResponse) => {
      this.showloader = false;
      this.openErrorSnackbar();
    });;
    if (bulkOpDetailResult != undefined && bulkOpDetailResult.result.single.responses[0].body.BulkStatus == 'Done') {
      clearInterval(this.intervalid);
      this.SeedErrorData(bulkOpDetailResult);
      if (bulkData.find((x: any) => x.Order == Configuiconstant.FIFTHORDER) != undefined) {
        this.ProcessFifthOrderData(bulkData)
      }
      else {
        this.showloader = false;
        if (this.errorList.length > 0) {
          this.IsErrorExist = true;
          this.openWarningSnackbar();
        }
        else {
          this.refreshUploader.emit(true);
          this.openSuccessSnackbar();
        }
      }
    }
  }
  private ProcessFifthOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequestInstance.Requests = [];
    //TODO
    if (this.bulkRequestInstance.Requests.length != undefined && this.bulkRequestInstance.Requests.length > 0) {
    }
    else {
      this.showloader = false;
      if (this.errorList.length > 0) {
        this.IsErrorExist = true;
        this.openWarningSnackbar();
      }
      else {
        this.refreshUploader.emit(true);
        this.openSuccessSnackbar();
      }
    }
  }
  private SeedErrorData(errorData: any) {
    for (let index = 0; index < errorData.result.single.responses.length; index++) {
      let element = errorData.result.single.responses[index];
      if (element.body != null && element.body.errors != null && element.body.errors.length > 0) {
        for (let indexerror = 0; indexerror < element.body.errors.length; indexerror++) {
          this.errorList.push({ requestcorelationid: element.body.errors[indexerror].detail, errormessge: element.body.errors[indexerror].message })
        }
      }
      else if (element.body != null && element.body.success == true) {
      }
    }
  }
  private SortExcelDataByOrderThenSheetName(datajson: any): any[] {
    return datajson.sort((a: any, b: any) => a.Order - b.Order).sort((a: any, b: any) => {
      const nameA = a.SheetName.toUpperCase(); // ignore upper and lowercase
      const nameB = b.SheetName.toUpperCase(); // ignore upper and lowercase
      if (nameA < nameB) {
        return -1;
      }
      if (nameA > nameB) {
        return 1;
      }
      // names must be equal
      return 0;
    });
  }
}
