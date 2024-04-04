import { Component } from '@angular/core';
import { IFileUploadConfig } from '@aristocrat/components/molecules/file-uploader';
import { ExcelService } from 'src/app/services/excel.service';
import { lastValueFrom } from 'rxjs';
import { ExternalService } from 'src/app/services/external.service';
import * as Excel from 'exceljs';
import { MatSnackBar } from '@angular/material/snack-bar';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';

import * as jsonConfigListData from 'src/assets/configurationlist.json'
import * as jsonfiluploadConfigData from 'src/assets/fileuploadconfig.json'
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { Configuiconstant } from 'src/app/shared/constants/Configuiconstant';
import { LocationStrategy } from '@angular/common';
import { environment } from 'src/environments/environment';
import { ExcelDataValidationHelper } from 'src/app/helpers/ExcelDataValidationHelper';

@Component({
  selector: 'app-update-configuration',
  templateUrl: './update-configuration.component.html',
  styleUrls: ['./update-configuration.component.css']
})
export class UpdateConfigurationComponent {
  locationDropdownConfig: IDropdownConfig;
  handleLocationChange(event: IDropdownEvent) {
    if (event.type == 'SEARCH') {
      this.locationDropdownConfig.list = this.confgiList.configurations.filter((item: any) => item.name.toLowerCase().indexOf(event.data) > -1);
    }
    this.configureselection = [];
    this.configureselection.push(event.data.value);
  }
  confgiList: any = jsonConfigListData;
  ddlconfgiList: any = jsonfiluploadConfigData;
  configureselection: any[] = [];
  isExportDone: boolean = false;
  isFileImportDone: boolean = false;
  loadPercentage: number = 0;//TODO
  uploadedFile: File;
  arrayBuffer: any;
  isFileUploading: boolean = false;
  fileUploaderConfig: IFileUploadConfig;
  UploadedFileData: any[] = [];
  ExportedData: any[] = [];
  progresscount: number = 0;
  showUI: boolean = false;
  configurationName: any[] = [];
  exhelper: ExcelDataValidationHelper = new ExcelDataValidationHelper();
  constructor(public excelService: ExcelService,
    private externalService: ExternalService,
    private snackbar: MatSnackBar, private httpClient: HttpClient,
    private locationStrategy: LocationStrategy) {
  }

  public ngOnInit(): void {
    this.locationDropdownConfig = {
      placeholder: 'Configuration',
      valueSelector: {
        viewValue: 'name',
        value: 'value'
      },
      list: this.SortConfigByOrderThenSheetName(),
      multiple: true
    }
    this.fileUploaderConfig = {
      backgroundColor: this.ddlconfgiList.backgroundColor,
      fileUploadText: this.ddlconfgiList.fileUploadText,
      seperatorText: "",
      supportedFiles: this.ddlconfgiList.supportedFiles,
      supportedFileText: this.ddlconfgiList.supportedFileText,
      uploadBtnText: this.ddlconfgiList.uploadBtnText,
      borderColor: this.ddlconfgiList.borderColor,
      isExtended: true
    }
    for (let index = 0; index < this.confgiList.configurations.length; index++) {
      let config: any = { Name: this.confgiList.configurations[index].name, Value: this.confgiList.configurations[index].value };
      this.configurationName.push(config);
    }
    this.SetEnvToken();
    this.showUI = true;
  }

  //Below Code will be removed once single sign on part implemented
  private async SetEnvToken() {
    const responsedata = this.httpClient.get('' + this.locationStrategy.getBaseHref() + 'assets/temptokenfile.json')
    const getallResponse = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => {});
    let param: any = getallResponse;
    environment.token=param.authtoken
    environment.web_api_url=param.singlednsname
  }

  private SortConfigByOrderThenSheetName(): any[] | null {
    return this.confgiList.configurations.sort((a: any, b: any) => a.order - b.order).sort((a: any, b: any) => {
      const nameA = a.sheetname.toUpperCase(); // ignore upper and lowercase
      const nameB = b.sheetname.toUpperCase(); // ignore upper and lowercase
      if (nameA < nameB) {
        return -1;
      }
      if (nameA > nameB) {
        return 1;
      }
      // names must be equal
      return 0;
    });
  }

  ProgressLoad(): void {
    if (this.loadPercentage == 100) {
      this.isFileImportDone = false;
    }
    else {
      //TODO
    }
  }

  HandleFileUploaderEvents(event: any) {
    this.isFileUploading = true;
    this.uploadedFile = event[0];
    if (this.uploadedFile) {
      if (event[0].name.split('.')[1] === 'xlsx') {
        this.ReadFile();
      }
      else {
        event = [];
        this.SnackbarOpen(this.snackbar, 'Please select only xlsx file');
        this.isFileUploading = false;
      }
    }
    else
      this.isFileUploading = false;
  }

  private ReadFile() {
    this.UploadedFileData=[];
    this.fileUploaderConfig.fileUploadText = this.uploadedFile.name;
    let fileReader = new FileReader();
    fileReader.readAsArrayBuffer(this.uploadedFile);
    fileReader.onload = async (e) => {
      this.arrayBuffer = fileReader.result;
      const workbook1 = new Excel.Workbook();
      await workbook1.xlsx.load(this.arrayBuffer);
      workbook1.worksheets.forEach((sheet) => {
        try {
          // read first row as data keys
          let jsonData: any[] = [];
          let sname = sheet.name;
          let firstRow = sheet.getRow(1);
          if (!firstRow.cellCount) return;
          let keys: any = firstRow.values;
          sheet.eachRow((row, rowNumber) => {
            if (rowNumber == 1) return;
            let values: any = row.values
            let obj: any = {};
            for (let i = 1; i < keys.length; i++) {
              obj[keys[i]] = values[i];
            }
            jsonData.push(obj);
          })
          jsonData = jsonData.filter(this.filterAddUpdateCol);
          if (jsonData.length == 0)
            throw "Invalid excel!.. Please upload valid excel file.";
          this.UploadedFileData.push({ 'Data': jsonData, 'DataCount': jsonData.length, 'Order': this.GetOrderFromData(sname), 'SheetName': sname });
        }
        catch (error: any) {
          this.SnackbarOpen(this.snackbar, error);
          this.isFileUploading = false;
        }
      });
      this.isFileUploading = false;
    }
  }

  filterAddUpdateCol(item: any) {
    try {
      let invalidEntries = 0;
      if (item[Configuiconstant.EXCELFIRSTCOLNAME].length == 0) {
        invalidEntries++;
        return false;
      }
      return true;
    } catch (error) {
      return false;
    }

  }

  GetOrderFromData(sheetname: string): number {
    let orderdetail: any = this.confgiList.configurations.find((x: any) => x.sheetname == sheetname);
    if (orderdetail != undefined && orderdetail != null) {
      return orderdetail.order;
    }
    else if (sheetname === Configuiconstant.FUNCAUTH) {
      return Configuiconstant.FIRSTORDER;
    }
    else if (sheetname === Configuiconstant.FUNCAUTHREASON) {
      return Configuiconstant.SECONDORDER;
    }
    else if (sheetname === Configuiconstant.PAYMENTMETHODSHEETNAME) {
      return Configuiconstant.FIRSTORDER;
    }
    else if (sheetname === Configuiconstant.OUTLETPAYMENTMETHODSHEETNAME) {
      return Configuiconstant.FOURTHORDER;
    }
    return 1;
  }

  async ExportData() {
    this.snackbar.dismiss();
    this.isExportDone = true;
    this.ExportedData = [];
    if (this.configureselection[0] != undefined && this.configureselection[0] != null && this.configureselection[0].length > 0) {
      for (let index = 0; index < this.configureselection[0].length; index++) {
        let element = this.configureselection[0][index];
        const resultData = this.confgiList.configurations.find((x: any) => x.name === element);
        if (resultData.list != undefined) {
          for (let index1 = 0; index1 < resultData.list.length; index1++) {
            const element = resultData.list[index1];
            const responsedata = this.externalService.GetAllData(element.apiurl);
            const getallResponse = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { });
            if (getallResponse != undefined) {
              let param: any = getallResponse.result == undefined ? getallResponse.Result : getallResponse.result.single;
              const propertyResult: any = this.MapAPIResponse(param, element.sheetname);
              this.ExportedData.push({ Data: propertyResult, SheetName: element.sheetname, Order:element.order });
            }
          }
        }
        else {
          const responsedata = this.externalService.GetAllData(resultData.apiurl);
          const getallResponse = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { });
          if (getallResponse != undefined) {
            let param: any = getallResponse.result == undefined ? getallResponse.Result : getallResponse.result.single;
            const sheetnameData = resultData.sheetname.split('/');
            if (resultData.sheetname.indexOf('/')>0 && sheetnameData.length > 0) {
              for (let index = 0; index < sheetnameData.length; index++) {
                const element = sheetnameData[index];
                const propertyResult: any = this.MapAPIResponse(param, this.GetSheetname(element));
                this.ExportedData.push({ Data: propertyResult, SheetName: this.GetSheetname(element) });
              }
            }
            else {
              const propertyResult: any = this.MapAPIResponse(param, resultData.sheetname);
              this.ExportedData.push({ Data: propertyResult, SheetName: resultData.sheetname });
            }
          }
        }
      }
      if (this.ExportedData.length > 0) {
        this.isExportDone = false;
        this.excelService.ExportExcelUsingLib(this.ExportedData, false);
      }
      else {
        this.isExportDone = false;
        this.SnackbarOpen(this.snackbar, 'Error occured!');
      }
    }
    else {
      this.SnackbarOpen(this.snackbar, 'Please select Configuration');
      this.isExportDone = false;
    }
  }

  private SnackbarOpen(snbar: MatSnackBar, snbarMessage: string) {
    this.exhelper.SnackbarOpen(snbar, snbarMessage);
  }

  GetSheetname(element: any): string {
    let sheet: string = element;
    switch (element) {
      case Configuiconstant.REASON:
        sheet = Configuiconstant.FUNCAUTHREASON
        break;
      case Configuiconstant.OUTLETPAYMENTMETHODSHEETNAME:
        sheet = Configuiconstant.OUTLETPAYMENTMETHODSHEETNAME
        break;
      default:
        break;
    }
    return sheet;
  }


  MapAPIResponse(dataJson: any, sheetname: string): any {
    let output: any = [];
    let config: any = [];
    if (dataJson.find((x: any) => x.Config) != undefined)
      config = dataJson.map((x: any) => x.Config);
    switch (sheetname) {
      case Configuiconstant.OUTLET:
        output = this.GetOutletResponse(dataJson);
        break;
      case Configuiconstant.OUTLETTYPE:
        output = this.GetOutletTypeMethod(dataJson);
        break;
      case Configuiconstant.CONFIG:
        output = this.GetConfigResponse(dataJson);
        break;
      case Configuiconstant.CONFIGDETAIL:
        const configdetaildatajson = dataJson.map((x: any) => x.ConfigDetails).filter((y: any) => y.length > 0);
        let result: any[] = [];
        for (let index = 0; index < configdetaildatajson.length; index++) {
          const element = configdetaildatajson[index];
          for (let index1 = 0; index1 < element.length; index1++) {
            const element1 = element[index1];
            result.push(element1)
          }
        }
        output = this.GetConfigDetailResponse(result, config);
        break;
      case Configuiconstant.CONFIGPROPDETAIL:
        const configpropdetaildatajson = dataJson.map((x: any) => x.ConfigPropDetails).filter((y: any) => y.length > 0);
        let resultconfigprop: any[] = [];
        for (let index = 0; index < configpropdetaildatajson.length; index++) {
          const element = configpropdetaildatajson[index];
          for (let index1 = 0; index1 < element.length; index1++) {
            const element1 = element[index1];
            resultconfigprop.push(element1)
          }
        }
        output = this.GetConfgiPropDetailResponse(resultconfigprop, config);
        break;
      case Configuiconstant.PRINTER:
        output = this.excelService.CustomMap(dataJson, (r1: any) => ({
          'Id': r1.PrinterID,
          'Printer Path': r1.PrinterPath,
          'Property Code': r1.PropertyCode,
          'Add/Update': false
        }))
        break;
      case Configuiconstant.PROPERTY:
        output = this.GetPropertyResponse(dataJson);
        break;
      case Configuiconstant.FUNCAUTH:
        output = this.GetFuncAuthResponse(dataJson);
        break;
      case Configuiconstant.FUNCAUTHREASON:
        const functauthreasjson = dataJson.map((x: any) => x.Reasons).filter((y: any) => y.length > 0);
        let result1: any[] = [];
        for (let index = 0; index < functauthreasjson.length; index++) {
          const element = functauthreasjson[index];
          for (let index1 = 0; index1 < element.length; index1++) {
            const element1 = element[index1];
            result1.push(element1)
          }
        }
        output = this.GetFuncAuthReasonResponse(result1);
        break;
      case Configuiconstant.COUNTDOWNSHEETNAME:
        output = this.GetCountdownResponse(dataJson);
        break;
      case Configuiconstant.PAYMENTMETHODSHEETNAME:
        output = this.GetPaymentResponse(dataJson);
        break;
      case Configuiconstant.OUTLETPAYMENTMETHODSHEETNAME:
        output = this.GetOutletPaymentResponse(dataJson);
        break;
      default:
        break;
    }
    return output;
  }
  GetOutletPaymentResponse(dataJson: any): any {
    return this.excelService.CustomMap(dataJson, (r1: any) => ({
      'Id': r1.outletPaymentMethodsMappingID,
      'PaymentMethod': r1.methodID,
      'Outlet Name': r1.outletName,
      'Client Name': r1.clientName,
      'Ratio': r1.ratio,
      'AccountId': r1.accountId,
      'Active': r1.active,
      'PaymentMethodID': r1.paymentMethodID,
      'OutletId': r1.outletId,
      'Add/Update': false
    }));
  }
  GetPaymentResponse(dataJson: any): any {
    return this.excelService.CustomMap(dataJson, (r1: any) => ({
      'Id': r1.paymentMethodID,
      'Payment Method': r1.methodID,
      'Client': r1.clientName,
      'Ratio': r1.ratio,
      'AccountId': r1.accountId,
      'Add/Update': false
    }));
  }
  GetCountdownResponse(dataJson: any): any {
    return this.excelService.CustomMap(dataJson, (r1: any) => ({
      'Id': r1.ID,
      'PropertyCode': this.IsEmptyData(r1.CorpProp)?r1.PropertyName:r1.CorpProp,
      'Tier': r1.Tier,
      'Game Type': r1.GameType,
      'Subgame Type': r1.SubGameType,
      'Meter Denom': r1.MeterDenom,
      'Subgame Denom': r1.SubGameDenom,
      'Coin In': r1.CoinIn,
      'Balance Earned': r1.BalanceEarned,
      'AccountId': r1.Bucket,
      'Active': r1.Active,
      'Add/Update': false
    }));
  }
  IsEmptyData(val: any): boolean {
    return (val === undefined || val == null || val.length <= 0) ? true : false;
  }
  GetFuncAuthReasonResponse(dataJson: any): any {
    return this.excelService.CustomMap(dataJson, (r1: any) => ({
      'Id': r1.ReasonID,
      'Function Name': r1.FunctionName,
      'Reason': r1.Reason,
      'Active': r1.Active,
      'IsUpdated': r1.IsUpdated,
      'Add/Update': false
    }));
  }
  GetFuncAuthResponse(dataJson: any): any {
    return this.excelService.CustomMap(dataJson, (r1: any) => ({
      'Id': r1.FuctionId,
      'Function Name': r1.FunctionName,
      'PasswordRequired': r1.PasswordRequired,
      'ReasonRequired': r1.ReasonRequired,
      'CommentRequired': r1.CommentRequired,
      'PasswordVisible': r1.PasswordVisible,
      'ReasonVisible': r1.ReasonVisible,
      'CommentVisible': r1.CommentVisible,
      'Secondary User Authorization': r1.SecondaryUserAuthorization,
      'Secondary User Authorization Visible':r1.SecondaryUserAuthorizationVisible,
      'Add/Update': false
    }));
  }

  private GetPropertyResponse(dataJson: any): any {
    return this.excelService.CustomMap(dataJson, (f1: any) => ({
      Id: f1.extensions[1].value,
      Name: f1.propertyProfile.propertyName,
      Description: f1.propertyProfile.propertyDesc,
      Active: f1.propertyProfile.propertyActive,
      'Region': f1.propertyProfile.region,
      'Zipcode': f1.propertyProfile.zipCode,
      'Prop Code': f1.propertyProfile.propCode,
      'Corp Prop ID': f1.propertyProfile.corpProp,
      'Corp Prop Message': f1.propertyProfile.corpPropMsg,
      'Timezone': f1.propertyProfile.timeZone,
      'Comps Exchange Level': f1.propertyProfile.compXchLevel,
      'Casino Code': f1.propertyProfile.oasisCasinoCode,
      'Parent Property Name': f1.propertyProfile.parentPropertyName,
      'Child Property': f1.propertyProfile.childProperty,
      'Calc Comps': f1.propertyProfile.calcComps,
      'Calc Points': f1.propertyProfile.calcPoints,
      'Calc Tier Points': f1.propertyProfile.calcTierPoints,
      'Non Casino': f1.propertyProfile.isNonCasino,
      'Include Free Play': f1.propertyProfile.includeFreePlay,
      'Comps on DAP': f1.propertyProfile.compOnDAP,
      'Comp Exchange Foreign Contribution': f1.propertyProfile.compXchContributeForeign,
      'Enable Daylight Savings': f1.propertyProfile.dayLightSavingEnabled,
      'Discretionary Comps': f1.propertyProfile.discretionaryCompsEnabled,
      'Include Promo Played': f1.propertyProfile.includePromoPlayed,
      'Offset': f1.propertyProfile.timeZoneDiff,
      'UniversalPromoMethod': f1.propertyProfile.universalPromoMethod,
      'S2sClientURL': f1.propertyProfile.s2sClientURL,
      'ListenerServiceURL': f1.propertyProfile.listenerServiceURL,
      'Add/Update': false
    }));
  }

  private GetOutletTypeMethod(dataJson: any): any {
    return this.excelService.CustomMap(dataJson, (r1: any) => ({
      'Id': r1.OutletTypeId,
      'Outlet Type': r1.OutletType,
      'Description': r1.OutletTypeDesc,
      'External': r1.External,
      'Freeplay': r1.Freeplay,
      'Active': r1.Active,
      'Add/Update': false
    }));
  }

  private GetOutletResponse(dataJson: any): any {
    return this.excelService.CustomMap(dataJson, (r1: any) => ({
      Id: r1.id,
      'Outlet Name': r1.name,
      'Outlet Description': r1.description,
      'POS Id': r1.posid,
      'Form': r1.formType,
      'CorpProp': r1.corpProp,
      Printer: r1.printerPath,
      'Outlet Type': r1.outletType,
      'Auto Settle comps': r1.autoSettle,
      'Active': r1.active,
      'Add/Update': false
    }));
  }

  private GetConfigDetailResponse(dataJson: any, config: any): any {
    return this.excelService.CustomMap(dataJson, (r1: any) => ({
      Id: r1.ConfigDetailID,
      ConfigId: r1.ConfigID,
      ConfigCode: config.find((x: any) => x.ConfigID == r1.ConfigID).ConfigCode,
      ConfigValue1: r1.ConfigValue1,
      ConfigValue2: r1.ConfigValue2,
      ConfigValue3: r1.ConfigValue3,
      ConfigValue4: r1.ConfigValue4,
      ConfigValue5: r1.ConfigValue5,
      ConfigValue6: r1.ConfigValue6,
      ActiveFlag: r1.ActiveFlag,
      'Add/Update': false
    }));
  }

  private GetConfgiPropDetailResponse(dataJson: any, config: any): any {
    return this.excelService.CustomMap(dataJson, (r1: any) => ({
      Id: r1.ConfigPropDetailID,
      ConfigId: r1.ConfigID,
      ConfigCode: config.find((x: any) => x.ConfigID == r1.ConfigID).ConfigCode,
      PropertyID: r1.PropertyID,
      CorpProp: r1.CorpProp,
      ConfigValue1: r1.ConfigValue1,
      ConfigValue2: r1.ConfigValue2,
      ConfigValue3: r1.ConfigValue3,
      ConfigValue4: r1.ConfigValue4,
      ConfigValue5: r1.ConfigValue5,
      ConfigValue6: r1.ConfigValue6,
      ActiveFlag: r1.ActiveFlag,
      'Add/Update': false
    }));
  }

  private GetConfigResponse(dataJson: any): any {
    return this.excelService.CustomMap(dataJson, (r1: any) => ({
      Id: r1.Config.ConfigID,
      ConfigCode: r1.Config.ConfigCode,
      ConfigDescription: r1.Config.ConfigDescription,
      ConfigValue1: r1.Config.ConfigValue1,
      ConfigValue2: r1.Config.ConfigValue2,
      GroupFlag: r1.Config.GroupFlag,
      GroupDictionary: r1.Config.GroupDictionary,
      'Add/Update': false
    }));
  }

  ImportData(): void {
    if (this.UploadedFileData.length == 0) {
      this.SnackbarOpen(this.snackbar, 'Please choose file to import');
    }
    else {
      this.excelService.showloader = true;
      this.excelService.BulkOperationProcess(this.UploadedFileData);
    }
  }

  DownloadError() {
    this.excelService.ExportErrorExcel();
  }
}
