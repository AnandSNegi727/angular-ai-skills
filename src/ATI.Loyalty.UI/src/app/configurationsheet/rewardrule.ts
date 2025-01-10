import * as Excel from 'exceljs';
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";
import { DatePipe } from '@angular/common';
export class Rewardrule extends Sheet {
  override ProcessData(filterData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    for (let index1 = 0; index1 < filterData[index].Data.length; index1++) {
      if (filterData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.REWARDRULE;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = HttpMethod[HttpMethod.Patch];
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}RewardRule`;
        v1.Body = this.GetRewardRulebody(filterData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }

  }
  GetRewardRulebody(data: any, guid: string): object | undefined {
    const pipe = new DatePipe('en-US');
    let result: any = {
      "ruleID": this.IsEmptyData(data.Id) ? 0 : data.Id,
      "ruleName": this.IsEmptyData(data['Rule Name']) ? '' : data['Rule Name'].toString(),
      "ruleDescription": this.IsEmptyData(data['Rule Description']) ? '' : data['Rule Description'].toString(),
      "preAction": this.IsEmptyData(data['Pre Action']) ? '' : data['Pre Action'].toString(),
      "postAction": this.IsEmptyData(data['Post Action']) ? '' : data['Post Action'].toString(),
      "activationDate": this.IsEmptyData(data['FromDate']) ? '' : pipe.transform(data['FromDate'],'MM/dd/yyyy'),
      "deactivationDate": this.IsEmptyData(data['ToDate']) ? '' : pipe.transform(data['ToDate'],'MM/dd/yyyy'),
      "combinableFlag": this.IsEmptyData(data['CombinableFlag']) ? false : data['CombinableFlag'],
      "ruleString": this.IsEmptyData(data['Rule']) ? '' : data['Rule'].toString(),
      "baseRule": this.IsEmptyData(data['BaseRule']) ? false : data['BaseRule'],
      "sortOrder": this.IsEmptyData(data['SortOrder']) ? 0 : data['SortOrder'],
      "status": this.IsEmptyData(data['Status']) ? '' : this.PostRuleStatus(data['Status'].toString()),
      "isAutoConfig":true,
      "extensions": [
        { "name": "UniqueIdentifier", "value": guid }
      ]
    }
    return result;
  }
  PostRuleStatus(status: string):string {
    let rulestatus: string = '';
    switch (status) {
      case 'In Development':
        rulestatus = 'InDevelopment'
        break;
      case 'Awaiting Approval':
        rulestatus = 'PendingApproval'
        break;
      default:
        rulestatus = status;
        break;
    }
    return rulestatus;
  }
  GetRuleStatus(status: string):string {
    let rulestatus: string = '';
    switch (status) {
      case 'InDevelopment':
        rulestatus = 'In Development'
        break;
      case 'PendingApproval':
        rulestatus = 'Awaiting Approval'
        break;
      default:
        rulestatus = status;
        break;
    }
    return rulestatus;
  }

  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Rule Name': '', 'Rule Description': '', 'Status': '', 'FromDate': '', 'ToDate': '', 'Pre Action': '', 'Rule': '', 'Post Action': '', 'CombinableFlag': '', 'BaseRule': '', 'SortOrder': ''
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
    this.exhelper.AddValidationInRewardRuleSheet(worksheet);
  }
  override MapAPIResponse(datajson: any) {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': r1.RuleID,
      'Rule Name': r1.RuleName,
      'Rule Description': r1.RuleDescription,
      'Status': this.GetRuleStatus(r1.Status),
      'FromDate': r1.ActivationDate,
      'ToDate': r1.DeactivationDate,
      'Pre Action': r1.PreAction,
      'Rule': r1.RuleString,
      'Post Action': r1.PostAction,
      'CombinableFlag': r1.CombinableFlag,
      'BaseRule': r1.BaseRule,
      'SortOrder': r1.SortOrder,
      'Add/Update': false
    }))
  }
}
