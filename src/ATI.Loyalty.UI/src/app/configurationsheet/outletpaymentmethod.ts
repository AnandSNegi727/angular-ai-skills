import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class Outletpaymentmethod extends Sheet {
  override ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    let paymentoutletcollection:any[]=[]
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.OUTLETPAYMENTMETHODSHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        const guid = crypto.randomUUID();
        let data=filterSecondOrderData[index].Data[index1];
        paymentoutletcollection.push({
          id: this.IsEmptyData(data.Id) ? 0 : data.Id,
          userId:1,
          paymentInfo:[
            {
              paymentMethodID: this.IsEmptyData(data.PaymentMethodID) ? 0 : data.PaymentMethodID,
              methodID:this.IsEmptyData(data['PaymentMethod'])?'':data['PaymentMethod'].toString(),
              clientName:this.IsEmptyData(data['Client Name'])?'':data['Client Name'].toString(),
              active:data['Active'],
              outletName:this.IsEmptyData(data['Outlet Name'])?'':data['Outlet Name'].toString(),
              accountId:this.IsEmptyData(data['Bucket View'])?'':data['Bucket View'].toString(),
              outletPaymentMethodsMappingID:this.IsEmptyData(data.Id) ? 0 : data.Id,
              outletId: this.IsEmptyData(data.OutletId) ? 0 : data.OutletId,
              ratio:this.IsEmptyData(data['Ratio'])?0:data['Ratio'],
              extensions: [{ "name": "UniqueIdentifier", "value": guid }]
            }
          ],
          extensions: [{ "name": "UniqueIdentifier", "value": guid }]
        })
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
      }
    }

    if (paymentoutletcollection.length > 0) {
      let v1 = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      v1.Id = guid;
      v1.Headers = { 'UserId': environment.userid };
      v1.Method = HttpMethod[HttpMethod.Patch];
      v1.Url = `${environment.web_api_url}${environment.web_propertyeapi_url}paymentmethod/bulk`;
      v1.Body = paymentoutletcollection
      bulkRequest.Requests.push(v1);
    }
  }

  override AddBlankRow(worksheet: Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '','Outlet Name':'', 'PaymentMethod': '', 'Client Name': '', 'Bucket View': '',
      'Ratio': '','Active':'','PaymentMethodID':'',OutletId:''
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
    this.exhelper.addvalidationinpaymentmethodsheet(worksheet,["Client Name"] );
    this.exhelper.addvalidationforactivecolumn(worksheet);
    worksheet.protect('', {});
    worksheet.getColumnKey('PaymentMethodID').hidden=true
    worksheet.getColumnKey('OutletId').hidden=true
  }
  override AddColumnInSheet(iserror: boolean, worksheet: Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.PAYMENTOUTLETCONCATENATE).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }
  MapAPIResponse(datajson: any):any {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.outletPaymentMethodsMappingID,
      'PaymentMethod': r1.methodID,
      'Outlet Name': r1.outletName,
      'Client Name': r1.clientName,
      'Ratio': r1.ratio,
      'Bucket View': r1.BucketViewDisplayName,
      'Active': r1.active,
      'PaymentMethodID': r1.paymentMethodID,
      'OutletId': r1.outletId,
      'Add/Update': false
    }));
  }
}
