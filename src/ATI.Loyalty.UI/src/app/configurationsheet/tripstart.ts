import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class TripStart extends Sheet {
  ProcessData(filterOrderSecondData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterOrderSecondData[index].Data.length; index1++) {
      if (filterOrderSecondData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterOrderSecondData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.TRIPSTARTSHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        const guid = crypto.randomUUID();
        let r = new BulkOperationRequest();
        r.Id = guid;
        r.Headers = { 'UserId': '1' };
        r.Method = HttpMethod[HttpMethod.Put];
        let urlextension: string = '';
        if (filterOrderSecondData[index].Data[index1].Id !== undefined && filterOrderSecondData[index].Data[index1].Id.length != 0) {
          urlextension = `/${filterOrderSecondData[index].Data[index1].Id}`;
        }
        r.Url = `${environment.web_api_url}${environment.web_backendeapi_url}TripStart${urlextension}`;
        r.Body = this.getImportedAttributes(filterOrderSecondData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(r);
      }
    }
  }

  AddBlankRow(worksheet: Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Trip Name': '', 'Trip Type': '', 'Trip Events': '','CloseTripAtCheckout':''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.MANAGETRIPCONCATENATESHEETNAME).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }

  ApplyValidation(worksheet: Worksheet): void {
    this.exhelper.addvalidationintripstartsheet(worksheet);
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id' && x.key != 'Trip Name' && x.key != 'Trip Type') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
  }
  MapAPIResponse(datajson: any) {
    return this.CustomMap(datajson, (r1: any) => ({
      Id: r1.TripId,
      'Trip Name': r1.Name,
      'Trip Type': r1.TripTypeName,
      'Trip Events': this.getTripEvents(r1.TripsEvents),
      'CloseTripAtCheckout': r1.CloseAtCheckout,
      'Add/Update': false
    }));
  }


  private getImportedAttributes(data: any, guid: string): object | undefined {
    let configBody: any = {
      TripId: data['Id'] == "" ? 0 : data['Id'],
      Name: data['Trip Name'],
      TripsEvents: this.IsEmptyData(data['Trip Events']) ? [] : this.getTripEventsCollection(data['Trip Events'].toString()),
      TripTypeName: data['Trip Type'],
      CloseAtCheckout: this.IsEmptyData(data['Trip Events']) ? false : (this.getTripEventsCollection(data['Trip Events'].toString())?.filter(x => x.TripEventName == "Check In")?.length > 0 ? data['CloseTripAtCheckout'] : false),
      Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
    }
    return configBody;
  }

  private getTripEvents(data: any): string {
    var name: string[] = [];
    if (data != undefined && data.length > 0) {
      data.map((item: any) => {
        name.push(item.TripEventName);
      })
      name.join(', ');
      return name.toString();
    } else
      return '';
  }

  getTripEventsCollection(exceldata: any) {
    let tripEventCollection: any[] = [];
    var name: string[] = [];
    name.push(exceldata.split(","));
    for (let firstarray of name) {
      for (let i of firstarray) {
        tripEventCollection.push({
          TripEventName: this.IsEmptyData(i) ? '' : i,
        });
      }
    }
    return tripEventCollection;
  }
}
