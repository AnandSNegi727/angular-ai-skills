import { Component, Input } from '@angular/core';
import { IFileUploadConfig } from '@aristocrat/components/molecules/file-uploader';
import * as XLSX from 'xlsx';
import { HttpClient } from '@angular/common/http';
import { CompService } from 'src/app/services/comp.service';
import { OutletTypeService } from 'src/app/services/outlet-type.service';
import { ExcelService } from 'src/app/services/excel.service';
import { PrinterService } from 'src/app/services/printer.service';
import { OutletType } from 'src/app/models/outlet-type';
import { delay, lastValueFrom } from 'rxjs';
import { PropertyService } from 'src/app/services/property.service';
import { BulkOperationService } from 'src/app/services/bulk-operation.service';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Property } from 'src/app/models/property';
import { MatSelectChange } from '@angular/material/select';

interface Food {
  value: string;
  viewValue: string;
}

@Component({
  selector: 'app-update-configuration',
  templateUrl: './update-configuration.component.html',
  styleUrls: ['./update-configuration.component.css']
})
export class UpdateConfigurationComponent {

  configureselection: any[] = [];
  isExportDone: boolean = false;
  isFileUploading1: boolean = false;
  loadPercentage: number = 0;//TODO
  uploadedFile: File;
  fileList: any;
  arrayBuffer: any;
  isFileUploading: boolean = false;
  getCompButtonName: string = "Get Comps"
  fileUploaderConfig: IFileUploadConfig = {
    backgroundColor: "#17a2b8",
    fileUploadText: "Select",
    seperatorText: "",
    supportedFiles: ".xlsx",
    supportedFileText: "Excel File(.xlsx)",
    uploadBtnText: "Upload",
    borderColor: "#17a2b8",
    isExtended: true
  };
  UploadedFileData: any[] = [];
  ExportedData: any[] = [];
  errorList: any[] = [];
  intervalid: any;
  messagetodisplay: string;
  progresscount: number = 0;
  IsErrorExist: boolean = false;

  EventFired(datachnage: any) {
    this.configureselection = [];
    this.configureselection.push(datachnage.value);
    console.log(this.configureselection);
  }

  constructor(private compService: CompService,
    private excelS: ExcelService,
    private prin: PrinterService,
    private propService: PropertyService,
    private bulkservice: BulkOperationService,
    private _snackBar: MatSnackBar) {
  }

  ProgressLoad(): void {
    if (this.loadPercentage == 100) {
      console.log('Item loaded');

      this.isFileUploading1 = false;
    }
    else {
      //console.log('Loading' + this.loadPercentage + '% completed');
    }
  }

  HandleFileUploaderEvents(event: any) {
    this.isFileUploading = true;
    console.log(this.isFileUploading);
    console.log('before setting file');
    this.uploadedFile = event[0];
    console.log('after setting file');
    console.log(this.isFileUploading);
    if (this.uploadedFile) {
      this.readFile();
    }
    else
      this.isFileUploading = false;
  }

  private readFile() {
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
        //console.log(XLSX.utils.sheet_to_json(worksheet, { raw: true }));
        this.UploadedFileData.push(XLSX.utils.sheet_to_json(worksheet, { raw: true }));
        console.debug(this.UploadedFileData);
        this.fileList = [];
        this.isFileUploading = false;
      }
    }
  }
  getComps() {
    this.compService.getCompItems()
      .subscribe((res: any) => {
        console.log(res);
      });
  }


  async ExportData() {
    this._snackBar.dismiss();
    this.isExportDone = true;
    this.ExportedData = [];
    console.log(this.configureselection)
    if (this.configureselection[0] != undefined && this.configureselection[0] != null && this.configureselection[0].length > 0) {
      for (let index = 0; index < this.configureselection[0].length; index++) {
        let element = this.configureselection[0][index];
        console.log(element)
        switch (element) {
          case 'Property':
            const propertyData = this.propService.GetAllProperty();
            const getAllProp = await lastValueFrom(propertyData);
            console.log(getAllProp);
            let propertyResult: any = this.MapAPIResponse(getAllProp.result.single);
            this.ExportedData.push(propertyResult);
            break;
          case 'Printer':
            const printerData = await this.prin.GetAllPrinter();
            const getallPrinter = await lastValueFrom(printerData);
            let output: any = this.MapAPIResponse(getallPrinter.Result);
            this.ExportedData.push(output);
            break;
          default:
            break;
        }
      }
      if (this.ExportedData.length > 0) {
        this.isExportDone = false;

        this.excelS.ExportExcel(this.ExportedData,'ExportedData',false);
      }
    }
    else {
      this._snackBar.open('Please select Configuration', 'Close');
      this.isExportDone = false;
    }
    console.log(this.ExportedData);
  }


  MapAPIResponse(dataJson: any): any {
    let output: any = [];
    if (dataJson.find((x: any) => x.propertyProfile != undefined) && dataJson.find((x: any) => x.propertyProfile != null)) //Property Response
    {
      output = this.excelS.CustomMap(dataJson, (f1: any) => ({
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
      output = this.excelS.CustomMap(dataJson, (r1: any) => ({
        PrinterID: r1.PrinterID,
        PrinterPath: r1.PrinterPath,
        PropertyCode: r1.PropertyCode,
        IsEdit: false
      }))
    }
    return output;
  }

  ImportData(): void {
    this.isFileUploading1 = true;
    console.info('Import Called');
    this.excelS.BulkOperationProcess(this.UploadedFileData)
      .subscribe((res) => {
        console.log(res.result.single.responses[0].body);
        let bulkidprocess: string = res.result.single.responses[0].body.bulkId;
        if (bulkidprocess != null) {
          this.CallGetBulkOperation(bulkidprocess);
        }
      });
  }


  private CallGetBulkOperation(bulkidprocess: string) {
    if (this.isFileUploading1) {
      if (!this.intervalid) {
        this.intervalid = setInterval(() => {

          if (this.loadPercentage < 100) {
            this.bulkservice.GetBulkOperationDetail(bulkidprocess)
              .subscribe(
                (r1: any) => {
                  console.log('Bulk id response ' + JSON.stringify(r1.result.single.responses)
                  );

                  if (r1.result.single.responses[0].body.BulkStatus == 'Done') {
                    this.isFileUploading1 = false;
                    clearInterval(this.intervalid);

                    for (let index = 0; index < r1.result.single.responses.length; index++) {
                      let element = r1.result.single.responses[index];
                      if (element.body.errors != null && element.body.errors.length > 0) {
                        this.IsErrorExist = true;
                        this.messagetodisplay = 'Saved successfully with errors!'

                        this.errorList.push({ RequestCoorelationid: element.id, exception: element.body.errors[0].message == null ? element.body.errors[0].detail : element.body.errors[0].message })
                      }
                      else if (element.body.success == true) {
                        this.messagetodisplay = this.messagetodisplay == '' ? 'Saved successfully!' : this.messagetodisplay;
                      }
                    }
                    this._snackBar.open(this.messagetodisplay, 'close');
                  }



                  // for (let index = 0; index < r1.result.single.responses.length; index++) {
                  //   let element = r1.result.single.responses[index];
                  //   if (element.body != null && element.body.BulkStatus == 'Done') {
                  //     this.progresscount=r1.result.single.responses.length-1;


                  //     this._snackBar.open(this.messagetodisplay,'close');

                  //     continue;
                  //   }
                  //   else if (element.body.success == false && element.body.errors != null
                  //     && r1.result.single.responses[0].body.BulkStatus == 'Done') {
                  //     this.IsErrorExist=true;
                  //     console.log(element.body.errors[0]);

                  //     if(element.body.errors != null && element.body.errors.length>0)
                  //     {
                  //       this.messagetodisplay='Saved successfully with errors!'
                  //     }
                  //     else
                  //     {
                  //       this.messagetodisplay='Saved successfully'
                  //     }

                  //     this.errorList.push({RequestCoorelationid:element.id, exception: element.body.errors[0].message})
                  //   }
                  //   else if (element.body.success == true)
                  //   {

                  //   }
                  //   this.loadPercentage = this.loadPercentage + 1;

                  // }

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

  clearl() {
    clearInterval(this.intervalid);
  }

  DownloadError() {
    console.info('Download error logic comes here');
    this.excelS.ExportErrorExcel(this.errorList);

  }
}
