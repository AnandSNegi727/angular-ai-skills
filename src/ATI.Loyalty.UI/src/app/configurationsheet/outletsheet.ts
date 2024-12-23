import * as Excel from 'exceljs';
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class Outletsheet extends Sheet {
  override ProcessData(filterThirdOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    let outletbody: any[] = [];
    for (let index1 = 0; index1 < filterThirdOrderData[index].Data.length; index1++) {
      if (filterThirdOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterThirdOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.Data.find((y: any) => y['POS Id'] != undefined);
        let indexget = bulkData.findIndex(isLargeNumber);
        let d1 = filterThirdOrderData[index].Data[index1];
        let d2 = crypto.randomUUID();
        let outletbodysend: any = {
          Id: d1.Id == '' ? 0 : d1.Id,
          propertyID: 1, corpProp: d1['CorpProp'], name: d1['Outlet Name'], description: d1['Outlet Description'], formType: d1.Form,
          outletType: d1['Outlet Type'], autoSettle: d1['Auto Settle Comps'], posid: d1['POS Id'],
          printerPath: d1.Printer, active: d1.Active,
          extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
        };
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
        outletbody.push(outletbodysend);
      }
    }
    if (outletbody.length > 0) {
      let v1 = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      v1.Id = guid;
      v1.Headers = { 'UserId': environment.userid };
      v1.Method = HttpMethod[HttpMethod.Patch];
      v1.Url = `${environment.web_api_url}${environment.web_propertyeapi_url}outlet`;
      v1.Body = outletbody;
      bulkRequest.Requests.push(v1);
    }
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Outlet Name': '', 'Outlet Description': '', 'POS Id': '',
      'Form': '','CorpProp':'','Printer':'','Outlet Type':'','Auto Settle comps':'','Active':''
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
    this.exhelper.addvalidationforTrueFalseColumn(worksheet,['Auto Settle comps', 'Active'])
    worksheet.protect('', {});   
  }
  MapAPIResponse(datajson: any):any {
    return this.CustomMap(datajson, (r1: any) => ({
      Id: r1.id,
      'Outlet Name': r1.name,
      'Outlet Description': r1.description,
      'POS Id': r1.posid,
      'Form': r1.formType,
      'CorpProp': r1.corpProp,
      Printer: r1.printerPath,
      'Outlet Type': r1.outletType,
      'Auto Settle comps': r1.autoSettle,
      'Active': r1.active,
      'Add/Update': false
    }));
  }
  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.OUTLET).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }
}
