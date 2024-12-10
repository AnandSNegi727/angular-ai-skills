import { EnrollmentDefault } from './enrollment-default';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('EnrollmentDefault', () => {
  it('should create an instance', () => {
    expect(new EnrollmentDefault()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=303;
    let d1 = new EnrollmentDefault();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.ENROLLMENTDEFAULT)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new EnrollmentDefault();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.ENROLLMENTDEFAULT)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;    
    expect(validationmodel.D2.type).toEqual('list');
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.ENROLLMENTDEFAULT });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new EnrollmentDefault();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new EnrollmentDefault();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      EnrollmentDefaultKey: 'AccountType', 'EnrollmentDefaultChoiceValue': 'test'
      , 'Active': true },
      {
        EnrollmentDefaultKey: 'IdentificationType', 'EnrollmentDefaultChoiceValue': 'test'
        , 'Active': true }  ,
        {
          EnrollmentDefaultKey: 'AddressType', 'EnrollmentDefaultChoiceValue': 'test'
          , 'Active': true }  ,
          {
            EnrollmentDefaultKey: 'CountryType', 'EnrollmentDefaultChoiceValue': 'test'
            , 'Active': true }  ,
            {
              EnrollmentDefaultKey: 'EmailType', 'EnrollmentDefaultChoiceValue': 'test'
              , 'Active': true }  ,
              {
                EnrollmentDefaultKey: 'SMSType', 'EnrollmentDefaultChoiceValue': 'test'
                , 'Active': true }    ,
                {
                  EnrollmentDefaultKey: 'SocialNetworkType', 'EnrollmentDefaultChoiceValue': 'test'
                  , 'Active': true }   ,
                  {
                    EnrollmentDefaultKey: 'TelephoneType', 'EnrollmentDefaultChoiceValue': 'test'
                    , 'Active': true }   ,
                
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(8);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Configure Enrollment Defaults': '', 'Value': '', Active: '', Country: ''
    }];
  }
});
