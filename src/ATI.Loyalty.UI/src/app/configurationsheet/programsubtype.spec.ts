import { Programsubtype } from './programsubtype';

import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('Programsubtype', () => {
  it('should create an instance', () => {
    expect(new Programsubtype()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new Programsubtype();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.PROGRAMSUBTYPESHEETNAME)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });


  it('TestApplyValidation', () => {
    let d1 = new Programsubtype();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.PROGRAMSUBTYPESHEETNAME)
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.PROGRAMSUBTYPESHEETNAME });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new Programsubtype();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new Programsubtype();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      id: '1', 'name': 'test1','active':'1','programName':'DcompADTRange',
 },
      {
        id: '2', 'name': 'test2','active':'0','programName':'DcompADTRange1',
        }    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(2);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Name': '', 'Program Name': '','Active': ''
    }];
  }

});
