
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';
import { AdtRangeName } from './adtrangename';

describe('AdtRangeName', () => {
  it('should create an instance', () => {
    expect(new AdtRangeName()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new AdtRangeName();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.ADTRANGENAMESHEETNAME)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new AdtRangeName();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.ADTRANGENAMESHEETNAME)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;    
    expect(validationmodel.I2.type).toEqual('list');
    expect(validationmodel.I2.error).toEqual('Please select valid value from dropdown');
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
      Id: '1',ADTRangeGroupID:'1', 'Add/Update': true, 'ADT Range Group': '', 'ADT Range Name': '', 'ADT Range Description': '', 'Minimum ADT Range': '', 'Maximum ADT Range': '', 'Active': ''
    },
    {
      Id: '1',ADTRangeGroupID:'', 'Add/Update': true, 'ADT Range Group': '', 'ADT Range Name': '', 'ADT Range Description': '', 'Minimum ADT Range': '', 'Maximum ADT Range': '', 'Active': ''
    }];
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.ADTRANGENAMESHEETNAME });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new AdtRangeName();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new AdtRangeName();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      ADTLevelID: '1', 'ADTRangeGroupID': '1','ADTRangeGroupName':'DCompRange','ADTLevelName':'DcompADTRange',
      'ADTLevelDesc':'test','ADTMin':1,'ADTMax':2, 'Active': true },
      {
        ADTLevelID: '2', 'ADTRangeGroupID': '1','ADTRangeGroupName':'DCompRange1','ADTLevelName':'DcompADTRange1',
        'ADTLevelDesc':'test1','ADTMin':1,'ADTMax':2, 'Active': true }    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(2);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'ADT Range Group': '', 'ADT Range Name': '', 'ADT Range Description': '', 'Minimum ADT Range': '', 'Maximum ADT Range': '', 'Active': ''
    }];
  }
});
