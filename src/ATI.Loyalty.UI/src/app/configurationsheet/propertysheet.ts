import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
import { Property } from '../models/property';

export class Propertysheet extends Sheet {
  ApplyValidation(worksheet: Excel.Worksheet): void {
    this.exhelper.AddValidationInPropertySheet(worksheet);
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
  }
  AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    //Need to add blank row so that we can duplicate the same to desired number of blank row
    worksheet.addRow({
      Id: '', 'Add/Update': '', Name: '', Description: '', 'Active': '', Region: '', Zipcode: '', 'Prop Code': '', 'Corp Prop ID': '', 'Corp Prop Message': '', 'Timezone': '', Offset: '', 'Comps Exchange Level': '',
      'Casino Code': '', 'Parent Property Name': '', 'Child Property': '', 'Calc Comps': '', 'Calc Points': '', 'Calc Tier Points': '', 'Non Casino': '', 'Include Free Play': '', 'Comps on DAP': '',
      'Comp Exchange Foreign Contribution': '', 'Enable Daylight Savings': '', 'Discretionary Comps': '', 'Include Promo Played': '', 'UniversalPromoMethod': '', 'S2sClientURL': '',
      'ListenerServiceURL': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1]['Add/Update'] != '' && filterOrderFirstData[index].Data[index1]['Add/Update'] == true) {
        const isLargeNumber = (element1: any) => element1.Data.find((y: any) => y['Child Property'] != undefined);
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = filterOrderFirstData[index].Data[index1].Id == undefined || filterOrderFirstData[index].Data[index1].Id === '' ? HttpMethod[HttpMethod.Post] : HttpMethod[HttpMethod.Put];
        v1.Url = 'https://localhost:49976/api/v1/propertyInfo'
        //`${environment.web_api_url}${environment.web_propertyeapi_url}propertyInfo`;
        v1.Body = this.GetDataPropertyBody(filterOrderFirstData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }
  MapAPIResponse(dataJson: any):any {
    return this.CustomMap(dataJson, (f1: any) => ({
      Id: f1.extensions[1].value,
      Name: f1.propertyProfile.propertyName,
      Description: f1.propertyProfile.propertyDesc,
      Active: f1.propertyProfile.propertyActive,
      'Region': f1.propertyProfile.region,
      'Zipcode': f1.propertyProfile.zipCode,
      'Prop Code': f1.propertyProfile.propCode,
      'Corp Prop ID': f1.propertyProfile.corpProp,
      'Corp Prop Message': f1.propertyProfile.corpPropMsg,
      'Timezone': f1.propertyProfile.timeZone,
      'Comps Exchange Level': f1.propertyProfile.compXchLevel,
      'Casino Code': f1.propertyProfile.oasisCasinoCode,
      'Parent Property Name': f1.propertyProfile.parentPropertyName,
      'Child Property': f1.propertyProfile.childProperty,
      'Calc Comps': f1.propertyProfile.calcComps,
      'Calc Points': f1.propertyProfile.calcPoints,
      'Calc Tier Points': f1.propertyProfile.calcTierPoints,
      'Non Casino': f1.propertyProfile.isNonCasino,
      'Include Free Play': f1.propertyProfile.includeFreePlay,
      'Comps on DAP': f1.propertyProfile.compOnDAP,
      'Comp Exchange Foreign Contribution': f1.propertyProfile.compXchContributeForeign,
      'Enable Daylight Savings': f1.propertyProfile.dayLightSavingEnabled,
      'Discretionary Comps': f1.propertyProfile.discretionaryCompsEnabled,
      'Include Promo Played': f1.propertyProfile.includePromoPlayed,
      'Offset': f1.propertyProfile.timeZoneDiff,
      'UniversalPromoMethod': f1.propertyProfile.universalPromoMethod,
      'S2sClientURL': f1.propertyProfile.s2sClientURL,
      'ListenerServiceURL': f1.propertyProfile.listenerServiceURL,
      'Add/Update': false
    }));
  }
  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.PROPERTYCONCATENATESHEETNAME).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }
  GetDataPropertyBody(data: any, guildid: string): Property | undefined {
    let propertyInstance: Property = new Property();
    propertyInstance.PropertyName = data.Name;
    propertyInstance.PropertyDesc = data.Description;
    propertyInstance.Region = data.Region;
    propertyInstance.ZipCode = data.Zipcode;
    propertyInstance.PropCode = data['Prop Code'];
    propertyInstance.CorpProp = data['Corp Prop ID'];
    propertyInstance.CorpPropMsg = data['Corp Prop Message'];
    propertyInstance.TimeZone = data.Timezone;
    propertyInstance.CompXchLevel = data['Comps Exchange Level'];
    propertyInstance.ParentPropertyName = data['Parent Property Name'];
    propertyInstance.ChildProperty = data['Child Property'];
    propertyInstance.CalcComps = data['Calc Comps'];
    propertyInstance.CalcPoints = data['Calc Points'];
    propertyInstance.CalcTierPoints = data['Calc Tier Points'];
    propertyInstance.IsNonCasino = data['Non Casino'];
    propertyInstance.OasisCasinoCode = data['Casino Code'];
    propertyInstance.IncludePromoPlayed = data['Include Promo Played'];
    propertyInstance.DiscretionaryCompsEnabled = data['Discretionary Comps'];
    propertyInstance.S2sClientURL = data.S2sClientURL;
    propertyInstance.ListenerServiceURL = data.ListenerServiceURL;
    propertyInstance.CompXchContributeForeign = data['Comp Exchange Foreign Contribution'];
    propertyInstance.CompXchLevel = data['Comps Exchange Level'];
    propertyInstance.DayLightSavingEnabled = data['Enable Daylight Savings'];
    propertyInstance.TimeZoneDiff = data.Offset;
    propertyInstance.UniversalPromoMethod = data.UniversalPromoMethod
    propertyInstance.Extensions = [{ "name": "UniqueIdentifier", "value": guildid }]
    propertyInstance.PropertyActive = data.Active;
    return propertyInstance;
  }
}
