import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
import { ExcelDataValidationHelper } from '../helpers/ExcelDataValidationHelper';
export class Funcauthorizationreason extends Sheet {

  ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
        if (x.key != 'Function Name' && x.key != 'Error') {
          this.exhelper.AddValidationInFuncAuthSheet(worksheet, x.key);
        }
      }
    })
    worksheet.protect('', {});
  }
  AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Function Name': '', 'Reason': '', 'Active': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.FUNCAUTHCONCATENATESHEETNAME).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }

  ProcessData(filterOrderSecondData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    let configdetailData: any[] = [];
    for (let index1 = 0; index1 < filterOrderSecondData[index].Data.length; index1++) {
      if (filterOrderSecondData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterOrderSecondData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.FUNCAUTHREASON;
        let indexget = bulkData.findIndex(isLargeNumber);
        let d1 = filterOrderSecondData[index].Data[index1];
        let d2 = crypto.randomUUID();
        configdetailData.push({
          ReasonID: this.IsEmptyData(d1.Id) ? 0 : d1.Id,
          Reason: d1.Reason,
          Active: d1.Active,
          FunctionName: d1['Function Name'],
          Extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
        });
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
      }
    }
    if (configdetailData.length > 0) {
      let bulkRequestToSend = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      bulkRequestToSend.Id = guid;
      bulkRequestToSend.Headers = { 'UserId': environment.userid };
      bulkRequestToSend.Method = HttpMethod[HttpMethod.Put];
      bulkRequestToSend.Url = `${environment.web_api_url}${environment.web_backendeapi_url}FunctionAuthorization/1`;      
      bulkRequestToSend.Body =
      {
        IsUpdated: true,
        IsFunctionAuthorizationUpdateRequired: false,
        Reasons: configdetailData,
        Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
      }
      bulkRequest.Requests.push(bulkRequestToSend);
    }
  }
  MapAPIResponse(dataJson: any):any {
    const functauthreasjson = dataJson.map((x: any) => x.Reasons).filter((y: any) => y.length > 0);
        let result1: any[] = [];
        for (let index = 0; index < functauthreasjson.length; index++) {
          const element = functauthreasjson[index];
          for (let index1 = 0; index1 < element.length; index1++) {
            const element1 = element[index1];
            result1.push(element1)
          }
        }
        return this.CustomMap(result1, (r1: any) => ({
          'Id': r1.ReasonID,
          'Function Name': r1.FunctionName,
          'Reason': r1.Reason,
          'Active': r1.Active,
          'IsUpdated': r1.IsUpdated,
          'Add/Update': false
        }));
  }
}
