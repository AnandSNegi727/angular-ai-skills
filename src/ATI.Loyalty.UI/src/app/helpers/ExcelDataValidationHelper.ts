import * as Excel from 'exceljs';
import { DataValidationOperator } from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
export class ExcelDataValidationHelper {
  constructor() {
  }

  ApplyDataValidation(worksheet: Excel.Worksheet, type: string, formula: any[], error: string, columnKey: string, datavalidOperator?: DataValidationOperator) {
    switch (type) {
      case 'list':
        worksheet.getColumnKey(columnKey).eachCell((x: Excel.Cell, ron: number) => {
          x.dataValidation = {
            type: type,
            allowBlank: false,
            formulae: formula,
            error: error,
            showErrorMessage: true,
          };
        })
        break;
      case 'textLength':
        worksheet.getColumnKey(columnKey).eachCell((x: Excel.Cell, ron: number) => {
          x.dataValidation = {
            type: type,
            operator: datavalidOperator,
            allowBlank: false,
            formulae: formula,
            error: error,
            showErrorMessage: true,
          };
        })
        break

      default:
        break;
    }
  }

  AddValidationInPropertySheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [2], 'Max length is 2', 'Casino Code', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [4], 'Max length is 4', 'Prop Code', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [1], 'Max length is 1', 'Comps Exchange Level', 'equal');
    this.ApplyDataValidation(worksheet, 'textLength', [5], 'Max length is 5', 'Zipcode', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'list', ['"U,L,N"'], Configuiconstant.LISTDATAVALIDATIONERROR, 'UniversalPromoMethod');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Active');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Child Property');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Calc Comps');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Calc Points');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Calc Tier Points');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Non Casino');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Include Free Play');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Comps on DAP');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Comp Exchange Foreign Contribution');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Enable Daylight Savings');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Discretionary Comps');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Include Promo Played');
    this.ApplyDataValidation(worksheet, 'list', this.GetRegionFormaula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Region');
  }
  AddValidationInConfigSheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'GroupFlag');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigDescription', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue1', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue2', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'GroupDictionary', 'lessThanOrEqual');
  }
  AddValidationInConfigPropSheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [2], 'Corp prop should be of 2 char length', 'CorpProp', 'equal');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'ActiveFlag');
    this.AddConfigValueMaxLengthValidation(worksheet);
  }
  AddValidationInConfigDetailSheet(worksheet: Excel.Worksheet) {
    this.AddConfigValueMaxLengthValidation(worksheet);
  }
  AddValidationInFuncAuthSheet(worksheet: Excel.Worksheet, columnKey: string | undefined) {
    if (columnKey != undefined && columnKey != 'Reason')
      this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, columnKey);
    else
      this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'Reason', 'lessThanOrEqual');
  }
  private AddConfigValueMaxLengthValidation(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue1', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue2', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue3', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue4', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue5', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue6', 'lessThanOrEqual');
  }

  GetTrueFalseFormula(): any[] {
    return ['"TRUE,FALSE"'];
  }
  //If required we can move below data in json file
  GetRegionFormaula(): any[] {
    return ['"Midwest,Southern,NorthEast,Western,Eastern"'];
  }
}
