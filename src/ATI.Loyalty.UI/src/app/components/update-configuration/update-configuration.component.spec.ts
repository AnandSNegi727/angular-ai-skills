import { ComponentFixture, TestBed } from '@angular/core/testing';
import { UpdateConfigurationComponent } from './update-configuration.component';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatCardMdImage, MatCardModule } from '@angular/material/card';
import { ATDropDownModule } from '@aristocrat/components/atoms/dropdown';
import { ATButtonModule } from '@aristocrat/components/atoms/button';
import { ATFileUploaderModule } from '@aristocrat/components/molecules/file-uploader';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';


describe('UpdateConfigurationComponent', () => {

  let httpClient: HttpClient;
  let httpTestingController: HttpTestingController;
  let component: UpdateConfigurationComponent;
  let fixture: ComponentFixture<UpdateConfigurationComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [UpdateConfigurationComponent],
      imports: [ HttpClientTestingModule ,MatSnackBarModule,MatCardModule,ATDropDownModule,ATButtonModule,ATFileUploaderModule,BrowserAnimationsModule]
    });
    httpClient = TestBed.inject(HttpClient);
    httpTestingController = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(UpdateConfigurationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
