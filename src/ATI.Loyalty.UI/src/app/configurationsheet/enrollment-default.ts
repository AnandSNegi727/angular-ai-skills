import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
import * as staticmasterdata from 'src/assets/staticdata.json'
export class EnrollmentDefault extends Sheet {
  staticdata: any = staticmasterdata;
  override ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    let enrollmentdefualtcollection: any[] = [];
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.ENROLLMENTDEFAULT;
        let indexget = bulkData.findIndex(isLargeNumber);
        let d1 = filterOrderFirstData[index].Data[index1];
        let d2 = crypto.randomUUID();
        enrollmentdefualtcollection.push({
          enrollmentDefaultKey: d1.Id,
          enrollmentDefaultChoiceValue: d1.Value,
          active: d1.Active,
          extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
        });
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
      }
    }

    if (enrollmentdefualtcollection.length > 0) {
      let bulkRequestToSend = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      bulkRequestToSend.Id = guid;
      bulkRequestToSend.Headers = { 'UserId': environment.userid };
      bulkRequestToSend.Method = HttpMethod[HttpMethod.Patch];
      bulkRequestToSend.Url = `${environment.web_api_url}${environment.web_backendeapi_url}MetaData/UpdateEnrollmentDefaults`;
      bulkRequestToSend.Body = enrollmentdefualtcollection;
      bulkRequest.Requests.push(bulkRequestToSend);
    }
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Configure Enrollment Defaults': '', 'Value': '', Active: '', Country: ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, 300, true);
    worksheet.getColumnKey('Country').eachCell((y: Excel.Cell, ronumber: number) => {
      if (ronumber > 1) {
        if (this.staticdata.countrydata[ronumber - 2] != undefined) {
          y.value = this.staticdata.countrydata[ronumber - 2];
        }
      }
    });
    worksheet.getColumnKey('Country').hidden = true;
  }
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id' && x.key != 'Configure Enrollment Defaults') {
        x.protection = { locked: false }
      }
    })
    this.exhelper.addvalidationinenrollmentdefault(worksheet)
    worksheet.protect('', {});

  }
  override MapAPIResponse(datajson: any) {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.EnrollmentDefaultKey,
      'Configure Enrollment Defaults': this.getenrolldeftext(r1.EnrollmentDefaultKey),
      'Value': r1.EnrollmentDefaultChoiceValue,
      'Active': r1.Active,
      'Country': '',
      'Add/Update': false
    }));
  }
  getenrolldeftext(EnrollmentDefaultKey: any): string {
    let enrollData: string = ''
    switch (EnrollmentDefaultKey) {
      case 'AccountType':
        enrollData = 'Enable Default Account Type'
        break;
      case 'IdentificationType':
        enrollData = 'Enable Default Identification Type'
        break;
      case 'AddressType':
        enrollData = 'Enable Default Address Type'
        break;
      case 'CountryType':
        enrollData = 'Enable Default Country Type'
        break;
      case 'EmailType':
        enrollData = 'Enable Default Email Type'
        break;
      case 'SMSType':
        enrollData = 'Enable Default SMS Type'
        break;
      case 'SocialNetworkType':
        enrollData = 'Enable Default Social Network Type'
        break;
      case 'TelephoneType':
        enrollData = 'Enable Default Telephone Type'
        break;
      default:
        break;
    }
    return enrollData;
  }
}
