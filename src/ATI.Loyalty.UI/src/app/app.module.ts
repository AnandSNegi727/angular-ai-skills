import { APP_INITIALIZER, NgModule } from '@angular/core';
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
import { MatSidenavModule } from '@angular/material/sidenav';
import { ExcelUploaderComponent } from './excel-uploader/excel-uploader.component';
import { FormsModule } from '@angular/forms';
import { SampleUiComponent } from './components/sample-ui/sample-ui.component';
import { MatGridListModule } from '@angular/material/grid-list';
import { CheckboxListComponent } from './checkbox-list/checkbox-list.component';
import { CommonModule } from '@angular/common';
import { MatCheckboxModule } from '@angular/material/checkbox';

import {MatMenuModule} from '@angular/material/menu';
import {MatDialogModule} from '@angular/material/dialog';



import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { FlexLayoutModule } from '@angular/flex-layout';
import { CompslipComponent } from './components/compslip/compslip.component';
import { AuthService } from '@aristocrat/components/auth';
import { AuthModule } from '@aristocrat/components/auth';
import { InitializerService } from './services/initializer.service';
import { environment } from 'src/environments/environment';
import { PermissionDialogComponent } from './shared-components/permission-dialog/permission-dialog.component';

export function initializerFactory(initializer: InitializerService) {
  return () => initializer.authenticate();
}


@NgModule({
  declarations: [
    AppComponent,
    UpdateConfigurationComponent,
    SampleUiComponent,
    ExcelUploaderComponent,
    CheckboxListComponent,
    CompslipComponent,
    PermissionDialogComponent
  ],
  imports: [
    CommonModule,
    MatTabsModule,
    FlexLayoutModule,
    MatListModule,
    MatIconModule,
    MatCheckboxModule,
    MatSidenavModule,
    FormsModule,
    MatGridListModule,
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
    MatInputModule,
    MatMenuModule,
    MatDialogModule,
    AuthModule.forRoot({
      settings: environment.OIDC_CLIENT_SETTINGS,
      appName: environment.appName,
    }),
  ],
  providers: [
    {provide: APP_INITIALIZER,useFactory: initializerFactory,deps: [InitializerService],multi: true,},
    {provide: HTTP_INTERCEPTORS, useClass: HttpRequestInterceptor,multi:true},AuthService
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
