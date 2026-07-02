import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DynamicControlsResponse, EnrollmentOtherConfigurationResponse, Properties, RewardRule, RewardRuleListResponse, RewardRuleResponse, RewardRuleStatus } from '../models/rewardrule';
import { RewardRuleConstant } from '../shared/constants/rewardRuleConstant';
import { GroupResponse } from '../models/group';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class RewardruleService {
  private _navTempData: any;

  constructor(private httpClient: HttpClient, private router: Router) {
  }

  GetAllProperty(apiurl: string): Observable<Properties> {
    return this.httpClient.get<Properties>(apiurl);
  }
  GetRewardRules(apiurl: string, filters: { [key: string]: any }, top: number = 0, skip: number = 0) {
    let params = new HttpParams();

    // Construct $search query
    const searchParams: string[] = [];

    for (const key in filters) {
      if (filters[key] !== undefined && filters[key] !== null && filters[key] !== '') {
        const value = Array.isArray(filters[key]) ? filters[key].join(',') : filters[key];
        searchParams.push(`${key}=${value}`);
      }
    }

    if (searchParams.length) {
      params = params.set('$search', searchParams.join(','));
    }

    // Paging params
    params = params.set('$top', top.toString());
    params = params.set('$skip', skip.toString());
    return this.httpClient.get<RewardRuleListResponse>(apiurl, { params });
  }
  postRewardRule(apiurl: string, rewardRuleObj: RewardRule): Observable<RewardRuleResponse> {
    return this.httpClient.post<RewardRuleResponse>(`${apiurl}`, rewardRuleObj);
  }

  getRewardRuleById(apiurl: string): Observable<RewardRuleResponse> {
    return this.httpClient.get<RewardRuleResponse>(`${apiurl}`);
  }

  UpdateRewardRuleStatus(apiurl: string, rewardRuleObj: RewardRuleStatus): Observable<any[]> {
    return this.httpClient.patch<any[]>(`${apiurl}`, rewardRuleObj);
  }
  GetRewardRuleEligibility(apiurl: string): Observable<DynamicControlsResponse> {
    return this.httpClient.get<DynamicControlsResponse>(apiurl);
  }
  GetEnrollmentOtherConfiguration(apiurl: string): Observable<EnrollmentOtherConfigurationResponse> {
    return this.httpClient.get<EnrollmentOtherConfigurationResponse>(apiurl);
  }
  GetGroupDataById(apiurl: string): Observable<GroupResponse> {
    return this.httpClient.get<GroupResponse>(apiurl);
  }
  putRewardRule(apiurl: string, rewardRuleObj: RewardRule): Observable<RewardRuleResponse> {
    return this.httpClient.put<RewardRuleResponse>(`${apiurl}`, rewardRuleObj);
  }
  GetRewardRuleCriteria(apiurl: string): Observable<DynamicControlsResponse> {
    return this.httpClient.get<DynamicControlsResponse>(apiurl);
  }
  postCopyRewardRule(apiurl: string, ruleid: number): Observable<any> {
    return this.httpClient.post<any>(`${apiurl}`, ruleid);
  }

  setTempData(tempData: any) {
    this._navTempData = tempData;
  }
  getTempData(): any {
    const data = this._navTempData;
    this._navTempData = null;
    return data;
  }

  setRewardRuleEditDataInSessionStorage(key: string, value: any) {
    sessionStorage.setItem(key, btoa(value.toString()))
  }
  getRewardRuleEditDataFromSessionStorage(keys: string[]): any {
    let ruleDetail: any;
    for (const key of keys) {
      ruleDetail = sessionStorage.getItem(key);
      if (ruleDetail != undefined && ruleDetail != null && ruleDetail != '') {
        break;
      }
    }
    return (ruleDetail != undefined && ruleDetail != null && ruleDetail != '') ? atob(ruleDetail) : ''
  }
  removeKeyFromSessionStorage(key: string) {
    sessionStorage.removeItem(key);
  }
  isEditOrCopyModeEnable(): boolean {
    let enable: boolean = false;
    let ruleDetail: any = sessionStorage.getItem(RewardRuleConstant.EDITMODE)
    enable = (ruleDetail != undefined && ruleDetail != null && ruleDetail != '') ? true : false;

    if (!enable) {
      ruleDetail = sessionStorage.getItem(RewardRuleConstant.COPY)
      enable = (ruleDetail != undefined && ruleDetail != null && ruleDetail != '') ? true : false;
    }
    return enable;
  }

  redirectToListPage() {
    const contextRaw = sessionStorage.getItem(RewardRuleConstant.REDIRECTCONTEXT);
    const context = contextRaw
      ? JSON.parse(atob(contextRaw))
      : null;
    if (context) {
      context.ruleId = null;
      context.ruleStatus = null;
      context.openSummaary = null;

      sessionStorage.setItem(RewardRuleConstant.REDIRECTCONTEXT, btoa(JSON.stringify(context)));
    }

    if (context?.groupandreward) {
      this.router.navigate(['/rewardrulelist'], {
        queryParams: {
          GroupAndReward: RewardRuleConstant.MULTIPLIERRULES
        },
        replaceUrl: true
      });

    } else {
      this.router.navigate(['/rewardrulelist']);
    }
  }
}

