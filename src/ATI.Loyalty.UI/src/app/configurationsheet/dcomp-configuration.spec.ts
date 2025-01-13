import { DcompConfiguration } from './dcomp-configuration';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('DcompConfiguration', () => {
  it('should create an instance', () => {
    expect(new DcompConfiguration()).toBeTruthy();
  });

  
  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new DcompConfiguration();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.DCompConfiguration)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new DcompConfiguration();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.DCompConfiguration)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;    
    expect(validationmodel.E2.type).toEqual('list');
    expect(validationmodel.E2.error).toEqual('Please select valid value from dropdown');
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.DCompConfiguration });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new DcompConfiguration();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new DcompConfiguration();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{"CompParamID":1,"PropertyID":2,"BucketViewID":120,"BucketViewDisplayName":"Discretionary Comp","CorpProp":"B4","CompBasisID":2,"CompBasisDesc":"Trip Days","CompMethodID":1,"CompMethodDesc":"Actual Win","ConsiderQty":10,"BasisQty":10,"Active":true}  
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toBeGreaterThan(0);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Property Code': '', 'Bucket View': '', 'Comp Basis': '',
            'Comp Method': '', 'Consider Qty': '', 'Basis Qty': ''
    }];
  }

});
