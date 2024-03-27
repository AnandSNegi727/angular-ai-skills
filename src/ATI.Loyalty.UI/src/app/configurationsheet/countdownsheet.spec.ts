import { Countdownsheet } from './countdownsheet';
import * as Excel from 'exceljs';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import { Configuiconstant } from '../shared/constants/Configuiconstant';
describe('Countdownsheet', () => {
  it('InstanceCreationTest', () => {
    expect(new Countdownsheet()).toBeTruthy();
  });
  it('AddBlankRowTest', () => {
    let expectedRowCount:number=103;
    let d1=new Countdownsheet();
    const workbook = new Excel.Workbook();
    let worksheet: Excel.Worksheet;
    let datajson:any;
    let confgiList: any = jsonConfigListData;
    datajson=[{
      Id: '1', 'Add/Update': 'false', 'PropertyCode': 'PS', 'Tier': 'Copper', 'Game Type': 'BG',
      'Subgame Type': 'PL','Meter Denom': '1','Subgame Denom': '2','Coin In': '3','Balance Earned': '4',
      'AccountId':'Comps',Active:'true'
    }]
    worksheet = workbook.addWorksheet('sheet1');
    d1.AddColumnInSheet(false,worksheet,confgiList,Configuiconstant.COUNTDOWNSHEETNAME)
    d1.AddBlankRow(worksheet,datajson);
    expect(worksheet.rowCount).toEqual(expectedRowCount);
  });
});



