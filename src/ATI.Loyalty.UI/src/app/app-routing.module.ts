import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AutoConfigurationComponent } from './components/auto-configuration/auto-configuration.component';
import { LoggedOutComponent } from './components/logged-out/logged-out.component';
import { RewardRuleListComponent } from './components/rewardRuleList/rewardRuleList.component';
import { RewardruleComponent } from './components/rewardrule/rewardrule.component';
import { PageNotFoundComponent } from './components/pagenotfound/pagenotfound.component';
import { queryParamGuard } from './guards/query-param.guard';

const routes: Routes = [
  { path: '', redirectTo: 'rewardrulelist', pathMatch: 'full' },  
  { path: 'loggedout', component: LoggedOutComponent },
  { path: '', redirectTo: 'rewardrulelist', pathMatch: 'full' },
  { path: 'updateconfiguration', component: AutoConfigurationComponent },
  { path: 'rewardrulelist', component: RewardRuleListComponent, canActivate: [queryParamGuard] },
  { path: 'rewardrule', component: RewardruleComponent, canActivate: [queryParamGuard] },
  { path: 'PageNotFound', component: PageNotFoundComponent },
  { path: '**', redirectTo: 'PageNotFound' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
