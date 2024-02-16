import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { UpdateConfigurationComponent } from './components/update-configuration/update-configuration.component';
import { AppComponent } from './app.component';

const routes: Routes = [
  {path: '', redirectTo: 'updateconfiguration', pathMatch: 'full'},
  {path:'updateconfiguration',component:UpdateConfigurationComponent}
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
