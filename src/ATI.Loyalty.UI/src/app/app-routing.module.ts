import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AppComponent } from './app.component';
import { SampleUiComponent } from './components/sample-ui/sample-ui.component';
import { RewardRuleListComponent } from './components/rewardRuleList/rewardRuleList.component';

const routes: Routes = [
  { path: '', redirectTo: 'updateconfiguration', pathMatch: 'full' },  
  { path: 'updateconfiguration', component: SampleUiComponent },
  { path: 'rewardrulelist', component: RewardRuleListComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
