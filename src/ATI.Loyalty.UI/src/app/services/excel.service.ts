import { Injectable, getNgModuleById } from '@angular/core';
import * as XLSX from 'xlsx';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { BulkOperationService } from './bulk-operation.service';
import { Extension, Property } from '../models/property';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';

//import * as Excel from 'exceljs';

const EXCEL_TYPE = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8';
const EXCEL_EXTENSION = '.xlsx';

@Injectable({
  providedIn: 'root'
})
export class ExcelService {
  header: any[][] = [];
  FinalErrorList: any = [];
  PropertyErrorList: any = [];
  PrinterErrorCollection: any = [];
  requestbody: any[] = [];
  bulkRequest: BulkRequest = new BulkRequest();
  bulkOperationRe: BulkOperationRequest[] = [];
  ImportdataProcess: any = [];

  constructor(private bulkService: BulkOperationService, private http: HttpClient) { }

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
  BulkOperationProcess(bulkData: any[]): Observable<any> {
    this.ImportdataProcess = bulkData;
    this.bulkOperationRe = [];
    this.bulkRequest.Requests = this.bulkOperationRe;
    for (let index = 0; index < bulkData.length; index++) {
      let propertyData = bulkData[index][0]['Child Property'];

      if (propertyData != null) {//Creating Property bulk Request
        for (let index1 = 0; index1 < bulkData[index].length; index1++) {
          let v1 = new BulkOperationRequest();
          const guid = crypto.randomUUID();
          v1.Id = guid;
          v1.Headers = { 'UserId': '1' };
          v1.Method = HttpMethod[HttpMethod.Post];
          v1.Url = 'https://localhost:53856/api/v1/propertyInfo';//'https://loyalty.dev15v2.dev.local/loyalty.propertyinfoapi';// 'https://localhost:53856/api/v1/propertyInfo'//TODO
          v1.Body = this.GetDataPropertyBody(bulkData[index][index1], guid);
          this.ImportdataProcess[index][index1]['CorrelationId'] = guid;
          this.bulkRequest.Requests.push(v1);
        }
      }
    }

    //Creating Printer bulk request
    this.bulkRequest.Requests = this.bulkOperationRe;
    let v1 = new BulkOperationRequest();
    const guid = crypto.randomUUID();
    v1.Id = guid;
    v1.Headers = { 'UserId': '1' };
    v1.Method = HttpMethod[HttpMethod.Post];
    v1.Url = 'https://localhost:53848/api/v1/Printer'//TODO
    v1.Body = this.GetDataBody(bulkData[1], guid);
    this.ImportdataProcess[1]['CorrelationId'] = guid;
    this.bulkRequest.Requests.push(v1);
    console.log(this.bulkRequest);


    //Sending to Management API
    console.debug('Data which will import' + JSON.stringify(this.ImportdataProcess));

    return this.bulkService.BulkOperationProcess(this.bulkRequest);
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
    propertyInstance.correlationid = guildid;
    return propertyInstance;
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
}
