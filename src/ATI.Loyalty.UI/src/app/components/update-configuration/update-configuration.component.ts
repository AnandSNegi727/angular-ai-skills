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
import { Sheetfactory } from 'src/app/models/sheetfactory';
import { Sheet } from 'src/app/abstraction/sheet';
import { AuthService } from '@aristocrat/components/auth';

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
  fileinstance: File;
  isFileUploading: boolean = false;
  fileUploaderConfig: IFileUploadConfig;
  UploadedFileData: any[] = [];
   ExportedData: any[] = [];
  showUI: boolean = false;
  configurationName: any[] = [];
  exhelper: ExcelDataValidationHelper = new ExcelDataValidationHelper();
  constructor(public excelService: ExcelService,
    private externalService: ExternalService,
    private snackbar: MatSnackBar, private httpClient: HttpClient,
    private locationStrategy: LocationStrategy,
    private authService:AuthService) {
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
  HandleFileUploaderEvents(event: any) {
    this.isFileUploading = true;
    this.fileinstance = event[0];
    if (this.fileinstance) {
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
            await this.SeedExportDataCollection(element);
          }
        }
        else {
          await this.SeedExportDataCollection(resultData);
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
  ImportData(): void {
    if (this.UploadedFileData.length == 0) {
      this.SnackbarOpen(this.snackbar, 'Please choose file to import');
    }
    else {
      this.excelService.showloader = true;
      this.excelService.BulkOperationProcess(this.UploadedFileData);
    }
  }
  DownloadError(): void {
    this.excelService.ExportErrorExcel();
  }
  //Below Code will be removed once single sign on part implemented
  private async SetEnvToken() {
    const responsedata = this.httpClient.get('' + this.locationStrategy.getBaseHref() + 'assets/temptokenfile.json')
    const getallResponse = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { });
    let param: any = getallResponse;
    environment.token = param.authtoken;
    environment.web_api_url = param.singlednsname;
    environment.propertyCode = param.propertyCode;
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
  private ReadFile() {
    this.UploadedFileData = [];
    this.fileUploaderConfig.fileUploadText = this.fileinstance.name;
    let fileReader = new FileReader();
    fileReader.readAsArrayBuffer(this.fileinstance);
    fileReader.onload = async (e) => {
      const arrayBuffer: any = fileReader.result;
      const workbook1 = new Excel.Workbook();
      await workbook1.xlsx.load(arrayBuffer);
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
          this.UploadedFileData.push({ 'Data': jsonData, 'Order': this.GetOrderFromData(sname), 'SheetName': sname });
        }
        catch (error: any) {
          this.SnackbarOpen(this.snackbar, error);
          this.isFileUploading = false;
        }
      });
      this.isFileUploading = false;
    }
  }
  private filterAddUpdateCol(item: any) {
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
  private GetOrderFromData(sheetname: string): number {
    let orderdetail: any = this.confgiList.configurations.find((x: any) => x.sheetname == sheetname);
    if (orderdetail != undefined && orderdetail != null) {
      return orderdetail.order;
    }
    else if (this.confgiList.configurations.find((x: any) => x.list != undefined)) {
      let sortorder: any;
      orderdetail = this.confgiList.configurations.filter((x: any) => x.list);
      for (let index = 0; index < orderdetail.length; index++) {
        for (let index1 = 0; index1 < orderdetail[index].list.length; index1++) {
          const element = orderdetail[index].list[index1];
          if (element.sheetname === sheetname) {
            sortorder = element.order;
            break;
          }
        }
        if (sortorder != undefined) {
          break;
        }
      }
      return sortorder;
    }
    return 1;
  }
  private async SeedExportDataCollection(element: any) {
    const responsedata = this.externalService.GetAllData(element.apiurl);
    const getallResponse = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { });
    if (getallResponse != undefined) {
      let param: any = getallResponse.result == undefined ? getallResponse.Result : getallResponse.result.single;
      let sheetclass: Sheetfactory = new Sheetfactory();
      let sheetinstance: Sheet;
      sheetinstance = sheetclass.CresteSheetInstance(element.sheetname);
      sheetinstance.MapAPIResponse(param);
      const propertyResult: any = sheetinstance.MapAPIResponse(param);
      this.ExportedData.push({ Data: propertyResult, SheetName: element.sheetname });
    }
  }
  private SnackbarOpen(snbar: MatSnackBar, snbarMessage: string) {
    this.exhelper.SnackbarOpen(snbar, snbarMessage);
  }
  logOutIDS()
  {
    this.authService.signout();
  }
}
