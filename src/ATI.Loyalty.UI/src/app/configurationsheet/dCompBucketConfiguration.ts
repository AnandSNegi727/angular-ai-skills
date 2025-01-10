import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';

export class DCompBucketConfiguration extends Sheet {
  override ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.DCOMPBUCKETCONFIGURATION;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = HttpMethod[HttpMethod.Patch];
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}Dcomp/BucketConfig`;
        v1.Body = this.getDcompBucketConfigBody(filterSecondOrderData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Bucket View': '', 'ADT Range Group': '', 'Calculation Basis': '',
      'Calculation Type': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    this.exhelper.AddValidationInDcompBucketConfig(worksheet)
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
  }
  override MapAPIResponse(datajson: any) {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.BucketViewID,
      'Bucket View': r1.BucketViewDisplayName,
      'ADT Range Group': r1.ADTRangeGroupName,
      'Calculation Basis': this.mapExportedData(r1.CalculationBasis),
      'Calculation Type': this.mapExportedData(r1.CalculationType),
      'Add/Update': false
    }));
  }
  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.ManageDcomp).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }
  private getDcompBucketConfigBody(data: any, guid: string): object | undefined {
    let result: any = {
      BucketViewDisplayName: data['Bucket View'],
      ADTRangeGroupName: data['ADT Range Group'],
      CalculationBasis: this.mapImportedData(data['Calculation Basis']),
      CalculationType: this.mapImportedData(data['Calculation Type']),
      Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
    };
    return result;
  }
  private mapExportedData(data: string):string {
    switch (data) {
      case 'L':
        return 'Local';
      case 'R':
        return 'Regional';
      case 'G':
        return 'Global';
      case 'S':
        return 'Standard';
      case 'A':
        return 'Average';
      default:
        return '';
    }
  }
  private mapImportedData(data: string):string {
    switch (data) {
      case 'Regional':
        return 'R';
      case 'Local':
        return 'L';
      case 'Global':
        return 'G';
      case 'Standard':
        return 'S';
      case 'Average':
        return 'A';
      default:
        return '';
    }
  }
}
