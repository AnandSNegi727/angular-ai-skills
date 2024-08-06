import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { PromoExpirationRule } from './promoexpirationrule';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'

describe('PromoExpirationRule', () => {
  it('TestInstanceCreation', () => {
    expect(new PromoExpirationRule()).toBeTruthy();
  });
  it('TestAddBlankRow', () => {
    let expectedRowCount: number = 103;
    let d1 = new PromoExpirationRule();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson: any;
    let confgiList: any = jsonConfigListData;
    datajson = DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.PROMOEXPIRATIONRULESHEETNAME)
    d1.AddBlankRow(worksheet, datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });
  it('TestApplyValidation', () => {
    let d1 = new PromoExpirationRule();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson: any;
    let confgiList: any = jsonConfigListData;
    datajson = DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.PROMOEXPIRATIONRULESHEETNAME)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation: any = worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;
    expect(validationmodel.E2.type).toEqual('list');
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 1, 'SheetName': Configuiconstant.PROMOEXPIRATIONRULESHEETNAME });
    ImportdataProcess = filterFirstOrderData = bulkData;
    let promoexpirationruleinstance = new PromoExpirationRule();
    promoexpirationruleinstance.ProcessData(filterFirstOrderData, 0, bulkData, ImportdataProcess, bulkRequest);
    expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  function DummyData(): any {
    return [{
      Id: '1', 'Add/Update': true, 'Expiration Method Name': 'test', 'Gaming Days': 0, 'No Expiration':true
    }];
  }
});
