import { RevenueCenterGroup } from './revenue-center-group';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('RevenueCenterGroup', () => {
  it('should create an instance', () => {
    expect(new RevenueCenterGroup()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new RevenueCenterGroup();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.REVENUECENTERGROUPSHEETNAME)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new RevenueCenterGroup();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.REVENUECENTERGROUPSHEETNAME)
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.REVENUECENTERGROUPSHEETNAME });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new RevenueCenterGroup();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new RevenueCenterGroup();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[
      {
        "terminalGroupID": 3,
        "groupName": "Group_A3",
        "propertyId": 3,
        "active": true,
        "corpProp": "A3",
        "terminalDetails": [
            {
                "terminalID": "3",
                "terminalName": "asdeeretertertgfgrg8797894t36456456456456546565498",
                "terminalGroupID": 3
            }
        ]
    } ,
    {
      "terminalGroupID": 45,
      "groupName": "Group_1",
      "propertyId": 5,
      "active": true,
      "corpProp": "A2",
      "terminalDetails": [
          {
              "terminalID": "78",
              "terminalName": "RevCenter1",
              "terminalGroupID": 45
          }
      ]
  }  
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(2);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true,'Group Name': '', 'Property Code': '', 'Revenue Center Name': '',
      'Active': ''
    }];
  }

});


