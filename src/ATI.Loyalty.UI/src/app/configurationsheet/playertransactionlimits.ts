import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class Playertransactionlimits extends Sheet{
    ProcessData(datajsonfilter: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
        throw new Error("Method not implemented.");
    }
    AddBlankRow(worksheet: Worksheet, datajson: any): void {
        worksheet.addRows(datajson);
        worksheet.addRow({
          Id: '', 'Add/Update': '', 'AD User Group': '', 'Account Id': '', 'Maximum Limit Per Transaction': '',
          'Per Transaction Override': '','Maximum Limit Per User Per Gaming Day': '','Per User Per Gaming Day Override': '',
          'Maximum Limit Per Guest Per Gaming Day': '','Per Guest Per Gaming Day Override': '','Maximum Limit For Negative Comp Issuance': '',
          'Maximum Negative Comp Balance Override': '','Authorized Outlets': ''
        });
        const lastRow: any = worksheet.lastRow?.number
        worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
    }
    ApplyValidation(worksheet: Worksheet): void {
        this.exhelper.AddValidationInCompLimitSheet(worksheet);

        worksheet.protect('', {});
    }

    MapAPIResponse(datajson: any) {
        let complimits:any[] =[];
        let authorizedOutlets:any[] =[];
        let finalResult:any[] = [];
        let adName:string = "";
        let authorizedOutletName:any[] =[];
        let allOutlets:string = "";
        let compTransDetail:any;
        for(let index = 0; index < datajson.length;index++)
            {
                adName = datajson[index].ADGroupName;
                complimits = datajson[index].CompLimitsList;
                for(let index = 0; index < complimits.length;index++)
                    {
                        compTransDetail = complimits[index];
                        authorizedOutlets = compTransDetail.AuthorizedOutlets;
                        authorizedOutletName = authorizedOutlets.map((x:any) => x.OutletName);
                        allOutlets = authorizedOutletName.join(",");
                        finalResult.push({ADGroupName:adName,XMLName:compTransDetail.XmlName,LimitsPerTransaction:compTransDetail.LimitsPerTransaction,
                            OverrideLimitsPerTransaction:compTransDetail.OverrideLimitsPerTransaction,
                            LimitsPerUser:compTransDetail.LimitsPerUser,
                            OverrideLimitsPerUser:compTransDetail.OverrideLimitsPerUser,
                            LimitsPerGuest:compTransDetail.LimitsPerGuest,
                            OverrideLimitsPerGuest:compTransDetail.OverrideLimitsPerGuest,
                            MaxNegativeLimits:compTransDetail.MaxNegativeLimits,
                            OverrideMaxNegativeLimits:compTransDetail.OverrideMaxNegativeLimits,
                            AuthorizedOutlets:allOutlets
                        })
                    }
            }
        return this.CustomMap(finalResult, (r1: any) => ({
            Id: 0,
            'AD User Group': r1.ADGroupName,
            'Add/Update': false,
            'Account Id': r1.XMLName,
            'Maximum Limit Per Transaction': r1.LimitsPerTransaction,
            'Per Transaction Override': r1.OverrideLimitsPerTransaction,
            'Maximum Limit Per User Per Gaming Day': r1.LimitsPerUser,
            'Per User Per Gaming Day Override': r1.OverrideLimitsPerUser,
            'Maximum Limit Per Guest Per Gaming Day': r1.LimitsPerGuest,
            'Per Guest Per Gaming Day Override': r1.OverrideLimitsPerGuest,
            'Maximum Limit For Negative Comp Issuance': r1.MaxNegativeLimits,
            'Maximum Negative Comp Balance Override': r1.OverrideMaxNegativeLimits,
            'Authorized Outlets': r1.AuthorizedOutlets
          }));
    }
}
