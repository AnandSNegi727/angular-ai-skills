import { Injectable } from '@angular/core';
import * as XLSX from 'xlsx';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { BulkOperationService } from './bulk-operation.service';
import { Property } from '../models/property';
import { Observable, lastValueFrom } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { MatSnackBar } from '@angular/material/snack-bar';
const EXCEL_TYPE = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8';
const EXCEL_EXTENSION = '.xlsx';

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
  iscorelationuse: boolean = true;//TODO
  errorList: any[] = [];
  ImportdataProcess: any = [];

  constructor(private bulkOperationService: BulkOperationService, private http: HttpClient,private _snackBar: MatSnackBar) { }

  ExportExcel(json: any[], excelFileName: string, IsErrorExist: boolean): void {
    const workbook = XLSX.utils.book_new();
    if (json.length > 0 && json[0].length != null && json[0].length != undefined) {
      for (let index = 0; index < json.length; index++) {
        const outboundWorksheet: XLSX.WorkSheet = XLSX.utils.json_to_sheet(json[index]);
        XLSX.utils.sheet_add_aoa(outboundWorksheet, this.Getheader(json[index], IsErrorExist));//TODO
        //Starting in the second row to avoid overriding and skipping headers
        XLSX.utils.sheet_add_json(outboundWorksheet, json[index], { origin: 'A2', skipHeader: true });
        XLSX.utils.book_append_sheet(workbook, outboundWorksheet, this.GetSheetName(json, index));//TODO
      }
    }
    else {
      const outboundWorksheet: XLSX.WorkSheet = XLSX.utils.json_to_sheet(json);
      //Starting in the second row to avoid overriding and skipping headers
      XLSX.utils.sheet_add_json(outboundWorksheet, json, { origin: 'A2', skipHeader: true });
      XLSX.utils.book_append_sheet(workbook, outboundWorksheet, 'Sheet1');//TODO
    }
    const excelBuffer: any = XLSX.writeFile(workbook, excelFileName + '_filename.xlsx');
  }

  private GetSheetName(json: any[], index: number): string | undefined {
    let sheetName: string = '';
    json[index].forEach((x: any) => {
      if (x['Corp Prop ID'] != null || x.CorpPropID != null) {
        sheetName = 'Configure Property'
      }
      else {
        sheetName = 'Printer'
      }
    })
    return sheetName + this.ErrorExistText(json[index]);
  }

  private ErrorExistText(data1: any) {
    let returndata: string = '' + data1.find((x: any) => x.Exception) == undefined || data1.find((x: any) => x.Exception) == null ? '' : '(E)' + ''
    return returndata;
  }

  ExportErrorExcel(json: any[]) {
    console.log('Error list ' + JSON.stringify(json));
    console.log('Request list ' + JSON.stringify(this.bulkRequest.Requests));
    for (let index = 0; index < json.length; index++) {
      let a1: any = json[index].RequestCoorelationid;
      for (let index2 = 0; index2 < this.ImportdataProcess.length; index2++) {
        let element = this.ImportdataProcess[index2];
        for (let index3 = 0; index3 < element.length; index3++) {
          let element2 = element[index3];
          if (element2.CorrelationId == a1) {
            element2.CorrelationId = null;
            this.ImportdataProcess[index2][index3]['Exception'] = json[index].exception
          }
        }
      }
    }
    this.ImportdataProcess.forEach((element: any) => {
      element.forEach((a1: any) => { delete a1.CorrelationId })
    });
    console.log(this.ImportdataProcess);
    if (this.ImportdataProcess.length > 0) {
      this.ExportExcel(this.ImportdataProcess, 'ErrorList', true);
    }
  }


  //TODO:
  private Getheader(data: any, errorOccured: boolean): any[][] {
    if (data[0].OutletType != null) {
      this.header = [
        ['Id', 'Outlet Type', 'Description', 'CreatedBy', 'UpdatedBy', 'Active', 'External', 'Freeplay', 'Add/Update']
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

  GetDataBody(data: any, guildidnew: string): object | undefined {
    let d2: any = this.CustomMap(data, (r1: any) => ({
      PrinterPath: r1['Printer Path'],
      PropertyID: r1['Property ID'],
      propertyCode: 'PS'
    }));
    return d2;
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
    let filterOrderFirstData = bulkData.filter((x: any) => x.Order == 1);
    if (filterOrderFirstData.length > 0) {
      for (let index = 0; index < filterOrderFirstData.length; index++) {
        let propertyData = filterOrderFirstData[index].Data.find((x: any) => x['Child Property'] != undefined);//Property Post/Put/Delete
        if (propertyData != undefined && propertyData != null) {
          for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
            if (filterOrderFirstData[index].Data[index1]['Add/Update'] != '' && filterOrderFirstData[index].Data[index1]['Add/Update'] == true) {
              let v1 = new BulkOperationRequest();
              const guid = crypto.randomUUID();
              v1.Id = guid;
              v1.Headers = { 'UserId': '1' };
              v1.Method = filterOrderFirstData[index].Data[index1].Id == undefined || filterOrderFirstData[index].Data[index1].Id === '' ? HttpMethod[HttpMethod.Post] : HttpMethod[HttpMethod.Put];
              v1.Url = `${environment.web_api_url}${environment.web_propertyeapi_url}propertyInfo`;
              v1.Body = this.GetDataPropertyBody(filterOrderFirstData[index].Data[index1], guid);
              if (this.ImportdataProcess[index] != undefined) { this.ImportdataProcess[index].Data[index1]['CorrelationId'] = guid; }
              this.bulkRequest.Requests.push(v1);
            }
          }
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Outlet Type'] != undefined)) { //Outlet type Post/Put/Delete
          for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
            if (filterOrderFirstData[index].Data[index1]['Add/Update'] == true) {
              let v1 = new BulkOperationRequest();
              const guid = crypto.randomUUID();
              v1.Id = guid;
              v1.Headers = { 'UserId': '1' };
              v1.Method = filterOrderFirstData[index].Data[index1].ID == undefined || filterOrderFirstData[index].Data[index1].ID === '' ? HttpMethod[HttpMethod.Post] : HttpMethod[HttpMethod.Put];
              v1.Url = v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}outlettype`;
              v1.Body = this.GetOutletType(filterOrderFirstData[index].Data[index1], guid);
              if (this.ImportdataProcess[index] != undefined) { this.ImportdataProcess[index].Data[index1]['CorrelationId'] = guid; }
              this.bulkRequest.Requests.push(v1);
            }
          }
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Function Name'] != undefined)){
          //TODO-Func Auth code goes here
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Tier Name'] != undefined)){
          //TODO -Configure Tier code goes here
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['ConfigCode'] != undefined)){
          //TODO -ConfigCode code goes here
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Configure Enrollment Defaults'] != undefined)){
          //TODO -Configure Enrollment Defaults code goes here
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Configure Duplicate Criteria'] != undefined)){
          //TODO -Configure Duplicate Criteria code goes here
        }
        else if (filterOrderFirstData[index].Data.find((x: any) => x['Identification Type'] != undefined)){
          //TODO -Configure Identification code goes here
        }
      }
    }

    const bulkProcessDataResponse = this.bulkOperationService.BulkOperationProcess(this.bulkRequest);
    const bulkResult = await lastValueFrom(bulkProcessDataResponse);
    let bulkidprocess: string = bulkResult.result.single.responses[0].body.bulkId;
    this.intervalid = setInterval((x: any) => {
      this.CheckFirstOrderDataProgress(bulkidprocess, bulkData);
    }, 5000);

  }
  private async CheckFirstOrderDataProgress(bulkidprocess: string, data: any) {
    const getBulkOpDetail = this.bulkOperationService.GetBulkOperationDetail(bulkidprocess);
    const bulkOpDetailResult = await lastValueFrom(getBulkOpDetail);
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
          console.log(this.errorList)
          this.IsErrorExist = true;
          this._snackBar.open('Saved successfully with error', 'Close', { duration: 3000 })

        }
        else {
          this._snackBar.open('Saved successfully', 'Close', { duration: 3000 })
        }
      }
    }
  }

  ProcessSecondOrderData(bulkData: any[]) {
    //TODO
  }
  ProcessThirdOrderData(bulkData: any[]) {
    //TODO
  }
  ProcessFourthOrderData(bulkData: any[]) {
    //TODO
  }
  ProcessFifthOrderData(bulkData: any[]) {
    //TODO
  }
  GetDataPropertyBody(data: any, guildid: string): Property | undefined {
    console.info('Property request Mapping')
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
    propertyInstance.TimeZoneDiff = data.TimeZoneDiff;
    propertyInstance.UniversalPromoMethod = data.UniversalPromoMethod
    propertyInstance.Extensions = [{ "name": "UniqueIdentifier", "type": "stringType", "value": guildid }]
    return propertyInstance;
  }
  GetOutletType(data: any, guildid: string) {
    let d2: any = {
      OutletType: data['Outlet Type'],
      OutletTypeDesc: data['Description'],
      Active: data['Active'],
      External: data['External'],
      Freeplay: data['Freeplay'],
      Extensions: [{ "name": "UniqueIdentifier", "type": "stringType", "value": guildid }]
    }
    return d2;
  }
  SeedErrorData(errorData: any) {
    for (let index = 0; index < errorData.result.single.responses.length; index++) {
      let element = errorData.result.single.responses[index];
      if (element.body.errors != null && element.body.errors.length > 0) {
        if (this.iscorelationuse) {
          this.errorList.push({
            RequestCoorelationid: element.id, exception:
              element.body.errors[0].message == null ?
                element.body.errors[0].detail : element.body.errors[0].message
          })
        }
        else {
          this.errorList.push({ RequestCoorelationid: element.body.errors[0].detail, exception: element.body.errors[0].message })
        }
      }
      else if (element.body.success == true) {
      }
    }
  }
}
