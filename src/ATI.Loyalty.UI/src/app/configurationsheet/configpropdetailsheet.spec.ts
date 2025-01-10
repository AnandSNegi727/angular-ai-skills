import { Configpropdetailsheet } from './configpropdetailsheet';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('Configpropdetailsheet', () => {
  it('should create an instance', () => {
    expect(new Configpropdetailsheet()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new Configpropdetailsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGPROPDETAIL)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new Configpropdetailsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGPROPDETAIL)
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.CONFIGPROPDETAIL });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new Configpropdetailsheet();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new Configpropdetailsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{"Config": {
                "CacheId": null,
                "ConfigID": 103,
                "ConfigCode": "GamingDayStartTime",
                "ConfigDescription": "Gaming Day Start time",
                "ConfigValue1": "13:00",
                "ConfigValue2": null,
                "GroupFlag": false,
                "GroupDictionary": null
            },
            "ConfigDetails": [],
            "ConfigPropDetails": [
                {
                    "CacheId": null,
                    "ConfigPropDetailID": 11,
                    "ConfigID": 103,
                    "ConfigCode": null,
                    "PropertyID": 1,
                    "CorpProp": "E4",
                    "ActiveFlag": true,
                    "ConfigValue1": "13",
                    "ConfigValue2": null,
                    "ConfigValue3": "Y",
                    "ConfigValue4": null,
                    "ConfigValue5": null,
                    "ConfigValue6": null,
                    "Extensions": []
                }
            ],
            "Extensions": [] }    
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(1);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, ConfigCode: '', CorpProp: '', ActiveFlag: '',
      ConfigValue1: '', ConfigValue2: '', ConfigValue3: '',
      ConfigValue4: '', ConfigValue5: '', ConfigValue6: ''
    }];
  }
});
