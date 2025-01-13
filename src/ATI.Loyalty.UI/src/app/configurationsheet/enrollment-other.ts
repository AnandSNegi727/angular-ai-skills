import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
export class EnrollmentOther extends Sheet {

  override ProcessData(datajsonfilter: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    let request: any;
    let propertyageexceptionindex: number = 9;
    let postdataindex: number = 8;
    let enrollmentExceptionData: any[] = [];
    let UniqueIdentifier_DefaultCountError: string = crypto.randomUUID();
    let UniqueIdentifier_MinAgeError: string = crypto.randomUUID();
    let UniqueIdentifier_AddressTypeError: string = crypto.randomUUID();
    let isCallApi=false;

    const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.CONFIGUREENROLLMENTOTHER;
    let indexget = bulkData.findIndex(isLargeNumber);

    if (datajsonfilter[index].Data[0][Configuiconstant.EXCELFIRSTCOLNAME] == true || datajsonfilter[index].Data[1][Configuiconstant.EXCELFIRSTCOLNAME] == true ||
      datajsonfilter[index].Data[2][Configuiconstant.EXCELFIRSTCOLNAME] == true || datajsonfilter[index].Data[3][Configuiconstant.EXCELFIRSTCOLNAME] == true ||
      datajsonfilter[index].Data[4][Configuiconstant.EXCELFIRSTCOLNAME] == true ||
      datajsonfilter[index].Data[6][Configuiconstant.EXCELFIRSTCOLNAME] == true || datajsonfilter[index].Data[7][Configuiconstant.EXCELFIRSTCOLNAME] == true
    ) {
      isCallApi = true;
    }

    if (datajsonfilter[index].Data.length > postdataindex) {
      for (let index2 = propertyageexceptionindex; index2 < datajsonfilter[index].Data.length; index2++) {
        const guildidnew = crypto.randomUUID();
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index2]['CorrelationId'] = guildidnew; }

        if (datajsonfilter[index].Data[index2][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
          isCallApi = true;
          enrollmentExceptionData.push({
            corpProp: datajsonfilter[index].Data.length > 8 ? datajsonfilter[index].Data[index2]['Enrollment Configuration'].toString() :
              datajsonfilter[index].Data[index2]['Id'] == undefined ? datajsonfilter[index].Data[index2]['Enrollment Configuration'].toString() :
                JSON.parse(datajsonfilter[index].Data[index2]['OldValue']).CorpProp.toString(),

            age: datajsonfilter[index].Data.length > 8 ? this.IsEmptyData(datajsonfilter[index].Data[index2]['Value']) ? 0 : datajsonfilter[index].Data[index2]['Value'] :
              datajsonfilter[index].Data[index2]['Id'] == undefined ? this.IsEmptyData(datajsonfilter[index].Data[index2]['Value']) ? 0 : datajsonfilter[index].Data[index2]['Value'] :
                this.IsEmptyData(JSON.parse(datajsonfilter[index].Data[index2]['OldValue']).Age) ? 0 : JSON.parse(datajsonfilter[index].Data[index2]['OldValue']).Age,
            active: this.IsEmptyData(datajsonfilter[index].Data[index2][Configuiconstant.ACTIONCOLNAME]) ? false : datajsonfilter[index].Data[index2][Configuiconstant.ACTIONCOLNAME],
            EnrollmentExceptionID: this.IsEmptyData(datajsonfilter[index].Data[index2]['Id'])?0:datajsonfilter[index].Data[index2]['Id'],
            Extensions: [{ "name": "UniqueIdentifier", "value": guildidnew }]
          }
          )
        }
      }
    }


    const guid = crypto.randomUUID();
    request = {
      EnrollmentOtherCriteriaID: datajsonfilter[index].Data[0]['Id'],
      EnableContactPreference: datajsonfilter[index].Data[0][Configuiconstant.EXCELFIRSTCOLNAME] == true ? datajsonfilter[index].Data[0]['Value'] : datajsonfilter[index].Data[0]['OldValue'],
      DefaultOptIn: datajsonfilter[index].Data[1][Configuiconstant.EXCELFIRSTCOLNAME] == true ? datajsonfilter[index].Data[1]['Value'] : datajsonfilter[index].Data[1]['OldValue'],
      EnableDuplicateCheck: datajsonfilter[index].Data[2][Configuiconstant.EXCELFIRSTCOLNAME] == true ? datajsonfilter[index].Data[2]['Value'] : datajsonfilter[index].Data[2]['OldValue'],
      EnableTempAddress: datajsonfilter[index].Data[3][Configuiconstant.EXCELFIRSTCOLNAME] == true ? datajsonfilter[index].Data[3]['Value'] : datajsonfilter[index].Data[3]['OldValue'],


      DisablePOBox: datajsonfilter[index].Data[4][Configuiconstant.EXCELFIRSTCOLNAME] == true ? datajsonfilter[index].Data[4]['Action'] : JSON.parse(datajsonfilter[index].Data[4]['OldValue'].split('/')[1]),
      POBox: datajsonfilter[index].Data[4][Configuiconstant.EXCELFIRSTCOLNAME] == true ? datajsonfilter[index].Data[4]['Value'] : datajsonfilter[index].Data[4]['OldValue'].split('/')[0],


      PromptDefault: datajsonfilter[index].Data[6][Configuiconstant.EXCELFIRSTCOLNAME] == true ? this.isPromptOption1(datajsonfilter[index].Data[6]['Enrollment Configuration']) : this.isPromptOption1(datajsonfilter[index].Data[6]['OldValue'].split('/')[1]),

      DefaultCount: datajsonfilter[index].Data[6][Configuiconstant.EXCELFIRSTCOLNAME] == true ? this.IsEmptyData(datajsonfilter[index].Data[6]['Value']) ? 0 : datajsonfilter[index].Data[6]['Value'] :
        this.IsEmptyData(datajsonfilter[index].Data[6]['OldValue'].split('/')[0]) ? 0 : datajsonfilter[index].Data[6]['OldValue'].split('/')[0],

      PromptUserDefined: datajsonfilter[index].Data[6][Configuiconstant.EXCELFIRSTCOLNAME] == true ? this.isPromptOption2(datajsonfilter[index].Data[6]['Enrollment Configuration']) : this.isPromptOption2(datajsonfilter[index].Data[6]['OldValue'].split('/')[1]),

      MinEnrollmentAge: datajsonfilter[index].Data[7][Configuiconstant.EXCELFIRSTCOLNAME] == true ? this.IsEmptyData(datajsonfilter[index].Data[7]['Value']) ? 0 : datajsonfilter[index].Data[7]['Value'] : this.IsEmptyData(datajsonfilter[index].Data[7]['OldValue']) ? 0 : datajsonfilter[index].Data[7]['OldValue'],

      enrollmentException: enrollmentExceptionData,
      Extensions: [{ "name": "UniqueIdentifier", "value": guid },
      { "name": "UniqueIdentifier_DefaultCountError", "value": UniqueIdentifier_DefaultCountError },
      { "name": "UniqueIdentifier_MinAgeError", "value": UniqueIdentifier_MinAgeError },
      { "name": "UniqueIdentifier_AddressTypeError", "value": UniqueIdentifier_AddressTypeError }
      ],
      IsConfigUI: true
    }

    if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[6]['CorrelationId'] = UniqueIdentifier_DefaultCountError; }
    if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[7]['CorrelationId'] = UniqueIdentifier_MinAgeError; }
    if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[4]['CorrelationId'] = UniqueIdentifier_AddressTypeError; }

    if (isCallApi == true) {
      let bulkRequestToSend = new BulkOperationRequest();
      bulkRequestToSend.Id = guid;
      bulkRequestToSend.Headers = { 'UserId': environment.userid };
      bulkRequestToSend.Method = HttpMethod[HttpMethod.Patch];
      bulkRequestToSend.Url = `${environment.web_api_url}${environment.web_backendeapi_url}MetaData/UpdateEnrollmentOtherConfiguration`;
      bulkRequestToSend.Body = request;
      bulkRequest.Requests.push(bulkRequestToSend);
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
      originaldata.push({
        'Enrollment Configuration': 'Enable contact preferences (Opt-In, Preference, Global Preference)', 'Value': datajson[0].EnableContactPreference, 'Add/Update': false,
        'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': '', 'OldValue': datajson[0].EnableContactPreference
      })
      originaldata.push({ 'Enrollment Configuration': 'Default Opt In', 'Value': datajson[0].DefaultOptIn, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': '', 'OldValue': datajson[0].DefaultOptIn })
      originaldata.push({ 'Enrollment Configuration': 'Enable Duplicate Checking', 'Value': datajson[0].EnableDuplicateCheck, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': '', 'OldValue': datajson[0].EnableDuplicateCheck })
      originaldata.push({ 'Enrollment Configuration': 'Enable seasonal address', 'Value': datajson[0].EnableTempAddress, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': '', 'OldValue': datajson[0].EnableTempAddress })
      originaldata.push({
        'Enrollment Configuration': 'Disable PO Box for', 'Value': datajson[0].POBox, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': datajson[0].DisablePOBox,
        'OldValue': datajson[0].POBox + '/' + datajson[0].DisablePOBox
      })
      originaldata.push({ 'Enrollment Configuration': 'Print Card', 'Value': 'Print Count', 'Add/Update': '', 'Id': 0, 'Action': '' })
      originaldata.push({
        'Enrollment Configuration': this.getPrintCardKey(datajson[0]), 'Value': datajson[0].DefaultCount == 0 ? '' : datajson[0].DefaultCount, 'Add/Update': false,
        'Id': datajson[0].EnrollmentOtherCriteriaID,
        'Action': '', 'OldValue': datajson[0].DefaultCount + '/' + this.getPrintCardKey(datajson[0])
      })
      originaldata.push({
        'Enrollment Configuration': 'Minimum Enrollment Age', 'Value': datajson[0].MinEnrollmentAge, 'Add/Update': false, 'Id': datajson[0].EnrollmentOtherCriteriaID, 'Action': '',
        'OldValue': datajson[0].MinEnrollmentAge
      })
      originaldata.push({ 'Enrollment Configuration': 'Property Age Exception', 'Value': '', 'Add/Update': '', 'Id': 0, 'Action': '' })
      for (let index = 0; index < datajson[0].enrollmentException.length; index++) {
        const element = datajson[0].enrollmentException[index];
        originaldata.push({ 'Enrollment Configuration': element.CorpProp, 'Value': element.Age, 'Add/Update': false, 'Id': element.EnrollmentExceptionID, 'Action': true, 'OldValue': element })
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
  isPromptOption1(data: any): boolean {
    let result: boolean = false;
    if (data === 'Option 1: Prompt for default # of cards to be printed.') {
      result = true;
    }
    return result;

  }
  isPromptOption2(data: any): boolean {
    let result: boolean = false;
    if (data === 'Option 2: Prompt for user defined # of cards to be printed.') {
      result = true;
    }
    return result;

  }
  
  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.CONFIGUREENROLLMENTOTHER).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }
}
