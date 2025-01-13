import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
import { Worksheet } from 'exceljs';

export class ConfigureDuplicateCriteria extends Sheet {
    override ProcessData(datajsonfilter: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {

        let request: any;

        for (let index1 = 0; index1 < datajsonfilter[index].Data.length; index1++) {
            if (datajsonfilter[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
                request = {
                    EnrollmentDuplicateCriteriaID: datajsonfilter[index].Data[0]['Id'],
                    FirstName: datajsonfilter[index].Data[0]['Duplicate Criteria'],
                    LastName: datajsonfilter[index].Data[1]['Duplicate Criteria'],
                    Birthday: datajsonfilter[index].Data[2]['Duplicate Criteria'],
                    Gender: datajsonfilter[index].Data[3]['Duplicate Criteria'],
                    City: datajsonfilter[index].Data[4]['Duplicate Criteria'],
                    State: datajsonfilter[index].Data[5]['Duplicate Criteria'],
                    Address: datajsonfilter[index].Data[6]['Duplicate Criteria'],
                    Archived: datajsonfilter[index].Data[7]['Duplicate Criteria'],
                    Identification: datajsonfilter[index].Data[8]['Duplicate Criteria']

                }
                let bulkRequestToSend = new BulkOperationRequest();

                const guid = crypto.randomUUID();
                bulkRequestToSend.Id = guid;
                bulkRequestToSend.Headers = { 'UserId': environment.userid };
                bulkRequestToSend.Method = HttpMethod[HttpMethod.Patch];
                bulkRequestToSend.Url = `${environment.web_api_url}${environment.web_backendeapi_url}MetaData/UpdateEnrollmentDuplicateCriteria`;
                bulkRequestToSend.Body = request;
                bulkRequest.Requests.push(bulkRequestToSend);
                break;
            }
        }
    }
    override AddBlankRow(worksheet: Worksheet, datajson: any): void {
        worksheet.addRows(datajson);
    }
    override ApplyValidation(worksheet: Worksheet): void {
        this.exhelper.addvalidationforDuplicateCriteria(worksheet);
        worksheet.eachColumnKey((x: Excel.Column, index: number) => {
            if (x.key != 'Id' && x.key != 'Information Available') {
                x.protection = { locked: false }
            }
        })
        worksheet.protect('', {});
    }
    override MapAPIResponse(datajson: any) {
        let duplicate: any[] = [];
        if (datajson != null) {
            const kyes = Object.keys(datajson);
            const values = Object.values(datajson);
            for (let i = 1; i < kyes.length - 1; i++) {
                duplicate.push({ 'Information Available': kyes[i], 'Duplicate Criteria': values[i], 'Add/Update': false, 'Id': values[0] })
            }
        }
        return duplicate;
    }
}
