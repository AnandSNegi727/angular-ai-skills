import { Playertransactionlimits } from './playertransactionlimits';

import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('Playertransactionlimits', () => {
  it('should create an instance', () => {
    expect(new Playertransactionlimits()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new Playertransactionlimits();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.PLAYERTRANSACTIONLIMITS)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new Playertransactionlimits();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.PLAYERTRANSACTIONLIMITS)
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 4, 'SheetName': Configuiconstant.PLAYERTRANSACTIONLIMITS });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new Playertransactionlimits();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new Playertransactionlimits();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      "CompLimitsList": [
                {
                    "BucketViewID": 0,
                    "XmlName": "Comps",
                    "LimitsPerTransaction": 6666,
                    "LimitsPerUser": 666,
                    "MaxNegativeLimits": 6666,
                    "LimitsPerGuest": 6666,
                    "OverrideLimitsPerTransaction": true,
                    "OverrideLimitsPerUser": true,
                    "OverrideMaxNegativeLimits": true,
                    "OverrideLimitsPerGuest": true,
                    "AuthorizedOutlets": [
                        {
                            "BucketViewID": 0,
                            "OutletID": 0,
                            "OutletName": "pri123_Out1"
                        },
                        {
                            "BucketViewID": 0,
                            "OutletID": 0,
                            "OutletName": "AutomationOutlet2"
                        },
                        {
                            "BucketViewID": 0,
                            "OutletID": 0,
                            "OutletName": "InfogensisOutlet"
                        },
                        {
                            "BucketViewID": 0,
                            "OutletID": 0,
                            "OutletName": "Sah1001GenericCompLOC"
                        }
                    ],
                    "BucketViewDisplayName": "Comp Dollars"
                  }      ]
                
     }    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(1);
  });


  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'AD User Group': '', 'Account Id': '', 'Maximum Limit Per Transaction': '',
            'Per Transaction Override': '', 'Maximum Limit Per User Per Gaming Day': '', 'Per User Per Gaming Day Override': '',
            'Maximum Limit Per Guest Per Gaming Day': '', 'Per Guest Per Gaming Day Override': '', 'Maximum Limit For Negative Comp Issuance': '',
            'Maximum Negative Comp Balance Override': '', 'Authorized Outlets': ''
    }];
  }

});
