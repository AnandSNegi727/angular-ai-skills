import { Injectable } from '@angular/core';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { BulkOperationService } from './bulk-operation.service';
import { lastValueFrom } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { MatSnackBar } from '@angular/material/snack-bar';
const EXCEL_TYPE = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8';
const EXCEL_EXTENSION = '.xlsx';
import * as Excel from 'exceljs';
import * as FileSaver from 'file-saver';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { ExcelDataValidationHelper } from '../helpers/ExcelDataValidationHelper';
import { Sheetfactory } from '../models/sheetfactory';
import { Sheet } from '../abstraction/sheet';

@Injectable({
  providedIn: 'root'
})
export class ExcelService {
  confgiList: any = jsonConfigListData;
  bulkRequest: BulkRequest = new BulkRequest();
  bulkOperationRequest: BulkOperationRequest[] = [];
  showloader: boolean = false;
  IsErrorExist: boolean = false;
  intervalid: any;
  iscorelationuse: boolean = false;//TODO
  errorList: any[] = [];
  ImportdataProcess: any = [];
  exhelper: ExcelDataValidationHelper = new ExcelDataValidationHelper();
  sheetclass: Sheetfactory = new Sheetfactory();
  constructor(private bulkOperationService: BulkOperationService, private _snackBar: MatSnackBar) {
  }


  ExportErrorExcel() {
    let jsonData: any[] = this.errorList;
    for (let index = 0; index < jsonData.length; index++) {
      let a1: any = jsonData[index].RequestCoorelationid;
      for (let index2 = 0; index2 < this.ImportdataProcess.length; index2++) {
        let element = this.ImportdataProcess[index2].Data;
        for (let index3 = 0; index3 < element.length; index3++) {
          let element2 = element[index3];
          if (element2.CorrelationId != undefined && element2.CorrelationId == a1) {
            this.ImportdataProcess[index2].Data[index3][Configuiconstant.EXCELERRORCOLUMN] = jsonData[index].exception
          }
        }
      }
    }
    this.ImportdataProcess.forEach((element: any) => {
      element.Data.forEach((a1: any) => { if (a1.CorrelationId != undefined) { delete a1.CorrelationId } })
    });
    if (this.ImportdataProcess.length > 0) {
      this.ExportExcelUsingLib(this.ImportdataProcess, true);
    }
  }

  //TODO(Need to apply condtion for bulk request)
  BulkOperationProcess(bulkData: any[]) {
    this.errorList = [];
    this.IsErrorExist = false;
    this.ImportdataProcess = [];
    this.ImportdataProcess = bulkData;
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = this.bulkOperationRequest;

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
    }
  }

  //Custom Mapper
  CustomMap<T, K>(array: T[], transform: (item: T) => K): K[] {
    const result: K[] = [];
    for (const item of array) {
      const transformedItem = transform(item);
      if (transformedItem !== null && transformedItem !== undefined) {
        result.push(transformedItem);
      }
    }
    return result;
  }

  private async ProcessFirstOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = [];
    let sheetinstance:Sheet;
    let filterOrderFirstData = bulkData.filter((x: any) => x.Order == Configuiconstant.FIRSTORDER);
    if (filterOrderFirstData.length > 0) {
      for (let index = 0; index < filterOrderFirstData.length; index++) {
        sheetinstance=this.sheetclass.CresteSheetInstance(filterOrderFirstData[index].SheetName);

        sheetinstance.ProcessData(filterOrderFirstData, index, bulkData,this.ImportdataProcess,this.bulkRequest);
      }
    }
    if (this.bulkRequest.Requests.length > 0) {      
      const bulkProcessDataResponse = this.bulkOperationService.BulkOperationProcess(this.bulkRequest);
      const bulkResult = await lastValueFrom(bulkProcessDataResponse).catch((error: HttpErrorResponse) => {
        this.showloader = false;
        this.exhelper.SnackbarOpen(this._snackBar, 'Error occured!');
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
      this.exhelper.SnackbarOpen(this._snackBar, 'Error occured!');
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
          this.exhelper.SnackbarOpen(this._snackBar, 'Saved successfully with error!','success-with-error-snackbar');
        }
        else {
          this.exhelper.SnackbarOpen(this._snackBar, 'Saved successfully','success-snackbar');
        }
      }
    }
  }
  async ProcessSecondOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = [];
    let filterSecondOrderData = bulkData.filter((x: any) => x.Order == Configuiconstant.SECONDORDER);
    let sheetinstance:Sheet;
    if (filterSecondOrderData.length > 0) {
      for (let index = 0; index < filterSecondOrderData.length; index++) {
        let result = filterSecondOrderData[index].SheetName;
        sheetinstance=this.sheetclass.CresteSheetInstance(result);
        if (result != undefined && result != null && result == Configuiconstant.PRINTER) {
          sheetinstance.ProcessData(filterSecondOrderData, index, bulkData,this.ImportdataProcess,this.bulkRequest);
        }
        else if (result != undefined && result != null && result == Configuiconstant.CONFIGDETAIL) {
          sheetinstance.ProcessData(filterSecondOrderData, index, bulkData,this.ImportdataProcess,this.bulkRequest);
        }
        else if (result != undefined && result != null && result == Configuiconstant.CONFIGPROPDETAIL) {
          sheetinstance.ProcessData(filterSecondOrderData, index, bulkData,this.ImportdataProcess,this.bulkRequest);
        }
        else if (result != undefined && result != null && result == Configuiconstant.FUNCAUTHREASON) {
          sheetinstance.ProcessData(filterSecondOrderData, index, bulkData,this.ImportdataProcess,this.bulkRequest);
        }
        else if (result != undefined && result != null && result == Configuiconstant.COUNTDOWNSHEETNAME) {
          sheetinstance.ProcessData(filterSecondOrderData, index, bulkData,this.ImportdataProcess,this.bulkRequest);
        }
        else {
          //TODO
        }
      }
    }

    if (this.bulkRequest.Requests.length != undefined && this.bulkRequest.Requests.length > 0) {
      const bulkProcessDataResponse = this.bulkOperationService.BulkOperationProcess(this.bulkRequest);
      const bulkResult = await lastValueFrom(bulkProcessDataResponse).catch((error: HttpErrorResponse) => {
        this.showloader = false;
        this.exhelper.SnackbarOpen(this._snackBar, 'Error occured!');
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

  async ProcessThirdOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = [];
    let sheetinstance:Sheet;
    let filterThirdOrderData = bulkData.filter((x: any) => x.Order == Configuiconstant.THIRDORDER);
    if (filterThirdOrderData.length > 0) {
      for (let index = 0; index < filterThirdOrderData.length; index++) {
        sheetinstance=this.sheetclass.CresteSheetInstance(filterThirdOrderData[index].SheetName);
        let result = filterThirdOrderData[index].SheetName;
        if (result != undefined && result != null && result===Configuiconstant.OUTLET) {
          sheetinstance.ProcessData(filterThirdOrderData, index, bulkData,this.ImportdataProcess,this.bulkRequest);
        }
        else {
          //TODO
        }
      }
    }

    if (this.bulkRequest.Requests.length != undefined && this.bulkRequest.Requests.length > 0) {
      const bulkProcessDataResponse = this.bulkOperationService.BulkOperationProcess(this.bulkRequest);
      const bulkResult = await lastValueFrom(bulkProcessDataResponse).catch((error: HttpErrorResponse) => {
        this.showloader = false;
        this.exhelper.SnackbarOpen(this._snackBar, 'Error occured!');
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

  async CheckThirdOrderDataProgress(bulkidprocess: string, data: any[]) {
    const getBulkOpDetail = this.bulkOperationService.GetBulkOperationDetail(bulkidprocess);
    const bulkOpDetailResult = await lastValueFrom(getBulkOpDetail).catch((error: HttpErrorResponse) => {
      this.showloader = false;
      this.exhelper.SnackbarOpen(this._snackBar, 'Error occured!');
    });;
    if (bulkOpDetailResult !=undefined && bulkOpDetailResult.result.single.responses[0].body.BulkStatus == 'Done') {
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
          this.exhelper.SnackbarOpen(this._snackBar, 'Saved successfully with error!','success-with-error-snackbar');
        }
        else {
          this.exhelper.SnackbarOpen(this._snackBar, 'Saved successfully','success-snackbar');
        }
      }
    }
  }

  async CheckSecondOrderDataProgress(bulkidprocess: string, data: any[]) {
    const getBulkOpDetail = this.bulkOperationService.GetBulkOperationDetail(bulkidprocess);
    const bulkOpDetailResult = await lastValueFrom(getBulkOpDetail).catch((error: HttpErrorResponse) => {
      this.showloader = false;
      this.exhelper.SnackbarOpen(this._snackBar, 'Error occured!');
    });;
    if (bulkOpDetailResult!=undefined && bulkOpDetailResult.result.single.responses[0].body.BulkStatus == 'Done') {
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
          this.exhelper.SnackbarOpen(this._snackBar, 'Saved successfully with error!','success-with-error-snackbar');
        }
        else {
          this.exhelper.SnackbarOpen(this._snackBar, 'Saved successfully','success-snackbar');
        }
      }
    }
  }
  async ProcessFourthOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = [];
    let sheetinstance:Sheet;
    let filterOrderFourthData = bulkData.filter((x: any) => x.Order == Configuiconstant.FOURTHORDER);
    if (filterOrderFourthData.length > 0) {
      for (let index = 0; index < filterOrderFourthData.length; index++) {
        sheetinstance=this.sheetclass.CresteSheetInstance(filterOrderFourthData[index].SheetName);
        sheetinstance.ProcessData(filterOrderFourthData, index, bulkData,this.ImportdataProcess,this.bulkRequest);
      }
    }
    if (this.bulkRequest.Requests.length != undefined && this.bulkRequest.Requests.length > 0) {      
      const bulkProcessDataResponse = this.bulkOperationService.BulkOperationProcess(this.bulkRequest);
      const bulkResult = await lastValueFrom(bulkProcessDataResponse).catch((error: HttpErrorResponse) => {
        this.showloader = false;
        this.exhelper.SnackbarOpen(this._snackBar, 'Error occured!');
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
  async CheckFourthOrderDataProgress(bulkidprocess: string, bulkData: any[]) {
    const getBulkOpDetail = this.bulkOperationService.GetBulkOperationDetail(bulkidprocess);
    const bulkOpDetailResult = await lastValueFrom(getBulkOpDetail).catch((error: HttpErrorResponse) => {
      this.showloader = false;
      this.exhelper.SnackbarOpen(this._snackBar, 'Error occured!');
    });;
    if (bulkOpDetailResult !=undefined && bulkOpDetailResult.result.single.responses[0].body.BulkStatus == 'Done') {
      clearInterval(this.intervalid);
      this.SeedErrorData(bulkOpDetailResult);
      if (bulkData.find((x: any) => x.Order == Configuiconstant.FIFTHORDER) != undefined) {
        this.ProcessFifthOrderData(bulkData)
      }
      else {
        this.showloader = false;
        if (this.errorList.length > 0) {
          this.IsErrorExist = true;
          this.exhelper.SnackbarOpen(this._snackBar, 'Saved successfully with error!','success-with-error-snackbar');
        }
        else {
          this.exhelper.SnackbarOpen(this._snackBar, 'Saved successfully','success-snackbar');
        }
      }
    }
  }
  ProcessFifthOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = [];
    //TODO
    if (this.bulkRequest.Requests.length != undefined && this.bulkRequest.Requests.length > 0) {
    }
    else {
      this.showloader = false;
      if (this.errorList.length > 0) {
        this.IsErrorExist = true;
        this.exhelper.SnackbarOpen(this._snackBar, 'Saved successfully with error!','success-with-error-snackbar');
      }
      else {
        this.exhelper.SnackbarOpen(this._snackBar, 'Saved successfully','success-snackbar');
      }
    }
  }
  SeedErrorData(errorData: any) {
    for (let index = 0; index < errorData.result.single.responses.length; index++) {
      let element = errorData.result.single.responses[index];
      if (element.body != null && element.body.errors != null && element.body.errors.length > 0) {
        if (this.iscorelationuse) {
          this.errorList.push({
            RequestCoorelationid: element.id, exception:
              element.body.errors[0].message == null ?
                element.body.errors[0].detail : element.body.errors[0].message
          })
        }
        else {
          for (let indexerror = 0; indexerror < element.body.errors.length; indexerror++) {
            this.errorList.push({ RequestCoorelationid: element.body.errors[indexerror].detail, exception: element.body.errors[indexerror].message })
          }
        }
      }
      else if (element.body != null && element.body.success == true) {
      }
    }
  }

  //TODO-Below logic will be changed accordingly if required once POC of excel completed
  ExportExcelUsingLib(dataJson: any[], iserror: boolean) {
    dataJson = this.SortExcelDataByOrderThenSheetName(dataJson);
    const workbook = new Excel.Workbook();
    let sheetinstance:Sheet;
    for (let index = 0; index < dataJson.length; index++) {
      const element = dataJson[index].Data;
      let worksheet: Excel.Worksheet;
      if (iserror && element.find((x: any) => x.Error != undefined && x.Error != '')) {
        worksheet = workbook.addWorksheet(dataJson[index].SheetName + '(E)', { properties: { showGridLines: false, tabColor: { argb: 'FFC0000' } } });
      }
      else {
        worksheet = workbook.addWorksheet(dataJson[index].SheetName);
      }

      sheetinstance= this.sheetclass.CresteSheetInstance(dataJson[index].SheetName);

      // Add the data to the worksheet
      switch (dataJson[index].SheetName) {
        case Configuiconstant.OUTLETTYPE:
        case Configuiconstant.PRINTER:
        case Configuiconstant.COUNTDOWNSHEETNAME:
        case Configuiconstant.OUTLET:
        case Configuiconstant.CONFIG:
        case Configuiconstant.CONFIGDETAIL:
        case Configuiconstant.CONFIGPROPDETAIL:
        case Configuiconstant.PROPERTY:
          sheetinstance.AddColumnInSheet(iserror, worksheet,this.confgiList,dataJson[index].SheetName);
          sheetinstance.AddBlankRow(worksheet,element)
          sheetinstance.ApplyValidation(worksheet);
          break;
        case Configuiconstant.FUNCAUTH:
        case Configuiconstant.FUNCAUTHREASON:
          sheetinstance.AddColumnInSheet(iserror, worksheet, this.confgiList, Configuiconstant.FUNCAUTHCONCATENATESHEETNAME)
          sheetinstance.AddBlankRow(worksheet, element);
          sheetinstance.ApplyValidation(worksheet);
          break;
        default:
          sheetinstance.AddColumnInSheet(iserror, worksheet,this.confgiList,dataJson[index].SheetName);
          sheetinstance.AddBlankRow(worksheet,element)
          sheetinstance.ApplyValidation(worksheet);
          break;
      }
      this.exhelper.ApplyCommonFunctionaltyInSheet(worksheet, iserror, element);
    }
    const filename: string = iserror ? Configuiconstant.ERROREXCELNAME : Configuiconstant.VALIDEXCELNAME;
    workbook.xlsx.writeBuffer()
      .then(buffer => FileSaver.saveAs(new Blob([buffer]), filename))
      .catch(err => console.log('Error writing excel export', err));
  }
  SortExcelDataByOrderThenSheetName(datajson: any): any[] {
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
