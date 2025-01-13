import { Outletsheet } from './outletsheet';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('Outletsheet', () => {
  it('should create an instance', () => {
    expect(new Outletsheet()).toBeTruthy();
  });
  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new Outletsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.OUTLET)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new Outletsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.OUTLET)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;   
    expect(worksheetwithvalidation.sheetProtection.sheet).toEqual(true);      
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.OUTLET });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new Outletsheet();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new Outletsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{"id": 1,
                "propertyID": 3,
                "corpProp": "A3",
                "name": "A3",
                "description": "test Outlet 1",
                "formType": "AWARDREDEEMSLIP",
                "formId": 1000000,
                "outletType": "foodnidhi_test",
                "outletTypeId": 1,
                "autoSettle": false,
                "posid": "8977",
                "printerPath": "test_saurabh",
                "userId": 0,
                "active": true,
                "extensions": []}    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(1);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Outlet Name': '', 'Outlet Description': '', 'POS Id': '', 'Form': '', 'CorpProp': '', 'Active': '','Printer':'',
      'Outlet Type':'','Auto Settle comps':''
    }];
  }
});
