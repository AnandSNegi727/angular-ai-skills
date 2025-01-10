import { Outlettypesheet } from './outlettypesheet';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('Outlettypesheet', () => {
  it('should create an instance', () => {
    expect(new Outlettypesheet()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new Outlettypesheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.OUTLETTYPE)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new Outlettypesheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.OUTLETTYPE)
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.OUTLETTYPE });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new Outlettypesheet();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });
  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new Outlettypesheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      "OutletTypeId": 260,
      "OutletType": "1 Aug 33711",
      "OutletTypeDesc": "Description1",
      "CreatedBy": null,
      "UpdatedBy": null,
      "Active": false,
      "External": true,
      "Freeplay": true,
      "Extensions": [] }    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(1);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Outlet Type': '', 'Description': '', 'External': '', 'Freeplay': ''
    }];
  }
});
