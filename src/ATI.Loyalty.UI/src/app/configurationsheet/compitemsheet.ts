import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
export class Compitemsheet extends Sheet {

  ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
        this.exhelper.AddValidationInCompitemsheet(worksheet)
      }
    })
    worksheet.protect('', {});
  }
  AddBlankRow(worksheet: Excel.Worksheet,datajson:any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Name': '', 'Description': '', 'OutletID': '',
      'CMSCompID': '', 'CustomerValue': '', 'InternalValue': '','UserId': '',Active:''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.COMPITEMSHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': filterSecondOrderData[index].Data[index1].UserId };
        v1.Method = filterSecondOrderData[index].Data[index1].Id !== undefined && filterSecondOrderData[index].Data[index1].Id.length != 0 ? HttpMethod[HttpMethod.Put] : HttpMethod[HttpMethod.Post];
        let urlextension: string = '';
        if (filterSecondOrderData[index].Data[index1].Id !== undefined && filterSecondOrderData[index].Data[index1].Id.length != 0) {
          urlextension = `/${filterSecondOrderData[index].Data[index1].Id}`;
        }

        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}Comp${urlextension}`;
        v1.Body = this.GetCountData(filterSecondOrderData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }

  MapAPIResponse(datajson: any):any {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.ID,
      'Name': r1.Name,
      'Description': r1.Description,
      'OutletID': r1.OutletID,
      'CMSCompID': r1.CMSCompID,
      'CustomerValue': r1.CustomerValue,
      'InternalValue': r1.InternalValue,
      'UserId': r1.UserId,
      'Active': r1.Active,
      'Add/Update': false
    }));
  }

  private GetCountData(data: any, guildid: string) {
    let result: any = {
      Id: this.IsEmptyData(data.Id) ? 0 : data.Id,
      Name: this.IsEmptyData(data['Name']) ? '' : data['Name'].toString(),
      Description: this.IsEmptyData(data['Description']) ? '' : data['Description'].toString(),
      OutletID: this.IsEmptyData(data['OutletID']) ? 0 : data['OutletID'],
      CMSCompID: this.IsEmptyData(data['CMSCompID']) ? '' : data['CMSCompID'].toString(),
      CustomerValue: this.IsEmptyData(data['CustomerValue']) ? 0 : data['CustomerValue'],
      InternalValue: this.IsEmptyData(data['InternalValue']) ? 0 : data['InternalValue'],
      UserId: this.IsEmptyData(data['UserId']) ? 0 : data['UserId'],
      active: data['Active'],
      name: 'Comp Rule',
      description: 'Comp Rule Desc',
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
    }
    return result;
  }
}
