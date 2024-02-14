import { Component } from '@angular/core';
import { IFileUploadConfig } from '@aristocrat/components/molecules/file-uploader';
import * as XLSX from 'xlsx';
import { ExcelService } from 'src/app/services/excel.service';
import { PrinterService } from 'src/app/services/printer.service';
import { lastValueFrom } from 'rxjs';
import { PropertyService } from 'src/app/services/property.service';
import { BulkOperationService } from 'src/app/services/bulk-operation.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { HttpErrorResponse} from '@angular/common/http';

import * as jsonConfigListData from 'src/assets/configurationlist.json'
import * as jsonfiluploadConfigData from 'src/assets/fileuploadconfig.json'
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';

@Component({
  selector: 'app-update-configuration',
  templateUrl: './update-configuration.component.html',
  styleUrls: ['./update-configuration.component.css']
})
export class UpdateConfigurationComponent {
locationDropdownConfig: IDropdownConfig;
handleLocationChange(event: IDropdownEvent) {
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
  configurationName: any[] = []

  constructor(public excelService: ExcelService,
    private printerService: PrinterService,
    private propertyService: PropertyService,
    private bulkOperationService: BulkOperationService,
    private snackbar: MatSnackBar) {
  }


  public ngOnInit(): void {
    this.locationDropdownConfig={
      placeholder: 'Configuration',
      valueSelector: {
        viewValue: 'name',
        value: 'value'
      },
      list: this.confgiList.configurations,
      multiple:true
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
    this.showUI = true;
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
      this.ReadFile();
    }
    else
      this.isFileUploading = false;
  }

  private ReadFile() {
    this.fileUploaderConfig.fileUploadText = this.uploadedFile.name;
    let fileReader = new FileReader();
    fileReader.readAsArrayBuffer(this.uploadedFile);
    fileReader.onload = (e) => {
      this.arrayBuffer = fileReader.result;
      var data = new Uint8Array(this.arrayBuffer);
      var arr = new Array();
      for (var i = 0; i != data.length; ++i) arr[i] = String.fromCharCode(data[i]);
      var bstr = arr.join("");
      var workbook = XLSX.read(bstr, { type: "binary" });
      for (let index = 0; index < workbook.SheetNames.length; index++) {
        var sheetname = workbook.SheetNames[index];
        var worksheet = workbook.Sheets[sheetname];
        let sheettojsondata: any = XLSX.utils.sheet_to_json(worksheet, { raw: true});
        this.UploadedFileData.push({ 'Data': sheettojsondata, 'DataCount': sheettojsondata.length, 'Order': this.GetOrderFromData(sheetname),'SheetName':sheetname });
        this.isFileUploading = false;
      }
    }
  }
  GetOrderFromData(sheetname: string): number {
    let orderdetail: any = this.confgiList.configurations.find((x: any) => x.sheetname == sheetname);
    if (orderdetail != undefined && orderdetail != null) {
      return orderdetail.order;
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
        switch (element) {
          case 'Property':
            const propertyData = this.propertyService.GetAllProperty();
            const getAllProp = await lastValueFrom(propertyData).catch((error: HttpErrorResponse) => {
              this.isExportDone = false;
            });
            let propertyResult: any = this.MapAPIResponse(getAllProp.result.single);
            let propertysheetname=this.confgiList.configurations.find((x:any)=>x.name===element);
            this.ExportedData.push({Data:propertyResult,SheetName:propertysheetname.sheetname});
            break;
          case 'Printer':
            const printerData = await this.printerService.GetAllPrinter();
            const getallPrinter = await lastValueFrom(printerData).catch((error: HttpErrorResponse) => {
              this.isExportDone = false;
            });;
            let output: any = this.MapAPIResponse(getallPrinter.Result);
            let printersheetname=this.confgiList.configurations.find((x:any)=>x.name===element);
            this.ExportedData.push({Data:output,SheetName:printersheetname.sheetname});
            break;
            case 'Outlet':
              const outletData = await this.propertyService.GetAllOutlet();
              const getalloutlet = await lastValueFrom(outletData).catch((error: HttpErrorResponse) => {
                this.isExportDone = false;
              });;
              let result: any = this.MapAPIResponse(getalloutlet.result.single);
              let outletsheetname=this.confgiList.configurations.find((x:any)=>x.name===element);
              this.ExportedData.push({Data:result,SheetName:outletsheetname.sheetname});
              break;
            case 'Outlet Type':
              const outlettypeData = await this.printerService.GetAllOutletType();
              const getalloutlettype = await lastValueFrom(outlettypeData).catch((error: HttpErrorResponse) => {
                this.isExportDone = false;
              });;
              let outlettyperesult: any = this.MapAPIResponse(getalloutlettype.Result);
              let outlettypesheetname=this.confgiList.configurations.find((x:any)=>x.name===element);
              this.ExportedData.push({Data:outlettyperesult,SheetName:outlettypesheetname.sheetname});
              break;
          default:
            break;
        }
      }
      if (this.ExportedData.length > 0) {
        this.isExportDone = false;
        this.excelService.ExportExcel(this.ExportedData, 'ExportedData', false);
      }
    }
    else {
      this.snackbar.open('Please select Configuration', 'Close');
      this.isExportDone = false;
    }
  }


  MapAPIResponse(dataJson: any): any {
    let output: any = [];
    if (dataJson.find((x: any) => x.propertyProfile != undefined) && dataJson.find((x: any) => x.propertyProfile != null)) //Property Response
    {
      output = this.excelService.CustomMap(dataJson, (f1: any) => ({
        id: f1.extensions[1].value,
        Name: f1.propertyProfile.propertyName,
        Description: f1.propertyProfile.propertyDesc,
        Region: f1.propertyProfile.region,
        Zipcode: f1.propertyProfile.zipcode,
        PropCode: f1.extensions[0].value,
        CorpPropID: f1.extensions[0].value,
        CorpPropMessage: f1.propertyProfile.corpPropMsg,
        TimeZone: f1.propertyProfile.timeZone,
        Offset: '',
        CompExchangeLevel: f1.propertyProfile.compXchLevel,
        CasinoCode: f1.propertyProfile.oasisCasinoCode,
        ParentProperty: f1.propertyProfile.parentPropertyName,
        ChildProperty: f1.propertyProfile.childProperty,
        CalcComp: f1.propertyProfile.calcComps,
        CalPoint: f1.propertyProfile.calcPoints,
        CalTierPoint: f1.propertyProfile.calcTierPoints,
        NonCasino: f1.propertyProfile.isNonCasino,
        IncludeFreePlay: f1.propertyProfile.includeFreePlay,
        CompOnDap: f1.propertyProfile.compOnDAP,
        CompExchnageForein: f1.propertyProfile.compXchContributeForeign,
        EnableDayLightSaving: f1.propertyProfile.dayLightSavingEnabled,
        DiscComp: f1.propertyProfile.discretionaryCompsEnabled,
        IncludePromoPlayed: f1.propertyProfile.includePromoPlayed,
        TimeZoneDiff: f1.propertyProfile.timeZoneDiff,
        UniversalPromoMethod: f1.propertyProfile.universalPromoMethod,
        S2sClientURL: f1.propertyProfile.s2sClientURL,
        ListenerServiceURL: f1.propertyProfile.listenerServiceURL,
        IsEdit: false
      }));
    }
    else if (dataJson.find((x: any) => x.PrinterID != null))//Printer Response
    {
      output = this.excelService.CustomMap(dataJson, (r1: any) => ({
        PrinterID: r1.PrinterID,
        PrinterPath: r1.PrinterPath,
        PropertyCode: r1.PropertyCode,
        IsEdit: false
      }))
    }
    else if (dataJson.find((x: any) => x.posid != null))//Outlet Response
    {
      output = this.excelService.CustomMap(dataJson, (r1: any) => ({
        Id: r1.id,
        OutletName: r1.name,
        OutletDesc: r1.description,
        Posid: r1.posid,
        Form: 'CompSlip',//TODO
        Corpprop: r1.corpProp,
        Printer: r1.printerPath,
        Outlettype: r1.outletType,
        Autosettlecomp: r1.autoSettle,
        Active: r1.active,
        IsEdit: false
      }))
    }
    else if (dataJson.find((x: any) => x.OutletType != null))//Outlet type Response
    {
      output = this.excelService.CustomMap(dataJson, (r1: any) => ({
        Id: r1.OutletTypeId,
        OutletType: r1.OutletType,
        OutletTypeDesc: r1.OutletTypeDesc,
        External: r1.External,
        Freeplay: r1.Freeplay,
        Active: r1.Active,
        IsEdit: false
      }))
    }
    else {
      //TODO
    }
    return output;
  }

  ImportData(): void {
    console.info('Import Called');
    if (this.UploadedFileData.length == 0) {
      this.snackbar.open('Please choose file to import', 'Close', { duration: 3000 })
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
