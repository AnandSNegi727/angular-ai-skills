import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class PromoExpirationRule extends Sheet {
  ProcessData(filterFirstOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    let promoexpirationrulecollection: any[] = []
    for (let index1 = 0; index1 < filterFirstOrderData[index].Data.length; index1++) {
      if (filterFirstOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterFirstOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.PROMOEXPIRATIONRULESHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        const guid = crypto.randomUUID();
        let data = filterFirstOrderData[index].Data[index1];
        promoexpirationrulecollection.push({
          ExpirationRuleID: data.Id,
          TransactionTypeName: data['Expiration Method Name'].toString(),
          GamingDays: data['Gaming Days'],
          Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
        });
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
      }
    }

    if (promoexpirationrulecollection.length > 0) {
      let v1 = new BulkOperationRequest();

      v1.Id = crypto.randomUUID();
      v1.Headers = { 'UserId': environment.userid };
      v1.Method = HttpMethod[HttpMethod.Patch];
      v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}PromoExpirationRule`
      v1.Body = promoexpirationrulecollection;
      bulkRequest.Requests.push(v1);
    }
  }

  AddBlankRow(worksheet: Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Expiration Method Name': '', 'Gaming Days': '', 'No Expiration':''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  ApplyValidation(worksheet: Worksheet): void {
    this.exhelper.addvalidationinpromoexpirationrulesheet(worksheet);
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id' && x.key != 'Expiration Method Name' && x.key != 'No Expiration') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
  }
  MapAPIResponse(datajson: any) {
    return this.CustomMap(datajson, (r1: any) => ({
      Id: r1.ExpirationRuleID,
      'Expiration Method Name': r1.TransactionTypeName,
      'Gaming Days': r1.GamingDays,
      'No Expiration': r1.NoExpiration,
      'Add/Update': false
    }));
  }
}
