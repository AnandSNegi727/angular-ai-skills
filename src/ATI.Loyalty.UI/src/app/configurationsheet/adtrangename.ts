import { Worksheet } from "exceljs";
import { Sheet } from "../abstraction/sheet";
import { BulkOperationRequest, BulkRequest, HttpMethod } from "../models/bulk-request";
import * as Excel from 'exceljs';
import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { environment } from "src/environments/environment";

export class AdtRangeName extends Sheet {

  ProcessData(filterOrderSecondData: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest) {
    for (let index1 = 0; index1 < filterOrderSecondData[index].Data.length; index1++) {
      let v1 = new BulkOperationRequest();
      if (filterOrderSecondData[index].Data[index1][Configuiconstant.EXCELFIRSTCOLNAME] == true) {
        const isLargeNumber = (element1: any) => element1.SheetName == Configuiconstant.ADTRANGENAMESHEETNAME;
        let indexget = bulkData.findIndex(isLargeNumber);
        const guid = crypto.randomUUID();
        v1.Id = guid;
        v1.Headers = { 'UserId':  environment.userid};
        v1.Method = filterOrderSecondData[index].Data[index1].Id !== undefined && filterOrderSecondData[index].Data[index1].Id.length != 0 ? HttpMethod[HttpMethod.Put] : HttpMethod[HttpMethod.Post];
        let urlextension: string = '';
        if (filterOrderSecondData[index].Data[index1].Id !== undefined && filterOrderSecondData[index].Data[index1].Id.length != 0) {
          urlextension = `/${filterOrderSecondData[index].Data[index1].Id}`;
        }
        v1.Url = `${environment.web_api_url}${environment.web_backendeapi_url}ADTLevel${urlextension}`;
        v1.Body = this.GetADTRangeGroupData(filterOrderSecondData[index].Data[index1], guid, filterOrderSecondData);
        if (ImportdataProcess[indexget] != undefined) { ImportdataProcess[indexget].Data[index1]['CorrelationId'] = guid; }
        bulkRequest.Requests.push(v1);
      }
    }
  }

  private GetADTRangeGroupData(data: any, guildid: string, bulkData: any[]) {
    let configdetailData: any[] = [];
    let adtrangeNameList = bulkData.find(e => e.SheetName === Configuiconstant.ADTRANGENAMESHEETNAME);   
    if (this.IsEmptyData(data['ADTRangeGroupID'])) {
      adtrangeNameList.Data.forEach((x: any) => {
        if (x['ADT Range Group'] == data['ADT Range Group']) {
          configdetailData.push({
            ADTLevelID: this.IsEmptyData(x['Id']) ? 0 : x['Id'],
            ADTLevelName: x['ADT Range Name'],
            ADTLevelDesc: x['ADT Range Description'],
            ADTMin: this.IsEmptyData(x['Minimum ADT Range']) ? 0 : x['Minimum ADT Range'],
            ADTMax: this.IsEmptyData(x['Maximum ADT Range']) ? 0 : x['Maximum ADT Range'],
            Active: x['Active'],
            Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
          });
        }
      })
    }
    if (!(this.IsEmptyData(data['ADTRangeGroupID']))) {
      adtrangeNameList.Data.forEach((x: any) => {
        if (x['ADTRangeGroupID'] == data['ADTRangeGroupID']) {
          configdetailData.push({
            ADTLevelID: this.IsEmptyData(x['Id']) ? 0 : x['Id'],
            ADTLevelName: x['ADT Range Name'],
            ADTLevelDesc: x['ADT Range Description'],
            ADTMin: this.IsEmptyData(x['Minimum ADT Range']) ? 0 : x['Minimum ADT Range'],
            ADTMax: this.IsEmptyData(x['Maximum ADT Range']) ? 0 : x['Maximum ADT Range'],
            Active: x['Active'],
            Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
          });
        }
        if (x['ADT Range Group'] == data['ADT Range Group'] && this.IsEmptyData(x['ADTRangeGroupID'])) {
          configdetailData.push({
            ADTLevelID: this.IsEmptyData(x['Id']) ? 0 : x['Id'],
            ADTLevelName: x['ADT Range Name'],
            ADTLevelDesc: x['ADT Range Description'],
            ADTMin: this.IsEmptyData(x['Minimum ADT Range']) ? 0 : x['Minimum ADT Range'],
            ADTMax: this.IsEmptyData(x['Maximum ADT Range']) ? 0 : x['Maximum ADT Range'],
            Active: x['Active'],
            Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
          });
        }
      })
    }

    let result: any = {
      ADTRangeGroupID: this.IsEmptyData(data['ADTRangeGroupID']) ? 0 : data['ADTRangeGroupID'],
      ADTRangeGroupName: data['ADT Range Group'],
      ADTLevels: configdetailData,
      UserID: '1',
      UpdatedBy: null,
      Active: data['Active'],
      IsUpdated: true,
      Extensions: [{ "name": "UniqueIdentifier", "value": guildid }]
    }
    return result;
  }

  AddBlankRow(worksheet: Worksheet, datajson: any): void {
    worksheet.addRows(datajson);
    worksheet.addRow({
      Id: '', ADTRangeGroupID: '', 'Add/Update': '', 'ADT Range Group': '', 'ADT Range Name': '', 'ADT Range Description': '', 'Minimum ADT Range': '', 'Maximum ADT Range': '', 'Active': ''
    });
    const lastRow: any = worksheet.lastRow?.number
    worksheet.duplicateRow(lastRow, Configuiconstant.DEFAULTBLANKROWCOUNT, true);
  }

  override AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    let exclelist: any = { configurations: confgiList.configurations.find((x: any) => x.sheetname === Configuiconstant.ManageDcomp).list }
    super.AddColumnInSheet(iserror, worksheet, exclelist, sheetname);
  }

  ApplyValidation(worksheet: Worksheet): void {
    worksheet.eachColumnKey((x: Excel.Column) => {
      if (x.key != 'Id') {
        x.protection = { locked: false }
      }
    })
    this.exhelper.addvalidationforactivecolumn(worksheet);
    worksheet.protect('', {});
    worksheet.getColumn(2).hidden = true;
  }
  MapAPIResponse(datajson: any) {
    datajson = this.OrderByName(datajson)
    return this.CustomMap(datajson, (r1: any) => ({
      Id: r1.ADTLevelID,
      ADTRangeGroupID: r1.ADTRangeGroupID,
      'ADT Range Group': r1.ADTRangeGroupName,
      'ADT Range Name': r1.ADTLevelName,
      'ADT Range Description': r1.ADTLevelDesc,
      'Minimum ADT Range': r1.ADTMin,
      'Maximum ADT Range': r1.ADTMax,
      'Active': r1.Active,
      'Add/Update': false
    }));
  }

  private OrderByName(datajson: any[]): any[] {
    return datajson.sort((a: any, b: any) => {
      const nameA = a.ADTLevelName.toUpperCase(); // ignore upper and lowercase
      const nameB = b.ADTLevelName.toUpperCase(); // ignore upper and lowercase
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
