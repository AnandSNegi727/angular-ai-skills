import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AppComponent } from './app.component';
import { SampleUiComponent } from './components/sample-ui/sample-ui.component';

const routes: Routes = [
  { path: '', redirectTo: 'updateconfiguration', pathMatch: 'full' },  
  { path: 'updateconfiguration', component: SampleUiComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
