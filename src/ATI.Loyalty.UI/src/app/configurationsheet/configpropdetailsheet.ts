import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';

export class Configpropdetailsheet extends Sheet {
  ApplyValidation(worksheet: Excel.Worksheet): void {
    //Adding data validation
    this.exhelper.AddValidationInConfigPropSheet(worksheet);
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
      Id: '', ConfigId: '', 'Add/Update': '', ConfigCode: '', CorpProp: '', ActiveFlag: '',
      ConfigValue1: '', ConfigValue2: '', ConfigValue3: '',
      ConfigValue4: '', ConfigValue5: '', ConfigValue6: ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  ProcessData(filterSecondOrderData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    let configpropdetailData: any[] = [];
    for (let index1 = 0; index1 < filterSecondOrderData[index].Data.length; index1++) {
      if (filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] != '' && filterSecondOrderData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.CONFIGPROPDETAIL;
        let indexget = bulkData.findIndex(isLargeNumber);
        let d1 = filterSecondOrderData[index].Data[index1];
        let d2 = crypto.randomUUID();
        configpropdetailData.push({
          ConfigPropDetailID: this.IsEmptyData(d1.Id) ? 0 : d1.Id,
          ConfigId: this.IsEmptyData(d1.ConfigId) ? 0 : d1.ConfigId,
          ConfigCode: d1.ConfigCode, ActiveFlag: d1.ActiveFlag, CorpProp: d1.CorpProp,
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
    if (configpropdetailData.length > 0) {
      let bulkRequestToSend = new BulkOperationRequest();
      const guid = crypto.randomUUID();
      bulkRequestToSend.Id = guid;
      bulkRequestToSend.Headers = { 'UserId': environment.userid };
      bulkRequestToSend.Method = HttpMethod[HttpMethod.Patch];
      bulkRequestToSend.Url =`${environment.web_api_url}${environment.web_backendeapi_url}configData`;
      bulkRequestToSend.Body = {
        Config: null,
        ConfigDetails: null,
        ConfigPropDetails: configpropdetailData,
        Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
      }
      bulkRequest.Requests.push(bulkRequestToSend);
    }
  }
  MapAPIResponse(dataJson: any):any {
    let config: any = [];
    if (dataJson.find((x: any) => x.Config) != undefined)
      config = dataJson.map((x: any) => x.Config);
    const configpropdetaildatajson = dataJson.map((x: any) => x.ConfigPropDetails).filter((y: any) => y.length > 0);
    let resultconfigprop: any[] = [];
    for (let index = 0; index < configpropdetaildatajson.length; index++) {
      const element = configpropdetaildatajson[index];
      for (let index1 = 0; index1 < element.length; index1++) {
        const element1 = element[index1];
        resultconfigprop.push(element1)
      }
    }
    return this.CustomMap(resultconfigprop, (r1: any) => ({
      Id: r1.ConfigPropDetailID,
      ConfigId: r1.ConfigID,
      ConfigCode: config.find((x: any) => x.ConfigID == r1.ConfigID).ConfigCode,
      PropertyID: r1.PropertyID,
      CorpProp: r1.CorpProp,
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

  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist:any={configurations:confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.CONFIGPROPDETAIL).list}
    super.AddColumnInSheet(iserror,worksheet,exclelist,sheetname);
  }
}
