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
import { AuthService } from '@aristocrat/components/auth';
import { AuthModule } from '@aristocrat/components/auth';
import { InitializerService } from './services/initializer.service';
import { environment } from 'src/environments/environment';

export function initializerFactory(initializer: InitializerService) {
  return () => initializer.authenticate();
}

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
    AuthModule.forRoot({
      settings: environment.OIDC_CLIENT_SETTINGS,
      appName: environment.appName,
    }),
  ],
  providers: [
    {
      provide: APP_INITIALIZER,
      useFactory: initializerFactory,
      deps: [InitializerService],
      multi: true,
    },
    {provide: HTTP_INTERCEPTORS, useClass: HttpRequestInterceptor,multi:true},
    AuthService,
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
