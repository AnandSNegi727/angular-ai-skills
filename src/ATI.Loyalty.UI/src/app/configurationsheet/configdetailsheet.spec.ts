import { Configdetailsheet } from './configdetailsheet';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('Configdetailsheet', () => {
  it('TestInstanceCreation', () => {
    expect(new Configdetailsheet()).toBeTruthy();
  });
  it('TestAddBlankRow', () => {
    let expectedRowCount: number = 103;
    let d1 = new Configdetailsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson: any;
    let confgiList: any = jsonConfigListData;
    datajson = DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGDETAIL)
    d1.AddBlankRow(worksheet, datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });
  it('TestApplyValidation', () => {
    let d1 = new Configdetailsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson: any;
    let confgiList: any = jsonConfigListData;
    datajson = DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGDETAIL)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation: any = worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;
    expect(validationmodel.E2.type).toEqual('textLength');
    expect(validationmodel.F2.type).toEqual('textLength');
    expect(validationmodel.G2.type).toEqual('textLength');
    expect(validationmodel.H2.type).toEqual('textLength');
    expect(validationmodel.I2.type).toEqual('textLength');
    expect(validationmodel.J2.type).toEqual('textLength');
  });
  it('TestProcessData', () => {
    let bulkData: any[] = [];
    let filterSecondOrderData: any[] = [];
    let ImportdataProcess: any;
    let bulkRequest: BulkRequest = new BulkRequest();
    let bulkOperationRequest: BulkOperationRequest[] = [];
    bulkRequest.Requests = bulkOperationRequest;
    let datajson: any;
    datajson = DummyData();
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.CONFIGDETAIL });
    ImportdataProcess = filterSecondOrderData = bulkData;
    let countdowninstance = new Configdetailsheet();
    countdowninstance.ProcessData(filterSecondOrderData, 0, bulkData, ImportdataProcess, bulkRequest);
    expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  function DummyData(): any {
    return [{
      Id: '1', 'ConfigId': '5', 'Add/Update': true, 'ConfigCode': 'AuthPassword', 'ConfigValue1': 'xps card printer', 'ConfigValue2': '1',
      'ConfigValue3': 'test1', 'ConfigValue4': 'test2', 'ConfigValue5': '745', 'ConfigValue6': '2221'
    }];
  }
});
