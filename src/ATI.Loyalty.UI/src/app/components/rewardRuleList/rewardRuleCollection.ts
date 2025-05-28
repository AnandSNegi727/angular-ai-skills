import { Worksheet } from "exceljs";
import { Sheet } from "src/app/abstraction/sheet";
import { BulkRequest } from "src/app/models/bulk-request";

export class RewardRuleCollection extends Sheet{
    override ProcessData(datajsonfilter: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
       
    }
    override AddBlankRow(worksheet: Worksheet, datajson: any): void {
       worksheet.addRows(datajson);
        worksheet.addRow({
          Id: '', 'Name': '', 'Status': '', 'Start Date/Time': '','End Date/Time': '','Property':''
        });
    }
    override ApplyValidation(worksheet: Worksheet): void {
        
    }
    override MapAPIResponse(datajson: any) {


         return this.CustomMap(datajson, (r1: any) => ({
      Id: r1.ruleId,
      Name: r1.ruleName,
      Status: r1.ruleStatus,
      'Start Date/Time': r1.startDateTime,
      'End Date/Time': r1.endDateTime,
      Property: r1.properties.join(", ")
    }));
        
    }
}
