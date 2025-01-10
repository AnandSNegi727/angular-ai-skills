import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';
import { AdjustmentLimitByBucketType } from './adjustment-limit-by-bucket-type';

describe('AdjustmentLimitByBucketType', () => {
  it('should create an instance', () => {
    expect(new AdjustmentLimitByBucketType()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new AdjustmentLimitByBucketType();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.ADJUSTMENTLIMITBYBUCKETTYPE)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new AdjustmentLimitByBucketType();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.ADJUSTMENTLIMITBYBUCKETTYPE)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;
    expect(validationmodel.E2.type).toEqual('decimal');
    expect(validationmodel.E2.error).toEqual('Maximum adjustment is invalid');

  });

  it('TestProcessData', () => {
    let bulkData:any[]=[];
    let filterSecondOrderData:any[]=[];
    let ImportdataProcess: any;
    let bulkRequest: BulkRequest=new BulkRequest();
    let bulkOperationRequest: BulkOperationRequest[] = [];
    bulkRequest.Requests=bulkOperationRequest;
    let datajson:any;
    datajson = DummyData();
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.ADJUSTMENTLIMITBYBUCKETTYPE });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new AdjustmentLimitByBucketType();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });


  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'AD User Group':'', 'Bucket View': '', 'Maximum adjustment': ''
    }];
  }

});
