import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
export class AdjustmentLimitByBucketType extends Sheet {
  override ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    let adjustmentlimitcollection: any[] = [];
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.ADJUSTMENTLIMITBYBUCKETTYPE;
        let indexget = bulkData.findIndex(isLargeNumber);
        let d1 = filterOrderFirstData[index].Data[index1];
        let d2 = crypto.randomUUID();
        adjustmentlimitcollection.push({
          adGroupLimitID: this.IsEmptyData(d1.Id)?0:d1.Id,
          adGroupName: this.IsEmptyData(d1['AD User Group'])?'':d1['AD User Group'],
          maxAdjustment: this.IsEmptyData(d1['Maximum adjustment'])?'':d1['Maximum adjustment'],
          xmlName: this.IsEmptyData(d1['Bucket View'])?'':d1['Bucket View'],
          BucketViewDisplayName:this.IsEmptyData(d1['Bucket View'])?'':d1['Bucket View'],
          extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
        });
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
      }
    }

    if (adjustmentlimitcollection.length > 0) {
      let bulkRequestToSend = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      bulkRequestToSend.Id = guid;
      bulkRequestToSend.Headers = { 'UserId': environment.userid };
      bulkRequestToSend.Method = HttpMethod[HttpMethod.Put];
      bulkRequestToSend.Url = `${environment.web_api_url}${environment.web_managementapi_url}TransactionLimits/BucketAdjustment`;
      bulkRequestToSend.Body = adjustmentlimitcollection;
      bulkRequest.Requests.push(bulkRequestToSend);
    }
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '','AD User Group':'', 'Bucket View': '', 'Maximum adjustment': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    this.exhelper.addvalidationinadjustmentlimitsheet(worksheet);
    worksheet.protect('', {});
  }
  override MapAPIResponse(datajson: any) {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.ADGroupLimitID,
      'AD User Group': r1.ADGroupName,
      'Maximum adjustment': r1.MaxAdjustment,
      'Bucket View': r1.BucketViewDisplayName,
      'Add/Update': false
    }));
  }
}
