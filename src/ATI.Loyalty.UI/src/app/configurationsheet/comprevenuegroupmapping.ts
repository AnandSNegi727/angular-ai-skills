import * as Excel from 'exceljs';
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class Comprevenuegroupmapping extends Sheet {
  override ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void {
    let revenuecentergroupmappingcollection:any[]=[]
      for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
        if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
          const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.COMPREVENUEGROUPMAPPING;
          let indexget = bulkData.findIndex(isLargeNumber);
          const guid = crypto.randomUUID();
          let data=filterSecondOrderData[index].Data[index1];
          revenuecentergroupmappingcollection.push({            
            groupName: this.IsEmptyData(data['Revenue Center Group Name'])?'':data['Revenue Center Group Name'].toString(),
            compName: this.IsEmptyData(data['Comp Name'])?'':data['Comp Name'].toString(),
            corpProp: this.IsEmptyData(data['Property Code'])?'':data['Property Code'].toString(),
            active:this.IsEmptyData(data['Active'])?false:data['Active'],
            Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
          });

          if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        }
      }

    if (revenuecentergroupmappingcollection.length > 0) {
      let v1 = new BulkOperationRequest();
      v1.Id = crypto.randomUUID();
      v1.Headers = { 'UserId': environment.userid };
      v1.Method = HttpMethod[HttpMethod.Patch];
      v1.Url = `${environment.web_api_url}${environment.web_marketingapi_url}revenuecenter/revenuecentergroupmappingbulk`;
      v1.Body = revenuecentergroupmappingcollection;
      bulkRequest.Requests.push(v1);
    }
  }
  override AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Property Code': '', 'Revenue Center Group Name': '', 'Comp Name': '',
      'Active': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  override ApplyValidation(worksheet: Excel.Worksheet): void {
    this.exhelper.AddRevenuCenterGroupMappingValueMaxLengthValidation(worksheet);    
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    this.exhelper.addvalidationforactivecolumn(worksheet);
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
  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.COMPREVENUEGROUPMAPPING).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }
}
