import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkRequest } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";

export class AdtRangeGroup extends Sheet {

  ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
  }

  AddBlankRow(worksheet: Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'ADT Range Group': '', 'Active': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.ADTRANGECONCATENATESHEETNAME).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }

  ApplyValidation(worksheet: Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    this.exhelper.addvalidationforactivecolumn(worksheet);
    worksheet.protect('', {});
  }

  MapAPIResponse(datajson: any) {
    datajson = this.OrderByName(datajson)
    return this.CustomMap(datajson, (r1: any) => ({
      Id: r1.ADTRangeGroupID,
      'ADT Range Group': r1.ADTRangeGroupName,
      'Active': r1.Active,
      'Add/Update': false
    }));
  }

  private OrderByName(datajson: any[]): any[] {
    return datajson.sort((a: any, b: any) => {
      const nameA = a.ADTRangeGroupName.toUpperCase(); // ignore upper and lowercase
      const nameB = b.ADTRangeGroupName.toUpperCase(); // ignore upper and lowercase
      if (nameA < nameB) {
        return -1;
      }
      if (nameA > nameB) {
        return 1;
      }
      // names must be equal
      return 0;
    });
  }
}
