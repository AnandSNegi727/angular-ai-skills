import { ManageTripDefinition } from './manage-trip-definition';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('ManageTripDefinition', () => {
  it('should create an instance', () => {
    expect(new ManageTripDefinition()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new ManageTripDefinition();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.TRIP)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new ManageTripDefinition();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.TRIP)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;  
    expect(validationmodel.J2.type).toEqual('list');
    expect(validationmodel.J2.error).toEqual('Please select valid value from dropdown');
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.TRIP });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new ManageTripDefinition();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new ManageTripDefinition();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      "ID": 1,
            "Name": "Local1",
            "Description": "Local@#",
            "TripTypeMasterID": 2,
            "MaxDays": 1,
            "InactivityDays": 1,
            "SortOrder": 1,
            "Active": true,
            "UseGamingDate": false,
            "PropertyGroups": [
                {
                    "ID": 0,
                    "Name": "GroupSah",
                    "Description": null,
                    "CreatedBy": null,
                    "UpdatedBy": null,
                    "CreatedDate": "0001-01-01T00:00:00",
                    "UpdatedDate": "0001-01-01T00:00:00",
                    "PropertyGroupsProperties": null,
                    "Active": false,
                    "TransactionPropertyGroupID": 0,
                    "IsDefault": false,
                    "TripTypeID": 1,
                    "IsAutoConfig": false,
                    "Extensions": []
                }] }    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(1);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Trip Name': '', 'Trip Description': '', 'Trip Type': '','Max # of days':'','Inactivity Days':'','Sort Order':'','Property Group':'',
      'Active': ''
    }];
  }
});
