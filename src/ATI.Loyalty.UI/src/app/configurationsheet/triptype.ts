import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class TripType extends Sheet {
  ProcessData(filterFirstOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    let tripTypeCollection: any[] = []
    for (let index1 = 0; index1 < filterFirstOrderData[index].Data.length; index1++) {
      if (filterFirstOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.TRIPTYPESHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': '1' };
        let data = filterFirstOrderData[index].Data[index1];
        tripTypeCollection.push({
          ID: this.IsEmptyData(data.Id) ? 0 : data.Id,
          Name: this.IsEmptyData(data['Trip Type']) ? '' : data['Trip Type'].toString(),
          Description: this.IsEmptyData(data['Trip Description']) ? '' : data['Trip Description'].toString(),
          Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
        });
        v1.Body = tripTypeCollection;
        v1.Method = filterFirstOrderData[index].Data[index1].Id !== undefined && filterFirstOrderData[index].Data[index1].Id.length != 0 ? HttpMethod[HttpMethod.Put] : HttpMethod[HttpMethod.Post];
        let urlextension: string = '';
        if (filterFirstOrderData[index].Data[index1].Id !== undefined && filterFirstOrderData[index].Data[index1].Id.length != 0) {
          urlextension = `/${filterFirstOrderData[index].Data[index1].Id}`;
        }
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}TripType${urlextension}`;
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }
  AddBlankRow(worksheet: Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Trip Type': '', 'Trip Definition': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.MANAGETRIPCONCATENATESHEETNAME).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }

  ApplyValidation(worksheet: Worksheet): void {
    this.exhelper.addvalidationintriptypeSheet(worksheet);
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
  }
  MapAPIResponse(datajson: any) {
    datajson = this.OrderByName(datajson)
    return this.CustomMap(datajson, (r1: any) => ({
      Id: r1.ID,
      'Trip Type': r1.Name,
      'Trip Description': r1.Description,
      'Add/Update': false
    }));
  }

  private OrderByName(datajson: any[]): any[] {
    return datajson.sort((a: any, b: any) => {
      const nameA = a.Name.toUpperCase(); // ignore upper and lowercase
      const nameB = b.Name.toUpperCase(); // ignore upper and lowercase
      if (nameA < nameB) {
        return -1;
      }
      if (nameA > nameB) {
        return 1;
      }
      // names must be equal
      return 0;
    });
  }
}
