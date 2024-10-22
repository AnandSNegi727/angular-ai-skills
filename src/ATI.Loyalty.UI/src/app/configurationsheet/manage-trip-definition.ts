import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class ManageTripDefinition extends Sheet{
  override ProcessData(filterFirstOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    let tripDefinition:any;
    for (let index1 = 0; index1 < filterFirstOrderData[index].Data.length; index1++) {
      if (filterFirstOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.TRIP;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        let data = filterFirstOrderData[index].Data[index1];
        tripDefinition={
          "id": this.IsEmptyData(data.Id) ? 0 : data.Id,
          "name": this.IsEmptyData(data['Trip Name']) ? '' : data['Trip Name'].toString(),
          "description": this.IsEmptyData(data['Trip Description']) ? '' : data['Trip Description'].toString(),
          "TripTypeName": this.IsEmptyData(data['Trip Type']) ? '' : data['Trip Type'].toString(),
          "maxDays": this.IsEmptyData(data['Max # of days']) ? 0 : data['Max # of days'],
          "inactivityDays": this.IsEmptyData(data['Inactivity Days']) ? 0 : data['Inactivity Days'],
          "sortOrder": this.IsEmptyData(data['Sort Order']) ? 0 : data['Sort Order'],
          "active": this.IsEmptyData(data['Active']) ? false : data['Active'],
          "isAutoConfig": true,
          "propertyGroups": [
            {
              "name": this.IsEmptyData(data['Property Group']) ? '' : data['Property Group'].toString(),
            }
          ],
          "extensions": [{ "name": "UniqueIdentifier", "value": guid }]
        }

        v1.Body = tripDefinition;
        v1.Method = filterFirstOrderData[index].Data[index1].Id !== undefined && filterFirstOrderData[index].Data[index1].Id.length != 0 ? HttpMethod[HttpMethod.Put] : HttpMethod[HttpMethod.Post];
        let urlextension: string = '';
        if (filterFirstOrderData[index].Data[index1].Id !== undefined && filterFirstOrderData[index].Data[index1].Id.length != 0) {
          urlextension = `/${filterFirstOrderData[index].Data[index1].Id}`;
        }
        v1.Url =`${environment.web_api_url}${environment.web_backendeapi_url}TripDefinition${urlextension}`;
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }
  override AddBlankRow(worksheet: Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Trip Name': '', 'Trip Description': '', 'Trip Type': '','Max # of days':'','Inactivity Days':'','Sort Order':'','Property Group':'',
      'Active': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.MANAGETRIPCONCATENATESHEETNAME).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }

  override ApplyValidation(worksheet: Worksheet): void {
    this.exhelper.AddValidationInTripConfigSheet(worksheet);
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
  }
  override MapAPIResponse(dataJson: any) {
    let terminalDetail: any = [];
    let terminalName: any[] = [];
    let name: string = '';
    if (dataJson.find((x: any) => x.PropertyGroups) != undefined)
      terminalDetail = dataJson.map((x: any) => x.PropertyGroups);

    for (let index = 0; index < terminalDetail.length; index++) {
      var data = terminalDetail[index];
      for (let terminalIndex = 0; terminalIndex < data.length; terminalIndex++) {
        if (terminalIndex > 0) {
          name = name.concat(',');
        }
        name = name.concat(data[terminalIndex].Name);
      }
      terminalName.push({ Name: name, GroupId: data[0].TripTypeID });
      name = '';
    }

    return this.CustomMap(dataJson, (r1: any) => ({
      Id: r1.ID,
      'Trip Name': r1.Name,
      'Trip Description': r1.Description,
      'Trip Type': r1.TripTypeName,
      'Max # of days': r1.MaxDays,
      'Inactivity Days': r1.InactivityDays,
      'Sort Order': r1.SortOrder,
      'Property Group': terminalName.find((x: any) => x.GroupId == r1.ID).Name,
      'Active': r1.Active,
      'Add/Update': false
    }));
  }
}
