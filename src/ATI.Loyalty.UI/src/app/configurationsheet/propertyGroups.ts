import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';

export class PropertyGroups extends Sheet {
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Corp Props': ''
      
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  override ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.PROPERTYGROUPS;
        let indexget = bulkData.findIndex(isLargeNumber);
        const guid = crypto.randomUUID();
        let r = new BulkOperationRequest();
        r.Id = guid;
        r.Headers = { 'UserId': environment.userid };
        r.Method = HttpMethod[HttpMethod.Post];
        r.Url = 'https://localhost:49976/api/v1/propertyInfo/propertyGroupinfo'
        // `${environment.web_api_url}${environment.web_propertyeapi_url}propertyinfo/propertyGroupinfo`;
        r.Body = this.getPropertyGroupBody(filterOrderFirstData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(r);
      }
    }      
  }
  override MapAPIResponse(dataJson: any): any {
    return this.CustomMap(dataJson, (r1: any) => ({
      'Id': r1.propertyGroupID,
      'Corp Props': r1.groupList,
      'Add/Update': false
    }));
  }
  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.PROPERTYCONCATENATESHEETNAME).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }
  private getPropertyGroupBody(data: any, guid: string): object | undefined {
    let configBody: any = {
      groupList: data['Corp Props'],
      Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
    }
    return configBody;
  }
}
