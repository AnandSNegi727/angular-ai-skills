import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class Paymentmethod extends Sheet {
  override ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.PAYMENTMETHODSHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = HttpMethod[HttpMethod.Patch];
        v1.Url = `${environment.web_api_url}${environment.web_propertyeapi_url}paymentmethod`;
        v1.Body = this.GetPaymentMethodData(filterSecondOrderData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }
  override AddBlankRow(worksheet: Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Payment Method': '', 'Client': '', 'Bucket View': '',
      'Ratio': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  override ApplyValidation(worksheet: Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    this.exhelper.addvalidationinpaymentmethodsheet(worksheet,["Client","Payment Method"] );
    worksheet.protect('', {});
  }

  override AddColumnInSheet(iserror: boolean, worksheet: Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.PAYMENTOUTLETCONCATENATE).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }
  MapAPIResponse(datajson: any):any {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.paymentMethodID,
      'Payment Method': r1.methodID,
      'Client': r1.clientName,
      'Ratio': r1.ratio,
      'Bucket View': r1.accountId,
      'Add/Update': false
    }));
  }

  private GetPaymentMethodData(data: any, guildid: string) {
    let result: any = {
      paymentMethodID: this.IsEmptyData(data.Id) ? 0 : data.Id,
      methodID: this.IsEmptyData(data['Payment Method'])?'':data['Payment Method'].toString(),
      clientName: this.IsEmptyData(data['Client'])?'':data['Client'].toString(),
      accountId: this.IsEmptyData(data['Bucket View'])?'':data['Bucket View'].toString(),
      ratio:this.IsEmptyData(data['Ratio'])?0:data['Ratio'],
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
    }
    return result;
  }
}

