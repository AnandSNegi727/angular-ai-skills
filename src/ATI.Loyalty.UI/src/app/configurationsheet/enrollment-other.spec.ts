import { EnrollmentOther } from './enrollment-other';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('EnrollmentOther', () => {
  it('should create an instance', () => {
    expect(new EnrollmentOther()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=10;
    let d1 = new EnrollmentOther();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGUREENROLLMENTOTHER)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new EnrollmentOther();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGUREENROLLMENTOTHER)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model; 
    expect(validationmodel.B11.type).toEqual('list');
    expect(validationmodel.B11.error).toEqual('Invalid value');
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.CONFIGUREENROLLMENTOTHER });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new EnrollmentOther();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new EnrollmentOther();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{"EnrollmentOtherCriteriaID": 1,
            "EnableContactPreference": false,
            "EnablePrintCard": false,
            "PromptDefault": true,
            "DefaultCount": 2,
            "PromptUserDefined": false,
            "DisplaySSN": false,
            "EnableDuplicateCheck": false,
            "DisablePOBox": false,
            "DefaultEnrollmentCountry": null,
            "EnableTempAddress": true,
            "MinEnrollmentAge": 18,
            "ExceptionCount": 0,
            "POBox": "Other,Home,Work",
            "CreatedBy": "Install",
            "DefaultOptIn": false,
            "MaxActiveCards": 4,
            "MaxActiveCardsNoLimit": false,
            "MenuId": 0,
            "UserId": 0,
            "enrollmentException": [],
            "IsConfigUI": false,
            "Extensions": [] }    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(9);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Enrollment Configuration': '', 'Value': '', 'OldValue': ''
       , 'Active': ''       
    },
    {
      Id: '1', 'Add/Update': true, 'Enrollment Configuration': '', 'Value': '', 'OldValue': ''
       , 'Active': ''       
    }
    ,{
      Id: '1', 'Add/Update': true, 'Enrollment Configuration': '', 'Value': '', 'OldValue': ''
       , 'Active': ''       
    },
    {
      Id: '1', 'Add/Update': true, 'Enrollment Configuration': '', 'Value': '', 'OldValue': ''
       , 'Active': ''       
    },
    {
      Id: '1', 'Add/Update': true, 'Enrollment Configuration': '', 'Value': '', 'OldValue': ''
       , 'Active': ''       
    },
    {
      Id: '1', 'Add/Update': '', 'Enrollment Configuration': '', 'Value': '', 'OldValue': ''
       , 'Active': ''       
    },
    {
      Id: '1', 'Add/Update': true, 'Enrollment Configuration': '', 'Value': '', 'OldValue': ''
       , 'Active': ''       
    },
    {
      Id: '1', 'Add/Update': true, 'Enrollment Configuration': '', 'Value': '', 'OldValue': ''
       , 'Active': ''       
    },
    {
      Id: '1', 'Add/Update': '', 'Enrollment Configuration': '', 'Value': '', 'OldValue': ''
       , 'Active': ''       
    }
  ];
  }

});
