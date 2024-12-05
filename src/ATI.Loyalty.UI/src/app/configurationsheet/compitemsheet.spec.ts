import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';
import { Compitemsheet } from './compitemsheet';
describe('Compitemsheet', () => {
  it('TestInstanceCreation', () => {
    expect(new Compitemsheet()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new Compitemsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.COMPITEMSHEETNAME)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });
  it('TestApplyValidation', () => {
    let d1 = new Compitemsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.COMPITEMSHEETNAME)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;
    expect(validationmodel.C2.type).toEqual('textLength');
    expect(validationmodel.D2.type).toEqual('textLength');
    expect(validationmodel.I2.type).toEqual('decimal');
    expect(validationmodel.J2.type).toEqual('decimal');
    expect(validationmodel.K2.type).toEqual('list');
  });
  it('TestProcessData', () => {
    let bulkData:any[]=[];
    let filterSecondOrderData:any[]=[];
    let ImportdataProcess: any;
    let bulkRequest: BulkRequest=new BulkRequest();
    let bulkOperationRequest: BulkOperationRequest[] = [];
    bulkRequest.Requests=bulkOperationRequest;
    let datajson:any;
    datajson = [{
      Id: '1', 'Add/Update': true, 'Comp Item': 'Infogenesis', 'Description': 'Infogenesis', 'OutletID': '1', 'Outlet Name':'Anand6',
      'Bucket View': 'Comps,Discretionary Comps', 'CMSCompID': 'X', 'Customer Comp Value': '10.00', 'Internal Comp Value': '10.00',Active:'true'
    }]
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 4, 'SheetName': Configuiconstant.COMPITEMSHEETNAME });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new Compitemsheet();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });


  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new Compitemsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      ID: '1', 'Name': 'Test1','Description':'DCompRange','OutletID':'1',
      'OutletName':'test','BucketViews':[{'BucketViewDisplayName':'test2'}],'CMSCompID':2, 'CustomerValue':1,
      'InternalValue':2,
      'Active': true },
      {
        ID: '2', 'Name': 'Test1','Description':'DCompRange1','OutletID':'2',
        'OutletName':'test','BucketViews':[{'BucketViewDisplayName':'test3'}],'CMSCompID':2, 'CustomerValue':1,
        'InternalValue':2, 'Active': true }    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(2);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Comp Item': 'Infogenesis', 'Description': 'Infogenesis', 'OutletID': '1', 'Outlet Name':'Anand6',
      'AccountId': 'Comps,Discretionary Comps', 'CMSCompID': 'X', 'Customer Comp Value': '10.00', 'Internal Comp Value': '10.00',Active:'true'
    }];
  }

});



