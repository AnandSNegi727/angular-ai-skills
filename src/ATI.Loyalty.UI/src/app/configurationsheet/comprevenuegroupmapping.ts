import * as Excel from 'exceljs';
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class Comprevenuegroupmapping extends Sheet {
  override ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
  }
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    this.exhelper.addvalidationforactivecolumn(worksheet);
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
  }
  MapAPIResponse(datajson: any):any {
    return this.CustomMap(datajson, (r1: any) => ({
      'Id': '',
      'Property Code': r1.corpProp,
      'Revenue Center Group Name': r1.groupName,
      'Comp Name': r1.compName,
      'Active': r1.active,
      'Add/Update': false
    }))
  }
}
