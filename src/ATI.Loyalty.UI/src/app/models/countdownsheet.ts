import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from './bulk-request';
export class Countdownsheet {

  AddSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any) {
    worksheet.columns = confgiList.configurations.find((x: any) => x.sheetname == Configuiconstant.COUNTDOWNSHEETNAME).excelheader;
    if (!iserror)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
  }
  ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[],ImportdataProcess: any ,bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.COUNTDOWNSHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': '1' };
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
  private GetCountData(data: any, guildid: string) {
    let result: any = {
      Id: this.isEmpty(data.Id) ? 0 : data.Id,
      corpProp: this.isEmpty(data['PropertyCode'])?'':data['PropertyCode'].toString(),
      tier: this.isEmpty(data['Tier'])?'':data['Tier'].toString(),
      bucket: this.isEmpty(data['AccountId'])?'':data['AccountId'].toString(),
      balanceEarned:this.isEmpty(data['Balance Earned'])?0:data['Balance Earned'],
      coinIn: this.isEmpty(data['Coin In'])?0:data['Coin In'],
      meterDenom: this.isEmpty(data['Meter Denom'])?0:data['Meter Denom'],
      subGameDenom: this.isEmpty(data['Subgame Denom'])?0:data['Subgame Denom'],
      gameType: this.isEmpty(data['Game Type'])?'':data['Game Type'].toString(),
      subGameType: this.isEmpty(data['Subgame Type'])?'':data['Subgame Type'].toString(),
      active:data['Active'],
      name:'CountDown Rule',
      description:'CountDown Rule Desc',
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
    }
    return result;
  }

  private isEmpty(val: any) {
    return (val === undefined || val == null || val.length <= 0) ? true : false;
  }
}
