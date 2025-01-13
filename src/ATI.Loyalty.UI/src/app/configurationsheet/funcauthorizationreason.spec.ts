import { Funcauthorizationreason } from './funcauthorizationreason';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('Funcauthorizationreason', () => {
  it('should create an instance', () => {
    expect(new Funcauthorizationreason()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new Funcauthorizationreason();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.FUNCAUTHREASON)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new Funcauthorizationreason();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.FUNCAUTHREASON)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;  
    expect(validationmodel.B2.type).toEqual('list');
    expect(validationmodel.B2.error).toEqual('Please select valid value from dropdown');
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.FUNCAUTHREASON });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new Funcauthorizationreason();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new Funcauthorizationreason();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{"FuctionId": 60058,
            "FunctionName": "Void Rating",
            "PasswordRequired": true,
            "PlayerPinRequired": false,
            "ReasonRequired": true,
            "CommentRequired": true,
            "PasswordVisible": true,
            "PlayerPinVisible": false,
            "ReasonVisible": true,
            "CommentVisible": true,
            "SecondaryUserAuthorization": false,
            "SecondaryUserAuthorizationVisible": false,
            "IsUpdated": false,
            "IsFunctionAuthorizationUpdateRequired": true,
            "Reasons": [
                {
                    "FunctionName": "Void Rating",
                    "Reason": "System Error",
                    "ReasonID": 135,
                    "Active": true,
                    "IsUpdated": false,
                    "Extensions": []
                },
                {
                    "FunctionName": "Void Rating",
                    "Reason": "Other",
                    "ReasonID": 136,
                    "Active": false,
                    "IsUpdated": false,
                    "Extensions": []
                },
                {
                    "FunctionName": "Void Rating",
                    "Reason": "Test_config",
                    "ReasonID": 267,
                    "Active": true,
                    "IsUpdated": false,
                    "Extensions": []
                },
                {
                    "FunctionName": "Void Rating",
                    "Reason": "nidhi_demo",
                    "ReasonID": 269,
                    "Active": true,
                    "IsUpdated": false,
                    "Extensions": []
                },
                {
                    "FunctionName": "Void Rating",
                    "Reason": "nidhi_demo1",
                    "ReasonID": 270,
                    "Active": true,
                    "IsUpdated": false,
                    "Extensions": []
                },
                {
                    "FunctionName": "Void Rating",
                    "Reason": "nidhi_demo2",
                    "ReasonID": 271,
                    "Active": true,
                    "IsUpdated": false,
                    "Extensions": []
                },
                {
                    "FunctionName": "Void Rating",
                    "Reason": "nidhi_demo3",
                    "ReasonID": 272,
                    "Active": true,
                    "IsUpdated": false,
                    "Extensions": []
                },
                {
                    "FunctionName": "Void Rating",
                    "Reason": "nidhi_demo4",
                    "ReasonID": 273,
                    "Active": true,
                    "IsUpdated": false,
                    "Extensions": []
                },
                {
                    "FunctionName": "Void Rating",
                    "Reason": "nidhi_demo5",
                    "ReasonID": 274,
                    "Active": true,
                    "IsUpdated": false,
                    "Extensions": []
                },
                {
                    "FunctionName": "Void Rating",
                    "Reason": "nidhi",
                    "ReasonID": 275,
                    "Active": true,
                    "IsUpdated": false,
                    "Extensions": []
                },
                {
                    "FunctionName": "Void Rating",
                    "Reason": "nidhi_demo_live",
                    "ReasonID": 288,
                    "Active": true,
                    "IsUpdated": false,
                    "Extensions": []
                },
                {
                    "FunctionName": "Void Rating",
                    "Reason": "priya_test",
                    "ReasonID": 475,
                    "Active": true,
                    "IsUpdated": false,
                    "Extensions": []
                }
            ],
            "Extensions": [] }    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(12);
  });
  
  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Function Name': '', 'Reason': '', 'Active': ''
    }];
  }

});
