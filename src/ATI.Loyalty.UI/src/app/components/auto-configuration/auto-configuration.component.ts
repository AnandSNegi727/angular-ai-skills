import { ChangeDetectorRef, Component, ViewChild, ViewEncapsulation } from '@angular/core';
import { IFileUploadConfig } from '@aristocrat/components/molecules/file-uploader';
import { ExcelService } from 'src/app/services/excel.service';
import { lastValueFrom } from 'rxjs';
import { ExternalService } from 'src/app/services/external.service';
import * as Excel from 'exceljs';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import * as jsonConfigListData from 'src/assets/configurationlist.json'
import * as jsonfiluploadConfigData from 'src/assets/fileuploadconfig.json'
import { IDropdownConfig } from '@aristocrat/components/atoms/dropdown';
import { Configuiconstant } from 'src/app/shared/constants/Configuiconstant';
import { LocationStrategy } from '@angular/common';
import { environment } from 'src/environments/environment';
import { ExcelDataValidationHelper } from 'src/app/helpers/ExcelDataValidationHelper';
import { Sheetfactory } from 'src/app/models/sheetfactory';
import { Sheet } from 'src/app/abstraction/sheet';
import { BreakpointObserver, Breakpoints, MediaMatcher } from '@angular/cdk/layout';
import { AuthService } from '@aristocrat/components/auth';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { PermissionDialogComponent } from 'src/app/shared-components/permission-dialog/permission-dialog.component';
import { CompslipComponent } from '../compslip/compslip.component';
import { RewardRuleConstant } from 'src/app/shared/constants/rewardRuleConstant';
import { writeLogoutTrace } from 'src/app/utils/logout-trace';

@Component({
  selector: 'app-auto-configuration',
  templateUrl: './auto-configuration.component.html',
  styleUrls: ['./auto-configuration.component.css'],
  encapsulation: ViewEncapsulation.None
})
export class AutoConfigurationComponent {
  private readonly logoutLogPrefix = '[LogoutSync][LoyaltyUI][AutoConfiguration]';
  private readonly logoutCallbackExpectedKey = 'loyaltyui.logoutCallbackExpected';
closecompslippreview() {
  this.child.closecompslippreview()
}
  @ViewChild(CompslipComponent) child!: CompslipComponent;
previewcompslip() {
  this.child.previewcompslip(); 
}

  htmlstring: string = ''
  showcompslip: boolean = false;
  printTemplate: string;
  isCompslipPreviewRemoved(selectedRadioButtonValue: boolean): void {
    this.showcompslip = selectedRadioButtonValue;
  }  
  isMobile: boolean;
  checkboxItems: { label: string, isChecked: boolean }[] = [];
  fileUploaderConfig: IFileUploadConfig;
  locationDropdownConfig: IDropdownConfig;
  confgiList: any = JSON.parse(JSON.stringify(jsonConfigListData));
  ddlconfgiList: any = jsonfiluploadConfigData;
  configureselection: any[] = [];
  fileinstance: File;
  UploadedFileData: any[] = [];
  ExportedData: any[] = [];
  configurationName: any[] = [];
  exhelper: ExcelDataValidationHelper = new ExcelDataValidationHelper();
  loggedinusername:string|undefined;
  isExportDone: boolean = false;
  activeTab: 'Export' | 'Import' = 'Export';
  isMasterSelect: boolean = false;
  checkedItems: { label: string, isChecked: boolean }[] = [];
  constructor(public excelService: ExcelService,
    private externalService: ExternalService,
    private httpClient: HttpClient,
    private locationStrategy: LocationStrategy, changeDetectorRef: ChangeDetectorRef, media: MediaMatcher,
    private breakpointObserver: BreakpointObserver,private authService:AuthService,
    private dialog: MatDialog
    ) {

    this.breakpointObserver.observe([
      Breakpoints.Handset
    ]).subscribe(result => {
      this.isMobile = result.matches;
    });


    if(!environment.isAutoConfigAllowed || !this.authService.isAuthenticated())
    { 
      this.loggedinusername=this.authService.user?.profile.name     
      const dialogConfig = new MatDialogConfig();
      dialogConfig.disableClose = true;
       dialogConfig.width='35%'
      this.dialog.open(PermissionDialogComponent,dialogConfig)    
    }
    else
    { 
      this.loggedinusername=this.authService.user?.profile.name   
    }
  }

  checkUncheckAll() {
    for (var i = 0; i < this.checkboxItems.length; i++) {
      this.checkboxItems[i].isChecked = this.isMasterSelect;
    }
    this.getCheckedItemList();
  }


  isAllSelected() {
    this.isMasterSelect = this.checkboxItems.every(function (item: any) {
      return item.isChecked == true;
    })
    this.getCheckedItemList();
  }

  getCheckedItemList() {
    this.configureselection = [];
    for (var i = 0; i < this.checkboxItems.length; i++) {
      if (this.checkboxItems[i].isChecked)
        this.configureselection.push(this.checkboxItems[i]);
    }
  }

  getSelectedItems(value: any) {
    this.configureselection = [];
    this.configureselection.push(value);
  }

  public ngOnInit(): void {
    this.confgiList.configurations = this.confgiList.configurations.filter((x: any) => x.name !== RewardRuleConstant.REWARDRULELISTSHEETNAME);
    this.locationDropdownConfig = {
      id:"",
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
      separatorText: "",
      supportedFiles: this.ddlconfgiList.supportedFiles,
      supportedFileText: this.ddlconfgiList.supportedFileText,
      uploadBtnText: this.ddlconfgiList.uploadBtnText,
      borderColor: this.ddlconfgiList.borderColor,
      isExtended: true
    }
    this.locationDropdownConfig?.list?.forEach(x => {
      this.checkboxItems.push({ label: x.name, isChecked: x.isSelected });
    })   
    this.SetEnvToken();    
  }

  async ExportData() {
    this.isExportDone = true;
    this.ExportedData = [];
    if (this.configureselection != undefined && this.configureselection != null && this.configureselection.length > 0) {
      for (let index = 0; index < this.configureselection.length; index++) {
        let element = this.configureselection[index].label;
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
        const key = 'SheetName';
        const arrayUniqueByKey = [...new Map(this.ExportedData.map(item =>
          [item[key], item])).values()];
        this.ExportedData = arrayUniqueByKey;
        this.isExportDone = false;
        this.excelService.ExportExcelUsingLib(this.ExportedData, false);       

        //Comp slip display
        this.showcompslip = this.configureselection.some((e: any) => e.label === Configuiconstant.COMPSLIP && e.isChecked === true);
        if (this.showcompslip === true) {
          let d1 = this.ExportedData.find(e => e.SheetName === Configuiconstant.COMPSLIP);          
          this.printTemplate = d1.Data[0].FormXML;          
        }
      }
      else {
        this.isExportDone = false;
        this.excelService.openErrorSnackbar();
      }
    }
    else {
      this.isExportDone = false;
      this.excelService.openErrorSnackbar("Please select Configuration");
    }
  }

  ImportData(): void {
    if (this.UploadedFileData.length == 0) {
      this.excelService.openErrorSnackbar("Please choose file to import");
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
    //environment.token = param.authtoken
    //environment.web_api_url = param.singlednsname
    //environment.propertyCode = param.propertyCode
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
          this.excelService.openErrorSnackbar(error);
          this.excelService.isFileUploading.next(false);
        }
      });
      this.excelService.isFileUploading.next(false);
    }
  }

  private filterAddUpdateCol(item: any) {
    try {
      let invalidEntries = 0;
      if (item[Configuiconstant.EXCELFIRSTCOLNAME] == undefined || item[Configuiconstant.EXCELFIRSTCOLNAME] == null) {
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
    if (orderdetail != undefined && orderdetail != null && orderdetail.order!=undefined) {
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
      const propertyResult: any = sheetinstance.MapAPIResponse(param);
      this.ExportedData.push({ Data: propertyResult, SheetName: element.sheetname });
    }
  }

  getUploadedFile(value: any) {
    if (value != null && value != undefined) {
      this.fileinstance = value;
      this.ReadFile();
    } else
      this.UploadedFileData = [];
  }
  logOutIDS()
  {
    writeLogoutTrace(this.logoutLogPrefix, 'LogOutIDS.Start', {
      userName: this.authService.user?.profile?.name,
      href: window.location.href
    });
    sessionStorage.setItem(this.logoutCallbackExpectedKey, 'true');
    writeLogoutTrace(this.logoutLogPrefix, 'LogOutIDS.LogoutCallbackMarked');
    
    //this.authService.signout();
    window.location.href = environment.web_app_logout_url;
    this.authService.notifyOtherTabs();
    writeLogoutTrace(this.logoutLogPrefix, 'LogOutIDS.NotifyOtherTabs');
    writeLogoutTrace(this.logoutLogPrefix, 'LogOutIDS.SignoutRedirectTriggered');
  }
}
