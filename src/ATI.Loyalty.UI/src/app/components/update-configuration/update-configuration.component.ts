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
  errorList: any[] = [];
  intervalid: any;
  messagetodisplay: string;
  progresscount: number = 0;
  isErrorExist: boolean = false;
  showUI: boolean = false;
  configurationName: any[] = []

  constructor(private excelService: ExcelService,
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
        var first_sheet_name = workbook.SheetNames[index];
        var worksheet = workbook.Sheets[first_sheet_name];
        this.UploadedFileData.push(XLSX.utils.sheet_to_json(worksheet, { raw: true }));
        console.debug(this.UploadedFileData);
        this.isFileUploading = false;
      }
    }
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
            this.ExportedData.push(propertyResult);
            break;
          case 'Printer':
            const printerData = await this.printerService.GetAllPrinter();
            const getallPrinter = await lastValueFrom(printerData).catch((error: HttpErrorResponse) => {
              this.isExportDone = false;
            });;
            let output: any = this.MapAPIResponse(getallPrinter.Result);
            this.ExportedData.push(output);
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
    return output;
  }

  ImportData(): void {
    console.info('Import Called');
    if (this.UploadedFileData.length == 0) {
      this.snackbar.open('Please choose file to import', 'Close', { duration: 3000 })
    }
    else {
      this.isFileImportDone = true;
      this.excelService.BulkOperationProcess(this.UploadedFileData)
        .subscribe
        (
          (res) => {
            let bulkidprocess: string = res.result.single.responses[0].body.bulkId;
            if (bulkidprocess != null) {
              this.CallGetBulkOperation(bulkidprocess);
            }
          }, (error: HttpErrorResponse) => { this.isFileImportDone = false; console.log('Somthing went wrong: ' + error.message) });
    }
  }


  private CallGetBulkOperation(bulkidprocess: string) {
    if (this.isFileImportDone) {
      if (!this.intervalid) {
        this.intervalid = setInterval(() => {

          if (this.loadPercentage < 100) {
            this.bulkOperationService.GetBulkOperationDetail(bulkidprocess)
              .subscribe(
                (r1: any) => {

                  if (r1.result.single.responses[0].body.BulkStatus == 'Done') {
                    this.isFileImportDone = false;
                    clearInterval(this.intervalid);

                    for (let index = 0; index < r1.result.single.responses.length; index++) {
                      let element = r1.result.single.responses[index];
                      if (element.body.errors != null && element.body.errors.length > 0) {
                        this.isErrorExist = true;
                        this.messagetodisplay = 'Saved successfully with errors!'

                        this.errorList.push({ RequestCoorelationid: element.id, exception: element.body.errors[0].message == null ? element.body.errors[0].detail : element.body.errors[0].message })
                      }
                      else if (element.body.success == true) {
                        this.messagetodisplay = this.messagetodisplay == '' ? 'Saved successfully!' : this.messagetodisplay;
                      }
                    }
                    this.snackbar.open(this.messagetodisplay, 'close');
                  }

                }
              );
          }
          else {
            clearInterval(this.intervalid);
          }
        }, 5000);
      }
    }
  }

  DownloadError() {
    console.info('Download error logic comes here');
    this.excelService.ExportErrorExcel(this.errorList);

  }
}
