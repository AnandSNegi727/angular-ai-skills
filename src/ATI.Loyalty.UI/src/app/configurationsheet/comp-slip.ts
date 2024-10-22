import * as Excel from 'exceljs';
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";
import { DatePipe } from '@angular/common';
export class CompSlip  extends Sheet {
  override ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.COMPSLIP;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = HttpMethod[HttpMethod.Patch];
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}PrintTemplate`        
        v1.Body = this.GetCompSlipData(filterOrderFirstData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }

  GetCompSlipData(data: any, guid: string): object | undefined {
    let compslipBody: any = {
    "formId": data['Id'],
    "formName": this.IsEmptyData(data['Form Name'])?'':data['Form Name'],
    "formDesc": this.IsEmptyData(data['Form Desc'])?'':data['Form Desc'],
    "formXML": this.IsEmptyData(data['FormXML'])?'':data['FormXML'],
     Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
    }
    return compslipBody;
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Form Name': '', 'Form Desc': '', 'FormXML': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id' && x.key != 'Form Name') {
        x.protection = { locked: false }
      }
     
    })
    worksheet.protect('', {});
  }
  override MapAPIResponse(datajson: any) {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.FormId,
      'Form Name': r1.FormName,
      'Form Desc': r1.FormDesc,
      'FormXML': r1.FormXML,
      'Add/Update': false
    }))
  }
}
