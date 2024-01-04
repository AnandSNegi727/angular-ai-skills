import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { UpdateConfigurationComponent } from './components/update-configuration/update-configuration.component';
import {ATTitleModule} from '@aristocrat/components/atoms/title'
@NgModule({
  declarations: [
    AppComponent,
    UpdateConfigurationComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    ATTitleModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
