import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Properties, RewardRule, RewardRuleResponse } from '../models/rewardrule';

@Injectable({
  providedIn: 'root'
})
export class RewardruleService {
  constructor(private httpClient: HttpClient) {
  }

  GetAllProperty(apiurl: string): Observable<Properties> {
    return this.httpClient.get<Properties>(apiurl);
  }

  postRewardRule(apiurl: string, rewardRuleObj: RewardRule): Observable<RewardRuleResponse> {
    return this.httpClient.post<RewardRuleResponse>(`${apiurl}`, rewardRuleObj);
  }
}
