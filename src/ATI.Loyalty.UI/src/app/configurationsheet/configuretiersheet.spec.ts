import { Configuretiersheet } from './configuretiersheet';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('Configuretiersheet', () => {
  it('should create an instance', () => {
    expect(new Configuretiersheet()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new Configuretiersheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGURETIER)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new Configuretiersheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGURETIER)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;
    expect(validationmodel.F2.type).toEqual('list');
    expect(validationmodel.F2.error).toEqual('Please select valid value from dropdown');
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 1, 'SheetName': Configuiconstant.CONFIGURETIER });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new Configuretiersheet();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Tier Name': '', 'Threshold': '', 'Sort Order': '', 'ATI Tier ID': '',
          'Active': '','Auto Promote': '','Auto Demote': '','Visible': '','Invitation Only': '',
          'Display Expiration':'','Print Expiration Date':'','Secondary System Card Level':'','Secondary System Tier Level':'',
          
    }];
  }
});
