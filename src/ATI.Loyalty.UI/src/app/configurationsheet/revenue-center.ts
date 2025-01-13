import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class RevenueCenter extends Sheet {

    ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
      let revenuecentercollection:any[]=[]
      for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
        if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
          const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.REVENUECENTERSHEETNAME;
          let indexget = bulkData.findIndex(isLargeNumber);
          const guid = crypto.randomUUID();
          let data=filterSecondOrderData[index].Data[index1];
          revenuecentercollection.push({
            id: this.IsEmptyData(data.Id) ? 0 : data.Id,
            name: this.IsEmptyData(data['Name'])?'':data['Name'].toString(),
            revenueCenterPOSTerminalId: this.IsEmptyData(data['POS Id'])?'':data['POS Id'].toString(),
            propertyCode: this.IsEmptyData(data['Property Code'])?'':data['Property Code'].toString(),
            active:this.IsEmptyData(data['Active'])?false:data['Active'],
            Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
          });

          if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        }
      }

      if (revenuecentercollection.length > 0) {
        let v1 = new BulkOperationRequest();
        v1.Id = crypto.randomUUID();
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = HttpMethod[HttpMethod.Patch];
        v1.Url = `${environment.web_api_url}${environment.web_marketingapi_url}revenuecenter/bulk`;
        v1.Body = revenuecentercollection;
        bulkRequest.Requests.push(v1);
      }

    }

    AddBlankRow(worksheet: Worksheet, datajson: any): void {
        worksheet.addRows(datajson);
        worksheet.addRow({
          Id: '', 'Add/Update': '', 'Name': '', 'POS Id': '', 'Property Code': '',
          'Active': ''
        });
        const lastRow: any = worksheet.lastRow?.number
        worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
    }

    ApplyValidation(worksheet: Worksheet): void {
      this.exhelper.AddRevenuCenterValueMaxLengthValidation(worksheet);
        worksheet.eachColumnKey((x: Excel.Column) => {
            if (x.key != 'Id') {
              x.protection = { locked: false }
            }
          })
          this.exhelper.addvalidationforactivecolumn(worksheet);
          worksheet.protect('', {});
    }
    override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
        let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.REVENUECENTERCONCATENATESHEETNAME).list}
        super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
      }

    MapAPIResponse(datajson: any) {
      datajson= this.OrderByName(datajson)
        return this.CustomMap(datajson, (r1: any) => ({
            Id: r1.id,
            'Name': r1.name,
            'POS Id': r1.revenueCenterPOSTerminalId,
            'Property Code': r1.propertyCode,
            'Active': r1.active,
            'Add/Update': false
          }));
    }

    private OrderByName(datajson: any[]):any[]
    {
      return datajson.sort((a: any, b: any) => {
        const nameA = a.name.toUpperCase(); // ignore upper and lowercase
        const nameB = b.name.toUpperCase(); // ignore upper and lowercase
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
