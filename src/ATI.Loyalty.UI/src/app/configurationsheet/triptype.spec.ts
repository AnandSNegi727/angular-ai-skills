import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { TripType } from './triptype';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'

describe('TripType', () => {
  it('TestInstanceCreation', () => {
    expect(new TripType()).toBeTruthy();
  });
  it('TestAddBlankRow', () => {
    let expectedRowCount: number = 103;
    let d1 = new TripType();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson: any;
    let confgiList: any = jsonConfigListData;
    datajson = DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.TRIPTYPESHEETNAME)
    d1.AddBlankRow(worksheet, datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });
  it('TestApplyValidation', () => {
    let d1 = new TripType();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson: any;
    let confgiList: any = jsonConfigListData;
    datajson = DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.TRIPTYPESHEETNAME)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation: any = worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;
    expect(validationmodel.C2.type).toEqual('textLength');
    expect(validationmodel.D2.type).toEqual('textLength');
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 1, 'SheetName': Configuiconstant.TRIPTYPESHEETNAME });
    ImportdataProcess = filterFirstOrderData = bulkData;
    let triptypeinstance = new TripType();
    triptypeinstance.ProcessData(filterFirstOrderData, 0, bulkData, ImportdataProcess, bulkRequest);
    expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new TripType();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      "ID": 1,
      "Name": "Default",
      "Description": "Default",
      "CreatedBy": "Install",
      "UpdatedBy": null,
      "CreatedDate": "2023-06-01T01:04:15.417",
      "UpdatedDate": "0001-01-01T00:00:00",
      "Extensions": []
  },
  {
      "ID": 2,
      "Name": "Local",
      "Description": "Local",
      "CreatedBy": "oladmin",
      "UpdatedBy": null,
      "CreatedDate": "2023-09-12T06:14:09.863",
      "UpdatedDate": "0001-01-01T00:00:00",
      "Extensions": []
  } 
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(2);
  });

  function DummyData(): any {
    return [{
      Id: '1', 'Add/Update': true, 'Trip Type': 'test', 'Trip Description': 'test'
    }];
  }
});
