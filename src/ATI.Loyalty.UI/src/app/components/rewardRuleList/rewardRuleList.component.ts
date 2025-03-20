import { Component, OnInit } from '@angular/core';
import { FormControl } from '@angular/forms';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { ISearchBarConfig } from '@aristocrat/components/atoms/search-bar';

const statusList = [
  { label: 'All', value: 'All' },
  { label: 'Active', value: 'Active' },
  { label: 'Inactive', value: 'Inactive' },
  { label: 'Pending For Approval', value: 'Pending' },
];

@Component({
  selector: 'app-rewardRuleList',
  templateUrl: './rewardRuleList.component.html',
  styleUrls: ['./rewardRuleList.component.css']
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
    placeholder: '',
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

  handleSearchEventemit($event: any) {
    //TODO
  }
  constructor() {
  }

  handleEventsemit(event1: IDropdownEvent) {
    //TODO
  }

  ngOnInit() {
  }

}
