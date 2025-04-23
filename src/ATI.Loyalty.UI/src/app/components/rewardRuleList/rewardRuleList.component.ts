import { Component, OnInit } from '@angular/core';
import { FormControl } from '@angular/forms';
import { Router } from '@angular/router';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { ISearchBarConfig } from '@aristocrat/components/atoms/search-bar';
import { AuthService } from '@aristocrat/components/auth';
import { RewardRuleHelper } from 'src/app/helpers/RewardRuleHelper';
import { Configuiconstant } from 'src/app/shared/constants/Configuiconstant';
import { RewardRuleListRight, RewardRuleListSearchFilter } from '../../models/rewardrule';
import { RewardruleService } from '../../services/rewardrule.service';
import { environment } from '../../../environments/environment';
import { DatePipe } from '@angular/common';
import { ColumnDefinition } from '@aristocrat/components/molecules/table/src/table.entity';


const statusList = [
  { label: 'All', value: 'all' },
  { label: 'Active', value: 'active' },
  { label: 'Approved', value: 'approved' },
  { label: 'Awaiting approval', value: 'awaiting approval' },
  { label: 'In Draft', value: 'draft' },
  { label: 'Inactive ', value: 'inactive ' },
];

@Component({
  selector: 'app-rewardRuleList',
  templateUrl: './rewardRuleList.component.html',
  styleUrls: ['./rewardRuleList.component.css'],
  providers: [RewardRuleHelper, DatePipe]
})
export class RewardRuleListComponent implements OnInit {
  selectedStatus: string;
  draftLabel: string = '<at-label state="draft" [solid]="false" label="Draft"></at-label>';
  activeLabel: string = '<at-label state="approved" [solid]="false" label="Active"></at-label>';
  approvedLabel: string = '<at-label state="approved" [solid]="false" label="Approved"></at-label>';
  awaitingApprovalLabel: string = '<at-label state="pending" [solid]="false" label="Awaiting Approval"></at-label>';
  inActiveLabel: string = '<at-label state="rejected" [solid]="false" label="In Active"></at-label>';
  columnDefinition: ColumnDefinition[] = [
    {
      "field": "ruleName",
      "header": "Name",
      "type": "text",
      "width": "20%"
    },
    {
      "field": "ruleStatus",
      "header": "Status",
      "type": "text",
      "width": "10%"
    },
    {
      "field": "startDateTime",
      "header": "Start Date/Time",
      "type": "text",
      "width": "15%"
    },
    {
      "field": "endDateTime",
      "header": "End Date/Time",
      "type": "text",
      "width": "15%"
    },
    {
      "field": "propertyNames",
      "header": "Property",
      "type": "text",
      "width": "25%"
    },
    {
      "field": "action",
      "header": "Action",
      "type": "action",
      "width": "10%"
    }
  ];
  tableData: RewardRuleListRight[] = [];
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
    list: [...statusList]
  };
  isVisible: boolean = false;
  buildRulePermission: boolean;

  constructor(private datePipe: DatePipe, private rewardRuleService: RewardruleService, private router: Router, public rewardruleHelper: RewardRuleHelper, public authService: AuthService) {
  }
  ngOnInit() {
    this.buildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
    this.isVisible = this.rewardruleHelper.isPermissionExist(Configuiconstant.VIEWREWARDRULES);
    this.getRewardRules();
  }


  handleeventofsearchbox(searcheventData: any) {
    //TODO
  }
  handleEventofselectlist(dropdowneventdata: IDropdownEvent) {
    this.selectedStatus = dropdowneventdata?.data?.value;
    console.log("this.selectedStatus:", this.selectedStatus);
    this.getRewardRules(this.selectedStatus);
    //TODO
  }
  unauthorizedpopclose() {
    this.authService.signout()
  }
  createRule() {
    this.router.navigate(['/rewardruleform']);
  }

  getStatusFilters(selectedStatus: string = "") {
    switch (selectedStatus) {
      case "all":
        return ['draft', 'active', 'inactive', 'approved', 'awaiting approval'];
      case "active":
        return ['active'];
      case "approved":
        return ['approved'];
      case "awaiting approval":
        return ['awaiting approval'];
      case "draft":
        return ['draft'];
      case "inactive":
        return ['inactive'];
      default:
        return ['active'];
    }
  }

  getRewardRules(selectedStatus:string = "") {
    var filters: RewardRuleListSearchFilter = {
      ruleName: '',
      RewardRuleStatusNames: this.getStatusFilters(selectedStatus),
      startDate: '',
      endDate: ''
    };
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule`;

    this.rewardRuleService.GetRewardRules(urlname, filters, 100, 0).subscribe(response => {
      console.log('API response:', response?.result?.single[0]?.right);
      this.tableData = response?.result?.single[0]?.right;
      this.tableData.forEach(item => {
        /*item.ruleStatus = this.setRuleStatus(item.ruleStatus);*/
        item.startDateTime = this.datePipe.transform(item.startDateTime, 'MM/dd/YYYY hh:mm a') ?? "";
        item.endDateTime = this.datePipe.transform(item.endDateTime, 'MM/dd/YYYY hh:mm a') ?? "";
        item.propertyNames = item.properties.join(", ");
      })
      console.log("this.tableData:", this.tableData);
    });

  }

  setRuleStatus(ruleStatus:string) {
    switch (ruleStatus) {
      case 'Draft':
        return this.draftLabel;
      case 'Awaiting approval':
        return this.awaitingApprovalLabel;
      case 'Inactive':
        return this.inActiveLabel;
      case 'Approved':
        return this.approvedLabel;
      case 'Active':
        return this.activeLabel;
    }
    return "";
  }
}
