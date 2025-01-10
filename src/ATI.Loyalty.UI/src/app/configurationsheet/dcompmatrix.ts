import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';

export class Dcompmatrix extends Sheet {
  override ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.DCOMPMATRIX;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = HttpMethod[HttpMethod.Patch];
        let urlextension: string = '';
        if (filterSecondOrderData[index].Data[index1].Id !== undefined && filterSecondOrderData[index].Data[index1].Id.length != 0) {
          urlextension = `/${filterSecondOrderData[index].Data[index1].Id}`;
        }
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}Dcomp/Matrix`;
        v1.Body = this.getdcompmatrixbody(filterSecondOrderData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }
  getdcompmatrixbody(data: any, guildid: string): object | undefined {
    let dcompmartrix: any[];
    dcompmartrix = [{
      adtLevelID: this.IsEmptyData(data.Id) ? 0 : data.Id,
      adtLevelName: this.IsEmptyData(data['ADT Range Name']) ? '' : data['ADT Range Name'].toString(),
      slotTheoPCT: this.IsEmptyData(data['Slot Theo']) || isNaN(data['Slot Theo']) ? 0 : data['Slot Theo'],
      slotActPCT: this.IsEmptyData(data['Slot Actual']) || isNaN(data['Slot Actual']) ? 0 : data['Slot Actual'],
      tableTheoPCT: this.IsEmptyData(data['Table Theo']) || isNaN(data['Table Theo']) ? 0 : data['Table Theo'],
      tableActPCT: this.IsEmptyData(data['Table Actual']) || isNaN(data['Table Actual']) ? 0 : data['Table Actual'],
      otherTheoPCT: this.IsEmptyData(data['Other Theo']) || isNaN(data['Other Theo']) ? 0 : data['Other Theo'],
      otherActPCT: this.IsEmptyData(data['Other Actual']) || isNaN(data['Other Actual']) ? 0 : data['Other Actual'],
      active: this.IsEmptyData(data['Active']) ? true : data['Active'],
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
    }]
    let result: any = {
      adtLevelName: this.IsEmptyData(data['ADT Range Name']) ? '' : data['ADT Range Name'].toString(),
      corpProp: this.IsEmptyData(data['CorpProp']) ? '' : data['CorpProp'].toString(),
      tierName: this.IsEmptyData(data['Tier Name']) ? '' : data['Tier Name'].toString(),
      bucketViewDisplayName: this.IsEmptyData(data['Bucket View']) ? '' : data['Bucket View'].toString(),
      configureByTier: this.IsEmptyData(data['Configure By Tier']) ? false : data['Configure By Tier'],
      dcompBucketMatrix: dcompmartrix,
      bucketViewID: this.IsEmptyData(data.BucketViewID) ? 0 : data.BucketViewID,
      propertyID: this.IsEmptyData(data.PropertyID) ? 0 : data.PropertyID,
      tierID: this.IsEmptyData(data.TierID) ? null : data.TierID,
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
    }
    return result;
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Bucket View': '', 'CorpProp': '', 'Tier Name': '',
      'ADT Range Name': '', 'Slot Actual': '', 'Slot Theo': '', 'Table Actual': '', 'Table Theo': '',
      'Other Actual': '', 'Other Theo': '',
      Active: ''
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
    worksheet.protect('', {});
    worksheet.getColumnKey("PropertyID").hidden = true;
    worksheet.getColumnKey("BucketViewID").hidden = true;
    worksheet.getColumnKey("TierID").hidden = true;
    this.exhelper.addvalidationforTrueFalseColumn(worksheet, ['Configure By Tier', 'Active'])
    this.exhelper.addValidationForDcompMatrix(worksheet, ['Slot Actual', 'Slot Theo', 'Table Actual', 'Table Theo', 'Other Actual', 'Other Theo'])
  }
  override MapAPIResponse(datajson: any) {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.ADTLevelID,
      'Bucket View': r1.BucketViewDisplayName,
      'CorpProp': r1.CorpProp,
      'Configure By Tier': r1.ConfigureByTier,
      'Tier Name': r1.TierName,
      'ADT Range Name': r1.ADTLevelName,
      'Slot Actual': r1.SlotActPCT,
      'Slot Theo': r1.SlotTheoPCT,
      'Table Actual': r1.TableActPCT,
      'Table Theo': r1.TableTheoPCT,
      'Other Actual': r1.OtherActPCT,
      'Other Theo': r1.OtherTheoPCT,
      'Active': r1.Active,
      'BucketViewID': r1.BucketViewID,
      'PropertyID': r1.PropertyID,
      'TierID': r1.TierID,
      'Add/Update': false
    }));
  }
  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.ManageDcomp).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }
}
