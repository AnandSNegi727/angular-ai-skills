import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SampleUiComponent } from './components/sample-ui/sample-ui.component';
import { RewardRuleListComponent } from './components/rewardRuleList/rewardRuleList.component';
import { RewardruleComponent } from './components/rewardrule/rewardrule.component';
import { PermissiondeniedComponent } from './components/permissiondenied/permissiondenied.component';

const routes: Routes = [
  { path: '', redirectTo: 'rewardrulelist', pathMatch: 'full' },  
  { path: 'updateconfiguration', component: SampleUiComponent },
  { path: 'rewardrulelist', component: RewardRuleListComponent },
  { path: 'rewardrule', component: RewardruleComponent },
  { path: 'permissiondenied', component: PermissiondeniedComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
