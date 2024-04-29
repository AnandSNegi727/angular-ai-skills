import * as Excel from 'exceljs';
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class Comprevenuegroupmapping extends Sheet {
  override ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    let compRevenueGroupMappingAddRequestBody: any[] = [];
    let compRevenueGroupMappingUpdateRequestBody: any[] = [];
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
          if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
          compRevenueGroupMappingAddRequestBody.push(printerAddBodySend);
        }
        else {
          let printerEditBodySend: any = {
            PrinterID: d1.Id,
            PrinterPath: d1['Printer Path'], PropertyCode: d1['Property Code'],
            extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
          };
          if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
          compRevenueGroupMappingUpdateRequestBody.push(printerEditBodySend);
        }
      }
    }
    if (compRevenueGroupMappingAddRequestBody.length > 0) {
      let v1 = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      v1.Id = guid;
      v1.Headers = { 'UserId': '1' };
      v1.Method = HttpMethod[HttpMethod.Post];
      v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}Printer`;
      v1.Body = compRevenueGroupMappingAddRequestBody
      bulkRequest.Requests.push(v1);
    }

    if (compRevenueGroupMappingUpdateRequestBody.length > 0) {
      let v2 = new BulkOperationRequest();
      const guid1 = crypto.randomUUID();
      v2.Id = guid1;
      v2.Headers = { 'UserId': '1' };
      v2.Method = HttpMethod[HttpMethod.Put];
      v2.Url =`${environment.web_api_url}${environment.web_backendeapi_url}Printer`;
      v2.Body = compRevenueGroupMappingUpdateRequestBody
      bulkRequest.Requests.push(v2);
    }
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
  }
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    this.exhelper.Addvalidationforactivecolumn(worksheet);
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
  }
  MapAPIResponse(datajson: any):any {
    return this.CustomMap(datajson, (r1: any) => ({
      'Property Code': r1.corpProp,
      'Revenue Center Group Name': r1.groupName,
      'Comp Name': r1.compName,
      'Active': true
    }))
  }
}