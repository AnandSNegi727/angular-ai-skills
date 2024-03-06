import { Injectable } from '@angular/core';
import * as XLSX from 'xlsx';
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

@Injectable({
  providedIn: 'root'
})
export class ExcelService {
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

  constructor(private bulkOperationService: BulkOperationService, private http: HttpClient, private _snackBar: MatSnackBar) { }

  ExportExcel(json: any[], excelFileName: string, IsErrorExist: boolean): void {
    const workbook = XLSX.utils.book_new();
    if (json.length > 0) {
      for (let index = 0; index < json.length; index++) {
        const outboundWorksheet: XLSX.WorkSheet = XLSX.utils.json_to_sheet(json[index].Data);
        XLSX.utils.sheet_add_aoa(outboundWorksheet, this.Getheader(json[index].Data, IsErrorExist));//TODO
        //Starting in the second row to avoid overriding and skipping headers
        XLSX.utils.sheet_add_json(outboundWorksheet, json[index].Data, { origin: 'A2', skipHeader: true });
        XLSX.utils.book_append_sheet(workbook, outboundWorksheet, this.GetSheetName(json[index].Data, json[index].SheetName));
      }
    }
    else {
      const outboundWorksheet: XLSX.WorkSheet = XLSX.utils.json_to_sheet(json);
      //Starting in the second row to avoid overriding and skipping headers
      XLSX.utils.sheet_add_json(outboundWorksheet, json, { origin: 'A2', skipHeader: true });
      XLSX.utils.book_append_sheet(workbook, outboundWorksheet, 'Sheet1');//TODO
    }
    const excelBuffer: any = XLSX.writeFile(workbook, excelFileName + '.xlsx');
  }

  private GetSheetName(json: any[], sheet: string): string | undefined {
    return sheet + this.ErrorExistText(json);
  }

  private ErrorExistText(data1: any) {
    let returndata: string = '' + data1.find((x: any) => x.Error) == undefined || data1.find((x: any) => x.Error) == null ? '' : '(E)' + ''
    return returndata;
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
            this.ImportdataProcess[index2].Data[index3]['Error'] = jsonData[index].exception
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


  //TODO:
  private Getheader(data: any, errorOccured: boolean): any[][] {
    if (data[0].OutletType != null) {
      this.header = [
        ['Id', 'Outlet Type', 'Description', 'Active', 'External', 'Freeplay', 'Add/Update']
      ];
    }
    else if (data[0].Posid != null) {
      this.header = [
        ['Id', 'Outlet Name', 'Outlet Description', 'POS Id', 'Form', 'CorpProp', 'Printer', 'Outlet Type', 'Auto Settle Comps', 'Active', 'Add/Update']
      ];
    }
    else if (data[0].PrinterID != null) {
      this.header = [
        ['PrinterID', 'Printer Path', 'Property Code', 'Add/Update']
      ];
    }
    else if (data[0].CorpPropID != null && errorOccured) {
      this.header = [
        ['Id', 'Name', 'Description', 'Region', 'Zipcode', 'Prop Code', 'Corp Prop ID',
          'Corp Prop Message', 'Timezone', 'Offset', 'Comps Exchange Level', 'Casino Code',
          'Parent Property Name', 'Child Property', 'Calc Comps', 'Calc Points', 'Calc Tier Points', 'Non Casino',
          'Include Free Play', 'Comps on DAP', 'Comp Exchange Foreign Contribution', 'Enable Daylight Savings',
          'Discretionary Comps', 'Include Promo Played',
          'TimeZoneDiff', 'UniversalPromoMethod', 'S2sClientURL', 'ListenerServiceURL',
          'Add/Update', 'Exception']
      ];
    }
    else if (data[0].CorpPropID != null && !errorOccured) {
      this.header = [
        ['Id', 'Name', 'Description', 'Region', 'Zipcode', 'Prop Code', 'Corp Prop ID',
          'Corp Prop Message', 'Timezone', 'Offset', 'Comps Exchange Level', 'Casino Code',
          'Parent Property Name', 'Child Property', 'Calc Comps', 'Calc Points', 'Calc Tier Points', 'Non Casino',
          'Include Free Play', 'Comps on DAP', 'Comp Exchange Foreign Contribution', 'Enable Daylight Savings',
          'Discretionary Comps', 'Include Promo Played',
          'TimeZoneDiff', 'UniversalPromoMethod', 'S2sClientURL', 'ListenerServiceURL',
          'Add/Update']
      ];
    }
    return this.header;
  }

  //TODO(Need to apply condtion for bulk request)
  BulkOperationProcess(bulkData: any[]) {
    this.ImportdataProcess = bulkData;
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = this.bulkOperationRequest;

    //Order bulk data
    bulkData.sort((a, b) => a.Order - b.Order);

    if (bulkData.filter((x: any) => x.Order == 1).length > 0)//Process order 1 data
    {
      this.ProcessFirstOrderData(bulkData);
    }
    else if (bulkData.filter((x: any) => x.Order == 2).length > 0)//Process order 2 data
    {
      this.ProcessSecondOrderData(bulkData);
    }
    else if (bulkData.filter((x: any) => x.Order == 3).length > 0)//Process order 3 data
    {
      this.ProcessThirdOrderData(bulkData);
    }
    else if (bulkData.filter((x: any) => x.Order == 4).length > 0)//Process order 4 data
    {
      this.ProcessFourthOrderData(bulkData);
    }
    else if (bulkData.filter((x: any) => x.Order == 5).length > 0)//Process order 5 data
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

  async ProcessFirstOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = [];
    let filterOrderFirstData = bulkData.filter((x: any) => x.Order == 1);
    if (filterOrderFirstData.length > 0) {
      for (let index = 0; index < filterOrderFirstData.length; index++) {
        let propertyData = filterOrderFirstData[index].Data.find((x: any) => x['Child Property'] != undefined);//Property Post/Put/Delete
        if (propertyData != undefined && propertyData != null) {
          this.ProcessPropertyData(filterOrderFirstData, index, bulkData);
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Outlet Type'] != undefined)) { //Outlet type Post/Put/Delete
          this.ProcessOutletTypeData(filterOrderFirstData, index, bulkData);
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Function Name'] != undefined)) {
          //TODO-Func Auth code goes here
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Tier Name'] != undefined)) {
          //TODO -Configure Tier code goes here
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['ConfigCode'] != undefined)) {
          //TODO -ConfigCode code goes here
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
        this._snackBar.open('Error occured!', 'Close', { duration: 3000 });
      });
      let bulkidprocess: string = bulkResult.result.single.responses[0].body.bulkId;
      this.intervalid = setInterval((x: any) => {
        this.CheckFirstOrderDataProgress(bulkidprocess, bulkData);
      }, 5000);
    }
    else {
      this.ProcessSecondOrderData(bulkData);
    }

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
      this._snackBar.open('Error occured!', 'Close', { duration: 3000 });
    })
    if (bulkOpDetailResult.result.single.responses[0].body.BulkStatus == 'Done') {
      clearInterval(this.intervalid);
      this.SeedErrorData(bulkOpDetailResult);
      if (data.find((x: any) => x.Order == 2) != undefined) {
        this.ProcessSecondOrderData(data)
      }
      else if (data.find((x: any) => x.Order == 3) != undefined) {
        this.ProcessThirdOrderData(data)
      }
      else if (data.find((x: any) => x.Order == 4) != undefined) {
        this.ProcessFourthOrderData(data)
      }
      else if (data.find((x: any) => x.Order == 5) != undefined) {
        this.ProcessFifthOrderData(data)
      }
      else {
        this.showloader = false;
        if (this.errorList.length > 0) {
          this.IsErrorExist = true;
          this._snackBar.open('Saved successfully with error', 'Close', { duration: 3000 })

        }
        else {
          this._snackBar.open('Saved successfully', 'Close', { duration: 3000 })
        }
      }
    }
  }
  async ProcessSecondOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = [];
    let filterThirdOrderData = bulkData.filter((x: any) => x.Order == 2);
    let printeRequestBody: any[] = [];
    if (filterThirdOrderData.length > 0) {
      for (let index = 0; index < filterThirdOrderData.length; index++) {
        let result = filterThirdOrderData[index].SheetName;
        if (result != undefined && result != null && result==Configuiconstant.PRINTER) {
          for (let index1 = 0; index1 < filterThirdOrderData[index].Data.length; index1++) {
            if (filterThirdOrderData[index].Data[index1]['Add/Update'] != '' && filterThirdOrderData[index].Data[index1]['Add/Update'] == true) {
              const isLargeNumber = (element1: any) => element1.Data.find((y: any) => y['Printer Path'] != undefined);
              let indexget = bulkData.findIndex(isLargeNumber);
              let d1 = filterThirdOrderData[index].Data[index1];
              let d2 = crypto.randomUUID();
              let printerBodySend: any = {
                PrinterID: d1.Id == '' ? null : d1.Id,
                PrinterPath: d1['Printer Path'], PropertyCode: d1['Property Code'],
                extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
              };
              if (this.ImportdataProcess[indexget] != undefined) { this.ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
              printeRequestBody.push(printerBodySend);
            }
          }
          let v1 = new BulkOperationRequest();
          const guid = crypto.randomUUID();
          v1.Id = guid;
          v1.Headers = { 'UserId': '1' };
          v1.Method = HttpMethod[HttpMethod.Put];
          v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}Printer`;
          v1.Body = printeRequestBody;
          this.bulkRequest.Requests.push(v1);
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
        this._snackBar.open('Error occured!', 'Close', { duration: 3000 });
      });;
      let bulkidprocess: string = bulkResult.result.single.responses[0].body.bulkId;
      this.intervalid = setInterval((x: any) => {
        this.CheckSecondOrderDataProgress(bulkidprocess, bulkData);
      }, 5000);
    }
    else {
      this.ProcessThirdOrderData(bulkData);
    }
  }
  async ProcessThirdOrderData(bulkData: any[]) {
    this.bulkOperationRequest = [];
    this.bulkRequest.Requests = [];
    let outletbody: any[] = [];
    let filterThirdOrderData = bulkData.filter((x: any) => x.Order == 3);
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
        this._snackBar.open('Error occured!', 'Close', { duration: 3000 });
      });;
      let bulkidprocess: string = bulkResult.result.single.responses[0].body.bulkId;
      this.intervalid = setInterval((x: any) => {
        this.CheckThirdOrderDataProgress(bulkidprocess, bulkData);
      }, 5000);
    }
    else {
      this.ProcessFourthOrderData(bulkData);
    }
  }
  private ProcessOutletData(filterThirdOrderData: any[], index: number, bulkData: any[], outletbody: any[]) {
    for (let index1 = 0; index1 < filterThirdOrderData[index].Data.length; index1++) {
      if (filterThirdOrderData[index].Data[index1]['Add/Update'] != '' && filterThirdOrderData[index].Data[index1]['Add/Update'] == true) {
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
      this._snackBar.open('Error occured!', 'Close', { duration: 3000 });
    });;
    if (bulkOpDetailResult.result.single.responses[0].body.BulkStatus == 'Done') {
      clearInterval(this.intervalid);
      this.SeedErrorData(bulkOpDetailResult);
      if (data.find((x: any) => x.Order == 4) != undefined) {
        this.ProcessFourthOrderData(data)
      }
      else if (data.find((x: any) => x.Order == 5) != undefined) {
        this.ProcessFifthOrderData(data)
      }
      else {
        this.showloader = false;
        if (this.errorList.length > 0) {
          this.IsErrorExist = true;
          this._snackBar.open('Saved successfully with error', 'Close', { duration: 3000 })

        }
        else {
          this._snackBar.open('Saved successfully', 'Close', { duration: 3000 })
        }
      }
    }
  }

  async CheckSecondOrderDataProgress(bulkidprocess: string, data: any[]) {
    const getBulkOpDetail = this.bulkOperationService.GetBulkOperationDetail(bulkidprocess);
    const bulkOpDetailResult = await lastValueFrom(getBulkOpDetail).catch((error: HttpErrorResponse) => {
      this.showloader = false;
      this._snackBar.open('Error occured!', 'Close', { duration: 3000 });
    });;
    if (bulkOpDetailResult.result.single.responses[0].body.BulkStatus == 'Done') {
      clearInterval(this.intervalid);
      this.SeedErrorData(bulkOpDetailResult);
      if (data.find((x: any) => x.Order == 3) != undefined) {
        this.ProcessThirdOrderData(data)
      }
      else if (data.find((x: any) => x.Order == 4) != undefined) {
        this.ProcessFourthOrderData(data)
      }
      else if (data.find((x: any) => x.Order == 5) != undefined) {
        this.ProcessFifthOrderData(data)
      }
      else {
        this.showloader = false;
        if (this.errorList.length > 0) {
          this.IsErrorExist = true;
          this._snackBar.open('Saved successfully with error', 'Close', { duration: 3000 })

        }
        else {
          this._snackBar.open('Saved successfully', 'Close', { duration: 3000 })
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
    propertyInstance.Active=data.Active;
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
          break;
        case Configuiconstant.OUTLET:
          this.AddOutletColumns(iserror, worksheet);
          break;
        case Configuiconstant.CONFIG:
          this.AddConfigColumns(iserror, worksheet);
          break;
        case Configuiconstant.CONFIGDETAIL:
          this.AddConfigDetailColumns(iserror, worksheet);
          break;
        case Configuiconstant.CONFIGPROPDETAIL:
          this.AddConfigPropDetailColumns(iserror, worksheet);
          break;
        case Configuiconstant.PRINTER:
          this.AddPrinterColumns(iserror, worksheet);
          break;
        case Configuiconstant.PROPERTY:
          this.AddPropertyColumns(iserror, worksheet);
          break;
        default:
          break;
      }
      worksheet.addRows(element);
      worksheet.getRow(1).font={bold:true};
      if (iserror)
        this.ApplyRowColor(iserror, worksheet);//Adding color if error occured
      worksheet.getColumn(1).hidden = true; //Hiding id column in excel
    }
    const filename: string = iserror ? 'Configuration_Error.xlsx' : 'Configuration.xlsx';
    workbook.xlsx.writeBuffer()
      .then(buffer => FileSaver.saveAs(new Blob([buffer]), filename))
      .catch(err => console.log('Error writing excel export', err));
  }

  AddPropertyColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    if (!iserror) {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'IsEdit' },
        { header: 'Name', key: 'Name' },
        { header: 'Description', key: 'Description' },
        { header: 'Active', key: 'Active' },
        { header: 'Region', key: 'Region' },
        { header: 'Zipcode', key: 'Zipcode' },
        { header: 'Prop Code', key: 'PropCode' },
        { header: 'Corp Prop ID', key: 'CorpPropID' },
        { header: 'Corp Prop Message', key: 'CorpPropMessage' },
        { header: 'Timezone', key: 'TimeZone' },
        { header: 'Offset', key: 'TimeZoneDiff' },
        { header: 'Comps Exchange Level', key: 'CompExchangeLevel' },
        { header: 'Casino Code', key: 'CasinoCode' },
        { header: 'Parent Property Name', key: 'ParentProperty' },
        { header: 'Child Property', key: 'ChildProperty' },
        { header: 'Calc Comps', key: 'CalcComp' },
        { header: 'Calc Points', key: 'CalPoint' },
        { header: 'Calc Tier Points', key: 'CalTierPoint' },
        { header: 'Non Casino', key: 'NonCasino' },
        { header: 'Include Free Play', key: 'IncludeFreePlay' },
        { header: 'Comps on DAP', key: 'CompOnDap' },
        { header: 'Comp Exchange Foreign Contribution', key: 'CompExchnageForein' },
        { header: 'Enable Daylight Savings', key: 'EnableDayLightSaving' },
        { header: 'Discretionary Comps', key: 'DiscComp' },
        { header: 'Include Promo Played', key: 'IncludePromoPlayed' },
        { header: 'UniversalPromoMethod', key: 'UniversalPromoMethod' },
        { header: 'S2sClientURL', key: 'S2sClientURL' },
        { header: 'ListenerServiceURL', key: 'ListenerServiceURL' }
      ];
    }
    else {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'Add/Update' },
        { header: 'Name', key: 'Name' },
        { header: 'Description', key: 'Description' },
        { header: 'Active', key: 'Active' },
        { header: 'Region', key: 'Region' },
        { header: 'Zipcode', key: 'Zipcode' },
        { header: 'Prop Code', key: 'Prop Code' },
        { header: 'Corp Prop ID', key: 'Corp Prop ID' },
        { header: 'Corp Prop Message', key: 'Corp Prop Message' },
        { header: 'Timezone', key: 'Timezone' },
        { header: 'Offset', key: 'Offset' },
        { header: 'Comps Exchange Level', key: 'Comps Exchange Level' },
        { header: 'Casino Code', key: 'Casino Code' },
        { header: 'Parent Property Name', key: 'Parent Property Name' },
        { header: 'Child Property', key: 'Child Property' },
        { header: 'Calc Comps', key: 'Calc Comps' },
        { header: 'Calc Points', key: 'Calc Points' },
        { header: 'Calc Tier Points', key: 'Calc Tier Points' },
        { header: 'Non Casino', key: 'Non Casino' },
        { header: 'Include Free Play', key: 'Include Free Play' },
        { header: 'Comps on DAP', key: 'Comps on DAP' },
        { header: 'Comp Exchange Foreign Contribution', key: 'Comp Exchange Foreign Contribution' },
        { header: 'Enable Daylight Savings', key: 'Enable Daylight Savings' },
        { header: 'Discretionary Comps', key: 'Discretionary Comps' },
        { header: 'Include Promo Played', key: 'Include Promo Played' },
        { header: 'UniversalPromoMethod', key: 'UniversalPromoMethod' },
        { header: 'S2sClientURL', key: 'S2sClientURL' },
        { header: 'ListenerServiceURL', key: 'ListenerServiceURL' },
        { header: 'Error', key: 'Error' }
      ];
    }
  }
  AddPrinterColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    if (!iserror) {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'IsEdit' },
        { header: 'Printer Path', key: 'PrinterPath' },
        { header: 'Property Code', key: 'PropertyCode' }
      ];
    }
    else {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'Add/Update' },
        { header: 'Printer Path', key: 'Printer Path' },
        { header: 'Property Code', key: 'Property Code' },
        { header: 'Error', key: 'Error' }
      ];
    }
  }

  private AddOutletTypeColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    if (!iserror) {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'IsEdit' },
        { header: 'Outlet Type', key: 'OutletType' },
        { header: 'Description', key: 'OutletTypeDesc' },
        { header: 'Active', key: 'Active' },
        { header: 'External', key: 'External' },
        { header: 'Freeplay', key: 'Freeplay' }
      ];
    }
    else {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'Add/Update' },
        { header: 'Outlet Type', key: 'Outlet Type' },
        { header: 'Description', key: 'Description' },
        { header: 'Active', key: 'Active' },
        { header: 'External', key: 'External' },
        { header: 'Freeplay', key: 'Freeplay' },
        { header: 'Error', key: 'Error' }
      ];
    }
  }

  private AddOutletColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    if (!iserror) {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'IsEdit' },
        { header: 'Outlet Name', key: 'OutletName' },
        { header: 'Outlet Description', key: 'OutletDesc' },
        { header: 'POS Id', key: 'Posid' },
        { header: 'Form', key: 'Form' },
        { header: 'CorpProp', key: 'Corpprop' },
        { header: 'Printer', key: 'Printer' },
        { header: 'Outlet Type', key: 'Outlettype' },
        { header: 'Auto Settle comps', key: 'Autosettlecomp' },
        { header: 'Active', key: 'Active' }
      ];
    }
    else {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'Add/Update' },
        { header: 'Outlet Name', key: 'Outlet Name' },
        { header: 'Outlet Description', key: 'Outlet Description' },
        { header: 'POS Id', key: 'POS Id' },
        { header: 'Form', key: 'Form' },
        { header: 'CorpProp', key: 'CorpProp' },
        { header: 'Printer', key: 'Printer' },
        { header: 'Outlet Type', key: 'Outlet Type' },
        { header: 'Auto Settle comps', key: 'Auto Settle comps' },
        { header: 'Active', key: 'Active' },
        { header: 'Error', key: 'Error' }
      ];
    }
  }

  private AddConfigColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    if (!iserror) {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'IsEdit' },
        { header: 'Config Code', key: 'ConfigCode' },
        { header: 'Description', key: 'ConfigDescription' },
        { header: 'ConfigValue1', key: 'ConfigValue1' },
        { header: 'ConfigValue2', key: 'ConfigValue2' },
        { header: 'GroupFlag', key: 'GroupFlag' },
        { header: 'GroupDictionary', key: 'GroupDictionary' }
      ];
    }
    else {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'Add/Update' },
        { header: 'Config Code', key: 'Config Code' },
        { header: 'Description', key: 'Description' },
        { header: 'ConfigValue1', key: 'ConfigValue1' },
        { header: 'ConfigValue2', key: 'ConfigValue2' },
        { header: 'GroupFlag', key: 'GroupFlag' },
        { header: 'GroupDictionary', key: 'GroupDictionary' },
        { header: 'Error', key: 'Error' }
      ];
    }
  }

  private AddConfigDetailColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    if (!iserror) {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'IsEdit' },
        { header: 'Config Code', key: 'ConfigCode' },
        { header: 'ConfigValue1', key: 'ConfigValue1' },
        { header: 'ConfigValue2', key: 'ConfigValue2' },
        { header: 'ConfigValue3', key: 'ConfigValue3' },
        { header: 'ConfigValue4', key: 'ConfigValue4' },
        { header: 'ConfigValue5', key: 'ConfigValue5' },
        { header: 'ConfigValue6', key: 'ConfigValue6' },
        { header: 'ActiveFlag', key: 'ActiveFlag' }
      ];
    }
    else {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'Add/Update' },
        { header: 'Config Code', key: 'Config Code' },
        { header: 'Description', key: 'Description' },
        { header: 'ConfigValue1', key: 'ConfigValue1' },
        { header: 'ConfigValue2', key: 'ConfigValue2' },
        { header: 'ConfigValue3', key: 'ConfigValue3' },
        { header: 'ConfigValue4', key: 'ConfigValue4' },
        { header: 'ConfigValue5', key: 'ConfigValue5' },
        { header: 'ConfigValue6', key: 'ConfigValue6' },
        { header: 'ActiveFlag', key: 'ActiveFlag' },
        { header: 'Error', key: 'Error' }
      ];
    }
  }

  private AddConfigPropDetailColumns(iserror: boolean, worksheet: Excel.Worksheet) {
    if (!iserror) {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'IsEdit' },
        { header: 'Config Code', key: 'ConfigCode' },
        { header: 'CorpProp', key: 'CorpProp' },
        { header: 'ActiveFlag', key: 'ActiveFlag' },
        { header: 'ConfigValue1', key: 'ConfigValue1' },
        { header: 'ConfigValue2', key: 'ConfigValue2' },
        { header: 'ConfigValue3', key: 'ConfigValue3' },
        { header: 'ConfigValue4', key: 'ConfigValue4' },
        { header: 'ConfigValue5', key: 'ConfigValue5' },
        { header: 'ConfigValue6', key: 'ConfigValue6' }

      ];
    }
    else {
      worksheet.columns = [
        { header: 'Id', key: 'Id' },
        { header: 'Add/Update', key: 'Add/Update' },
        { header: 'Config Code', key: 'Config Code' },
        { header: 'CorpProp', key: 'CorpProp' },
        { header: 'ActiveFlag', key: 'ActiveFlag' },
        { header: 'ConfigValue1', key: 'ConfigValue1' },
        { header: 'ConfigValue2', key: 'ConfigValue2' },
        { header: 'ConfigValue3', key: 'ConfigValue3' },
        { header: 'ConfigValue4', key: 'ConfigValue4' },
        { header: 'ConfigValue5', key: 'ConfigValue5' },
        { header: 'ConfigValue6', key: 'ConfigValue6' },
        { header: 'Error', key: 'Error' }
      ];
    }
  }

  private ApplyRowColor(iserror: boolean, worksheet: Excel.Worksheet) {
    if (iserror) {
      worksheet.eachRow((row, rowNumber) => {
        if (row.getCell('Error').value != undefined && row.getCell('Error').value != null && row.getCell('Error').value != 'Error') {
          row.fill = {
            type: 'pattern',
            pattern: 'solid',
            fgColor: { argb: 'FFC0000' },
          };
        }
      });
    }
  }
}
