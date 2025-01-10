import * as Excel from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { environment } from 'src/environments/environment';
import { BulkOperationRequest, BulkRequest, HttpMethod } from '../models/bulk-request';
import { Sheet } from '../abstraction/sheet';


export class Configsheet extends Sheet {
  ApplyValidation(worksheet: Excel.Worksheet): void {
    this.exhelper.AddValidationInConfigSheet(worksheet);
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
    worksheet.addRow({ Id: '', ConfigId: '', 'Add/Update': '', ConfigCode: '', ConfigDescription: '', ConfigValue1: '', ConfigValue2: '', GroupFlag: '', GroupDictionary: '' });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }
  ProcessData(filterOrderFirstData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterOrderFirstData[index].Data.length; index1++) {
      if (filterOrderFirstData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.CONFIG;
        let indexget = bulkData.findIndex(isLargeNumber);
        let v1 = new BulkOperationRequest();
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId': environment.userid };
        v1.Method = HttpMethod[HttpMethod.Patch];
        v1.Url =  `${environment.web_api_url}${environment.web_backendeapi_url}configData`;
        v1.Body = this.GetConfigData(filterOrderFirstData[index].Data[index1], guid);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }
  MapAPIResponse(datajson: any):any {
    return this.CustomMap(datajson, (r1: any) => ({
      Id: r1.Config.ConfigID,
      ConfigCode: r1.Config.ConfigCode,
      ConfigDescription: r1.Config.ConfigDescription,
      ConfigValue1: r1.Config.ConfigValue1,
      ConfigValue2: r1.Config.ConfigValue2,
      GroupFlag: r1.Config.GroupFlag,
      GroupDictionary: r1.Config.GroupDictionary,
      'Add/Update': false
    }));
  }
  GetConfigData(data: any, guid: string): object | undefined {
    let configBody: any = {
      Config: {
        ConfigID: data['Id'], ConfigCode: data['ConfigCode'], ConfigDescription: data['ConfigDescription'],
        ConfigValue1: data.ConfigValue1 != undefined ? data.ConfigValue1 : '',
        ConfigValue2: data.ConfigValue2 != undefined ? data.ConfigValue2 : '',
        GroupFlag: data['GroupFlag'], GroupDictionary: data['GroupDictionary']
      },
      ConfigDetails: [],
      ConfigPropDetails: [],
      Extensions: [{ "name": "UniqueIdentifier", "value": guid }]
    }
    return configBody;
  }
}
