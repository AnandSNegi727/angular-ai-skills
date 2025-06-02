import { environment } from "src/environments/environment";
import { RewardRuleContant } from "../shared/constants/rewardRuleContant";
import { ISearchBarConfig } from "@aristocrat/components/atoms/search-bar";
import { FormControl } from "@angular/forms";
import { IDropdownConfig } from "@aristocrat/components/atoms/dropdown";
import { IPaginationConfig } from "@aristocrat/components/molecules/pagination";

export class RewardRuleHelper {
    permissionList: any = environment.usergroupPermission;
    constructor() {
    }
    isPermissionExist(permissionName: string): boolean {
        let permissionExist: boolean = false;
        let permission = this.permissionList.find((x: any) => x.FunctionName === permissionName)
        if (permission != undefined)
            permissionExist = true;
        return permissionExist;
    }
    getFilterBySelectedStatus(selectedStatus: string = "") {
        if (selectedStatus === '') {
            selectedStatus = RewardRuleContant.ACTIVESTATUS.toLowerCase()
        }
        switch (selectedStatus) {
            case RewardRuleContant.AllSTATUS.toLowerCase():
                return [
                    RewardRuleContant.DRAFT.toLowerCase(),
                    RewardRuleContant.ACTIVESTATUS.toLowerCase(),
                    RewardRuleContant.INACTIVE.toLowerCase(),
                    RewardRuleContant.AWAITINGAPPROVAL.toLowerCase()
                ];
            default:
                return [selectedStatus];
        }
    }
    getRuleStateByStatus(ruleStatus: string): string {
        let rleStatus: string = '';

        switch (ruleStatus) {
            case RewardRuleContant.INACTIVE:
                rleStatus = RewardRuleContant.REJECTEDSTATE.toLowerCase()
                break;
            case RewardRuleContant.DRAFT:
                rleStatus = RewardRuleContant.DRAFT.toLowerCase()
                break;
            case RewardRuleContant.ACTIVESTATUS:
                rleStatus = RewardRuleContant.APPROVEDSTATE.toLowerCase()
                break;
            case RewardRuleContant.AWAITINGAPPROVAL:
                rleStatus = RewardRuleContant.PENDINGSTATE.toLowerCase()
                break;
            default:
                break;
        }

        return rleStatus;
    }
    getDefaultSearbarConfig(): ISearchBarConfig {
        let searchBarConfig: ISearchBarConfig = {
            id: "search-bar",
            placeholder: "Search",
            type: "text",
            size: "medium",
            color: "grey",
            disabled: false,
            control: new FormControl()
        }
        return searchBarConfig;
    }
    getDefaultDropDownConfig(): IDropdownConfig {
        let defaultDropDownConfig: IDropdownConfig = {
            suffixIcon: 'at-down',
            placeholder: 'Select',
            pagination: true,
            defaultValue: 'active',
            dropdownControl: new FormControl(''),
            showSearch: false,
            multiple: false,
            valueSelector: {
                viewValue: 'label',
                value: 'value',
            },
            list: [...this.getDefaultStatusList()]
        };
        return defaultDropDownConfig;
    }
    getDefaultPaginationConfig(): IPaginationConfig {
        let defaultDropDownConfig: IPaginationConfig = {
            previousButtonDisabled: false,
            nextButtonDisabled: false,
            totalResults: RewardRuleContant.DEFAULTTOPVALUE,
            pageSize: RewardRuleContant.DEFAULTPAGESIZEVALUE,
            pageOffsets: [25, 50, 75, 100],
            pageNumber: 1,
            changePageImmediately: true,
            includeWrapper: true,
            errorTimeout: 3000,
            handleError: true,
            dropdownLabel: 'Items per page',
            previousButtonAriaLabel: 'Previous page',
            nextButtonAriaLabel: 'Next page',
            paginationAriaLabel: 'Pagination navigation',
            ofLabel: 'of',
            inputAriaLabel: 'Page number',
            pageLabel: '',
            idPrefix: 'storybook-',
        };
        return defaultDropDownConfig;
    }
    getDefaultStatusList() {
        let statsList: any[] = [];
        statsList = [
            { label: RewardRuleContant.AllSTATUS, value: 'all' },
            { label: RewardRuleContant.ACTIVESTATUS, value: 'active' },
            { label: RewardRuleContant.AWAITINGAPPROVAL, value: 'awaiting approval' },
            { label: RewardRuleContant.INDRAFT, value: 'draft' },
            { label: RewardRuleContant.INACTIVE, value: 'inactive' },
        ]
        return statsList
    }
    take<T>(array: T[], count: number | undefined): T[] {
        return array.slice(0, count);
    }
    skip<T>(array: T[], count: number): T[] {
        return array.slice(count);
    }
    getDefaultSuccessSnabarConfig() {
        let successSnackBar = {
            type: 'success',
            message: 'Success Message',
            buttonText: '',
            hideAfter: 1000
        }
        return successSnackBar;
    }
    getDefaultErrorSnabarConfig() {
        let errorSnackBar = {
            type: 'error',
            message: 'Error Message',
            buttonText: '',
            hideAfter: 1000
        }
        return errorSnackBar;
    }
    getBulkActionActionsByRuleStatus(ruleStatus:string,disableActiveAction:boolean=false,disableInactiveAction:boolean=false)
    {
        let ruleStatusWithPerm: any[] = [];
        let message: string = 'Not Available For This Rule Status';
        switch (ruleStatus) {            
              case RewardRuleContant.ACTIVESTATUS.toLowerCase():
                ruleStatusWithPerm.push({ action: RewardRuleContant.DRAFT, disabledAction: true, disableMessage: message })
                ruleStatusWithPerm.push({ action: RewardRuleContant.MAKEINACTIVE, disabledAction: disableInactiveAction })                
                ruleStatusWithPerm.push({ action: RewardRuleContant.SENDFORAPPROVAL, disabledAction: true, disableMessage: message })          
                         
                break;
            case RewardRuleContant.AWAITINGAPPROVAL.toLowerCase():
                ruleStatusWithPerm.push({ action: RewardRuleContant.DRAFT, disabledAction: true, disableMessage: message })
                ruleStatusWithPerm.push({ action: RewardRuleContant.MAKEACTIVE, disabledAction: disableActiveAction })                
                ruleStatusWithPerm.push({ action: RewardRuleContant.MAKEINACTIVE, disabledAction: disableInactiveAction })                
                break;
            case RewardRuleContant.DRAFT.toLowerCase():
                ruleStatusWithPerm.push({ action: RewardRuleContant.MAKEACTIVE, disabledAction: true, disableMessage: message })
                ruleStatusWithPerm.push({ action: RewardRuleContant.MAKEINACTIVE, disabledAction: disableInactiveAction })                
                ruleStatusWithPerm.push({ action: RewardRuleContant.SENDFORAPPROVAL, disabledAction: false })                
                break;
            case RewardRuleContant.INACTIVE.toLowerCase():
                ruleStatusWithPerm.push({ action: RewardRuleContant.DRAFT, disabledAction: false })
                ruleStatusWithPerm.push({ action: RewardRuleContant.MAKEACTIVE, disabledAction: true, disableMessage: message })
                ruleStatusWithPerm.push({ action: RewardRuleContant.SENDFORAPPROVAL, disabledAction: false })                                
                break;
            default:
                break;
        }

        return ruleStatusWithPerm;
    }
}
