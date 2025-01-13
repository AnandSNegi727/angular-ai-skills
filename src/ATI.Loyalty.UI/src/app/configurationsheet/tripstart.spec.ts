import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { TripStart } from './tripstart';
import { TripType } from './triptype';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'

describe('TripStart', () => {
  it('TestInstanceCreation', () => {
    expect(new TripStart()).toBeTruthy();
  });
  it('TestAddBlankRow', () => {
    let expectedRowCount: number = 103;
    let d1 = new TripStart();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson: any;
    let confgiList: any = jsonConfigListData;
    datajson = DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.TRIPSTARTSHEETNAME)
    d1.AddBlankRow(worksheet, datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });
  it('TestApplyValidation', () => {
    let d1 = new TripStart();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson: any;
    let confgiList: any = jsonConfigListData;
    datajson = DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.TRIPSTARTSHEETNAME)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation: any = worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;
    expect(validationmodel.C2.type).toEqual('textLength');
    expect(validationmodel.D2.type).toEqual('textLength');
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.TRIPSTARTSHEETNAME });
    ImportdataProcess = filterSecondOrderData = bulkData;
    let tripstartinstance = new TripStart();
    tripstartinstance.ProcessData(filterSecondOrderData, 0, bulkData, ImportdataProcess, bulkRequest);
    expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('TestMapAPIResponse', () => {
    let apiData = DummyData();
    let tripstart: TripStart;
    tripstart=new TripStart();
    let mappedData = tripstart.MapAPIResponse(apiData);
    expect(mappedData.length).toBeGreaterThan(0);
  });

  function DummyData(): any {
    return [{
      Id: '1', 'Add/Update': true, 'Trip Name': 'test', 'Trip Type': 'test', 'Trip Events':'a1,b1'
    }];
  }
});
