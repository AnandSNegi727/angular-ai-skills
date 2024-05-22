import { Sheet } from "../abstraction/sheet";
import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkRequest } from "../models/bulk-request";

export class Configuretierbonussheet extends Sheet{
  override ProcessData(datajsonfilter: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    throw new Error("Method not implemented.");
  }
  override MapAPIResponse(datajson: any) {
    throw new Error("Method not implemented.");
  }
    ApplyValidation(worksheet: Excel.Worksheet): void {
        worksheet.eachColumnKey((x: Excel.Column, index: number) => {
          if (x.key != 'Id') {
            x.protection = { locked: false }
            //this.exhelper.AddValidationInSCountdownsheet(worksheet)
          }
        })
        worksheet.protect('', {});
      }
      override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
        let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.CONFIGURETIERCONCATENATESHEETNAME).list}
        super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
      }
      AddBlankRow(worksheet: Excel.Worksheet,datajson:any): void {
        worksheet.addRows(datajson);
        worksheet.addRow({
          'Tier Name': '', 'Bucket': '', 'Bonus': '', 'NoExpiration': '',
          'Add/Update':''
        });
        const lastRow: any = worksheet.lastRow?.number
        worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
      }
}
