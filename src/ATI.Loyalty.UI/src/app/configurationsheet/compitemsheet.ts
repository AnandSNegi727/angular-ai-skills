import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';
export class Compitemsheet extends Sheet {

  ApplyValidation(worksheet: Excel.Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
        this.exhelper.AddValidationInCompitemsheet(worksheet)
      }
    })
    worksheet.protect('', {});
    worksheet.getColumn(5).hidden = true;
    worksheet.getColumn(8).hidden = true;
  }

  AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', 'Add/Update': '', 'Comp Item': '', 'Description': '', 'OutletID': '', 'Outlet Name': '', 'Bucket View': '',
      'CMSCompID': '', 'Customer Comp Value': '', 'Internal Comp Value': '', Active: ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    let compitemcollection: any[] = []
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.COMPITEMSHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        const guid = crypto.randomUUID();

        let data = filterSecondOrderData[index].Data[index1];
        compitemcollection.push({
          Id: this.IsEmptyData(data.Id) ? 0 : data.Id,
          Name: this.IsEmptyData(data['Comp Item']) ? '' : data['Comp Item'].toString(),
          Description: this.IsEmptyData(data['Description']) ? '' : data['Description'].toString(),
          OutletID: this.IsEmptyData(data['OutletID']) ? 0 : data['OutletID'],
          OutletName: this.IsEmptyData(data['Outlet Name']) ? '' : data['Outlet Name'].toString(),
          BucketViews: this.IsEmptyData(data['Bucket View']) ? [] : this.getBucketViewsCollection(data['Bucket View'].toString()),
          CMSCompID: this.IsEmptyData(data['CMSCompID']) ? '' : data['CMSCompID'].toString(),
          CustomerValue: this.IsEmptyData(data['Customer Comp Value']) ? 0 : data['Customer Comp Value'],
          InternalValue: this.IsEmptyData(data['Internal Comp Value']) ? 0 : data['Internal Comp Value'],
          active: this.IsEmptyData(data['Active']) ? false : data['Active'],
          Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
        });
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
      }
    }

    if (compitemcollection.length > 0) {
      let v1 = new BulkOperationRequest();
      v1.Id = crypto.randomUUID();
      v1.Headers = { 'UserId': environment.userid };
      v1.Method = HttpMethod[HttpMethod.Patch];
      v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}Comp`
      v1.Body = compitemcollection;
      bulkRequest.Requests.push(v1);
    }

  }

  getBucketViewsCollection(exceldata: any) {
    let bucketviewcollection: any[] = [];
    var name: string[] = [];
    name.push(exceldata.split(","));
    for (let firstarray of name) {
      for (let i of firstarray) {
        bucketviewcollection.push({
          BucketViewID: 0,
          XmlName: this.IsEmptyData(i) ? '' : i,
          BucketViewDisplayName: this.IsEmptyData(i) ? '' : i,
        });
      }
    }
    return bucketviewcollection;
  }

  MapAPIResponse(datajson: any): any {
    return this.CustomMap(datajson, (r1: any) => ({
      'ID': r1.ID,
      'Comp Item': r1.Name,
      'Description': r1.Description,
      'OutletID': r1.OutletID,
      'Outlet Name': r1.OutletName,
      'Bucket View': this.getaccountids(r1.BucketViews),
      'CMSCompID': r1.CMSCompID,
      'Customer Comp Value': r1.CustomerValue,
      'Internal Comp Value': r1.InternalValue,
      'Active': r1.Active,
      'Add/Update': false
    }));
  }

  private getaccountids(data: any): string {
    var name: string[] = [];
    if (data != undefined && data.length > 0) {
      data.map((item: any) => {
        name.push(item.BucketViewDisplayName);
      })
      let accountidscommaseperated:string= name.join(', ');
      return accountidscommaseperated;
    } else
      return '';
  }

  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.COMPITEMSHEETNAME).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }
}
