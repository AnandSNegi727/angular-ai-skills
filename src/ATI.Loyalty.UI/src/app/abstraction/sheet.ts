import * as Excel from 'exceljs';
import { BulkRequest } from '../models/bulk-request';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { ExcelDataValidationHelper } from '../helpers/ExcelDataValidationHelper';
export abstract class Sheet {
  exhelper: ExcelDataValidationHelper=new ExcelDataValidationHelper();
  abstract ProcessData(datajsonfilter: any[], index: number, bulkData: any[], ImportdataProcess: any, bulkRequest: BulkRequest): void;
  abstract AddBlankRow(worksheet: Excel.Worksheet,datajson:any):void;
  abstract ApplyValidation(worksheet: Excel.Worksheet):void;
  abstract MapAPIResponse(datajson:any):any;

  IsEmptyData(val: any): boolean {
    return (val === undefined || val == null || val.length <= 0 ||val==0) ? true : false;
  }
  AddColumnInSheet(iserror: boolean, worksheet: Excel.Worksheet, confgiList: any, sheetname: string): void {
    worksheet.columns = confgiList.configurations.find((x: any) => x.sheetname === sheetname).excelheader;
    if (!iserror && worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN) !== undefined)
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
  }
  CustomMap<T, K>(array: T[], transform: (item: T) => K): K[] {
    const result: K[] = [];
    for (const item of array) {
      const transformedItem = transform(item);
      if (transformedItem !== null && transformedItem !== undefined) {
        result.push(transformedItem);
      }
    }
    return result;
  }
}
