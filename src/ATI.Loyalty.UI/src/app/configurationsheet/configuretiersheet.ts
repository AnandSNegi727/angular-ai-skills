import { Sheet } from "../abstraction/sheet";
import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { Configuretierrequest, PropertyClubConfiguration } from "../models/configuretierrequest";

export class Configuretiersheet extends Sheet{
  ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1]['Add/Update'] != '' && filterOrderFirstData[index].Data[index1]['Add/Update'] == true) {
        const isLargeNumber = (element1: any) => element1.Data.find((y: any) => y['Child Property'] != undefined);
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': '1' };
        v1.Method = filterOrderFirstData[index].Data[index1].Id == undefined || filterOrderFirstData[index].Data[index1].Id === '' ? HttpMethod[HttpMethod.Post] : HttpMethod[HttpMethod.Put];
        let urlextension: string = '';
        
        if (filterOrderFirstData[index].Data[index1].Id !== undefined && filterOrderFirstData[index].Data[index1].Id.length!=0) {
          urlextension = `/${filterOrderFirstData[index].Data[index1].Id}`;
        }

        v1.Url = `${environment.web_api_url}${environment.web_propertyeapi_url}PropertyInfo/clubranks${urlextension}`;
        v1.Body = this.GetConfigureTierBody(filterOrderFirstData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }

  GetConfigureTierBody(data: any, guid: string){
let propertyClubConfig:PropertyClubConfiguration= {
  SortOrder:data['Sort Order'],
  ATITierID:data['ATI Tier ID'],
  AutoPromote:data['Auto Promote'],
  AutoDemote:data['Auto Demote'],
  Visible:data.Visible,
  InvitationOnly:data['Invitation Only'],
  DisplayExpiration:data['Display Expiration'],
  PrintExpirationDate:data['Print Expiration Date'],
  SecondarySystemCardLevel:data['Secondary System Card Level'],
  SecondarySystemTierLevel:data['Secondary System Tier Level'],
  Extensions:[]
}

    let configureTierBody: Configuretierrequest = {
      clubId: this.IsEmptyData(data.Id) ? 0 : data.Id,
      ClubName:data['Tier Name'],
      ClubThreshold:data.Threshhold,
      PropertyClubConfig:propertyClubConfig,
      CreatedUpdatedBy:data.CreatedUpdatedBy,
      ClubActive:data.Active,
      Extensions:[{ "name": "UniqueIdentifier", "value": guid }],
      UniqueIdentifier:guid
      }
    return configureTierBody;
  }

  MapAPIResponse(dataJson: any):any {
    return this.CustomMap(dataJson, (f1: any) => ({
        Id:f1.clubId,
        'Tier Name': f1.clubName,
        Threshhold: f1.endValue,
        'ATI Tier ID':f1.propertyClubConfig.atiTierID,
        Active:f1.clubActive,
        'Auto Promote':f1.propertyClubConfig.autoPromote,
        'Auto Demote':f1.propertyClubConfig.autoDemote,
        Visible: f1.extensions[1].value,
        'Invitation Only': f1.extensions[0].value,
        'Display Expiration': f1.propertyClubConfig.displayExpiration,
        'Print Expiration Date':f1.propertyClubConfig.printExpirationDate,
        'Secondary System Card Level':f1.propertyClubConfig.secondarySystemCardLevel,
        'Secondary System Tier Level':f1.propertyClubConfig.secondarySystemTierLevel,
        'Sort Order':f1.rankId,
        'Add/Update': false
      }));
  }

  ApplyValidation(worksheet: Excel.Worksheet): void {
        worksheet.eachColumnKey((x: Excel.Column, index: number) => {
          if (x.key != 'Id') {
            x.protection = { locked: false }
            this.exhelper.AddvalidationInConfigureTierSheet(worksheet)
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
          Id: '', 'Tier Name': '', 'Threshhold': '', 'Sort Order': '', 'ATI Tier ID': '',
          'Active': '','Auto Promote': '','Auto Demote': '','Visible': '','Invitation Only': '',
          'Display Expiration':'','Print Expiration Date':'','Secondary System Card Level':'','Secondary System Tier Level':'',
          'Add/Update':''
        });
        const lastRow: any = worksheet.lastRow?.number
        worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
      }
}
