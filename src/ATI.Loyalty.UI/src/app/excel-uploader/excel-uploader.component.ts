import { Component, EventEmitter, Input, Output, ViewEncapsulation } from '@angular/core';
import { IFileUploadConfig } from '@aristocrat/components/molecules/file-uploader';
import * as jsonfiluploadConfigData from 'src/assets/fileuploadconfig.json'
import { MatSnackBar } from '@angular/material/snack-bar';
import { ExcelService } from '../services/excel.service';
import { ExcelDataValidationHelper } from '../helpers/ExcelDataValidationHelper';

@Component({
  selector: 'app-excel-uploader',
  templateUrl: './excel-uploader.component.html',
  styleUrls: ['./excel-uploader.component.css'],
  encapsulation: ViewEncapsulation.None
})
export class ExcelUploaderComponent {
  @Input() isMobileView: boolean = false;
  ddlconfgiList: any = jsonfiluploadConfigData;
  exhelper: ExcelDataValidationHelper = new ExcelDataValidationHelper();
  fileUploaderConfig: IFileUploadConfig;
  selectedFileName: string = "";
  @Output() uploadedFile: EventEmitter<any> = new EventEmitter();
  isFileUploading: boolean = false;
  isRefereshUpload = true;
  constructor(public excelService: ExcelService, private snackbar: MatSnackBar) {
    this.excelService.getIsFileUploading.subscribe(value => this.isFileUploading = value);

    this.excelService.refreshUploader.subscribe(value => {
      if (value == true)
        this.onDeleteFile();
    })
  }
  public ngOnInit(): void {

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
  }

  HandleFileUploaderEvents(event: any) {
    this.excelService.isFileUploading.next(true);
    if (event[0]) {
      this.validateExcel(event[0]);
    }
  }

  private SnackbarOpen(snbar: MatSnackBar, snbarMessage: string, cssclassname: string = 'custom-snackbar') {
    this.exhelper.SnackbarOpen(snbar, snbarMessage, cssclassname);
  }

  onDragOver(event: any): void {
    event.preventDefault();
  }

  onDropFile(event: any): void {
    this.excelService.isFileUploading.next(true);
    event.preventDefault();
    const file = event.dataTransfer.files[0];
    if (file) {
      this.validateExcel(file);
    }
  }

  onDeleteFile(): void {
    this.selectedFileName = "";
    this.uploadedFile.emit(null);
    this.excelService.isFileUploading.next(false);
    this.isRefereshUpload = false;
    setTimeout(() => {
      this.isRefereshUpload = true;
    }, 0);
  }

  validateExcel(data: any) {
    if (data.name.split('.')[1] === 'xlsx') {
      this.selectedFileName = data.name;
      this.excelService.isFileUploading.next(false);
      this.uploadedFile.emit(data);
    }
    else {
      this.SnackbarOpen(this.snackbar, 'Please select only xlsx file', 'error-snackbar');
      this.selectedFileName = "";
      this.excelService.isFileUploading.next(false);
    }
  }
}
