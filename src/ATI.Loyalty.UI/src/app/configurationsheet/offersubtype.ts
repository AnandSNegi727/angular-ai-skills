import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class Offersubtype extends Sheet {
    ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
      let offertTypeCollection:any[]=[]
      for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
        if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
          const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.OFFERSUBTYPESHEETNAME;
          let indexget = bulkData.findIndex(isLargeNumber);
          const guid = crypto.randomUUID();
          let data=filterSecondOrderData[index].Data[index1];
          offertTypeCollection.push({
            id: this.IsEmptyData(data.Id) ? 0 : data.Id,
            offerSubTypeName: this.IsEmptyData(data['Name'])?'':data['Name'].toString(),
            offerSubTypeCode: this.IsEmptyData(data['Code'])?'':data['Code'].toString(),
            offerTypeName: this.IsEmptyData(data['OfferTypeName'])?false:data['OfferTypeName'],
            active:this.IsEmptyData(data['Active'])?false:data['Active'],
            Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
          });

          if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        }
      }


      let v1 = new BulkOperationRequest();

      v1.Id = crypto.randomUUID();
      v1.Headers = { 'UserId': environment.userid };
      v1.Method = HttpMethod[HttpMethod.Patch];
      v1.Url =`${environment.web_api_url}${environment.web_marketingapi_url}offertype/offersubtype`;
      v1.Body = offertTypeCollection;
      bulkRequest.Requests.push(v1);
    }
    AddBlankRow(worksheet: Worksheet, datajson: any): void {
        worksheet.addRows(datajson);
        worksheet.addRow({
          Id: '', 'Add/Update': '', 'Name': '', 'Code': '', 'OfferTypeName': '','Active': ''
        });
        const lastRow: any = worksheet.lastRow?.number
        worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
    }

    override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
        let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.OFFERTYPECONCATENATESHEETNAME).list}
        super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
      }

    ApplyValidation(worksheet: Worksheet): void {
        this.exhelper.AddvalidationInOfferSubTypeSheet(worksheet);
        worksheet.eachColumnKey((x: Excel.Column) => {
            if (x.key != 'Id') {
              x.protection = { locked: false }
            }
          })
          this.exhelper.addvalidationforactivecolumn(worksheet);
          worksheet.protect('', {});
    }
    MapAPIResponse(datajson: any) {
        datajson= this.OrderByName(datajson)
        return this.CustomMap(datajson, (r1: any) => ({
            Id: r1.id,
            'Name': r1.offerSubTypeName,
            'Code': r1.offerSubTypeCode,
            'OfferTypeName': r1.offerTypeName,
            'Active': r1.active,
            'Add/Update': false
          }));
    }

    private OrderByName(datajson: any[]):any[]
    {
      return datajson.sort((a: any, b: any) => {
        const nameA = a.offerSubTypeName.toUpperCase(); // ignore upper and lowercase
        const nameB = b.offerSubTypeName.toUpperCase(); // ignore upper and lowercase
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
