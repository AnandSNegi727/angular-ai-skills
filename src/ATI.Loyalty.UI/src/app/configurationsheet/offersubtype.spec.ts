import { Offersubtype } from './offersubtype';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('Offersubtype', () => {
  it('should create an instance', () => {
    expect(new Offersubtype()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new Offersubtype();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.OFFERSUBTYPESHEETNAME)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new Offersubtype();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.OFFERSUBTYPESHEETNAME)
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 2, 'SheetName': Configuiconstant.OFFERSUBTYPESHEETNAME });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new Offersubtype();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new Offersubtype();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      "id": 1,
      "offerTypeID": 12,
      "offerSubTypeName": "OfferSubType",
      "offerSubTypeCode": "O",
      "offerTypeName": "Promo",
      "active": false,
      "extensions": null
  },
  {
      "id": 2,
      "offerTypeID": 8,
      "offerSubTypeName": "ElectronicsSubType",
      "offerSubTypeCode": "E",
      "offerTypeName": "Electronics",
      "active": true,
      "extensions": null
  },
  {
      "id": 3,
      "offerTypeID": 13,
      "offerSubTypeName": "food",
      "offerSubTypeCode": "d",
      "offerTypeName": "Bonusing",
      "active": false,
      "extensions": null
  }   
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(3);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'Name': '', 'Code': '', 'OfferTypeName': '', 'Active': ''
    }];
  }

});
