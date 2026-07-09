
import { ATHeaderModule } from '@aristocrat/components/organisms/shell/header';
import { ATShellModule } from '@aristocrat/components/organisms/shell/at-shell';
import { ATModalDialogModule } from '@aristocrat/components/organisms/modal-dialog'
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';
import { CommonTranslateService } from 'src/common/services/common-translate.service';
import { AtiTranslationLoader } from 'src/common/translate.loader';

import { ATSnackbarModule } from '@aristocrat/components/organisms/snackbar';
import { ATFooterModule } from '@aristocrat/components/organisms/shell/footer';
import { ATSidenavModule } from '@aristocrat/components/organisms/shell/sidenav';
import { ATInputFieldModule } from '@aristocrat/components/atoms/input-field';import { APP_INITIALIZER, NgModule } from '@angular/core';
import { BrowserModule, DomSanitizer } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import {ATTitleModule} from '@aristocrat/components/atoms/title';
import {ATSearchBarModule} from '@aristocrat/components/atoms/search-bar';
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
import { AutoConfigurationComponent } from './components/auto-configuration/auto-configuration.component';
import { MatGridListModule } from '@angular/material/grid-list';
import { CheckboxListComponent } from './checkbox-list/checkbox-list.component';
import { CommonModule } from '@angular/common';
import { MatCheckboxModule } from '@angular/material/checkbox';

import {MatMenuModule} from '@angular/material/menu';
import {MatDialogModule} from '@angular/material/dialog';
import { ATAccordionModule } from '@aristocrat/components/molecules/accordion';


import { MatListModule } from '@angular/material/list';
import { MatIconModule, MatIconRegistry } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { FlexLayoutModule } from '@angular/flex-layout';
import { CompslipComponent } from './components/compslip/compslip.component';
import { AuthService } from '@aristocrat/components/auth';
import { AuthModule } from '@aristocrat/components/auth';
import { InitializerService } from './services/initializer.service';
import { environment } from 'src/environments/environment';
import { PermissionDialogComponent } from './shared-components/permission-dialog/permission-dialog.component';
import { RewardRuleListComponent } from './components/rewardRuleList/rewardRuleList.component';
import { ReactiveFormsModule } from '@angular/forms';
import { ATDatePickerModule } from '@aristocrat/components/atoms/date-picker';
import { ATDateTimePickerModule } from '@aristocrat/components/atoms/date-time-picker';
import { ATTimePickerModule } from '@aristocrat/components/atoms/time-picker';
import { ATCheckboxModule } from '@aristocrat/components/atoms/checkbox';
import { ATTableModule } from '@aristocrat/components/molecules/table';
import {ATProgressStepperModule} from '@aristocrat/components/molecules/progress-stepper';
import { ATLabelModule } from '@aristocrat/components/atoms/label';
import { RewardruleformComponent } from './components/rewardruleform/rewardruleform.component';
import { ATPaginationModule } from '@aristocrat/components/molecules/pagination';
import { AtCustomTableModule } from '@aristocrat/components/molecules/customtable';
import { RewardRuleEligibilityComponent } from './components/reward-rule-eligibility/reward-rule-eligibility.component';
import { RewardruleComponent } from './components/rewardrule/rewardrule.component';
import { ATRadioButtonModule } from '@aristocrat/components/atoms/radio-button';
import { PermissiondeniedComponent } from './components/permissiondenied/permissiondenied.component';
import { PageNotFoundComponent } from './components/pagenotfound/pagenotfound.component';
import { MultiplierscreenComponent } from './components/multiplierscreen/multiplierscreen.component';
import { RewardrulepreviewComponent } from './components/rewardrulepreview/rewardrulepreview.component';
import { RewardRuleCriteriaComponent } from './components/reward-rule-criteria/reward-rule-criteria.component';
import { BucketearningComponent } from './components/bucketearning/bucketearning.component';
import { SummaryScreenComponent } from './components/summary-screen/summary-screen.component';
import { PeriodicAwardComponent } from './components/periodic-award/periodic-award.component';
import { EnvironmentConfig } from '@aristocrat/components/cookie-auth';
import { ATTextAreaModule } from '@aristocrat/components/atoms/text-area';
import { ATTooltipModule } from '@aristocrat/components/atoms/tooltip';
import { ATSpinnerModule } from '@aristocrat/components/atoms/spinner';
import { LoggedOutComponent } from './components/logged-out/logged-out.component';
export function initializerFactory(initializer: InitializerService) {
  return () => initializer.authenticate();
}


export function customTranslateLoader(http: HttpClient, commonTranslate: CommonTranslateService) {
  return new AtiTranslationLoader(http, './assets/i18n', '/global/', commonTranslate);
}
@NgModule({
  declarations: [
    AppComponent,
    AutoConfigurationComponent,
    ExcelUploaderComponent,
    CheckboxListComponent,
    CompslipComponent,
    PermissionDialogComponent,
    RewardRuleListComponent,
    RewardruleformComponent,
    RewardRuleEligibilityComponent,
    RewardruleComponent,
    PermissiondeniedComponent,
    PageNotFoundComponent,
    MultiplierscreenComponent,
    RewardrulepreviewComponent,
    RewardRuleCriteriaComponent,
    BucketearningComponent,
    SummaryScreenComponent,
    PeriodicAwardComponent,
    LoggedOutComponent
  ],
  imports: [CommonModule,
    ATPaginationModule,
    AtCustomTableModule,
    ATModalDialogModule,
    ATRadioButtonModule,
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
    ATTooltipModule,
    ATSpinnerModule,
    ATFileUploaderModule,
    ATButtonModule,
    ATTableModule,
    ATProgressStepperModule,
    MatProgressSpinnerModule,
    ATSearchBarModule,
    MatFormFieldModule,
    MatSelectModule,
    BrowserAnimationsModule,
    MatCardModule
    ,MatToolbarModule,
    MatRadioModule,
    MatDatepickerModule,
    ATLabelModule,
    MatProgressBarModule,
    ATDropDownModule,
    MatSnackBarModule,
    MatInputModule,
    MatMenuModule,
    MatDialogModule,
    ATDatePickerModule,
    ATDateTimePickerModule,
    ATTimePickerModule,
    ReactiveFormsModule,
    ATCheckboxModule,
    ATAccordionModule,
    ATTextAreaModule,
    AuthModule.forRoot({
      settings: environment.OIDC_CLIENT_SETTINGS,
      appName: environment.appName,
    }),HttpClientModule,
    ATHeaderModule,
    ATShellModule,
    BrowserAnimationsModule,
    CommonModule,
    MatToolbarModule,
    ATButtonModule,
    ATFooterModule,
    ATSidenavModule,
    ATInputFieldModule,
    ATSnackbarModule,
    TranslateModule.forRoot({
      defaultLanguage: environment.language || 'en-US',
      loader: {
        provide: TranslateLoader,
        useFactory: customTranslateLoader,
        deps: [HttpClient, CommonTranslateService],
      },
    })],
  providers: [
    {provide: APP_INITIALIZER,useFactory: initializerFactory,
      deps: [InitializerService], multi: true,
    },
    {
      provide: EnvironmentConfig,
      useValue: environment
    },
    {provide: HTTP_INTERCEPTORS, useClass: HttpRequestInterceptor,multi:true},AuthService
  ],
  bootstrap: [AppComponent]
})
export class AppModule {
  constructor(
    private matIconRegistry: MatIconRegistry,
    private sanitizer: DomSanitizer
  ) {
    this.registerIcons();
  }
  private registerIcons() {
    this.matIconRegistry.addSvgIcon(
      'dropdown-icon',
      this.sanitizer.bypassSecurityTrustResourceUrl('assets/Down.svg')
    );
  } }
