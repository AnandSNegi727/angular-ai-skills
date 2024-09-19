import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SampleUiComponent } from './sample-ui.component';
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

describe('SampleUiComponent', () => {
  let httpClient: HttpClient;
  let httpTestingController: HttpTestingController;
  let component: SampleUiComponent;
  let fixture: ComponentFixture<SampleUiComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [SampleUiComponent, ExcelUploaderComponent,
                    CheckboxListComponent],
      imports: [HttpClientTestingModule ,MatSnackBarModule,MatCardModule,ATDropDownModule,ATButtonModule,ATFileUploaderModule,
                BrowserAnimationsModule,MatSidenavModule,MatToolbarModule,MatCheckboxModule,FormsModule]
    });
    httpClient = TestBed.inject(HttpClient);
    httpTestingController = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(SampleUiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
