import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { GameTypeSheet } from './gametypesheet';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'

describe('GameTypeSheet', () => {
  it('TestInstanceCreation', () => {
    expect(new GameTypeSheet()).toBeTruthy();
  });
  it('TestAddBlankRow', () => {
    let expectedRowCount: number = 103;
    let d1 = new GameTypeSheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson: any;
    let confgiList: any = jsonConfigListData;
    datajson = DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.GAMETYPESHEETNAME)
    d1.AddBlankRow(worksheet, datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });
  it('TestApplyValidation', () => {
    let d1 = new GameTypeSheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson: any;
    let confgiList: any = jsonConfigListData;
    datajson = DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.GAMETYPESHEETNAME)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation: any = worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;
    expect(validationmodel.B2.type).toEqual('list');
  });
  it('TestProcessData', () => {
    let bulkData: any[] = [];
    let filterFirstOrderData: any[] = [];
    let ImportdataProcess: any;
    let bulkRequest: BulkRequest = new BulkRequest();
    let bulkOperationRequest: BulkOperationRequest[] = [];
    bulkRequest.Requests = bulkOperationRequest;
    let datajson: any;
    datajson = DummyData();
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 1, 'SheetName': Configuiconstant.GAMETYPESHEETNAME });
    ImportdataProcess = filterFirstOrderData = bulkData;
    let countdowninstance = new GameTypeSheet();
    countdowninstance.ProcessData(filterFirstOrderData, 0, bulkData, ImportdataProcess, bulkRequest);
    expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  function DummyData(): any {
    return [{
      Id: '1', 'Add/Update': true, 'GameType': 'test', 'GameTypeName': 'test', 'GameTypeDesc': 'test', Active: 'true'
    }];
  }
});
