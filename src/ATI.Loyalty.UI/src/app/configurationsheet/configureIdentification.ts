import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
export class ConfigureIdentification extends Sheet {

  MapAPIResponse(datajson: any): any {
    return this.CustomMap(datajson, (r1: any) => ({
      Id: r1.IdentifcationTypeId,
      'Identification Type': r1.IdentificationTypeName,
      'Add/Update': false,
      'ID Number': this.GetExportedAttributes(r1, 'ID Number'),
      'Date Of Birth': this.GetExportedAttributes(r1, 'Date of Birth'),
      'Expiration Date': this.GetExportedAttributes(r1, 'Expiration Date'),
      Country: this.GetExportedAttributes(r1, 'Country'),
      State: this.GetExportedAttributes(r1, 'State'),
      Nationality: this.GetExportedAttributes(r1, 'Nationality'),
      Gender: this.GetExportedAttributes(r1, 'Gender')
    }));
  }

  ApplyValidation(worksheet: Excel.Worksheet): void {
    this.exhelper.AddValidationInConfigIdentification(worksheet)
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
  }

  AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson)
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Identification Type': '', 'ID Number': '', 'Date Of Birth': '',
      'Expiration Date': '', 'Country': '', 'State': '', 'Nationality': '', 'Gender': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.CONFIGUREIDENTIFICATION;
        let indexget = bulkData.findIndex(isLargeNumber);
        const guid = crypto.randomUUID();
        let r = new BulkOperationRequest();
        r.Id = guid;
        r.Method = HttpMethod[HttpMethod.Put];
        r.Url = `${environment.web_api_url}${environment.web_backendeapi_url}IdentificationCriteria/${filterOrderFirstData[index].Data[index1].Id}`;
        r.Body = this.GetImportedAttributes(filterOrderFirstData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(r);
      }
    }
  }

  private GetExportedAttributes(r1: any, attibute: string): any {
    let data: any = r1.IdentificationAttributes.find((attr: { FieldName: string; FieldValue: number }) => attr.FieldName === attibute)?.FieldValue
    return this.MapExportedData(data)
  }

  private MapExportedData(data: any): any {
    if (data == 0)
      return 'Required';
    else if (data == 1)
      return 'Optional';
    else if (data == 2)
      return 'Not Visible';
  }

  private GetImportedAttributes(data: any, guid: string): object | undefined {
    let configBody: any = {
      IdentifcationTypeId: data['Id'],
      IdentificationTypeName: data['Identification Type'],
      IdentificationAttributes: [
        { "FieldName": "ID Number", "FieldValue": this.MapImportedData(data['ID Number']) },
        { "FieldName": "Date of Birth", "FieldValue": this.MapImportedData(data['Date Of Birth']) },
        { "FieldName": "Expiration Date", "FieldValue": this.MapImportedData(data['Expiration Date']) },
        { "FieldName": "Country", "FieldValue": this.MapImportedData(data['Country']) },
        { "FieldName": "State", "FieldValue": this.MapImportedData(data['State']) },
        { "FieldName": "Nationality", "FieldValue": this.MapImportedData(data['Nationality']) },
        { "FieldName": "Gender", "FieldValue": this.MapImportedData(data['Gender']) },
      ],
      Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
    }
    return configBody;
  }

  private MapImportedData(data: any): any {
    if (data == 'Required')
      return 0;
    else if (data == 'Optional')
      return 1;
    else if (data == 'Not Visible')
      return 2;
  }
}
