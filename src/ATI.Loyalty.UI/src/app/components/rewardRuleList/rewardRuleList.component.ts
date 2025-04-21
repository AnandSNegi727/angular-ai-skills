import { Component, OnInit } from '@angular/core';
import { FormControl } from '@angular/forms';
import { Router } from '@angular/router';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { ISearchBarConfig } from '@aristocrat/components/atoms/search-bar';
import { AuthService } from '@aristocrat/components/auth';
import { RewardRuleHelper } from 'src/app/helpers/RewardRuleHelper';
import { Configuiconstant } from 'src/app/shared/constants/Configuiconstant';


const statusList = [
  { label: 'All', value: 'All' },
  { label: 'Active', value: 'Active' },
  { label: 'Inactive', value: 'Inactive' },
  { label: 'Awaiting approval', value: 'Pending' },
];

@Component({
  selector: 'app-rewardRuleList',
  templateUrl: './rewardRuleList.component.html',
  styleUrls: ['./rewardRuleList.component.css'],
  providers: [RewardRuleHelper]
})
export class RewardRuleListComponent implements OnInit {

  searchBarConfig: ISearchBarConfig = {
    "id": "search-bar",
    "placeholder": "Search",
    "type": "text",
    "size": "medium",
    "color": "grey",
    "disabled": false,
  }
  configdropdown: IDropdownConfig = {
    suffixIcon: 'at-down',
    placeholder: 'Select',
    pagination:true,
    dropdownControl: new FormControl(''),
    showSearch: false,
    multiple: false,    

    valueSelector: {
      viewValue: 'label',
      value: 'value',
    },
    list: [...statusList],
    inputType: ''
  };
  isVisible: boolean = false;
  buildRulePermission: boolean;

  constructor(private router: Router, public rewardruleHelper: RewardRuleHelper, public authService: AuthService) {
  }
  ngOnInit() {
    this.buildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
    this.isVisible = this.rewardruleHelper.isPermissionExist(Configuiconstant.VIEWREWARDRULES); 
  }


  handleeventofsearchbox(searcheventData: any) {
    //TODO
  }
  handleEventofselectlist(dropdowneventdata: IDropdownEvent) {
    //TODO
  }
  unauthorizedpopclose() {
    this.authService.signout()
  }
  createRule() {
    this.router.navigate(['/rewardruleform']);
  }
}
