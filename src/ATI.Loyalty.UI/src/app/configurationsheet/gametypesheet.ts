import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
export class GameTypeSheet extends Sheet {

  ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
        this.exhelper.addvalidationingametypesheet(worksheet)
      }
    })
    worksheet.protect('', {});
  }
  AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'GameType': '', 'GameTypeName': '', 'GameTypeDesc': '', Active: ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  ProcessData(filterFirstOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterFirstOrderData[index].Data.length; index1++) {
      if (filterFirstOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.GAMETYPESHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = filterFirstOrderData[index].Data[index1].Id !== undefined && filterFirstOrderData[index].Data[index1].Id.length != 0 ? HttpMethod[HttpMethod.Put] : HttpMethod[HttpMethod.Post];
        let urlextension: string = '';
        if (filterFirstOrderData[index].Data[index1].Id !== undefined && filterFirstOrderData[index].Data[index1].Id.length != 0) {
          urlextension = `/${filterFirstOrderData[index].Data[index1].Id}`;
        }
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}GameType${urlextension}`;
        v1.Body = this.GetGameTypeData(filterFirstOrderData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }
  MapAPIResponse(datajson: any): any {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.GameTypeID,
      'GameType': r1.GameType,
      'GameTypeName': r1.GameTypeName,
      'GameTypeDesc': r1.GameTypeDesc,
      'Active': r1.Active,
      'Add/Update': false
    }));
  }

  private GetGameTypeData(data: any, guildid: string) {
    let result: any = {
      GameTypeID: this.IsEmptyData(data.Id) ? 0 : data.Id,
      GameType: this.IsEmptyData(data['GameType']) ? '' : data['GameType'].toString(),
      GameTypeName: this.IsEmptyData(data['GameTypeName']) ? '' : data['GameTypeName'].toString(),
      GameTypeDesc: this.IsEmptyData(data['GameTypeDesc']) ? '' : data['GameTypeDesc'].toString(),
      Active: this.IsEmptyData(data['Active']) ? true : data['Active'],
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
    }
    return result;
  }
}
