import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
export class ConfigureEnrolmentType extends Sheet {

  MapAPIResponse(datajson: any): any {
    return this.CustomMap(datajson, (r1: any) => ({
      Id: r1.EnrollmentTypeId,
      'Enrollment Name': r1.EnrollmentTypeName,
      'CorpProps': this.getCorpProps(r1.Properties),
      'Account Type': r1.AccountTypeMasterName,
      'Default': r1.IsEnrollmentDefault,
      'Add/Update': false,
      'Player Identity 1': this.getExportedAttributes(r1, 'Player Identity 1'),
      'Player Identity 2': this.getExportedAttributes(r1, 'Player Identity 2'),
      Gender: this.getExportedAttributes(r1, 'Gender'),
      Occupation: this.getExportedAttributes(r1, 'Occupation'),
      Identification: this.getExportedAttributes(r1, 'Identification'),
      Address: this.getExportedAttributes(r1, 'Address'),
      Telephone: this.getExportedAttributes(r1, 'Telephone'),
      'Email address': this.getExportedAttributes(r1, 'Email address'),
      'Social Network': this.getExportedAttributes(r1, 'Social Network'),
      SMS: this.getExportedAttributes(r1, 'SMS'),
      PIN: this.getExportedAttributes(r1, 'PIN'),
      SSN: this.getExportedAttributes(r1, 'SSN'),
      'Enrollment Property': this.getExportedAttributes(r1, 'Enrollment Property')
    }));
  }

  ApplyValidation(worksheet: Excel.Worksheet): void {
    this.exhelper.addvalidationInconfigenrollmenttype(worksheet)
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
  }

  AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson)
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Enrollment Name': '', 'CorpProps': '', 'Account Type': '', 'Default': '', 'Player Identity 1': '', 'Player Identity 2': '', 'Gender': '',
      'Occupation': '', 'Identification': '', 'Address': '', 'Telephone': '', 'Email address': '', 'Social Network': '', 'SMS': '', 'PIN': '', 'SSN': '', 'Enrollment Property': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.CONFIGUREENROLLMENTTYPE;
        let indexget = bulkData.findIndex(isLargeNumber);
        const guid = crypto.randomUUID();
        let r = new BulkOperationRequest();
        r.Id = guid;
        r.Headers = { 'UserId': environment.userid };
        r.Method = filterOrderFirstData[index].Data[index1].Id !== undefined && filterOrderFirstData[index].Data[index1].Id.length != 0 ? HttpMethod[HttpMethod.Put] : HttpMethod[HttpMethod.Post];
        let urlextension: string = '';
        if (filterOrderFirstData[index].Data[index1].Id !== undefined && filterOrderFirstData[index].Data[index1].Id.length != 0) {
          urlextension = `/${filterOrderFirstData[index].Data[index1].Id}`;
        }
        r.Url = `${environment.web_api_url}${environment.web_backendeapi_url}EnrollmentType${urlextension}`;
        r.Body = this.getImportedAttributes(filterOrderFirstData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(r);
      }
    }
  }

  private getExportedAttributes(r1: any, attibute: string): any {
    let data: any = r1.EnrollmentAttributes.find((attr: { FieldName: string; FieldValue: number }) => attr.FieldName === attibute)?.FieldValue
    return this.mapExportedData(data)
  }

  private mapExportedData(data: number): string {
    switch (data) {
      case 0:
        return 'Required';
      case 2:
        return 'Not Visible';
      case 1:
      default:
        return 'Optional';
    }
  }

  private getImportedAttributes(data: any, guid: string): object | undefined {
    let configBody: any = {
      EnrollmentTypeId: data['Id'] == "" ? 0 : data['Id'],
      EnrollmentTypeName: data['Enrollment Name'],
      Properties: this.IsEmptyData(data['CorpProps']) ? [] : this.getCorpPropsCollection(data['CorpProps'].toString()),
      AccountTypeMasterName: data['Account Type'],
      IsEnrollmentDefault: data['Default'] == "" ? false : data['Default'],
      EnrollmentAttributes: [
        { "FieldName": "Player Identity 1", "FieldValue": this.mapImportedData(data['Player Identity 1']) },
        { "FieldName": "Player Identity 2", "FieldValue": this.mapImportedData(data['Player Identity 2']) },
        { "FieldName": "Gender", "FieldValue": this.mapImportedData(data['Gender']) },
        { "FieldName": "Occupation", "FieldValue": this.mapImportedData(data['Occupation']) },
        { "FieldName": "Identification", "FieldValue": this.mapImportedData(data['Identification']) },
        { "FieldName": "Address", "FieldValue": this.mapImportedData(data['Address']) },
        { "FieldName": "Telephone", "FieldValue": this.mapImportedData(data['Telephone']) },
        { "FieldName": "Email address", "FieldValue": this.mapImportedData(data['Email address']) },
        { "FieldName": "Social Network", "FieldValue": this.mapImportedData(data['Social Network']) },
        { "FieldName": "SMS", "FieldValue": this.mapImportedData(data['SMS']) },
        { "FieldName": "PIN", "FieldValue": this.mapImportedData(data['PIN']) },
        { "FieldName": "SSN", "FieldValue": this.mapImportedData(data['SSN']) },
        { "FieldName": "Enrollment Property", "FieldValue": this.mapImportedData(data['Enrollment Property']) },
      ],
      Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
    }
    return configBody;
  }

  private mapImportedData(data: string): number {
    switch (data) {
      case 'Required':
        return 0;
      case 'Not Visible':
        return 2;
      case 'Optional':
      default:
        return 1;
    }
  }


  private getCorpProps(data: any): string {
    var name: string[] = [];
    if (data != undefined && data.length > 0) {
      data.map((item: any) => {
        name.push(item.CorpProp);
      })
      let corppropcommaseperated:string= name.join(', ');
      return corppropcommaseperated;
    } else
      return '';
  }

  getCorpPropsCollection(exceldata: any) {
    let corpPropsCollection: any[] = [];
    var name: string[] = [];
    name.push(exceldata.split(","));
    for (let firstarray of name) {
      for (let i of firstarray) {
        corpPropsCollection.push({
          CorpProp: this.IsEmptyData(i) ? '' : i,
        });
      }
    }
    return corpPropsCollection;
  }
  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.CONFIGUREENROLLMENTTYPE).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }
}
