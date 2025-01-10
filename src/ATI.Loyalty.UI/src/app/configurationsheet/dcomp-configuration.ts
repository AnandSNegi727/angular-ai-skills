import * as Excel from 'exceljs';
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class DcompConfiguration extends Sheet{
    ProcessData(datajsonfilter: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
        let dcompConfigs: any;
        for (let index1 = 0; index1 < datajsonfilter[index].Data.length; index1++) {
            if (datajsonfilter[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
                const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.DCompConfiguration;
                let indexget = bulkData.findIndex(isLargeNumber);
                const guid = crypto.randomUUID();
                let data = datajsonfilter[index].Data[index1];

                dcompConfigs ={
                    CorpProp: this.IsEmptyData(data['Property Code']) ? "" : data['Property Code'],
                    BucketViewDisplayName: this.IsEmptyData(data['Bucket View']) ? '' : data['Bucket View'],
                    DcompBucketParam: {
                        CompParamID: this.IsEmptyData(data.Id) ? 0 : data.Id,
                        CompBasisDesc: this.IsEmptyData(data['Comp Basis']) ? "" : data['Comp Basis'],
                        CompMethodDesc: this.IsEmptyData(data['Comp Method']) ? "" : data['Comp Method'],
                        ConsiderQty: this.IsEmptyData(data['Consider Qty']) ? 0 : data['Consider Qty'],
                        BasisQty: this.IsEmptyData(data['Basis Qty']) ? 0 : data['Basis Qty']
                    },
                    Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
                };

                if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
                if (dcompConfigs != undefined) {
                    let bulkRequestToSend = new BulkOperationRequest();
                    const guid = crypto.randomUUID();
                    bulkRequestToSend.Id = guid;
                    bulkRequestToSend.Headers = { 'UserId': environment.userid };
                    bulkRequestToSend.Method = HttpMethod[HttpMethod.Patch];
                    bulkRequestToSend.Url =`${environment.web_api_url}${environment.web_backendeapi_url}Dcomp/Param`;
                    bulkRequestToSend.Body = dcompConfigs;
                    bulkRequest.Requests.push(bulkRequestToSend);
                  }
            }
        }
    }

    AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
        worksheet.addRows(datajson);
        worksheet.addRow({
            Id: '', 'Add/Update': '', 'Property Code': '', 'Bucket View': '', 'Comp Basis': '',
            'Comp Method': '', 'Consider Qty': '', 'Basis Qty': ''
        });
        const lastRow: any = worksheet.lastRow?.number
        worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
    }
    ApplyValidation(worksheet: Excel.Worksheet): void {
        this.exhelper.AddValidationInDcompConfigurationSheet(worksheet);
        worksheet.eachColumnKey((x: Excel.Column) => {
            if (x.key != 'Id') {
              x.protection = { locked: false }
            }
          })

        worksheet.protect('', {});
    }
    MapAPIResponse(datajson: any) {
        let finalResult: any[] = [];
        let dcompConfig: any;
        for (let index = 0; index < datajson.length; index++) {
            dcompConfig = datajson[index];
            finalResult.push({
                CompParamID : dcompConfig.CompParamID,
                BucketViewDisplayName : dcompConfig.BucketViewDisplayName,
                CorpProp : dcompConfig.CorpProp,
                CompBasisDesc : dcompConfig.CompBasisDesc,
                CompMethodDesc : dcompConfig.CompMethodDesc,
                ConsiderQty : dcompConfig.ConsiderQty,
                BasisQty : dcompConfig.BasisQty
            })
        }
        return this.CustomMap(finalResult, (r1: any) => ({
            Id: r1.CompParamID,
            'Property Code': r1.CorpProp,
            'Add/Update': false,
            'Bucket View': r1.BucketViewDisplayName,
            'Comp Basis': r1.CompBasisDesc,
            'Comp Method': r1.CompMethodDesc,
            'Consider Qty': r1.ConsiderQty,
            'Basis Qty': r1.BasisQty
        }));
    }
    override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
      let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.ManageDcomp).list}
      super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
    }
}
