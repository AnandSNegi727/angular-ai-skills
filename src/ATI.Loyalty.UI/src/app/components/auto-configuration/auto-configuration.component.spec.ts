import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AutoConfigurationComponent } from './auto-configuration.component';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatCardModule } from '@angular/material/card';
import { ATDropDownModule } from '@aristocrat/components/atoms/dropdown';
import { ATButtonModule } from '@aristocrat/components/atoms/button';
import { ATFileUploaderModule } from '@aristocrat/components/molecules/file-uploader';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { HttpClient } from '@angular/common/http';
import { MatSidenavContainer, MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { CheckboxListComponent } from 'src/app/checkbox-list/checkbox-list.component';
import { ExcelUploaderComponent } from 'src/app/excel-uploader/excel-uploader.component';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { FormsModule } from '@angular/forms';
import { AuthService } from '@aristocrat/components/auth';
import { MatDialogModule } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { ExcelService } from 'src/app/services/excel.service';

describe('AutoConfigurationComponent', () => {
  let httpClient: HttpClient;
  let httpTestingController: HttpTestingController;
  let component: AutoConfigurationComponent;
  let fixture: ComponentFixture<AutoConfigurationComponent>;
  let authServiceMock: jasmine.SpyObj<AuthService>;

  let snackbarSpy: jasmine.Spy;
  let excelServiceMock: jasmine.SpyObj<ExcelService>;

  let seedExportDataCollectionSpy: jasmine.Spy;

  beforeEach(() => {

     // Create a mock for ExcelService
     excelServiceMock = jasmine.createSpyObj('ExcelService', ['BulkOperationProcess','ExportErrorExcel','ExportExcelUsingLib']);
     excelServiceMock.showloader = false; // Initial state

   
    authServiceMock = jasmine.createSpyObj('AuthService', ['verifyAuthentication', 'notifyOtherTabs','signout','logoutFromOtherApp', 'isAuthenticated']);
    authServiceMock.isAuthenticated.and.returnValue(true);
    (authServiceMock as any).user = { profile: { name: 'test.user' } };

    TestBed.configureTestingModule({
      declarations: [AutoConfigurationComponent, ExcelUploaderComponent,
                    CheckboxListComponent],
      imports: [HttpClientTestingModule ,MatSnackBarModule,MatCardModule,ATDropDownModule,ATButtonModule,ATFileUploaderModule,
                BrowserAnimationsModule,MatSidenavModule,MatToolbarModule,MatCheckboxModule,FormsModule,MatDialogModule,MatIconModule,
                MatFormFieldModule 
              ],
      providers:[{provide:AuthService,useValue: authServiceMock}]   
    });
    httpClient = TestBed.inject(HttpClient);
    httpTestingController = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(AutoConfigurationComponent);
    component = fixture.componentInstance;  
    
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });


  it('ImportData_empty', () => {
    // Set UploadedFileData to an empty array
    component.UploadedFileData = [];

    // Call the ImportData method
    component.ImportData();

    
    expect(excelServiceMock.BulkOperationProcess).not.toHaveBeenCalled();
    expect(excelServiceMock.showloader).toBeFalse();
  });

  it('ImportData_not_empty', () => {
    // Set UploadedFileData to a non-empty array
    component.UploadedFileData = [{ data:'test' }];

    // Call the ImportData method
    component.ImportData();

    expect(excelServiceMock.BulkOperationProcess).not.toHaveBeenCalled();
    
  });

  it('DownloadError', () => {
    component.DownloadError();
    
    expect(excelServiceMock.ExportErrorExcel).not.toHaveBeenCalled();
    
  }); 

  it('logOutIDS should notify other tabs and sign out', () => {
    component.logOutIDS();

    expect(authServiceMock.notifyOtherTabs).toHaveBeenCalled();
    expect(authServiceMock.signout).toHaveBeenCalled();
  });

});
