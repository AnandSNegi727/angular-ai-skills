import * as Excel from 'exceljs';
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class Printer extends Sheet {
  override ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    let printerAddRequestBody: any[] = [];
    let printerUpdateRequestBody: any[] = [];
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.Data.find((y: any) => y['Printer Path'] != undefined);
        let indexget = bulkData.findIndex(isLargeNumber);
        let d1 = filterSecondOrderData[index].Data[index1];
        let d2 = crypto.randomUUID();
        if (this.IsEmptyData(d1.Id)) {
          let printerAddBodySend: any = {
            PrinterPath: d1['Printer Path'], PropertyCode: d1['Property Code'],
            extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
          };
          if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
          printerAddRequestBody.push(printerAddBodySend);
        }
        else {
          let printerEditBodySend: any = {
            PrinterID: d1.Id,
            PrinterPath: d1['Printer Path'], PropertyCode: d1['Property Code'],
            extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
          };
          if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
          printerUpdateRequestBody.push(printerEditBodySend);
        }
      }
    }
    if (printerAddRequestBody.length > 0) {
      let v1 = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      v1.Id = guid;
      v1.Headers = { 'UserId': environment.userid };
      v1.Method = HttpMethod[HttpMethod.Post];
      v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}Printer`;
      v1.Body = printerAddRequestBody
      bulkRequest.Requests.push(v1);
    }

    if (printerUpdateRequestBody.length > 0) {
      let v2 = new BulkOperationRequest();
      const guid1 = crypto.randomUUID();
      v2.Id = guid1;
      v2.Headers = { 'UserId': environment.userid };
      v2.Method = HttpMethod[HttpMethod.Put];
      v2.Url =`${environment.web_api_url}${environment.web_backendeapi_url}Printer`;
      v2.Body = printerUpdateRequestBody
      bulkRequest.Requests.push(v2);
    }
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Printer Path': '', 'Property Code': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
  }
  MapAPIResponse(datajson: any):any {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.PrinterID,
      'Printer Path': r1.PrinterPath,
      'Property Code': r1.PropertyCode,
      'Add/Update': false
    }))
  }
  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.PRINTER).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }
}
