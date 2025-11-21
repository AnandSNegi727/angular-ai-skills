import * as Excel from 'exceljs';
import { DataValidationOperator } from 'exceljs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { MatSnackBar } from '@angular/material/snack-bar';
import * as staticmasterdata from 'src/assets/staticdata.json'
export class ExcelDataValidationHelper {
  staticdata: any = staticmasterdata;
  constructor() {
  }

  ApplyDataValidation(worksheet: Excel.Worksheet, type: string, formula: any[], error: string, columnKey: string=Configuiconstant.EXCELFIRSTCOLNAME, 
                    datavalidOperator?: DataValidationOperator) {
    switch (type) {
      case 'list':
        worksheet.getColumnKey(columnKey).eachCell((x: Excel.Cell, ron: number) => {
          if (ron > 1) {
            x.dataValidation = {
              type: type,
              allowBlank: false,
              formulae: formula,
              error: error,
              errorStyle: "error",
              errorTitle: "Error",
              showErrorMessage: true,
            };
          }
        })
        break;
      case 'whole':
      case 'textLength':
      case 'decimal':
      case 'date':
        worksheet.getColumnKey(columnKey).eachCell((x: Excel.Cell, ron: number) => {
          if (ron > 1) {
            x.dataValidation = {
              type: type,
              operator: datavalidOperator,
              allowBlank: false,
              formulae: formula,
              error: error,
              errorStyle: "error",
              errorTitle: "Error",
              showErrorMessage: true,
            };
          }
        })
        break;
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
    this.ChangeStyleOfCellToText(worksheet,['E']);
  }


  //Changing style of cell of Type text
  ChangeStyleOfCellToText(worksheet: Excel.Worksheet, cellPrefix: string[]) {
    let noOfRowsCount: number = worksheet.lastRow == undefined ? Configuiconstant.DEFAULTBLANKROWCOUNT : worksheet.lastRow?.number;
    for (let index = 2; index < noOfRowsCount; index++) {
      for (let cellindex = 0; cellindex < cellPrefix.length; cellindex++) {
        worksheet.getCell(cellPrefix[cellindex] + index + '').numFmt = '@';        
      }      
    }
  }


  addvalidationingametypesheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, Configuiconstant.EXCELFIRSTCOLNAME);
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Active');
    this.ApplyDataValidation(worksheet, 'textLength', [20], 'Max length is 20', 'GameType', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [50], 'Max length is 50', 'GameTypeName', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'GameTypeDesc', 'lessThanOrEqual');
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
  ApplyCommonFunctionaltyInSheet(worksheet: Excel.Worksheet, iserror: boolean, element: any) {
    worksheet.getRow(1).font = { bold: true };
    worksheet.eachColumnKey((x: Excel.Column, ind: number) => {
      x.width = 15;
      x.alignment = { horizontal: 'left' };
      if (x.key === 'Configure Enrollment Defaults') {
        x.width = 33;
      }
      if (x.key === 'Comp Item' || x.key === 'Comp Name') {
        x.width = 40;
      }
      if (x.key === 'Outlet Name') {
        x.width = 25;
      }
      if (x.key === 'Trip Events') {
        x.width = 85;
      }
    });

    if (worksheet.name === Configuiconstant.CONFIGUREENROLLMENTOTHER || worksheet.name === Configuiconstant.CONFIGUREENROLLMENTOTHER + '(E)') {
      worksheet.getColumnKey('OldValue').hidden = true;
      worksheet.getRow(7).font = { bold: true };
      worksheet.getRow(10).font = { bold: true };
      worksheet.eachColumnKey((x: Excel.Column, ind: number) => {
        if (x.key === 'Enrollment Configuration') {
          x.width = 65;
        }
        else if (x.key === 'Value') {
          x.width = 20;
        }
      });
    }

    //Increase width of some column in reward rule sheet
    this.IncreaseRewardRuleSheetColumnWidth(worksheet);

    //Increase width of some column in Bucket expiration rule sheet
    this.IncreaseBucketExpirationRuleSheetColumnWidth(worksheet);

    //Hiding id column in excel
    if (worksheet.name != Configuiconstant.RewardRuleCollection)
      worksheet.getColumn(1).hidden = true;

    //Setting header fixed for all worksheet
    worksheet.views = [
      { state: 'frozen', ySplit: 1 }
    ];

    //Adding color if error occured
    if (iserror && element.find((x: any) => x.Error != undefined && x.Error != ''))
      this.ApplyRowColor(iserror, worksheet);

    //Hiding Tier Id Column
    if (worksheet.getColumnKey(Configuiconstant.TIERIDCOLUMN) != undefined) {
      worksheet.getColumnKey(Configuiconstant.TIERIDCOLUMN).hidden = true;
    }
    //Hiding error column if no error
    if (iserror && element.find((x: any) => x.Error != undefined && x.Error != '')) {
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = false;
    }
    else if (!worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN)==undefined){
      worksheet.getColumnKey(Configuiconstant.EXCELERRORCOLUMN).hidden = true;
    }
    if (worksheet.name != Configuiconstant.RewardRuleCollection) {
      this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, Configuiconstant.EXCELFIRSTCOLNAME);
    }

  }
  IncreaseBucketExpirationRuleSheetColumnWidth(worksheet: Excel.Worksheet) {
    if (worksheet.name === Configuiconstant.BUCKETEXPIRATIONRULE || worksheet.name === Configuiconstant.BUCKETEXPIRATIONRULE + '(E)') {
      worksheet.eachColumnKey((x: Excel.Column, ind: number) => {
        if (x.key === 'Expiration Rule Name' || x.key === 'Start/Expiration Time') {
          x.width = 20;
        }
        else  if (x.key === 'Rule Type') {
          x.width = 33;
        }
        else  if (x.key === 'Schedule Type') {
          x.width = 27;
        }
      });
    }
  }

  IncreaseRewardRuleSheetColumnWidth(worksheet: Excel.Worksheet) {
    if (worksheet.name === Configuiconstant.REWARDRULE || worksheet.name === Configuiconstant.REWARDRULE + '(E)') {
      worksheet.eachColumnKey((x: Excel.Column, ind: number) => {
        if (x.key === 'Rule Description' || x.key === 'Rule' || x.key === 'Post Action') {
          x.width = 65;
        }
        else if (x.key === 'Rule Name') {
          x.width = 45;
        }
        else if (x.key === 'BaseRule' ||x.key === 'SortOrder' || x.key === 'FromDate'|| x.key === 'ToDate') {
          x.width = 12;
        }
        else if (x.key === 'Status') {
          x.width = 18;
        }
      });
    }
  }
  SnackbarOpen(snbar: MatSnackBar, snbarMessage: string, cssclassname: string = 'custom-snackbar') {
    snbar.open(snbarMessage, 'X', { duration: Configuiconstant.SNACKBARDEFAULTDURATION, verticalPosition: 'top', horizontalPosition: 'right', panelClass: [cssclassname] });
  }

  AddValidationInSCountdownsheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, Configuiconstant.EXCELFIRSTCOLNAME);
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Active');

    //Decimal validation
    this.ApplyDataValidation(worksheet, 'decimal', this.GetDecimalFormula(), 'Balance Earned is invalid', 'Balance Earned', 'between');
    this.ApplyDataValidation(worksheet, 'decimal', this.GetDecimalFormula(), 'Meter Denom is invalid', 'Meter Denom', 'between');
    this.ApplyDataValidation(worksheet, 'decimal', this.GetDecimalFormula(), 'Subgame Denom is invalid', 'Subgame Denom', 'between');
    this.ApplyDataValidation(worksheet, 'decimal', this.GetDecimalFormula(), 'Coin In is invalid', 'Coin In', 'between');
  }

  AddValidationInCompitemsheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Active');
    this.ApplyDataValidation(worksheet, 'textLength', [50], 'Max length is 50', 'Comp Item', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [250], 'Max length is 250', 'Description', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'decimal', this.GetDecimalFormula(), 'Customer Value is invalid', 'Customer Comp Value', 'between');
    this.ApplyDataValidation(worksheet, 'decimal', this.GetDecimalFormula(), 'Internal Value is invalid', 'Internal Comp Value', 'between');
  }

  AddRevenuCenterValueMaxLengthValidation(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [1, 50], 'Max length is 50', 'Name', 'between');
    this.ApplyDataValidation(worksheet, 'textLength', [1, 50], 'Max length is 50', 'POS Id', 'between');
  }


  AddRevenuCenterGroupValueMaxLengthValidation(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [1, 150], 'Max length is 150', 'Group Name', 'between');
    this.ApplyDataValidation(worksheet, 'textLength', [2], 'Allowed 2 char', 'Property Code', 'equal');
    this.ApplyDataValidation(worksheet, 'textLength', [0], 'invalid revenue center', 'Revenue Center Name', 'greaterThan');
  }

  AddRevenuCenterGroupMappingValueMaxLengthValidation(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [2], 'Allowed 2 char', 'Property Code', 'equal');
    this.ApplyDataValidation(worksheet, 'textLength', [1, 150], 'Max length is 150', 'Revenue Center Group Name', 'between');
    this.ApplyDataValidation(worksheet, 'textLength', [1, 50], 'Max length is 50', 'Comp Name', 'between');
  }

  addvalidationinpaymentmethodsheet(worksheet: Excel.Worksheet, columms: string[]) {
    for (let index = 0; index < columms.length; index++) {
      const colKey = columms[index];
      if (colKey === 'Payment Method') {
        this.ApplyDataValidation(worksheet, 'textLength', [112], 'Max length is 112', colKey, 'lessThanOrEqual');
      }
      else {
        this.ApplyDataValidation(worksheet, 'list', this.GetSupportedClientList(), Configuiconstant.LISTDATAVALIDATIONERROR, colKey);
      }
    }
    //Decimal Validation
    this.ApplyDataValidation(worksheet, 'decimal', this.GetDecimalFormula(), 'Ratio is invalid', 'Ratio', 'between');
  }
  addvalidationforactivecolumn(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Active');
  }
  addvalidationforDuplicateCriteria(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Duplicate Criteria');
  }
  addvalidationinenrollmentother(worksheet: Excel.Worksheet) {
    worksheet.getCell('D2').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: this.GetTrueFalseFormula()
    };
    worksheet.getCell('D3').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: this.GetTrueFalseFormula()
    };
    worksheet.getCell('D4').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: this.GetTrueFalseFormula()
    };
    worksheet.getCell('D5').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: this.GetTrueFalseFormula()
    };
    worksheet.getCell('D9').dataValidation = {
      type: 'whole',
      allowBlank: true,
      formulae: this.GetDecimalFormula(),
      error: 'Invalid value',
      errorStyle: "error",
      errorTitle: "Error",
      showErrorMessage: true,
    };
    worksheet.getCell('E6').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: this.GetTrueFalseFormula()
    };
    worksheet.getCell('D8').dataValidation = {
      type: 'whole',
      allowBlank: true,
      formulae: this.GetDecimalFormula(),
      error: 'Invalid value',
      errorStyle: "error",
      errorTitle: "Error",
      showErrorMessage: true,
    };

    for (let index = 11; index < Configuiconstant.DEFAULTBLANKROWCOUNT; index++) {
      worksheet.getCell('D' + index + '').dataValidation = {
        type: 'whole',
        allowBlank: true,
        formulae: this.GetDecimalFormula(),
        error: 'Invalid value',
        errorStyle: "error",
        errorTitle: "Error",
        showErrorMessage: true,
      };
      worksheet.getCell('D' + index + '').alignment = { horizontal: 'left' }
      worksheet.getCell('B' + index + '').alignment = { horizontal: 'left' }
      worksheet.getCell('E' + index + '').alignment = { horizontal: 'left' }

      worksheet.getCell('E' + index + '').dataValidation = {
        type: 'list',
        allowBlank: true,
        formulae: this.GetTrueFalseFormula(),
        error: 'Invalid value',
        errorStyle: "error",
        errorTitle: "Error",
        showErrorMessage: true,
      };
      worksheet.getCell('B' + index + '').dataValidation = {
        type: 'list',
        allowBlank: true,
        formulae: this.GetTrueFalseFormula(),
        error: 'Invalid value',
        errorStyle: "error",
        errorTitle: "Error",
        showErrorMessage: true,
      };
    }
    worksheet.getCell('C8').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: this.GetOptionList()
    };

  }
  GetOptionList(): any[] {
    return ['"' + this.staticdata.EnrollmentOtherConfigOption + '"'];
  }
  addvalidationinenrollmentdefault(worksheet: Excel.Worksheet) {
    //Apply validation cell wise not columns wise
    worksheet.getCell('D2').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: ['"' + this.staticdata.accounttypedata + '"']
    };
    worksheet.getCell('D3').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: ['"' + this.staticdata.identificationtypedata + '"']
    };
    worksheet.getCell('D4').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: ['"' + this.staticdata.addresstypedata + '"']
    };
    const countrymasterdatacount: number = parseInt(this.staticdata.countrydata.length) + 1
    worksheet.getCell('D5').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: ['=F2:F' + countrymasterdatacount + '']
    };
    worksheet.getCell('D6').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: ['"' + this.staticdata.emailtypedata + '"']
    };
    worksheet.getCell('D7').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: ['"' + this.staticdata.smstypedata + '"']
    };
    worksheet.getCell('D8').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: ['"' + this.staticdata.socailnetworktype + '"']
    };
    worksheet.getCell('D9').dataValidation = {
      type: 'list',
      allowBlank: true,
      formulae: ['"' + this.staticdata.telephonetype + '"']
    };
    this.addvalidationforactivecolumn(worksheet);
  }
  addvalidationinadjustmentlimitsheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'decimal', this.GetDecimalFormula(), 'Maximum adjustment is invalid', 'Maximum adjustment', 'between');
  }

  addvalidationforTrueFalseColumn(worksheet: Excel.Worksheet, columms: string[]) {
    for (let index = 0; index < columms.length; index++) {
      const worksheetcolname = columms[index];
      this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, worksheetcolname);
    }
  }

  addValidationForDcompMatrix(worksheet: Excel.Worksheet, columms: string[]) {
    for (let index = 0; index < columms.length; index++) {
      const worksheetcolname = columms[index];
      this.ApplyDataValidation(worksheet, 'decimal', this.GetDecimalFormula(), "Invalid input", worksheetcolname);
    }
  }

  AddValidationInConfigIdentification(worksheet: Excel.Worksheet) {
    let columnNames = worksheet.columns.map(column => column.header);
    for (let i = 3; i < columnNames.length - 1; i++) {
      if (columnNames[i] != null && columnNames[i] !== undefined) {
        this.ApplyDataValidation(worksheet, 'list', ['"' + this.staticdata.ConfigIdentificationOptionsList + '"'], Configuiconstant.LISTDATAVALIDATIONERROR, (columnNames[i] as string) ?? '');
      }
    }
  }

  AddValidationInDcompBucketConfig(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'list', this.GetCalculationType(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Calculation Type');
    this.ApplyDataValidation(worksheet, 'list', this.GetCalculationBasis(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Calculation Basis');
  }

  GetDecimalFormula(): any[] {
    return [Number.MIN_SAFE_INTEGER, Number.MAX_SAFE_INTEGER]
  }
  GetDateFormula(): any[] {
    return ['"1/1/1900, 12/31/3000"']
  }

  GetDcompDecimal(): any[] {
    return [1, 9999999999]
  }

  private ApplyRowColor(iserror: boolean, worksheet: Excel.Worksheet) {
    if (iserror) {
      worksheet.eachRow((row, rowNumber) => {
        if (row.getCell(Configuiconstant.EXCELERRORCOLUMN).value != undefined && row.getCell(Configuiconstant.EXCELERRORCOLUMN).value != null && row.getCell(Configuiconstant.EXCELERRORCOLUMN).value != Configuiconstant.EXCELERRORCOLUMN) {
          row.fill = {
            type: 'pattern',
            pattern: 'solid',
            fgColor: { argb: 'FFC0000' },
          };
        }
      });
    }
  }
  private AddConfigValueMaxLengthValidation(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue1', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue2', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue3', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue4', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue5', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'ConfigValue6', 'lessThanOrEqual');
  }

  AddValidationInCompLimitSheet(worksheet: Excel.Worksheet) {
    let boolFields: any[] = ['Per Transaction Override', 'Per User Per Gaming Day Override', 'Per Guest Per Gaming Day Override', 'Maximum Negative Comp Balance Override'];
    for (let index = 0; index < boolFields.length; index++) {
      this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, boolFields[index]);
    }
    let numericFields: any[] = ['Maximum Limit Per Transaction', 'Maximum Limit Per User Per Gaming Day',
      'Maximum Limit Per Guest Per Gaming Day', 'Maximum Limit For Negative Comp Issuance'];
    for (let index = 0; index < numericFields.length; index++) {
      this.ApplyDataValidation(worksheet, 'whole', this.GetDecimalFormula(), "Invalid input", numericFields[index]);
    }
  }

  AddValidationInDcompConfigurationSheet(worksheet: Excel.Worksheet) {

    this.ApplyDataValidation(worksheet, 'list', this.GetCompBasis(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Comp Basis');
    this.ApplyDataValidation(worksheet, 'list', this.GetCompMethod(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Comp Method');
    this.ApplyDataValidation(worksheet, 'whole', this.GetDcompDecimal(), "Invalid input", 'Consider Qty');
    this.ApplyDataValidation(worksheet, 'whole', this.GetDcompDecimal(), "Invalid input", 'Basis Qty');
    this.ApplyDataValidation(worksheet, 'textLength', [2], 'Allowed 2 char', 'Property Code', 'equal');
  }

  AddvalidationInOfferTypeSheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Is Redeemable');
    this.ApplyDataValidation(worksheet, 'textLength', [1, 30], 'Max 30 characters allowed', 'Name', 'between');
    this.ApplyDataValidation(worksheet, 'textLength', [1, 10], 'Max 10 characters allowed', 'Code', 'between');
  }

  AddvalidationInProgramTypeSheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [1, 50], 'Max 50 characters allowed', 'Name', 'between');
  }

  addvalidationintriptypeSheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [1, 50], 'Max 50 characters allowed', 'Trip Type', 'between');
    this.ApplyDataValidation(worksheet, 'textLength', [1, 50], 'Max 50 characters allowed', 'Trip Description', 'between');
  }

  addvalidationintripstartsheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [1, 50], 'Max 50 characters allowed', 'Trip Name', 'between');
    this.ApplyDataValidation(worksheet, 'textLength', [1, 50], 'Max 50 characters allowed', 'Trip Type', 'between');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'CloseTripAtCheckout');
  }

  addvalidationinpromoexpirationrulesheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'No Expiration');
  }

  AddvalidationInProgramSubTypeSheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [1, 50], 'Max 50 characters allowed', 'Name', 'between');
  }

  AddvalidationInOfferSubTypeSheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'textLength', [1, 30], 'Max 30 characters allowed', 'OfferTypeName', 'between');
    this.ApplyDataValidation(worksheet, 'textLength', [1, 50], 'Max 50 characters allowed', 'Name', 'between');
    this.ApplyDataValidation(worksheet, 'textLength', [1], 'Max 1 characters allowed', 'Code', 'equal');
  }

  addvalidationInconfigenrollmenttype(worksheet: Excel.Worksheet) {
    let columnNames = worksheet.columns.map(column => column.header);
    this.ApplyDataValidation(worksheet, 'textLength', [100], 'Max length is 100', 'Enrollment Name', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'list', ['"' + this.staticdata.accounttypedata + '"'], Configuiconstant.LISTDATAVALIDATIONERROR, 'Account Type');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Default');
    for (let i = 6; i < columnNames.length - 1; i++) {
      if (columnNames[i] != null && columnNames[i] !== undefined) {
        this.ApplyDataValidation(worksheet, 'list', ['"' + this.staticdata.ConfigEnrollmentTypeOptionsList + '"'], Configuiconstant.LISTDATAVALIDATIONERROR, (columnNames[i] as string) ?? '');
      }
    }
  }

  AddvalidationInConfigureTierSheet(worksheet: Excel.Worksheet) {
    let columnNames = worksheet.columns.map(column => column.header);
    this.ApplyDataValidation(worksheet, 'textLength', [1, 50], 'Max length is 50', 'Tier Name', 'between');
    this.ApplyDataValidation(worksheet, 'whole', [0, 999999999], 'Invalid Threshold', 'Threshold', 'between');
    this.ApplyDataValidation(worksheet, 'whole', [0, 999999999], 'Invalid Sort Order', 'Sort Order', 'between');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Active');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Auto Promote');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Auto Demote');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Visible');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Invitation Only');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Display Expiration');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Print Expiration Date');
    this.ApplyDataValidation(worksheet, 'textLength', [0, 10], 'Max length is 10', 'ATI Tier ID', 'between');
    this.ApplyDataValidation(worksheet, 'whole', [0, 2147483647], 'Invalid ATI Tier ID', 'ATI Tier ID', 'between');
    this.ApplyDataValidation(worksheet, 'textLength', [0, 25], 'Max length is 25', 'Secondary System Card Level', 'between');
    this.ApplyDataValidation(worksheet, 'textLength', [0, 25], 'Max length is 25', 'Secondary System Tier Level', 'between');
  }

  AddvalidationInConfigureTierBonusSheet(worksheet: Excel.Worksheet) {
    let columnNames = worksheet.columns.map(column => column.header);
    this.ApplyDataValidation(worksheet, 'whole', [1, 999999999], 'Bonus', 'Bonus', 'between');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Active');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'NoExpiration');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Add/Update');
    this.ApplyDataValidation(worksheet, 'whole', [0, 999999], 'GamingDays', 'GamingDays', 'between');

  }
  AddValidationInRewardRuleSheet(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'list', ['"Active,Inactive,In Development,Awaiting Approval"'], Configuiconstant.LISTDATAVALIDATIONERROR, 'Status');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'CombinableFlag');
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'BaseRule');
    this.ApplyDataValidation(worksheet, 'whole', this.GetDecimalFormula(), 'Invalid SortOrder', 'SortOrder', 'between');
    this.ApplyDataValidation(worksheet, 'textLength', [100], 'Max length is 100', 'Rule Name', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [255], 'Max length is 255', 'Rule Description', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'date', this.GetDateFormula(), 'From Date should be in MM/dd/yyyy format', 'FromDate', 'between');
    this.ApplyDataValidation(worksheet, 'date', this.GetDateFormula(), 'To Date should be in MM/dd/yyyy format', 'ToDate', 'between');
  }

  AddValidationInTripConfigSheet(worksheet: Excel.Worksheet) {
    this.addvalidationforactivecolumn(worksheet);
    this.ApplyDataValidation(worksheet, 'whole', this.GetDcompDecimal(), "Invalid input", 'Max # of days');
    this.ApplyDataValidation(worksheet, 'whole', this.GetDcompDecimal(), "Invalid input", 'Inactivity Days');
    this.ApplyDataValidation(worksheet, 'whole', this.GetDcompDecimal(), "Invalid input", 'Sort Order');
    this.ApplyDataValidation(worksheet, 'textLength', [50], 'Max length is 50', 'Trip Name', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [50], 'Max length is 50', 'Trip Description', 'lessThanOrEqual');
    this.ApplyDataValidation(worksheet, 'textLength', [50], 'Max length is 50', 'Trip Type', 'lessThanOrEqual');
  }
  AddValidationInBucketExpirationSheet(worksheet: Excel.Worksheet) {
    this.addvalidationforactivecolumn(worksheet);
    this.ApplyDataValidation(worksheet, 'list', this.GetExpirationRuleTpe(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Rule Type');
    this.ApplyDataValidation(worksheet, 'list', this.GetScheduleType(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Schedule Type');
    this.ApplyDataValidation(worksheet, 'list', this.GetRuleTimePeriod(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Time Period');
    this.ApplyDataValidation(worksheet, 'list', this.GetScheduleMonth(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Month');

    this.ApplyDataValidation(worksheet, 'whole', this.GetDecimalFormula(), "Invalid input", 'Frequency');
    this.ApplyDataValidation(worksheet, 'whole', this.GetDecimalFormula(), "Invalid input", 'Month Day');

    this.ApplyDataValidation(worksheet, 'list', ['"Monday,Tuesday,Wednesday,Thursday,Friday,Saturday,Sunday"'], Configuiconstant.LISTDATAVALIDATIONERROR, 'Week Day');

    this.ApplyDataValidation(worksheet, 'date', this.GetDateFormula(), 'Date should be in MM/dd/yyyy format', 'Expiration Date', 'between');
    for (let index = 2; index < Configuiconstant.DEFAULTBLANKROWCOUNT; index++) {
      worksheet.getCell('J'+index+'').numFmt='@';
      worksheet.getCell('F'+index+'').numFmt='@';
    }
  }

  AddValidationInTripPropertyGroups(worksheet: Excel.Worksheet) {
    this.ApplyDataValidation(worksheet, 'list', this.GetTrueFalseFormula(), Configuiconstant.LISTDATAVALIDATIONERROR, 'Active');
  }

  private GetTrueFalseFormula(): any[] {
    return ['"TRUE,FALSE"'];
  }
  //If required we can move below data in json file
  private GetRegionFormaula(): any[] {
    return ['"Midwest,Southern,NorthEast,Western,Eastern"'];
  }
  private GetSupportedClientList(): any[] {
    return ['"Infogenesis,Micros,Opera"'];
  }
  private GetCompBasis(): any[] {
    return ['"' + this.staticdata.CompBasis + '"'];
  }
  private GetCompMethod(): any[] {
    return ['"' + this.staticdata.CompMethod + '"'];
  }
  private GetCalculationBasis(): any[] {
    return ['"' + this.staticdata.CalculationBasis + '"'];
  }
  private GetCalculationType(): any[] {
    return ['"' + this.staticdata.CalculationType + '"'];
  }
  private GetExpirationRuleTpe(): any[] {
    return ['"' + this.staticdata.ExpirationRuleType + '"'];
  }
  private GetScheduleType(): any[] {
    return ['"' + this.staticdata.ScheduleType + '"'];
  }
  private GetRuleTimePeriod(): any[] {
    return ['"' + this.staticdata.RuleTimePeriod + '"'];
  }
  private GetScheduleMonth(): any[] {
    return ['"' + this.staticdata.ScheduleMonth + '"'];
  }
}
