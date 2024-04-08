import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkRequest } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";

export class RevenueCenterGroup extends Sheet {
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
        let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.REVENUECENTERCONCATENATESHEETNAME).list }
        super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
    }

    MapAPIResponse(dataJson: any) {

        let terminalDetail: any = [];
        let terminalName: any[] = [];
        let name: string = '';
        if (dataJson.find((x: any) => x.terminalDetails) != undefined)
            terminalDetail = dataJson.map((x: any) => x.terminalDetails);

        for (let index = 0; index < terminalDetail.length; index++) {
            var data = terminalDetail[index];
            for (let terminalIndex = 0; terminalIndex < data.length; terminalIndex++) {
                if (terminalIndex > 0 ) {
                    name = name.concat(',');
                }
                name = name.concat(data[terminalIndex].terminalName);
            }
            terminalName.push({ Name: name, GroupId: data[0].terminalGroupID });
            name = '';
        }
        return this.CustomMap(dataJson, (r1: any) => ({
            Id: r1.terminalGroupID,
            'Name': r1.groupName,
            'RevenueCenterName': terminalName.find((x: any) => x.GroupId == r1.terminalGroupID).Name,
            'Property Code': r1.corpProp,
            'Active': r1.active,
            'Add/Update': false
        }));
    }
}
