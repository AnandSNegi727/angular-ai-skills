import { Propertysheet } from './propertysheet';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('Propertysheet', () => {
  it('should create an instance', () => {
    expect(new Propertysheet()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new Propertysheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.PROPERTY)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });


  it('TestApplyValidation', () => {
    let d1 = new Propertysheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.PROPERTY)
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
    bulkData.push({ 'Data': datajson, 'DataCount': 1, 'Order': 1, 'SheetName': Configuiconstant.PROPERTY });
    ImportdataProcess=filterSecondOrderData=bulkData;
    let compiteminstance = new Propertysheet();
    compiteminstance.ProcessData(filterSecondOrderData,0,bulkData,ImportdataProcess,bulkRequest);
     expect(bulkRequest.Requests.length).toBeGreaterThan(0);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, Name: '', Description: '', 'Active': '', Region: '', Zipcode: '', 'Prop Code': '', 'Corp Prop ID': '', 'Corp Prop Message': '', 'Timezone': '', Offset: '', 'Comps Exchange Level': '',
      'Casino Code': '', 'Parent Property Name': '', 'Child Property': '', 'Calc Comps': '', 'Calc Points': '', 'Calc Tier Points': '', 'Non Casino': '', 'Include Free Play': '', 'Comps on DAP': '',
      'Comp Exchange Foreign Contribution': '', 'Enable Daylight Savings': '', 'Discretionary Comps': '', 'Include Promo Played': '', 'UniversalPromoMethod': '', 'S2sClientURL': '',
      'ListenerServiceURL': ''
    }];
  }

});
