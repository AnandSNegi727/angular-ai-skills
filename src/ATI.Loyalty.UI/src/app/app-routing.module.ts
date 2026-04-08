import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SampleUiComponent } from './components/auto-configuration/auto-configuration.component';
import { RewardRuleListComponent } from './components/rewardRuleList/rewardRuleList.component';
import { RewardruleComponent } from './components/rewardrule/rewardrule.component';

const routes: Routes = [
  { path: '', redirectTo: 'rewardrulelist', pathMatch: 'full' },  
  { path: 'updateconfiguration', component: SampleUiComponent },
  { path: 'rewardrulelist', component: RewardRuleListComponent },
  { path: 'rewardrule', component: RewardruleComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
