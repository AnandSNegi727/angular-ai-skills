import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';

export class Configdetailsheet extends Sheet {
  MapAPIResponse(dataJson: any): any {
    let config: any = [];
    if (dataJson.find((x: any) => x.Config) != undefined)
      config = dataJson.map((x: any) => x.Config);
    const configdetaildatajson = dataJson.map((x: any) => x.ConfigDetails).filter((y: any) => y.length > 0);
    let result: any[] = [];
    for (let index = 0; index < configdetaildatajson.length; index++) {
      const element = configdetaildatajson[index];
      for (let index1 = 0; index1 < element.length; index1++) {
        const element1 = element[index1];
        result.push(element1)
      }
    }
    return this.CustomMap(result, (r1: any) => ({
      Id: r1.ConfigDetailID,
      ConfigId: r1.ConfigID,
      ConfigCode: config.find((x: any) => x.ConfigID == r1.ConfigID).ConfigCode,
      ConfigValue1: r1.ConfigValue1,
      ConfigValue2: r1.ConfigValue2,
      ConfigValue3: r1.ConfigValue3,
      ConfigValue4: r1.ConfigValue4,
      ConfigValue5: r1.ConfigValue5,
      ConfigValue6: r1.ConfigValue6,
      ActiveFlag: r1.ActiveFlag,
      'Add/Update': false
    }));
  }
  ApplyValidation(worksheet: Excel.Worksheet): void {
    this.exhelper.AddValidationInConfigDetailSheet(worksheet);
    worksheet.getColumnKey('ConfigId').hidden = true; //Hiding id column in excel
    worksheet.eachColumnKey((x: Excel.Column, index: number) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    worksheet.protect('', {});
  }
  AddBlankRow(worksheet: Excel.Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    //Need to add blank row so that we can duplicate the same to desired number of blank row
    worksheet.addRow({
      Id: '', ConfigId: '', 'Add/Update': '', ConfigCode: '', ConfigValue1: '', ConfigValue2: '', ConfigValue3: '', ConfigValue4: '', ConfigValue5: '', ConfigValue6: ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    let configdetailData: any[] = [];
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.CONFIGDETAIL;
        let indexget = bulkData.findIndex(isLargeNumber);
        let d1 = filterOrderFirstData[index].Data[index1];
        let d2 = crypto.randomUUID();
        configdetailData.push({
          ConfigDetailID: d1.Id, ConfigID: d1.ConfigId,
          ConfigValue1: d1.ConfigValue1 != undefined ? d1.ConfigValue1.toString() : '',
          ConfigValue2: d1.ConfigValue2 != undefined ? d1.ConfigValue2.toString() : '',
          ConfigValue3: d1.ConfigValue3 != undefined ? d1.ConfigValue3.toString() : '',
          ConfigValue4: d1.ConfigValue4 != undefined ? d1.ConfigValue4.toString() : '',
          ConfigValue5: d1.ConfigValue5 != undefined ? d1.ConfigValue5.toString() : '',
          ConfigValue6: d1.ConfigValue6 != undefined ? d1.ConfigValue6.toString() : '',
          Extensions: [{ "name": "UniqueIdentifier", "value": d2 }]
        });
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = d2; }
      }
    }
    if (configdetailData.length > 0) {
      let bulkRequestToSend = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      bulkRequestToSend.Id = guid;
      bulkRequestToSend.Headers = { 'UserId': environment.userid };
      bulkRequestToSend.Method = HttpMethod[HttpMethod.Patch];
      bulkRequestToSend.Url = `${environment.web_api_url}${environment.web_backendeapi_url}configData`;
      bulkRequestToSend.Body =
      {
        Config: null,
        ConfigDetails: configdetailData,
        ConfigPropDetails: [],
        Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
      }

      bulkRequest.Requests.push(bulkRequestToSend);
    }
  }


  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.CONFIGDETAIL).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }
}
