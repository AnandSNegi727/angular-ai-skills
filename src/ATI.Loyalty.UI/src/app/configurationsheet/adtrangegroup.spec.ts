import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { AdtRangeGroup } from "./adtrangegroup";

describe('AdtRangeGroup', () => {
  it('should create an instance', () => {
    expect(new AdtRangeGroup()).toBeTruthy();
  });

  it('TestAddBlankRow', () => {
    let expectedRowCount:number=103;
    let d1 = new AdtRangeGroup();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.ADTRANGEGROUPSHEETNAME)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });

  it('TestApplyValidation', () => {
    let d1 = new AdtRangeGroup();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=DummyData();
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false, worksheet, confgiList, Configuiconstant.ADTRANGEGROUPSHEETNAME)
    worksheet.addRows(datajson);
    d1.ApplyValidation(worksheet);
    let worksheetwithvalidation:any= worksheet;
    let validationmodel: any = worksheetwithvalidation.dataValidations.model;
    expect(validationmodel.D2.type).toEqual('list');
    expect(validationmodel.D2.error).toEqual('Please select valid value from dropdown');
  });

  it('MapAPIResponse', () => {
    let expectedRowCount:number=103;
    let d1 = new AdtRangeGroup();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      ADTRangeGroupID: '1', 'ADTRangeGroupName': 'DCompRange', 'Active': true },
      {
        ADTRangeGroupID: '2', 'ADTRangeGroupName': 'DCompRange1', 'Active': true
      }
    ];
    worksheet = workbook.addWorksheet('sheet1'); 
    let v1=d1.MapAPIResponse(datajson);
    expect(v1.length).toEqual(2);
  });

  function DummyData():any
  {
    return [{
      Id: '1', 'Add/Update': true, 'ADT Range Group': '', 'Active': ''
    }];
  }

});
