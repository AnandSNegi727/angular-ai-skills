import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { UpdateConfigurationComponent } from './components/update-configuration/update-configuration.component';
import {ATTitleModule} from '@aristocrat/components/atoms/title';
 import { HttpClientModule } from '@angular/common/http';
import {ATFileUploaderModule} from '@aristocrat/components/molecules/file-uploader'
import {ATButtonModule} from '@aristocrat/components/atoms/button'
import {MatProgressSpinnerModule} from '@angular/material/progress-spinner'
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { HttpRequestInterceptor } from './interceptors/http-request.interceptor';
import {MatFormFieldModule} from '@angular/material/form-field';
import {MatSelectModule} from '@angular/material/select';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import {MatCardModule} from '@angular/material/card';
import {MatToolbarModule} from '@angular/material/toolbar';
import {MatRadioModule} from '@angular/material/radio';
import {MatDatepickerModule} from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import {MatButtonModule} from '@angular/material/button';

import {ATDropDownModule} from '@aristocrat/components/atoms/dropdown'

import {MatProgressBarModule} from '@angular/material/progress-bar';
import {MatSnackBarModule} from '@angular/material/snack-bar';



@NgModule({
  declarations: [
    AppComponent,
    UpdateConfigurationComponent,
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    ATTitleModule,
    HttpClientModule,
    ATFileUploaderModule,
    ATButtonModule,
    MatProgressSpinnerModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule,
    BrowserAnimationsModule,
    MatCardModule
    ,MatToolbarModule,
    MatRadioModule,
    MatDatepickerModule,
    MatProgressBarModule,
    ATDropDownModule,
    MatSnackBarModule,
    MatInputModule
  ],
  providers: [
    {provide: HTTP_INTERCEPTORS, useClass: HttpRequestInterceptor,multi:true}
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
