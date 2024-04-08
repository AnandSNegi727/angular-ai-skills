import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkRequest } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";

export class RevenueCenter extends Sheet {

    ProcessData(datajsonfilter: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
        throw new Error("Method not implemented.");
    }

    AddBlankRow(worksheet: Worksheet, datajson: any): void {
        worksheet.addRows(datajson);
    }

    ApplyValidation(worksheet: Worksheet): void {
        worksheet.eachColumnKey((x: Excel.Column) => {
            if (x.key != 'Id') {
              x.protection = { locked: false }
            }
          })
          worksheet.protect('', {});
    }
    override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
        let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.REVENUECENTERCONCATENATESHEETNAME).list}
        super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
      }
      
    MapAPIResponse(datajson: any) {
        return this.CustomMap(datajson, (r1: any) => ({
            Id: r1.id,
            'Name': r1.name,
            'POS Terminal Id': r1.revenueCenterPOSTerminalId,
            'Property Code': r1.propertyCode,
            'Active': r1.active,
            'Add/Update': false
          }));
    }
}
