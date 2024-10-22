import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
import { ExcelDataValidationHelper } from '../helpers/ExcelDataValidationHelper';

export class Funcauthorization extends Sheet {


  ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id' && x.key != 'Function Name') {
        x.protection = { locked: false }
        if (x.key != 'Error')
          this.exhelper.AddValidationInFuncAuthSheet(worksheet, x.key);
      }
    })
    worksheet.protect('', {});
  }
  AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Function Name': '', 'PasswordRequired': '', 'ReasonRequired': '',
      'CommentRequired': '', 'PasswordVisible': '', ReasonVisible: '',
      'CommentVisible': '', 'Secondary User Authorization': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.FUNCAUTH;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = HttpMethod[HttpMethod.Put];
        let urlextension: string = '';
        if (filterOrderFirstData[index].Data[index1].Id !== undefined) {
          urlextension = `/${filterOrderFirstData[index].Data[index1].Id}`;
        }
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}FunctionAuthorization${urlextension}`;        
        v1.Body = this.GetData(filterOrderFirstData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }

  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.FUNCAUTHCONCATENATESHEETNAME).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }
  MapAPIResponse(datajson: any):any {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.FuctionId,
      'Function Name': r1.FunctionName,
      'PasswordRequired': r1.PasswordRequired,
      'ReasonRequired': r1.ReasonRequired,
      'CommentRequired': r1.CommentRequired,
      'PasswordVisible': r1.PasswordVisible,
      'ReasonVisible': r1.ReasonVisible,
      'CommentVisible': r1.CommentVisible,
      'Secondary User Authorization': r1.SecondaryUserAuthorization,
      'Secondary User Authorization Visible':r1.SecondaryUserAuthorizationVisible,
      'Add/Update': false
    }));
  }
  private GetData(data: any, guildid: string) {
    let result: any = {
      FuctionId: data['Id'],
      FunctionName: data['Function Name'],
      PasswordRequired: data['PasswordRequired'],
      ReasonRequired: data['ReasonRequired'],
      CommentRequired: data['CommentRequired'],
      PasswordVisible: data['PasswordVisible'],
      ReasonVisible: data['ReasonVisible'],
      CommentVisible: data['CommentVisible'],
      SecondaryUserAuthorization: data['Secondary User Authorization'],
      SecondaryUserAuthorizationVisible: data['Secondary User Authorization'],
      Reasons: null,
      IsUpdated: true,
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
    }
    return result;
  }
}
