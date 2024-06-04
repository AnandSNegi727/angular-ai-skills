import { Sheet } from "../abstraction/sheet";
import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { ConfigureTierBonusRequest } from "../models/configuretierbonusrequest";

export class Configuretierbonussheet extends Sheet{
  override ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
      for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
        if (filterOrderFirstData[index].Data[index1]['Add/Update'] != '' && filterOrderFirstData[index].Data[index1]['Add/Update'] == true) {
          const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.CONFIGURETIERBONUS;
          let indexget = bulkData.findIndex(isLargeNumber);
          let v1 = new BulkOperationRequest();
          const guid = crypto.randomUUID();
          v1.Id = guid;
          v1.Headers = { 'UserId': '1'};
          v1.Method = filterOrderFirstData[index].Data[index1].Id == undefined || filterOrderFirstData[index].Data[index1].Id === '' ? HttpMethod[HttpMethod.Post] : 
          filterOrderFirstData[index].Data[index1].Active == undefined || filterOrderFirstData[index].Data[index1].Active === true ? HttpMethod[HttpMethod.Put] : HttpMethod[HttpMethod.Delete]
          let urlextension: string = '';
          
          if (filterOrderFirstData[index].Data[index1].Id !== undefined && filterOrderFirstData[index].Data[index1].Id.length!=0) {
            urlextension = `/${filterOrderFirstData[index].Data[index1]['Tier Id']}/tierbonus/${filterOrderFirstData[index].Data[index1].Id}`;
          }
          else if(v1.Method === HttpMethod[HttpMethod.Delete])
          {
            urlextension = `/${filterOrderFirstData[index].Data[index1]['Tier Id']}/tierbonus/${filterOrderFirstData[index].Data[index1].Id}?uniqueIdentifierGuId=${guid}`;
          }
          else
          {
            urlextension = `/0/tierbonus`;
          }
  
          v1.Url = `${environment.web_api_url}${environment.web_propertyeapi_url}/PropertyInfo/clubranks${urlextension}`;
          v1.Body = this.GetConfigureTierBonusBody(filterOrderFirstData[index].Data[index1], guid);
          if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
          bulkRequest.Requests.push(v1);
        }
      }
    }
  GetConfigureTierBonusBody(data: any, guid: string) {
    let tierbonusbody: ConfigureTierBonusRequest = {
      AccountName:data['Bucket'],
      Bonus:data.Bonus,
      GamingDays:data.GamingDays,
      IsNoExpiration:data['NoExpiration'],
      TierBonusID:this.IsEmptyData(data.Id) ? 0 : data.Id,
      TierId:this.IsEmptyData(data['Tier Id']) ? 0 : data['Tier Id'],
      TierName:data['Tier Name'],
      Extensions:[{ "name": "UniqueIdentifier", "value": guid }],
      PropertyCode: environment.propertyCode,
      BucketViewDisplayName:data['Bucket']
    }

    return tierbonusbody;
  }
  override MapAPIResponse(datajson: any) {
    return this.CustomMap(datajson, (f1:any) => ({
      Id:f1.tierBonusID,
      'Tier Id':f1.tierID,
      Bonus:f1.bonus,
      Bucket:f1.bucketViewDisplayName,
      NoExpiration:f1.isNoExpiration,
      GamingDays:f1.gamingDays,
      'Tier Name':f1.tierName,
      Active:true,
      'Add/Update': false
    }));
  }
    ApplyValidation(worksheet: Excel.Worksheet): void {
        worksheet.eachColumnKey((x: Excel.Column, index: number) => {
          if (x.key != 'Id') {
            x.protection = { locked: false }
            this.exhelper.AddvalidationInConfigureTierBonusSheet(worksheet)
          }
        })
        worksheet.protect('', {});
      }
      override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
        let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.CONFIGURETIERCONCATENATESHEETNAME).list}
        super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
      }
      AddBlankRow(worksheet: Excel.Worksheet,datajson:any): void {
        worksheet.addRows(datajson);
        worksheet.addRow({
          Id:'','Tier Id':'', 'Tier Name': '', 'Bucket': '', 'Bonus': '', 'NoExpiration': '','GamingDays':'',
          'Add/Update':'',Active:''
        });
        const lastRow: any = worksheet.lastRow?.number
        worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
      }
}
