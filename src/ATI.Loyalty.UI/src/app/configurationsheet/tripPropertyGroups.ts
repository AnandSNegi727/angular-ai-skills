import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
export class TripPropertyGroups extends Sheet {

  override ApplyValidation(worksheet: Excel.Worksheet): void {
    this.exhelper.AddValidationInTripPropertyGroups(worksheet)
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
      'Id': '', 'Add/Update': '', 'Group Name': '', 'Description': '', 'Active': '','Corp Props':''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  override ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.TRIPPROPERTYGROUPSHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        const guid = crypto.randomUUID();
        let r = new BulkOperationRequest();
        r.Id = guid;
        r.Headers = { 'UserId': environment.userid };
        r.Method = filterSecondOrderData[index].Data[index1].Id !== undefined && filterSecondOrderData[index].Data[index1].Id.length != 0 ? HttpMethod[HttpMethod.Put] : HttpMethod[HttpMethod.Post];
        let urlextension: string = '';
        if (filterSecondOrderData[index].Data[index1].Id !== undefined && filterSecondOrderData[index].Data[index1].Id.length != 0) {
          urlextension = `/${filterSecondOrderData[index].Data[index1].Id}`;
        }
        r.Url = `${environment.web_api_url}${environment.web_backendeapi_url}PropertyGroup${urlextension}`;
        r.Body = this.getTripPropertyGroupBody(filterSecondOrderData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(r);
      }
    }
  }

  override MapAPIResponse(dataJson: any): any {
   dataJson = dataJson.filter((item :any)=> !item.IsDefault);
    return this.CustomMap(dataJson, (r1: any) => ({
      'Id': r1.ID,
      'Add/Update': false,
      'Group Name': r1.Name,
      'Description': r1.Description,
      'Active': r1.Active,
      'Corp Props': this.getCorpProps(r1.PropertyGroupsProperties)
    }));   
  }

  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.MANAGETRIPCONCATENATESHEETNAME).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }

  private getCorpProps(data: any[]): string {
    if (!data)
       return '';
    return data.map(property => property.CorpProp).join(', ');
  }

  private getTripPropertyGroupBody(data: any, guid: string): object | undefined {
    let configBody: any = {
      Id: this.IsEmptyData(data['Id']) ? 0 : data['Id'],
      Name: data['Group Name'],
      Description: data['Description'],
      Active: data['Active'],
      propertyGroupsProperties: this.IsEmptyData(data['Corp Props']) ? null : this.getGroupProperties(data), 
      CreatedBy: environment.loggedinusername,
      UpdatedBy: environment.loggedinusername,
      IsAutoConfig: true,
      Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
    }
    return configBody;
  }

  private getGroupProperties(data: any): object | undefined {
    const propsArray :string[]  = data['Corp Props'].split(',').map((prop:string) => prop.trim());
    const propertyGroupsProperties = propsArray.map((prop: string) => ({
      CorpProp: prop,
      PropertyGroupId: this.IsEmptyData(data['Id']) ? 0 : data['Id'],
    }));
    return propertyGroupsProperties;
  }
}
