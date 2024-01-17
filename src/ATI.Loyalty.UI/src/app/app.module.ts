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
    MatProgressSpinnerModule
  ],
  providers: [
    {provide: HTTP_INTERCEPTORS, useClass: HttpRequestInterceptor,multi:true}
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
