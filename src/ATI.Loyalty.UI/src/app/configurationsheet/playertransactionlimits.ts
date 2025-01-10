import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class Playertransactionlimits extends Sheet {
    ProcessData(datajsonfilter: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
        let compList: any[] = [];
        for (let index1 = 0; index1 < datajsonfilter[index].Data.length; index1++) {
            if (datajsonfilter[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
                const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.PLAYERTRANSACTIONLIMITS;
                let indexget = bulkData.findIndex(isLargeNumber);
                const guid = crypto.randomUUID();
                let data = datajsonfilter[index].Data[index1];
                let outlets: any[] = data["Authorized Outlets"].toString().split(',');
                let authorizedOutlets: any[] = [];
                if (outlets != null && outlets != undefined) {
                    for (let index = 0; index < outlets.length; index++) {
                        authorizedOutlets.push({outletName:outlets[index]});
                    }
                }
                compList.push({
                    adGroupID: this.IsEmptyData(data.Id) ? 0 : data.Id,
                    adGroupName: this.IsEmptyData(data['AD User Group']) ? '' : data['AD User Group'].toString(),
                    compLimitsList: [{
                        BucketViewDisplayName: this.IsEmptyData(data['Account Id']) ? '' : data['Account Id'].toString(),
                        limitsPerTransaction: this.IsEmptyData(data['Maximum Limit Per Transaction']) ? 0 : data['Maximum Limit Per Transaction'],
                        limitsPerUser: this.IsEmptyData(data['Maximum Limit Per User Per Gaming Day']) ? 0 : data['Maximum Limit Per User Per Gaming Day'],
                        maxNegativeLimits: this.IsEmptyData(data['Maximum Limit For Negative Comp Issuance']) ? 0 : data['Maximum Limit For Negative Comp Issuance'],
                        limitsPerGuest: this.IsEmptyData(data['Maximum Limit Per Guest Per Gaming Day']) ? 0 : data['Maximum Limit Per Guest Per Gaming Day'],
                        overrideLimitsPerTransaction: this.IsEmptyData(data['Per Transaction Override']) ? false : data['Per Transaction Override'],
                        overrideLimitsPerUser: this.IsEmptyData(data['Per User Per Gaming Day Override']) ? false : data['Per User Per Gaming Day Override'],
                        overrideMaxNegativeLimits: this.IsEmptyData(data['Maximum Negative Comp Balance Override']) ? false : data['Maximum Negative Comp Balance Override'],
                        overrideLimitsPerGuest: this.IsEmptyData(data['Per Guest Per Gaming Day Override']) ? false : data['Per Guest Per Gaming Day Override'],
                        authorizedOutlets: authorizedOutlets
                    }],
                    Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
                });

                if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
                if (compList.length > 0) {
                    let bulkRequestToSend = new BulkOperationRequest();
                    const guid = crypto.randomUUID();
                    bulkRequestToSend.Id = guid;
                    bulkRequestToSend.Headers = { 'UserId': environment.userid };
                    bulkRequestToSend.Method = HttpMethod[HttpMethod.Patch];
                    bulkRequestToSend.Url =`${environment.web_api_url}${environment.web_backendeapi_url}CompLimits`;
                    bulkRequestToSend.Body = compList;
                    bulkRequest.Requests.push(bulkRequestToSend);
                  }
            }
        }
    }
    AddBlankRow(worksheet: Worksheet, datajson: any): void {
        worksheet.addRows(datajson);
        worksheet.addRow({
            Id: '', 'Add/Update': '', 'AD User Group': '', 'Account Id': '', 'Maximum Limit Per Transaction': '',
            'Per Transaction Override': '', 'Maximum Limit Per User Per Gaming Day': '', 'Per User Per Gaming Day Override': '',
            'Maximum Limit Per Guest Per Gaming Day': '', 'Per Guest Per Gaming Day Override': '', 'Maximum Limit For Negative Comp Issuance': '',
            'Maximum Negative Comp Balance Override': '', 'Authorized Outlets': ''
        });
        const lastRow: any = worksheet.lastRow?.number
        worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
    }
    ApplyValidation(worksheet: Worksheet): void {
        this.exhelper.AddValidationInCompLimitSheet(worksheet);
        worksheet.eachColumnKey((x: Excel.Column) => {
            if (x.key != 'Id') {
              x.protection = { locked: false }
            }
          })

        worksheet.protect('', {});
    }

    MapAPIResponse(datajson: any) {
        let complimits: any[] = [];
        let authorizedOutlets: any[] = [];
        let finalResult: any[] = [];
        let adName: string = "";
        let authorizedOutletName: any[] = [];
        let allOutlets: string = "";
        let compTransDetail: any;
        for (let index = 0; index < datajson.length; index++) {
            adName = datajson[index].ADGroupName;
            complimits = datajson[index].CompLimitsList;
            for (let index = 0; index < complimits.length; index++) {
                compTransDetail = complimits[index];
                authorizedOutlets = compTransDetail.AuthorizedOutlets;
                authorizedOutletName = authorizedOutlets.map((x: any) => x.OutletName);
                allOutlets = authorizedOutletName.join(",");
                finalResult.push({
                    ADGroupName: adName, XMLName: compTransDetail.XmlName, LimitsPerTransaction: compTransDetail.LimitsPerTransaction,
                    OverrideLimitsPerTransaction: compTransDetail.OverrideLimitsPerTransaction,
                    LimitsPerUser: compTransDetail.LimitsPerUser,
                    OverrideLimitsPerUser: compTransDetail.OverrideLimitsPerUser,
                    LimitsPerGuest: compTransDetail.LimitsPerGuest,
                    OverrideLimitsPerGuest: compTransDetail.OverrideLimitsPerGuest,
                    MaxNegativeLimits: compTransDetail.MaxNegativeLimits,
                    OverrideMaxNegativeLimits: compTransDetail.OverrideMaxNegativeLimits,
                    AuthorizedOutlets: allOutlets,
                    BucketViewDisplayName: compTransDetail.BucketViewDisplayName
                })
            }
        }
        return this.CustomMap(finalResult, (r1: any) => ({
            Id: 0,
            'AD User Group': r1.ADGroupName,
            'Add/Update': false,
            'Account Id': r1.BucketViewDisplayName,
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

    override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
        let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.PLAYERTRANSACTIONLIMITS).list}
        super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
      }
}
