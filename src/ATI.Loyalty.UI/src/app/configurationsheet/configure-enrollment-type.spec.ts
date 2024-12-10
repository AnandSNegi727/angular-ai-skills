import { ConfigureEnrolmentType } from './configure-enrollment-type';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('ConfigureEnrollmentType', () => {
  it('should create an instance', () => {
    expect(new ConfigureEnrolmentType()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new ConfigureEnrolmentType();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGUREENROLLMENTTYPE)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new ConfigureEnrolmentType();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGUREENROLLMENTTYPE)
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 1, 'SheetName': Configuiconstant.ADTRANGENAMESHEETNAME });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new ConfigureEnrolmentType();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new ConfigureEnrolmentType();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      "EnrollmentTypeId": 1,
      "EnrollmentTypeName": "OLEnrollType001",
      "IsEnrollmentDefault": false,
      "AccountTypeMasterId": 1,
      "AccountTypeMasterName": "Standard",
      "Properties": [
          {
              "PropertyID": 3,
              "CorpProp": "A3"
          }
      ],
      "EnrollmentAttributes": [
          {
              "TypeCriteriaID": 1,
              "TypeFieldID": 1,
              "FieldName": "Player Identity 1",
              "FieldValue": 0
          },
          {
              "TypeCriteriaID": 2,
              "TypeFieldID": 2,
              "FieldName": "Player Identity 2",
              "FieldValue": 2
          },
          {
              "TypeCriteriaID": 3,
              "TypeFieldID": 3,
              "FieldName": "Gender",
              "FieldValue": 1
          },
          {
              "TypeCriteriaID": 4,
              "TypeFieldID": 4,
              "FieldName": "Identification",
              "FieldValue": 1
          },
          {
              "TypeCriteriaID": 5,
              "TypeFieldID": 5,
              "FieldName": "Address",
              "FieldValue": 1
          },
          {
              "TypeCriteriaID": 6,
              "TypeFieldID": 6,
              "FieldName": "Telephone",
              "FieldValue": 1
          },
          {
              "TypeCriteriaID": 7,
              "TypeFieldID": 7,
              "FieldName": "Email address",
              "FieldValue": 1
          },
          {
              "TypeCriteriaID": 8,
              "TypeFieldID": 8,
              "FieldName": "Social Network",
              "FieldValue": 1
          },
          {
              "TypeCriteriaID": 9,
              "TypeFieldID": 9,
              "FieldName": "SMS",
              "FieldValue": 1
          },
          {
              "TypeCriteriaID": 10,
              "TypeFieldID": 10,
              "FieldName": "PIN",
              "FieldValue": 1
          },
          {
              "TypeCriteriaID": 11,
              "TypeFieldID": 11,
              "FieldName": "SSN",
              "FieldValue": 1
          },
          {
              "TypeCriteriaID": 12,
              "TypeFieldID": 12,
              "FieldName": "Occupation",
              "FieldValue": 1
          },
          {
              "TypeCriteriaID": 13,
              "TypeFieldID": 13,
              "FieldName": "Enrollment Property",
              "FieldValue": 1
          }
      ],
      "Extensions": []
  },
  {
      "EnrollmentTypeId": 2,
      "EnrollmentTypeName": "Credit",
      "IsEnrollmentDefault": false,
      "AccountTypeMasterId": 3,
      "AccountTypeMasterName": "Credit",
      "Properties": [
          {
              "PropertyID": 1,
              "CorpProp": "E4"
          },
          {
              "PropertyID": 3,
              "CorpProp": "A3"
          },
          {
              "PropertyID": 5,
              "CorpProp": "A2"
          },
          {
              "PropertyID": 10,
              "CorpProp": "A7"
          },
          {
              "PropertyID": 130,
              "CorpProp": "B1"
          },
          {
              "PropertyID": 131,
              "CorpProp": "PT"
          },
          {
              "PropertyID": 132,
              "CorpProp": "tr"
          },
          {
              "PropertyID": 133,
              "CorpProp": "dd"
          },
          {
              "PropertyID": 135,
              "CorpProp": "OP"
          },
          {
              "PropertyID": 136,
              "CorpProp": "Z4"
          }
      ],
      "EnrollmentAttributes": [],
      "Extensions": []
  },
       
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(2);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Enrollment Name': '', 'CorpProps': '', 'Account Type': '', 'Default': '', 'Player Identity 1': '', 'Player Identity 2': '', 'Gender': '',
      'Occupation': '', 'Identification': '', 'Address': '', 'Telephone': '', 'Email address': '', 'Social Network': '', 'SMS': '', 'PIN': '', 'SSN': '', 'Enrollment Property': ''
    }];
  }

});
