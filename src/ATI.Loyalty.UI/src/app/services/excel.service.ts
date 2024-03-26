import { Injectable } from '@angular/core';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { BulkOperationService } from './bulk-operation.service';
import { Property } from '../models/property';
import { lastValueFrom } from 'rxjs';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { MatSnackBar } from '@angular/material/snack-bar';
const EXCEL_TYPE = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8';
const EXCEL_EXTENSION = '.xlsx';
import * as Excel from 'exceljs';
import * as FileSaver from 'file-saver';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { ExcelDataValidationHelper } from '../helpers/ExcelDataValidationHelper';
import { Countdownsheet } from '../models/countdownsheet';

@Injectable({
  providedIn: 'root'
})
export class ExcelService {
  confgiList: any = jsonConfigListData;
  header: any[][] = [];
  FinalErrorList: any = [];
  propertyErrorList: any = [];
  printerErrorList: any = [];
  requestbody: any[] = [];
  bulkRequest: BulkRequest = new BulkRequest();
  bulkOperationRequest: BulkOperationRequest[] = [];
  showloader: boolean = false;
  IsErrorExist: boolean = false;
  intervalid: any;
  iscorelationuse: boolean = false;//TODO
  errorList: any[] = [];
  ImportdataProcess: any = [];
  exhelper: ExcelDataValidationHelper = new ExcelDataValidationHelper();
  countdwnsheet: Countdownsheet = new Countdownsheet();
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
    let filterOrderFirstData = bulkData.filter((x: any) => x.Order == Configuiconstant.FIRSTORDER);
    if (filterOrderFirstData.length > 0) {
      for (let index = 0; index < filterOrderFirstData.length; index++) {
        if (filterOrderFirstData[index].SheetName == Configuiconstant.PROPERTY) {
          this.ProcessPropertyData(filterOrderFirstData, index, bulkData);
        }
        else if (filterOrderFirstData[index].SheetName == Configuiconstant.OUTLETTYPE) {
          this.ProcessOutletTypeData(filterOrderFirstData, index, bulkData);
        }
        else if (filterOrderFirstData[index].SheetName == Configuiconstant.FUNCAUTH) {
          this.ProcessFunAuthData(filterOrderFirstData, index, bulkData);
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Tier Name'] != undefined)) {
          //TODO -Configure Tier code goes here
        }
        else if (filterOrderFirstData[index].SheetName == Configuiconstant.CONFIG) {
          this.ProcessConfigData(filterOrderFirstData, index, bulkData);
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Configure Enrollment Defaults'] != undefined)) {
          //TODO -Configure Enrollment Defaults code goes here
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Configure Duplicate Criteria'] != undefined)) {
          //TODO -Configure Duplicate Criteria code goes here
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Identification Type'] != undefined)) {
          //TODO -Configure Identification code goes here
        }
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
  ProcessFunAuthData(filterOrderFirstData: any[], index: number, bulkData: any[]) {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.FUNCAUTH;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': '1' };
        v1.Method = HttpMethod[HttpMethod.Put];
        let urlextension: string = '';
        if (filterOrderFirstData[index].Data[index1].Id !== undefined) {
          urlextension = `/${filterOrderFirstData[index].Data[index1].Id}`;
        }
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}FunctionAuthorization${urlextension}`;
        v1.Body = this.GetFuncAuthData(filterOrderFirstData[index].Data[index1], guid);
        if (this.ImportdataProcess[indexget] != undefined) { this.ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        this.bulkRequest.Requests.push(v1);
      }
    }
  }
  ProcessConfigData(filterOrderFirstData: any[], index: number, bulkData: any[]) {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.CONFIG;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': '1' };
        v1.Method = HttpMethod[HttpMethod.Patch];
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}configData`;
        v1.Body = this.GetConfigData(filterOrderFirstData[index].Data[index1], guid);
        if (this.ImportdataProcess[indexget] != undefined) { this.ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        this.bulkRequest.Requests.push(v1);
      }
    }
  }
  GetConfigData(data: any, guid: string): object | undefined {
    let configBody: any = {
      Config: {
        ConfigID: data['Id'], ConfigCode: data['ConfigCode'], ConfigDescription: data['ConfigDescription'],
        ConfigValue1: data.ConfigValue1 != undefined ? data.ConfigValue1 : '',
        ConfigValue2: data.ConfigValue2 != undefined ? data.ConfigValue2 : '',
        GroupFlag: data['GroupFlag'], GroupDictionary: data['GroupDictionary']
      },
      ConfigDetails: [],
      ConfigPropDetails: [],
      Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
    }
    return configBody;
  }
  private ProcessOutletTypeData(filterOrderFirstData: any[], index: number, bulkData: any[]) {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1]['Add/Update'] == true) {
        const isLargeNumber = (element1: any) => element1.Data.find((y: any) => y['Outlet Type'] != undefined);
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': '1' };
        v1.Method = filterOrderFirstData[index].Data[index1].Id == undefined || filterOrderFirstData[index].Data[index1].Id === '' ? HttpMethod[HttpMethod.Post] : HttpMethod[HttpMethod.Put];
        let urlextension: string = '';
        if (filterOrderFirstData[index].Data[index1].Id !== undefined) {
          urlextension = `/${filterOrderFirstData[index].Data[index1].Id}`;
        }
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}outlettype${urlextension}`;
        v1.Body = this.GetOutletType(filterOrderFirstData[index].Data[index1], guid);
        if (this.ImportdataProcess[indexget] != undefined) { this.ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        this.bulkRequest.Requests.push(v1);
      }
    }
  }
  private ProcessPropertyData(filterOrderFirstData: any[], index: number, bulkData: any[]) {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1]['Add/Update'] != '' && filterOrderFirstData[index].Data[index1]['Add/Update'] == true) {
        const isLargeNumber = (element1: any) => element1.Data.find((y: any) => y['Child Property'] != undefined);
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': '1' };
        v1.Method = filterOrderFirstData[index].Data[index1].Id == undefined || filterOrderFirstData[index].Data[index1].Id === '' ? HttpMethod[HttpMethod.Post] : HttpMethod[HttpMethod.Put];
        v1.Url = `${environment.web_api_url}${environment.web_propertyeapi_url}propertyInfo`;
        v1.Body = this.GetDataPropertyBody(filterOrderFirstData[index].Data[index1], guid);
        if (this.ImportdataProcess[indexget] != undefined) { this.ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        this.bulkRequest.Requests.push(v1);
      }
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
    let printerAddRequestBody: any[] = [];
    let printerUpdateRequestBody: any[] = [];
    if (filterSecondOrderData.length > 0) {
      for (let index = 0; index < filterSecondOrderData.length; index++) {
        let result = filterSecondOrderData[index].SheetName;
        if (result != undefined && result != null && result == Configuiconstant.PRINTER) {
          for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
            if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
              const isLargeNumber = (element1: any) => element1.Data.find((y: any) => y['Printer Path'] != undefined);
              let indexget = bulkData.findIndex(isLargeNumber);
              let d1 = filterSecondOrderData[index].Data[index1];
              let d2 = crypto.randomUUID();
              if (d1.Id == undefined) {
                let printerAddBodySend: any = {
                  PrinterPath: d1['Printer Path'], PropertyCode: d1['Property Code'],
                  extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
                };
                if (this.ImportdataProcess[indexget] != undefined) { this.ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
                printerAddRequestBody.push(printerAddBodySend);
              }
              else {
                let printerEditBodySend: any = {
                  PrinterID: d1.Id,
                  PrinterPath: d1['Printer Path'], PropertyCode: d1['Property Code'],
                  extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
                };
                if (this.ImportdataProcess[indexget] != undefined) { this.ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
                printerUpdateRequestBody.push(printerEditBodySend);
              }
            }
          }
          if (printerAddRequestBody.length > 0) {
            let v1 = new BulkOperationRequest();
            const guid = crypto.randomUUID();
            v1.Id = guid;
            v1.Headers = { 'UserId': '1' };
            v1.Method = HttpMethod[HttpMethod.Post];
            v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}Printer`;
            v1.Body = printerAddRequestBody
            this.bulkRequest.Requests.push(v1);
          }

          if (printerUpdateRequestBody.length > 0) {
            let v2 = new BulkOperationRequest();
            const guid1 = crypto.randomUUID();
            v2.Id = guid1;
            v2.Headers = { 'UserId': '1' };
            v2.Method = HttpMethod[HttpMethod.Put];
            v2.Url = `${environment.web_api_url}${environment.web_backendeapi_url}Printer`;
            v2.Body = printerUpdateRequestBody
            this.bulkRequest.Requests.push(v2);
          }
        }
        else if (result != undefined && result != null && result == Configuiconstant.CONFIGDETAIL) {
          this.ProcessConfigDetailData(filterSecondOrderData, index, bulkData);
        }
        else if (result != undefined && result != null && result == Configuiconstant.CONFIGPROPDETAIL) {
          this.ProcessConfigPropDetailData(filterSecondOrderData, index, bulkData);
        }
        else if (result != undefined && result != null && result == Configuiconstant.FUNCAUTHREASON) {
          this.ProcessFuncAuthReasonData(filterSecondOrderData, index, bulkData);
        }
        else if (result != undefined && result != null && result == Configuiconstant.COUNTDOWNSHEETNAME) {
          this.countdwnsheet.ProcessData(filterSecondOrderData, index, bulkData,this.ImportdataProcess,this.bulkRequest) ;//.ProcessFuncAuthReasonData(filterSecondOrderData, index, bulkData);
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
  ProcessFuncAuthReasonData(filterOrderSecondData: any[], index: number, bulkData: any[]) {
    let configdetailData: any[] = [];
    for (let index1 = 0; index1 < filterOrderSecondData[index].Data.length; index1++) {
      if (filterOrderSecondData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterOrderSecondData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.FUNCAUTHREASON;
        let indexget = bulkData.findIndex(isLargeNumber);
        let d1 = filterOrderSecondData[index].Data[index1];
        let d2 = crypto.randomUUID();
        configdetailData.push({
          ReasonID: this.isEmpty(d1.Id) ? 0 : d1.Id,
          Reason: d1.Reason,
          Active: d1.Active,
          FunctionName: d1['Function Name'],
          Extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
        });
        if (this.ImportdataProcess[indexget] != undefined) { this.ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
      }
    }
    if (configdetailData.length > 0) {
      let bulkRequestToSend = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      bulkRequestToSend.Id = guid;
      bulkRequestToSend.Headers = { 'UserId': '1' };
      bulkRequestToSend.Method = HttpMethod[HttpMethod.Put];
      bulkRequestToSend.Url = `${environment.web_api_url}${environment.web_backendeapi_url}FunctionAuthorization/1`;
      bulkRequestToSend.Body =
      {
        IsUpdated: true,
        IsFunctionAuthorizationUpdateRequired: false,
        Reasons: configdetailData,
        Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
      }
      this.bulkRequest.Requests.push(bulkRequestToSend);
    }
  }
  ProcessConfigPropDetailData(filterSecondOrderData: any[], index: number, bulkData: any[]) {
    let configpropdetailData: any[] = [];
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.CONFIGPROPDETAIL;
        let indexget = bulkData.findIndex(isLargeNumber);
        let d1 = filterSecondOrderData[index].Data[index1];
        let d2 = crypto.randomUUID();
        configpropdetailData.push({
          ConfigPropDetailID: this.isEmpty(d1.Id) ? 0 : d1.Id,
          ConfigId: this.isEmpty(d1.ConfigId) ? 0 : d1.ConfigId,
          ConfigCode: d1.ConfigCode, ActiveFlag: d1.ActiveFlag, CorpProp: d1.CorpProp,
          ConfigValue1: d1.ConfigValue1 != undefined ? d1.ConfigValue1.toString() : '',
          ConfigValue2: d1.ConfigValue2 != undefined ? d1.ConfigValue2.toString() : '',
          ConfigValue3: d1.ConfigValue3 != undefined ? d1.ConfigValue3.toString() : '',
          ConfigValue4: d1.ConfigValue4 != undefined ? d1.ConfigValue4.toString() : '',
          ConfigValue5: d1.ConfigValue5 != undefined ? d1.ConfigValue5.toString() : '',
          ConfigValue6: d1.ConfigValue6 != undefined ? d1.ConfigValue6.toString() : '',
          Extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
        });
        if (this.ImportdataProcess[indexget] != undefined) { this.ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
      }
    }
    if (configpropdetailData.length > 0) {
      let bulkRequestToSend = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      bulkRequestToSend.Id = guid;
      bulkRequestToSend.Headers = { 'UserId': '1' };
      bulkRequestToSend.Method = HttpMethod[HttpMethod.Patch];
      bulkRequestToSend.Url = `${environment.web_api_url}${environment.web_backendeapi_url}configData`;
      bulkRequestToSend.Body = {
        Config: null,
        ConfigDetails: null,
        ConfigPropDetails: configpropdetailData,
        Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
      }
      this.bulkRequest.Requests.push(bulkRequestToSend);
    }
  }
  isEmpty(val: any) {
    return (val === undefined || val == null || val.length <= 0) ? true : false;
  }

  ProcessConfigDetailData(filterOrderFirstData: any[], index: number, bulkData: any[]) {
    let configdetailData: any[] = [];
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.CONFIGDETAIL;
        let indexget = bulkData.findIndex(isLargeNumber);
        let d1 = filterOrderFirstData[index].Data[index1];
        let d2 = crypto.randomUUID();
        configdetailData.push({
          ConfigDetailID: d1.Id, ConfigID: d1.ConfigId,
          ConfigValue1: d1.ConfigValue1 != undefined ? d1.ConfigValue1.toString() : '',
          ConfigValue2: d1.ConfigValue2 != undefined ? d1.ConfigValue2.toString() : '',
          ConfigValue3: d1.ConfigValue3 != undefined ? d1.ConfigValue3.toString() : '',
          ConfigValue4: d1.ConfigValue4 != undefined ? d1.ConfigValue4.toString() : '',
          ConfigValue5: d1.ConfigValue5 != undefined ? d1.ConfigValue5.toString() : '',
          ConfigValue6: d1.ConfigValue6 != undefined ? d1.ConfigValue6.toString() : '',
          Extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
        });
        if (this.ImportdataProcess[indexget] != undefined) { this.ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
      }
    }
    if (configdetailData.length > 0) {
      let bulkRequestToSend = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      bulkRequestToSend.Id = guid;
      bulkRequestToSend.Headers = { 'UserId': '1' };
      bulkRequestToSend.Method = HttpMethod[HttpMethod.Patch];
      bulkRequestToSend.Url = `${environment.web_api_url}${environment.web_backendeapi_url}configData`;
      bulkRequestToSend.Body =
      {
        Config: null,
        ConfigDetails: configdetailData,
        ConfigPropDetails: [],
        Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
      }

      this.bulkRequest.Requests.push(bulkRequestToSend);
    }
  }

  async ProcessThirdOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = [];
    let outletbody: any[] = [];
    let filterThirdOrderData = bulkData.filter((x: any) => x.Order == Configuiconstant.THIRDORDER);
    if (filterThirdOrderData.length > 0) {
      for (let index = 0; index < filterThirdOrderData.length; index++) {
        let result = filterThirdOrderData[index].Data.find((x: any) => x['POS Id'] != undefined);//Property Post/Put/Delete
        if (result != undefined && result != null) {
          this.ProcessOutletData(filterThirdOrderData, index, bulkData, outletbody);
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
  private ProcessOutletData(filterThirdOrderData: any[], index: number, bulkData: any[], outletbody: any[]) {
    for (let index1 = 0; index1 < filterThirdOrderData[index].Data.length; index1++) {
      if (filterThirdOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterThirdOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.Data.find((y: any) => y['POS Id'] != undefined);
        let indexget = bulkData.findIndex(isLargeNumber);
        let d1 = filterThirdOrderData[index].Data[index1];
        let d2 = crypto.randomUUID();
        let outletbodysend: any = {
          Id: d1.Id == '' ? null : d1.Id,
          propertyID: 1, corpProp: d1['CorpProp'], name: d1['Outlet Name'], description: d1['Outlet Description'], formType: d1.Form,
          outletType: d1['Outlet Type'], autoSettle: d1['Auto Settle Comps'], posid: d1['POS Id'],
          printerPath: d1.Printer, active: d1.Active,
          extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
        };
        if (this.ImportdataProcess[indexget] != undefined) { this.ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
        outletbody.push(outletbodysend);
      }
    }
    let v1 = new BulkOperationRequest();
    const guid = crypto.randomUUID();
    v1.Id = guid;
    v1.Headers = { 'UserId': '1' };
    v1.Method = HttpMethod[HttpMethod.Patch];
    v1.Url = `${environment.web_api_url}${environment.web_propertyeapi_url}outlet`;
    v1.Body = outletbody;
    this.bulkRequest.Requests.push(v1);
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
  ProcessFourthOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = [];
    //TODO
    if (this.bulkRequest.Requests.length != undefined && this.bulkRequest.Requests.length > 0) {
    }
    else {
      this.ProcessFifthOrderData(bulkData);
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
  GetDataPropertyBody(data: any, guildid: string): Property | undefined {
    let propertyInstance: Property = new Property();
    propertyInstance.PropertyName = data.Name;
    propertyInstance.PropertyDesc = data.Description;
    propertyInstance.Region = data.Region;
    propertyInstance.ZipCode = data.Zipcode;
    propertyInstance.PropCode = data['Prop Code'];
    propertyInstance.CorpProp = data['Corp Prop ID'];
    propertyInstance.CorpPropMsg = data['Corp Prop Message'];
    propertyInstance.TimeZone = data.Timezone;
    propertyInstance.CompXchLevel = data['Comps Exchange Level'];
    propertyInstance.ParentPropertyName = data['Parent Property Name'];
    propertyInstance.ChildProperty = data['Child Property'];
    propertyInstance.CalcComps = data['Calc Comps'];
    propertyInstance.CalcPoints = data['Calc Points'];
    propertyInstance.CalcTierPoints = data['Calc Tier Points'];
    propertyInstance.IsNonCasino = data['Non Casino'];
    propertyInstance.OasisCasinoCode = data['Casino Code'];
    propertyInstance.IncludePromoPlayed = data['Include Promo Played'];
    propertyInstance.DiscretionaryCompsEnabled = data['Discretionary Comps'];
    propertyInstance.S2sClientURL = data.S2sClientURL;
    propertyInstance.ListenerServiceURL = data.ListenerServiceURL;
    propertyInstance.CompXchContributeForeign = data['Comp Exchange Foreign Contribution'];
    propertyInstance.CompXchLevel = data['Comps Exchange Level'];
    propertyInstance.DayLightSavingEnabled = data['Enable Daylight Savings'];
    propertyInstance.TimeZoneDiff = data.Offset;
    propertyInstance.UniversalPromoMethod = data.UniversalPromoMethod
    propertyInstance.Extensions = [{ "name": "UniqueIdentifier", "value": guildid }]
    propertyInstance.PropertyActive = data.Active;
    return propertyInstance;
  }
  GetOutletType(data: any, guildid: string) {
    let d2: any = {
      OutletType: data['Outlet Type'],
      OutletTypeDesc: data['Description'],
      Active: data['Active'],
      External: data['External'],
      Freeplay: data['Freeplay'],
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
    }
    return d2;
  }
  GetFuncAuthData(data: any, guildid: string) {
    let d2: any = {
      FuctionId: data['Id'],
      FunctionName: data['Function Name'],
      PasswordRequired: data['PasswordRequired'],
      ReasonRequired: data['ReasonRequired'],
      CommentRequired: data['CommentRequired'],
      PasswordVisible: data['PasswordVisible'],
      ReasonVisible: data['ReasonVisible'],
      CommentVisible: data['CommentVisible'],
      SecondaryUserAuthorization: data['Secondary User Authorization'],
      SecondaryUserAuthorizationVisible: data['Secondary User Authorization'],
      Reasons: null,
      IsUpdated: true,
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
    }
    return d2;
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
    for (let index = 0; index < dataJson.length; index++) {
      const element = dataJson[index].Data;
      let worksheet: Excel.Worksheet;
      if (iserror && element.find((x: any) => x.Error != undefined && x.Error != '')) {
        worksheet = workbook.addWorksheet(dataJson[index].SheetName + '(E)', { properties: { showGridLines: false, tabColor: { argb: 'FFC0000' } } });
      }
      else {
        worksheet = workbook.addWorksheet(dataJson[index].SheetName);
      }
      // Add the data to the worksheet
      switch (dataJson[index].SheetName) {
        case Configuiconstant.OUTLETTYPE:
          this.AddOutletTypeColumns(iserror, worksheet);
          worksheet.addRows(element);
          break;
        case Configuiconstant.OUTLET:
          this.AddOutletColumns(iserror, worksheet);
          worksheet.addRows(element);
          break;
        case Configuiconstant.CONFIG:
          this.AddConfigColumns(iserror, worksheet);
          worksheet.addRows(element);
          //Need to add blank row so that we can duplicate the same to desired number of blank row
          worksheet.addRow({ Id: '', ConfigId: '', 'Add/Update': '', ConfigCode: '', ConfigDescription: '', ConfigValue1: '', ConfigValue2: '', GroupFlag: '', GroupDictionary: '' });
          let lastrowdata: any = worksheet.lastRow?.number
          worksheet.duplicateRow(lastrowdata, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
          //Adding data validation
          this.exhelper.AddValidationInConfigSheet(worksheet);
          break;
        case Configuiconstant.CONFIGDETAIL:
          this.AddConfigDetailColumns(iserror, worksheet);
          worksheet.addRows(element);
          //Need to add blank row so that we can duplicate the same to desired number of blank row
          worksheet.addRow({
            Id: '', ConfigId: '', 'Add/Update': '', ConfigCode: '', ConfigValue1: '', ConfigValue2: '', ConfigValue3: '', ConfigValue4: '', ConfigValue5: '', ConfigValue6: ''
          });
          let lastrowdataconfig: any = worksheet.lastRow?.number
          worksheet.duplicateRow(lastrowdataconfig, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
          //Adding data validation
          this.exhelper.AddValidationInConfigDetailSheet(worksheet);
          worksheet.getColumnKey('ConfigId').hidden = true; //Hiding id column in excel
          break;
        case Configuiconstant.CONFIGPROPDETAIL:
          this.AddConfigPropDetailColumns(iserror, worksheet);
          worksheet.addRows(element);
          //Need to add blank row so that we can duplicate the same to desired number of blank row
          worksheet.addRow({
            Id: '', ConfigId: '', 'Add/Update': '', ConfigCode: '', CorpProp: '', ActiveFlag: '',
            ConfigValue1: '', ConfigValue2: '', ConfigValue3: '',
            ConfigValue4: '', ConfigValue5: '', ConfigValue6: ''
          });
          let num1: any = worksheet.lastRow?.number
          worksheet.duplicateRow(num1, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
          //Adding data validation
          this.exhelper.AddValidationInConfigPropSheet(worksheet);
          worksheet.getColumnKey('ConfigId').hidden = true; //Hiding id column in excel
          break;
        case Configuiconstant.PRINTER:
          this.AddPrinterColumns(iserror, worksheet);
          worksheet.addRows(element);
          break;
        case Configuiconstant.PROPERTY:
          this.AddPropertyColumns(iserror, worksheet);
          worksheet.addRows(element);
          //Need to add blank row so that we can duplicate the same to desired number of blank row
          worksheet.addRow({
            Id: '', 'Add/Update': '', Name: '', Description: '', 'Active': '', Region: '', Zipcode: '', 'Prop Code': '', 'Corp Prop ID': '', 'Corp Prop Message': '', 'Timezone': '', Offset: '', 'Comps Exchange Level': '',
            'Casino Code': '', 'Parent Property Name': '', 'Child Property': '', 'Calc Comps': '', 'Calc Points': '', 'Calc Tier Points': '', 'Non Casino': '', 'Include Free Play': '', 'Comps on DAP': '',
            'Comp Exchange Foreign Contribution': '', 'Enable Daylight Savings': '', 'Discretionary Comps': '', 'Include Promo Played': '', 'UniversalPromoMethod': '', 'S2sClientURL': '',
            'ListenerServiceURL': ''
          });
          let num: any = worksheet.lastRow?.number
          worksheet.duplicateRow(num, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
          //Adding data validation
          this.exhelper.AddValidationInPropertySheet(worksheet);
          break;
        case Configuiconstant.FUNCAUTH:
          this.AddFuncAuthColumns(iserror, worksheet);
          worksheet.addRows(element);
          //Need to add blank row so that we can duplicate the same to desired number of blank row
          worksheet.addRow({
            Id: '', 'Add/Update': '', 'Function Name': '', 'PasswordRequired': '', 'ReasonRequired': '',
            'CommentRequired': '', 'PasswordVisible': '', ReasonVisible: '',
            'CommentVisible': '', 'Secondary User Authorization': ''
          });
          let num2: any = worksheet.lastRow?.number
          worksheet.duplicateRow(num2, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
          worksheet.eachColumnKey((x: Excel.Column) => {
            if (x.key != 'Id' && x.key != 'Function Name') {
              x.protection = { locked: false }
              if (x.key != 'Error')
                this.exhelper.AddValidationInFuncAuthSheet(worksheet, x.key);
            }
          })
          worksheet.protect('', {});
          break;
        case Configuiconstant.FUNCAUTHREASON:
          this.AddFuncAuthReasonColumns(iserror, worksheet);
          worksheet.addRows(element);
          //Need to add blank row so that we can duplicate the same to desired number of blank row
          worksheet.addRow({
            Id: '', 'Add/Update': '', 'Function Name': '', 'Reason': '', 'Active': ''
          });
          let num3: any = worksheet.lastRow?.number
          worksheet.duplicateRow(num3, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
          worksheet.eachColumnKey((x: Excel.Column) => {
            if (x.key != 'Id') {
              x.protection = { locked: false }
              if (x.key != 'Function Name' && x.key != 'Error') {
                this.exhelper.AddValidationInFuncAuthSheet(worksheet, x.key);
              }
            }
          })
          worksheet.protect('', {});
          break;
        case Configuiconstant.COUNTDOWNSHEETNAME:
          this.AddCountdownColumns(iserror, worksheet);
          this.countdwnsheet.AddSheet(iserror, worksheet, this.confgiList)
          worksheet.addRows(element);
          //Need to add blank row so that we can duplicate the same to desired number of blank row
          worksheet.addRow({
            Id: '', 'Add/Update': '', 'PropertyCode': '', 'Tier': '', 'Game Type': '',
            'Subgame Type': '','Meter Denom': '','Subgame Denom': '','Coin In': '','Balance Earned': '',
            'AccountId':'',Active:''
          });
          let num4: any = worksheet.lastRow?.number
          worksheet.duplicateRow(num4, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
          worksheet.eachColumnKey((x: Excel.Column, index: number) => {
            console.log(x.number)
            if (x.key != 'Id') {
              x.protection = { locked: false }
              this.exhelper.AddValidationInSCountdownsheet(worksheet)
            }
          })
          worksheet.protect('', {});
          break;
        default:
          break;
      }
      this.exhelper.ApplyCommonFunctionaltyInSheet(worksheet, iserror, element);
    }
    const filename: string = iserror ? Configuiconstant.ERROREXCELNAME : Configuiconstant.VALIDEXCELNAME;
    workbook.xlsx.writeBuffer()
      .then(buffer => FileSaver.saveAs(new Blob([buffer]), filename))
      .catch(err => console.log('Error writing excel export', err));
  }

  AddFuncAuthReasonColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    worksheet.columns = this.confgiList.configurations.find((x: any) => x.sheetname == Configuiconstant.FUNCAUTHCONCATENATESHEETNAME).excelheaderreason;
    if (!iserror)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
  }
  AddFuncAuthColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    worksheet.columns = this.confgiList.configurations.find((x: any) => x.sheetname == Configuiconstant.FUNCAUTHCONCATENATESHEETNAME).excelheader;
    if (!iserror)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
  }

  private AddPropertyColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    worksheet.columns = this.confgiList.configurations.find((x: any) => x.sheetname == Configuiconstant.PROPERTY).excelheader;
    if (!iserror)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
  }
  private AddPrinterColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    worksheet.columns = this.confgiList.configurations.find((x: any) => x.sheetname == Configuiconstant.PRINTER).excelheader;
    if (!iserror)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
  }
  private AddOutletTypeColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    worksheet.columns = this.confgiList.configurations.find((x: any) => x.sheetname == Configuiconstant.OUTLETTYPE).excelheader;
    if (!iserror)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
  }
  private AddOutletColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    worksheet.columns = this.confgiList.configurations.find((x: any) => x.sheetname == Configuiconstant.OUTLET).excelheader;
    if (!iserror)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
  }
  private AddConfigColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    worksheet.columns = this.confgiList.configurations.find((x: any) => x.sheetname == Configuiconstant.CONFIG).excelheader;
    if (!iserror)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
  }
  private AddConfigDetailColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    worksheet.columns = this.confgiList.configurations.find((x: any) => x.sheetname == Configuiconstant.CONFIGDETAIL).excelheader;
    if (!iserror)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
  }
  private AddConfigPropDetailColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    worksheet.columns = this.confgiList.configurations.find((x: any) => x.sheetname == Configuiconstant.CONFIGPROPDETAIL).excelheader;
    if (!iserror)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
  }
  private AddCountdownColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    worksheet.columns = this.confgiList.configurations.find((x: any) => x.sheetname == Configuiconstant.COUNTDOWNSHEETNAME).excelheader;
    if (!iserror)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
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
