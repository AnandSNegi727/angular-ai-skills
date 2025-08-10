import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DynamicControlsResponse, EnrollmentOtherConfigurationResponse, Properties, RewardRule, RewardRuleListResponse, RewardRuleResponse } from '../models/rewardrule';

@Injectable({
  providedIn: 'root'
})
export class RewardruleService {
  private _navTempData: any;
  constructor(private httpClient: HttpClient) {
  }

  GetAllProperty(apiurl: string): Observable<Properties> {
    return this.httpClient.get<Properties>(apiurl);
  }
  GetRewardRules(apiurl: string,filters: { [key: string]: any }, top: number = 0, skip: number = 0) {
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

  UpdateRewardRuleStatus(apiurl: string, rewardRuleObj: any[]): Observable<any[]>
  { 
    return this.httpClient.patch<any[]>(`${apiurl}`, rewardRuleObj);
  }

  GetRewardRuleEligibility(apiurl: string): Observable<DynamicControlsResponse> {
    return this.httpClient.get<DynamicControlsResponse>(apiurl);
  }

  GetEnrollmentOtherConfiguration(apiurl: string): Observable<EnrollmentOtherConfigurationResponse> {
    return this.httpClient.get<EnrollmentOtherConfigurationResponse>(apiurl);
  }

  putRewardRule(apiurl: string, rewardRuleObj: RewardRule): Observable<RewardRuleResponse> {
    return this.httpClient.put<RewardRuleResponse>(`${apiurl}`, rewardRuleObj);
  }

  GetRewardRuleCriteria(apiurl: string): Observable<DynamicControlsResponse> {
    return this.httpClient.get<DynamicControlsResponse>(apiurl);
  }  
  setTempData(tempData: any) {
    this._navTempData = tempData;
  }
  getTempData(): any {
    const data = this._navTempData;
    this._navTempData = null;  
    return data;
  }

}

