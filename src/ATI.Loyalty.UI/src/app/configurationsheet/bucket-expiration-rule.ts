import * as Excel from 'exceljs';
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";
import { DatePipe } from '@angular/common';
export class BucketExpirationRule extends Sheet {
  override ProcessData(filterData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    for (let index1 = 0; index1 < filterData[index].Data.length; index1++) {
      if (filterData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.BUCKETEXPIRATIONRULE;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': '1' };
        v1.Method = HttpMethod[HttpMethod.Patch];
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}BucketExpirationRule`;
        v1.Body = this.GetBucketExpirationRulebody(filterData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Expiration Rule Name': '', 'Bucket view': '', 'Rule Type': '', 'Value': '', 'Time Period': '', 'Schedule Type': '',
      'Expiration Date': '', 'Start/Expiration Time': '', 'Frequency': '', 'Month': '', 'Month Day': '', 'Week Day': '', 'Active': '', 'ExpirationScheduleId': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
    this.exhelper.AddValidationInBucketExpirationSheet(worksheet);

    worksheet.getColumnKey('ExpirationScheduleId').hidden = true;
  }
  override MapAPIResponse(datajson: any) {
    const pipe = new DatePipe('en-US');
    let scheduleMonthList: Map<number, string> = new Map();
    scheduleMonthList.set(1, "January");
    scheduleMonthList.set(2, "February");
    scheduleMonthList.set(3, "March");
    scheduleMonthList.set(4, "April");
    scheduleMonthList.set(5, "May");
    scheduleMonthList.set(6, "June");
    scheduleMonthList.set(7, "July");
    scheduleMonthList.set(8, "August");
    scheduleMonthList.set(9, "September");
    scheduleMonthList.set(10, "October");
    scheduleMonthList.set(11, "November");
    scheduleMonthList.set(12, "December");
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.BalanceExpirationRuleId,
      'Expiration Rule Name': r1.BalanceExpirationRuleName,
      'Bucket view': r1.BucketViewDisplayName,
      'Rule Type':this.GetRuleTypeByName(r1.ExpirationRuleTypeName),
      'Value': r1.Value,
      'Time Period': this.GetTimePeriodById(r1.TimePeriodId),
      'Schedule Type': this.GetScheduleTypeByName(r1.ExpirationSchedule.ScheduleTypeName),
      'Expiration Date': pipe.transform(r1.ExpirationSchedule.ScheduleDate, 'MM/dd/yyyy'),
      'Start/Expiration Time': r1.ExpirationSchedule.ScheduleTime.toString(),
      'Month Day': r1.ExpirationSchedule.ScheduleTypeName != 'WeeklyFrequency' ? r1.ExpirationSchedule.Value : '',
      'Month': scheduleMonthList.get(r1.ExpirationSchedule.ScheduleMonth),
      'Frequency': this.IsEmptyData(r1.ExpirationSchedule.Frequency) ? '' : r1.ExpirationSchedule.Frequency,
      'Week Day': r1.ExpirationSchedule.ScheduleTypeName == 'WeeklyFrequency' ? r1.ExpirationSchedule.Value : '',
      'Active': r1.IsActive,
      'ExpirationScheduleId': r1.ExpirationSchedule.ExpirationScheduleId,
      'Add/Update': false
    }))
  }
  GetTimePeriodById(TimePeriodId: any): string {
    let result: string = '';
    if (TimePeriodId == '1') {
      result = 'Days';
    }
    else if (TimePeriodId == '5') {
      result = 'Weeks';
    }
    else if (TimePeriodId == '2') {
      result = 'Months';
    }
    else if (TimePeriodId == '3') {
      result = 'Quarters';
    }
    else if (TimePeriodId == '4') {
      result = 'Years';
    }
    return result;
  }
  GetTimePeriodByName(TimePeriodName: any) {
    let result: string = '';
    if (TimePeriodName == 'Days') {
      result = '1';
    }
    else if (TimePeriodName == 'Weeks') {
      result = '5';
    }
    else if (TimePeriodName == 'Months') {
      result = '2';
    }
    else if (TimePeriodName == 'Quarters') {
      result = '3';
    }
    else if (TimePeriodName == 'Years') {
      result = '4';
    }
    return result;
  }
  GetSheduleMonthByName(data: string): number | undefined {
    let scheduleMonthCollection: Map<string, number> = new Map();
    scheduleMonthCollection.set("January", 1);
    scheduleMonthCollection.set("February", 2);
    scheduleMonthCollection.set("March", 3);
    scheduleMonthCollection.set("April", 4);
    scheduleMonthCollection.set("May", 5);
    scheduleMonthCollection.set("June", 6);
    scheduleMonthCollection.set("July", 7);
    scheduleMonthCollection.set("August", 8);
    scheduleMonthCollection.set("September", 9);
    scheduleMonthCollection.set("October", 10);
    scheduleMonthCollection.set("November", 11);
    scheduleMonthCollection.set("December", 12);
    return scheduleMonthCollection.get(data);
  }
  GetBucketExpirationRulebody(data: any, guid: string): object | undefined {
    const pipe = new DatePipe('en-US');
    data['Rule Type']=this.GetRuleTypeByNameForPatch(this.IsEmptyData(data['Rule Type']) ? '' : data['Rule Type'].toString());
    data['Schedule Type']=this.GetScheduleByNameForPatch(this.IsEmptyData(data['Schedule Type']) ? '' : data['Schedule Type'].toString());

    let result: any = {
      "BalanceExpirationRuleId": this.IsEmptyData(data.Id) ? 0 : data.Id,
      "BalanceExpirationRuleName": this.IsEmptyData(data['Expiration Rule Name']) ? '' : data['Expiration Rule Name'].toString(),
      "Value": data['Rule Type'] == 'Recurring' ? '' : this.IsEmptyData(data['Value']) ? '' : data['Value'].toString(),
      "TimePeriodId": (data['Rule Type'] == 'Recurring' || data['Rule Type']) == 'Fixed' || data['Rule Type'] == 'NumberOfTrips' || this.IsEmptyData(data['Time Period']) ? null : this.GetTimePeriodByName(data['Time Period']),
      "IsActive": this.IsEmptyData(data['Active']) ? false : data['Active'],
      "ExpirationRuleTypeName": this.IsEmptyData(data['Rule Type']) ? '' : data['Rule Type'].toString(),
      "BucketViewDisplayName": this.IsEmptyData(data['Bucket view']) ? '' : data['Bucket view'].toString(),

      "ExpirationSchedule": {
        "ScheduleTypeName": this.IsEmptyData(data['Schedule Type']) ? '' : data['Schedule Type'].toString(),
        "ScheduleDate": this.IsEmptyData(data['Expiration Date']) || data['Schedule Type'] != 'Fixed' ? null : pipe.transform(data['Expiration Date'], 'yyyy-MM-dd'),
        "ScheduleTime": this.IsEmptyData(data['Start/Expiration Time']) ? '00:00:00' : data['Start/Expiration Time'].toString(),
        "Frequency": data['Schedule Type'] == 'Fixed' || data['Schedule Type'] == 'Yearly' ? 0 : this.IsEmptyData(data['Frequency']) ? 0 : data['Frequency'],
        "Value": data['Schedule Type'] == 'Fixed' || data['Schedule Type'] == 'DailyFrequency' ? '' : data['Schedule Type'] == 'WeeklyFrequency' ? this.IsEmptyData(data['Week Day']) ? 'Monday' : data['Week Day'].toString() : this.IsEmptyData(data['Month Day']) ? '' : data['Month Day'].toString(),
        "ScheduleMonth": (data['Schedule Type'] != 'Yearly' || this.IsEmptyData(data['Month'])) ? null : this.GetSheduleMonthByName(data['Month']),
        "ExpirationScheduleId": this.IsEmptyData(data['ExpirationScheduleId']) ? 0 : data['ExpirationScheduleId']
      },
      "extensions": [
        { "name": "UniqueIdentifier", "value": guid }
      ]
    }
    return result;
  }
  GetRuleTypeByName(data: string): string {
    let result: string = '';

    if (data == 'Fixed')
      result = 'Expire on date'
    else if (data == 'Rolling')
      result = 'Expire balance older than'
    else if (data == 'Inactivity')
      result = 'Expire balance if player is inactive for'
    else if (data == 'NumberOfTrips')
      result = 'Expire balance after'
    else if (data == 'Recurring')
      result = 'Recurring Expiration'

    return result;
  }
  GetRuleTypeByNameForPatch(data: string): string {
    let result: string = '';

    if (data == 'Expire on date')
      result = 'Fixed'
    else if (data == 'Expire balance older than')
      result = 'Rolling'
    else if (data == 'Expire balance if player is inactive for')
      result = 'Inactivity'
    else if (data == 'Expire balance after')
      result = 'NumberOfTrips'
    else if (data == 'Recurring Expiration')
      result = 'Recurring'

    return result;

  }
  GetScheduleTypeByName(data: string): string {
    let result: string = '';

    if (data == 'Fixed')
      result = 'One time occurence'
    else if (data == 'DailyFrequency')
      result = 'Frequency: Run Every(Daily)'
    else if (data == 'WeeklyFrequency')
      result = 'Frequency: Run Every(Weekly)'
    else if (data == 'MonthlyFrequency')
      result = 'Frequency: Run Every(Monthly)'
    else if (data == 'Yearly')
      result = 'Frequency: Run Every(Yearly)'

    return result;
  }
  GetScheduleByNameForPatch(data: string): string {
    let result: string = '';

    if (data == 'One time occurence')
      result = 'Fixed'
    else if (data == 'Frequency: Run Every(Daily)')
      result = 'DailyFrequency'
    else if (data == 'Frequency: Run Every(Weekly)')
      result = 'WeeklyFrequency'
    else if (data == 'Frequency: Run Every(Monthly)')
      result = 'MonthlyFrequency'
    else if (data == 'Frequency: Run Every(Yearly)')
      result = 'Yearly'

    return result;

  }
}
