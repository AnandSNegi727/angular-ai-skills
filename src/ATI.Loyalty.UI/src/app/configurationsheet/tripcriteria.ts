import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';

export class TripCriteria extends Sheet {

  override ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    });
    worksheet.protect('', {});
  }

  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      'Id': '', 'Add/Update': '', 'Trip Name': '', 'Trip Description': '', 'Trip Type': '', 'Country': '', 'State/Province': '', 'City': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.MANAGETRIPCONCATENATESHEETNAME).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }

  override MapAPIResponse(dataJson: any): any {
    dataJson = dataJson.filter((item: any) => !item.IsDefault);
    return this.CustomMap(dataJson, (r1: any) => ({
      'Id': r1.TripDefinitionID,
      'Add/Update': false,
      'Trip Name': r1.TripDefinitionName,
      'Trip Description': r1.TripDefinitionDescription,
      'Trip Type': r1.TripTypeName,
      'Country': this.getCountryName(r1),
      'State/Province': this.getStateName(r1),
      'City': this.getCityName(r1)
    }));
  }

  override ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.TRIPCRITERIASHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        const guid = crypto.randomUUID();
        let r = new BulkOperationRequest();
        r.Id = guid;
        r.Headers = { 'UserId': environment.userid };
        r.Method = HttpMethod[HttpMethod.Post];
        r.Url = `${environment.web_api_url}${environment.web_backendeapi_url}TripCriteria`;
        r.Body = this.getTripCriteriaBody(filterSecondOrderData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(r);
      } 
    }
  }

  private getTripCriteriaBody(data: any, guid: string): object | undefined {
    let configBody: any = {
      TripDefinitionID: this.IsEmptyData(data['Id']) ? 0 : data['Id'],
      TripDefinitionName: data['Trip Name'],
      TripDefinitionDescription: data['Trip Description'],
      TripTypeName: data['Trip Type'],
      Country:this.IsEmptyData(data['Country']) ? null : this.mapCountryName(data),
      States: this.IsEmptyData(data['State/Province']) ? null : this.mapStateName(data), 
      Cities: this.IsEmptyData(data['City']) ? null : this.mapCityName(data), 
      IsAutoConfig: true,
      Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
    }
    return configBody;
  }
  private mapCountryName(data : any): object | undefined {
    let Country: any = {
      CountryName: data['Country'],
    }
    return Country;
  }

  private mapStateName(data: any): object | undefined {
    const states: string[] = data['State/Province'].split(',').map((s: string) => s.trim());
    const state = states.map((s: string) => ({
      StateCodeDesc: s
    }));
    return state;
  }

  private mapCityName(data: any): object | undefined {
    const cities: string[] = data['City'].split(',').map((s: string) => s.trim());
    const city = cities.map((c: string) => ({
      CityCodeDesc: c
    }));
    return city;
  }

  private getCountryName(data: any): string {
    if (!data || !data.Country || !data.Country.CountryName) {
      return 'All';
    }
    return data.Country.CountryName;
  }

  private getStateName(data: any): string {
    if (!data || data.States.length==0 )
      return 'All';
    return data['States'].map((x: any) => x['StateCodeDesc']).join(', ');
  }

  private getCityName(data: any): string {
    if (!data || data.Cities.length==0)
      return 'All';
    return data['Cities'].map((x: any) => x['CityCodeDesc']).join(', ');
  }
}
