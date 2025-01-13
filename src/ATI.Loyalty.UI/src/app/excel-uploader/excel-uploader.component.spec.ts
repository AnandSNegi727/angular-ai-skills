import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ExcelUploaderComponent } from './excel-uploader.component';
import { HttpClient } from '@angular/common/http';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatCardModule } from '@angular/material/card';
import { ATDropDownModule } from '@aristocrat/components/atoms/dropdown';
import { ATButtonModule } from '@aristocrat/components/atoms/button';
import { ATFileUploaderModule } from '@aristocrat/components/molecules/file-uploader';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { FormsModule } from '@angular/forms';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

describe('ExcelUploaderComponent', () => {
  let httpClient: HttpClient;
  let httpTestingController: HttpTestingController;
  let component: ExcelUploaderComponent;
  let fixture: ComponentFixture<ExcelUploaderComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [ExcelUploaderComponent],
      imports: [HttpClientTestingModule ,ATFileUploaderModule,
        BrowserAnimationsModule,MatProgressSpinnerModule,MatSnackBarModule]
    });
    fixture = TestBed.createComponent(ExcelUploaderComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {

    component.validateExcel({name:'test.xlsx'})

    component.onDeleteFile()

    const mockEvent = {
      preventDefault: jasmine.createSpy('preventDefault'),
      dataTransfer: {
        files: [new File([''], 'test.xlsx', { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })]
      }
    } as any;

    component.onDropFile(mockEvent);

    component.onDragOver(mockEvent);

    component.HandleFileUploaderEvents(mockEvent);

    // Verify that preventDefault was called
    expect(mockEvent.preventDefault).toHaveBeenCalled();

    expect(component).toBeTruthy();
  });
});
