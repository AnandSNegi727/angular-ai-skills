import { Countdownsheet } from './countdownsheet';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';
describe('Countdownsheet', () => {
  it('TestInstanceCreation', () => {
    expect(new Countdownsheet()).toBeTruthy();
  });
  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1=new Countdownsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false,worksheet,confgiList,Configuiconstant.COUNTDOWNSHEETNAME)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });
  it('TestApplyValidation', () => {
    let d1=new Countdownsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false,worksheet,confgiList,Configuiconstant.COUNTDOWNSHEETNAME)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel:any=worksheetwithvalidation.dataValidations.model;
    expect(validationmodel.B2.type).toEqual('list');
  });
  it('TestProcessData', () => {
    let bulkData:any[]=[];
    let filterSecondOrderData:any[]=[];
    let ImportdataProcess: any;
    let bulkRequest: BulkRequest=new BulkRequest();
    let bulkOperationRequest: BulkOperationRequest[] = [];
    bulkRequest.Requests=bulkOperationRequest;
    let datajson:any;
    datajson=DummyData();
    bulkData.push({'Data':datajson,'DataCount':1,'Order':2,'SheetName':Configuiconstant.COUNTDOWNSHEETNAME});
    ImportdataProcess=filterSecondOrderData=bulkData;
    let countdowninstance=new Countdownsheet();
    countdowninstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'PropertyCode': 'PS', 'Tier': 'Copper', 'Game Type': 'BG',
      'Subgame Type': 'PL','Meter Denom': '1','Subgame Denom': '2','Coin In': '3','Balance Earned': '4',
      'AccountId':'Comps',Active:'true'
    }];
  }

});



