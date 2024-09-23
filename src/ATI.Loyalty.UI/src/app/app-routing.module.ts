import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { UpdateConfigurationComponent } from './components/update-configuration/update-configuration.component';
import { AppComponent } from './app.component';
import { SampleUiComponent } from './components/sample-ui/sample-ui.component';
import { CompslipComponent } from './components/compslip/compslip.component';

const routes: Routes = [
  { path: '', redirectTo: 'updateconfiguration', pathMatch: 'full' },
  { path: 'bak_updateconfiguration', component: UpdateConfigurationComponent },
  { path: 'updateconfiguration', component: SampleUiComponent },
  { path: 'compslip', component: CompslipComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
