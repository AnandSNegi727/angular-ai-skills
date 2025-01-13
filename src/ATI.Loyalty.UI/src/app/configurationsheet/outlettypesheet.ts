import * as Excel from 'exceljs';
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class Outlettypesheet extends Sheet {
  override ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1]['Add/Update'] == true) {
        const isLargeNumber = (element1: any) => element1.Data.find((y: any) => y['Outlet Type'] != undefined);
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = filterOrderFirstData[index].Data[index1].Id == undefined || filterOrderFirstData[index].Data[index1].Id === '' ? HttpMethod[HttpMethod.Post] : HttpMethod[HttpMethod.Put];
        let urlextension: string = '';
        if (!this.IsEmptyData(filterOrderFirstData[index].Data[index1].Id)) {
          urlextension = `/${filterOrderFirstData[index].Data[index1].Id}`;
        }
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}outlettype${urlextension}`;
        v1.Body = this.GetOutletType(filterOrderFirstData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Outlet Type': '', 'Description': '', 'Active': '',
      'External': '','Freeplay':''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    this.exhelper.addvalidationforTrueFalseColumn(worksheet,['Active','External', 'Freeplay'])
    worksheet.protect('', {});   
  }
  MapAPIResponse(dataJson: any):any {
    return this.CustomMap(dataJson, (r1: any) => ({
      'Id': r1.OutletTypeId,
      'Outlet Type': r1.OutletType,
      'Description': r1.OutletTypeDesc,
      'External': r1.External,
      'Freeplay': r1.Freeplay,
      'Active': r1.Active,
      'Add/Update': false
    }));
  }
  GetOutletType(data: any, guildid: string) {
    let d2: any = {
      OutletType: data['Outlet Type'],
      OutletTypeDesc: data['Description'],
      Active: data['Active'],
      External: data['External'],
      Freeplay: data['Freeplay'],
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
    }
    return d2;
  }
}
