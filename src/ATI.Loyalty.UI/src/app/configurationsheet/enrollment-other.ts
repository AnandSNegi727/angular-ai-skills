import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
export class EnrollmentOther extends Sheet {

  override ProcessData(datajsonfilter: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    let request: any;
    let propertyageexceptionindex:number=7;
    let postdataindex:number=6;
    let enrollmentExceptionData: any[] = [];
    for (let index1 = 0; index1 < propertyageexceptionindex; index1++) {
      if (datajsonfilter[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.CONFIGUREENROLLMENTOTHER;
        let indexget = bulkData.findIndex(isLargeNumber);
        if (datajsonfilter[index].Data.length > postdataindex) {
          for (let index2 = propertyageexceptionindex; index2 < datajsonfilter[index].Data.length; index2++) {
            const guildidnew = crypto.randomUUID();
            if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index2]['CorrelationId'] = guildidnew; }
            enrollmentExceptionData.push({
              corpProp: datajsonfilter[0].Data[index2]['Enrollment Configuration'],
              age: this.IsEmptyData(datajsonfilter[0].Data[index2]['Value']) ? 0 : datajsonfilter[0].Data[index2]['Value'],
              Extensions: [{ "name": "UniqueIdentifier", "value": guildidnew }]
            }
            )
          }
        }
        const guid = crypto.randomUUID();
        request = {
          EnrollmentOtherCriteriaID: datajsonfilter[0].Data[0]['Id'],
          EnableContactPreference: datajsonfilter[0].Data[0]['Value'],
          DefaultOptIn: datajsonfilter[0].Data[1]['Value'],
          EnableDuplicateCheck: datajsonfilter[0].Data[2]['Value'],
          EnableTempAddress: datajsonfilter[0].Data[3]['Value'],
          DisablePOBoxFor: datajsonfilter[0].Data[4]['Action'],
          POBox: datajsonfilter[0].Data[4]['Value'],
          PromptDefault: this.IsEmptyData(datajsonfilter[0].Data[5]['Value']) ? false : true,
          DefaultCount: this.IsEmptyData(datajsonfilter[0].Data[5]['Value']) ? 0 : datajsonfilter[0].Data[5]['Value'],
          PromptUserDefined: this.IsEmptyData(datajsonfilter[0].Data[5]['Value']) ? true : false,
          MinEnrollmentAge: this.IsEmptyData(datajsonfilter[0].Data[6]['Value']) ? 0 : datajsonfilter[0].Data[6]['Value'],
          enrollmentException: enrollmentExceptionData,
          Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
        }
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[6]['CorrelationId'] = guid; }
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[4]['CorrelationId'] = guid; }
        let bulkRequestToSend = new BulkOperationRequest();
        bulkRequestToSend.Id = guid;
        bulkRequestToSend.Headers = { 'UserId': '1' };
        bulkRequestToSend.Method = HttpMethod[HttpMethod.Patch];
        bulkRequestToSend.Url = `${environment.web_api_url}${environment.web_backendeapi_url}MetaData/UpdateEnrollmentOtherConfiguration`;
        bulkRequestToSend.Body = request;
        bulkRequest.Requests.push(bulkRequestToSend);
        break;
      }
    }
  }

  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
  }
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
    this.exhelper.addvalidationinenrollmentother(worksheet)
  }
  override MapAPIResponse(datajson: any) {
    let originaldata: any[] = [];
    if (datajson != null) {
      originaldata.push({ 'Enrollment Configuration': 'Enable contact preferences (Opt-In, Preference, Global Preference)', 'Value': datajson[0].EnableContactPreference, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': '' })
      originaldata.push({ 'Enrollment Configuration': 'Default Opt In', 'Value': datajson[0].DefaultOptIn, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': '' })
      originaldata.push({ 'Enrollment Configuration': 'Enable Duplicate Checking', 'Value': datajson[0].EnableDuplicateCheck, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': '' })
      originaldata.push({ 'Enrollment Configuration': 'Enable seasonal address', 'Value': datajson[0].EnableTempAddress, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': '' })
      originaldata.push({ 'Enrollment Configuration': 'Disable PO Box for', 'Value': datajson[0].POBox, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': datajson[0].DisablePOBoxFor })
      originaldata.push({ 'Enrollment Configuration': 'Print Card', 'Value': 'Print Count', 'Add/Update': '', 'Id': 0, 'Action': '' })
      originaldata.push({ 'Enrollment Configuration': this.getPrintCardKey(datajson[0]), 'Value': datajson[0].DefaultCount == 0 ? '' : datajson[0].DefaultCount, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': '' })
      originaldata.push({ 'Enrollment Configuration': 'Minimum Enrollment Age', 'Value': datajson[0].MinEnrollmentAge, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': '' })
      originaldata.push({ 'Enrollment Configuration': 'Property Age Exception', 'Value': '', 'Add/Update': '', 'Id': 0, 'Action': '' })
      for (let index = 0; index < datajson[0].enrollmentException.length; index++) {
        const element = datajson[0].enrollmentException[index];
        originaldata.push({ 'Enrollment Configuration': element.CorpProp, 'Value': element.Age, 'Add/Update': false, 'Id': element.EnrollmentExceptionID, 'Action': true })
      }
    }
    return originaldata;
  }

  getPrintCardKey(data: any): string {
    let res: string = '';
    if (data.PromptDefault) {
      res = 'Option 1: Prompt for default # of cards to be printed.'
    }
    else if (data.PromptUserDefined) {
      res = 'Option 2: Prompt for user defined # of cards to be printed.'
    }
    return res;
  }
}
