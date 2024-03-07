import * as Excel from 'exceljs';
import { DataValidationOperator } from 'exceljs';
export class ExcelDataValidationHelper
{
  constructor() {
  }

  ApplyDataValidation(worksheet:Excel.Worksheet,type:string,formula:any[],error:string,columnKey:string,datavalidOperator:DataValidationOperator)
  {
    switch (type) {
      case 'list':
        worksheet.getColumnKey(columnKey).eachCell((x:Excel.Cell,ron:number)=>{
          x.dataValidation={
            type: type,
            allowBlank: false,
            formulae:formula,
            error:error,
            showErrorMessage:true,
          };
        })
        break;
        case 'textLength':
          worksheet.getColumnKey(columnKey).eachCell((x:Excel.Cell,ron:number)=>{
            x.dataValidation={
              type: type,
              operator:datavalidOperator,
              allowBlank: false,
              formulae:formula,
              error:error,
              showErrorMessage:true,
            };
          })
        break

      default:
        break;
    }
  }

  GetTrueFalseFormula():any[] {
    return  ['"TRUE,FALSE"'];
   }
}
