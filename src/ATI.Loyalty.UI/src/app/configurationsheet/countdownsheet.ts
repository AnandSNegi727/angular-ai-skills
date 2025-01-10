import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
import { ExcelDataValidationHelper } from '../helpers/ExcelDataValidationHelper';
export class Countdownsheet extends Sheet {

  ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
        this.exhelper.AddValidationInSCountdownsheet(worksheet)
      }
    })
    worksheet.protect('', {});
  }
  AddBlankRow(worksheet: Excel.Worksheet,datajson:any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'PropertyCode': '', 'Tier': '', 'Game Type': '',
      'Subgame Type': '','Meter Denom': '','Subgame Denom': '','Coin In': '','Balance Earned': '',
      'AccountId':'',Active:''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[],ImportdataProcess: any ,bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.COUNTDOWNSHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = filterSecondOrderData[index].Data[index1].Id !== undefined && filterSecondOrderData[index].Data[index1].Id.length!=0? HttpMethod[HttpMethod.Put]: HttpMethod[HttpMethod.Post];
        let urlextension: string = '';
        if (filterSecondOrderData[index].Data[index1].Id !== undefined && filterSecondOrderData[index].Data[index1].Id.length!=0) {
          urlextension = `/${filterSecondOrderData[index].Data[index1].Id}`;
        }
        v1.Url =`${environment.web_api_url}${environment.web_backendeapi_url}CountDown${urlextension}`;
        v1.Body = this.GetCountData(filterSecondOrderData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }
  MapAPIResponse(datajson: any):any {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.ID,
      'PropertyCode': this.IsEmptyData(r1.CorpProp)?r1.PropertyName:r1.CorpProp,
      'Tier': r1.Tier,
      'Game Type': r1.GameType,
      'Subgame Type': r1.SubGameType,
      'Meter Denom': r1.MeterDenom,
      'Subgame Denom': r1.SubGameDenom,
      'Coin In': r1.CoinIn,
      'Balance Earned': r1.BalanceEarned,
      'AccountId': r1.Bucket,
      'Active': r1.Active,
      'Add/Update': false
    }));
  }

  private GetCountData(data: any, guildid: string) {
    let result: any = {
      Id: this.IsEmptyData(data.Id) ? 0 : data.Id,
      corpProp: this.IsEmptyData(data['PropertyCode'])?'':data['PropertyCode'].toString(),
      tier: this.IsEmptyData(data['Tier'])?'':data['Tier'].toString(),
      bucket: this.IsEmptyData(data['AccountId'])?'':data['AccountId'].toString(),
      balanceEarned:this.IsEmptyData(data['Balance Earned'])?0:data['Balance Earned'],
      coinIn: this.IsEmptyData(data['Coin In'])?0:data['Coin In'],
      meterDenom: this.IsEmptyData(data['Meter Denom'])?0:data['Meter Denom'],
      subGameDenom: this.IsEmptyData(data['Subgame Denom'])?0:data['Subgame Denom'],
      gameType: this.IsEmptyData(data['Game Type'])?'':data['Game Type'].toString(),
      subGameType: this.IsEmptyData(data['Subgame Type'])?'':data['Subgame Type'].toString(),
      active:data['Active'],
      name:'CountDown Rule',
      description:'CountDown Rule Desc',
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }, { "name": "CorpProp", "value": environment.propertyCode }]
    }
    return result;
  }
  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.COUNTDOWNSHEETNAME).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }
}
