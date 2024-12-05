import { ConfigureDuplicateCriteria } from './configure-duplicate-criteria';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { BulkOperationRequest, BulkRequest } from '../models/bulk-request';

describe('ConfigureDuplicateCriteria', () => {
  it('should create an instance', () => {
    expect(new ConfigureDuplicateCriteria()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=2;
    let d1 = new ConfigureDuplicateCriteria();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGUREDUPLICATECRITERIA)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new ConfigureDuplicateCriteria();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.CONFIGUREDUPLICATECRITERIA)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;  
    expect(validationmodel.D2.type).toEqual('list');
    expect(validationmodel.D2.error).toEqual('Please select valid value from dropdown');
  });  

  function DummyData():any
  {
    return [
      {Id: '1', 'Add/Update': true, 'Duplicate Criteria': ''}    
    ];
  }
});
