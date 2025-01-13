import { Rewardrule } from './rewardrule';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('Rewardrule', () => {
  it('should create an instance', () => {
    expect(new Rewardrule()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new Rewardrule();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.REWARDRULE)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new Rewardrule();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.REWARDRULE)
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
    datajson = [{
      Id: '1', 'Add/Update': true, 'Rule Name': '', 'Rule Description': '', 'Status': 'In Development', 'FromDate': '', 'ToDate': '', 'Pre Action': '', 
      'Rule': '', 'Post Action': '', 'CombinableFlag': '', 'BaseRule': '', 'SortOrder': ''
    },
    {
      Id: '2', 'Add/Update': true, 'Rule Name': '', 'Rule Description': '', 'Status': 'Awaiting Approval', 'FromDate': '', 'ToDate': '', 'Pre Action': '', 
      'Rule': '', 'Post Action': '', 'CombinableFlag': '', 'BaseRule': '', 'SortOrder': ''
    },
    {
      Id: '2', 'Add/Update': true, 'Rule Name': '', 'Rule Description': '', 'Status': 'Pending', 'FromDate': '', 'ToDate': '', 'Pre Action': '', 
      'Rule': '', 'Post Action': '', 'CombinableFlag': '', 'BaseRule': '', 'SortOrder': ''
    }
 
  ];
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.REWARDRULE });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new Rewardrule();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new Rewardrule();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{"RuleID": 10000059,
            "RuleName": "Sample Rule - Bucket Earning - Time Played",
            "RuleDescription": "Bucket Earnings Given for Property ID = 1 and Poker Rating based on the Time Played",
            "ViewableFlag": true,
            "EditableFlag": true,
            "ActiveFlag": false,
            "PreAction": "",
            "PostAction": "@BucketViewID=[BucketViewID];@BucketAmount=((@TimePlayed/60)*1000);EXECUTE AddPlayerBucketValue;",
            "ActivationDate": "01/01/2000",
            "DeactivationDate": "01/01/2900",
            "CombinableFlag": true,
            "RuleString": "@Property=1 AND @RatingTypeID=6 AND @TableGameType=\"PK\"",
            "BaseRule": true,
            "SortOrder": 10,
            "Status": "InDevelopment",
            "CreatedBy": "Install",
            "UpdatedBy": null,
            "IsAutoConfig": false,
            "Extensions": [] } ,
            {"RuleID": 10000057,
            "RuleName": "Priyanka123_update",
            "RuleDescription": "Priyanka123_update",
            "ViewableFlag": true,
            "EditableFlag": false,
            "ActiveFlag": false,
            "PreAction": "",
            "PostAction": "",
            "ActivationDate": "01/01/2026",
            "DeactivationDate": "01/01/2029",
            "CombinableFlag": true,
            "RuleString": "@Property=1 AND @RatingTypeID=9 AND @TotalAmountSpent > 0 AND (@RetailAmount/@TotalAmountSpent)<.4",
            "BaseRule": true,
            "SortOrder": 50,
            "Status": "PendingApproval",
            "CreatedBy": "oladmin",
            "UpdatedBy": null,
            "IsAutoConfig": false,
            "Extensions": []}   ,
            { "RuleID": 10000047,
              "RuleName": "RR_parul_test new",
              "RuleDescription": "test",
              "ViewableFlag": false,
              "EditableFlag": false,
              "ActiveFlag": false,
              "PreAction": "",
              "PostAction": "",
              "ActivationDate": "07/11/2024",
              "DeactivationDate": "07/13/2024",
              "CombinableFlag": false,
              "RuleString": "",
              "BaseRule": true,
              "SortOrder": 20,
              "Status": "Inactive",
              "CreatedBy": null,
              "UpdatedBy": null,
              "IsAutoConfig": false,
              "Extensions": []},

    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(3);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Rule Name': '', 'Rule Description': '', 'Status': '', 'FromDate': '', 'ToDate': '', 'Pre Action': '', 
      'Rule': '', 'Post Action': '', 'CombinableFlag': '', 'BaseRule': '', 'SortOrder': ''
    }];
  }

});
