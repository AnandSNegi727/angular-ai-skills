import { ConfigureDuplicateCriteria } from './configure-duplicate-criteria';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('ConfigureDuplicateCriteria', () => {
  it('should create an instance', () => {
    expect(new ConfigureDuplicateCriteria()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=2;
    let d1 = new ConfigureDuplicateCriteria();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGUREDUPLICATECRITERIA)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new ConfigureDuplicateCriteria();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGUREDUPLICATECRITERIA)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;  
    expect(validationmodel.D2.type).toEqual('list');
    expect(validationmodel.D2.error).toEqual('Please select valid value from dropdown');
  });  

  it('TestProcessData', () => {
    let bulkData:any[]=[];
    let filterSecondOrderData:any[]=[];
    let ImportdataProcess: any;
    let bulkRequest: BulkRequest=new BulkRequest();
    let bulkOperationRequest: BulkOperationRequest[] = [];
    bulkRequest.Requests=bulkOperationRequest;
    let datajson:any;
    let actualdat:any=DummyData()
    datajson =[{ 'Information Available': 'FirstName', 'Duplicate Criteria': true, 'Add/Update': true, 'Id': 1 },
      { 'Information Available': 'FirstName', 'Duplicate Criteria': true, 'Add/Update': false, 'Id': 1 },
      { 'Information Available': 'Gender', 'Duplicate Criteria': true, 'Add/Update': false, 'Id': 1 },
      { 'Information Available': 'Identification', 'Duplicate Criteria': true, 'Add/Update': false, 'Id': 1 },
      { 'Information Available': 'LastName', 'Duplicate Criteria': true, 'Add/Update': false, 'Id': 1 },
      { 'Information Available': 'State', 'Duplicate Criteria': true, 'Add/Update': false, 'Id': 1 },
      { 'Information Available': 'City', 'Duplicate Criteria': true, 'Add/Update': false, 'Id': 1 },
      { 'Information Available': 'Birthday', 'Duplicate Criteria': true, 'Add/Update': false, 'Id': 1 },
      { 'Information Available': 'Archived', 'Duplicate Criteria': true, 'Add/Update': false, 'Id': 1 },
      { 'Information Available': 'Address', 'Duplicate Criteria': true, 'Add/Update': false, 'Id': 1 }

    ]
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.CONFIGUREDUPLICATECRITERIA });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new ConfigureDuplicateCriteria();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new ConfigureDuplicateCriteria();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson={
      "EnrollmentDuplicateCriteriaID": 1,
      "FirstName": true,
      "LastName": true,
      "Birthday": true,
      "Gender": true,
      "City": true,
      "State": true,
      "Address": true,
      "Archived": true,
      "Identification": true,
      "Extensions": []
    }
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(9);
  });

  function DummyData():any
  {
    return [
      {Id: '1', 'Add/Update': true, 'Duplicate Criteria': ''}    
    ];
  }
});
