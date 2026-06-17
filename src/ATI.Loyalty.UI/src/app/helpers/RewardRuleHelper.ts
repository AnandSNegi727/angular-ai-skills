import { environment } from "src/environments/environment";
import { RewardRuleConstant } from "../shared/constants/rewardRuleConstant";
import { ISearchBarConfig } from "@aristocrat/components/atoms/search-bar";
import { FormControl } from "@angular/forms";
import { IDropdownConfig } from "@aristocrat/components/atoms/dropdown";
import { IPaginationConfig } from "@aristocrat/components/molecules/pagination";
import { ColumnDefinition } from "@aristocrat/components/molecules/customtable";
import { BucketEarningReward, MultiPlierReward, PeriodicAward, PreviewRewardRuleSingle } from "../models/rewardrule";
import { IInputFieldConfig } from "@aristocrat/components/atoms/input-field";
import { IFooter } from "@aristocrat/components/organisms/shell/footer";

export class RewardRuleHelper {
    permissionList: any = environment.usergroupPermission;
    completedSteps: number[] = [];
    constructor() {
    }
    isPermissionExist(permissionName: string): boolean {
      let permissionExist: boolean = false;
      if (!Array.isArray(this.permissionList)) return false;
        let permission = this.permissionList?.find((x: any) => x.FunctionName === permissionName)
        if (permission != undefined)
            permissionExist = true;
        return permissionExist;
    }
    getFilterBySelectedStatus(selectedStatus: string = "") {
        if (selectedStatus === '') {
            selectedStatus = RewardRuleConstant.ACTIVESTATUS.toLowerCase()
        }
        switch (selectedStatus) {
            case RewardRuleConstant.AllSTATUS.toLowerCase():
                return [
                    RewardRuleConstant.DRAFT.toLowerCase(),
                    RewardRuleConstant.ACTIVESTATUS.toLowerCase(),
                    RewardRuleConstant.INACTIVE.toLowerCase(),
                    RewardRuleConstant.AWAITINGAPPROVAL.toLowerCase()
                ];
            default:
                return [selectedStatus];
      }
    }

  getFilterForGroupAndRewards(selectedStatus: string = "") {
    if (selectedStatus === '') {
      selectedStatus = RewardRuleConstant.AllSTATUS.toLowerCase()
    }
    switch (selectedStatus) {
      case RewardRuleConstant.AllSTATUS.toLowerCase():
        return [
          RewardRuleConstant.DRAFT.toLowerCase(),
          RewardRuleConstant.INACTIVE.toLowerCase(),
          RewardRuleConstant.AWAITINGAPPROVAL.toLowerCase()
        ];
      default:
        return [selectedStatus];
    }
  }

  getRuleStateByStatus(ruleStatus: string): string {
        let rleStatus: string = '';

        switch (ruleStatus) {
            case RewardRuleConstant.INACTIVE:
                rleStatus = RewardRuleConstant.REJECTEDSTATE.toLowerCase()
                break;
            case RewardRuleConstant.DRAFT:
                rleStatus = RewardRuleConstant.DRAFT.toLowerCase()
                break;
            case RewardRuleConstant.ACTIVESTATUS:
                rleStatus = RewardRuleConstant.APPROVEDSTATE.toLowerCase()
                break;
            case RewardRuleConstant.AWAITINGAPPROVAL:
                rleStatus = RewardRuleConstant.PENDINGSTATE.toLowerCase()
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
      size: "small",
      disabled: false,
      color: "white",
      cta: true,
      control: new FormControl()
    }
    return searchBarConfig;
  }
  getDefaultDropDownConfig(): IDropdownConfig {
    let defaultDropDownConfig: IDropdownConfig = {
      id: "configdropdown",
      placeholder: "Select",
      valueSelector: {
        viewValue: 'label',
        value: 'value',
      },
      colorVariation: "default",
      size: "small",
      suffixIcon: "dropdown-icon"
    };
    return defaultDropDownConfig;
  }
    getDefaultPaginationConfig(): IPaginationConfig {
      let defaultDropDownConfig: IPaginationConfig = {
        paginationPlacement: 'bottom',
            previousButtonDisabled: false,
            nextButtonDisabled: false,
            totalResults: RewardRuleConstant.DEFAULTTOPVALUE,
            pageSize: RewardRuleConstant.DEFAULTPAGESIZEVALUE,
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
            { label: RewardRuleConstant.AllSTATUS, value: 'all' },
          { label: RewardRuleConstant.ACTIVESTATUS, value: 'active' },
          { label: this.toTitleCase(RewardRuleConstant.AWAITINGAPPROVAL), value: 'awaiting approval' },
            { label: RewardRuleConstant.INDRAFT, value: 'draft' },
            { label: RewardRuleConstant.INACTIVE, value: 'inactive' },
        ]
        return statsList
    }
    take<T>(array: T[], count: number | undefined): T[] {
        return array.slice(0, count);
    }
    skip<T>(array: T[], count: number): T[] {
        return array.slice(count);
    }
    getDefaultSuccessSnabarConfig(messageshow:string='Success Message',hideafterValue:number=1000) {
        let successSnackBar = {
            type: 'success',
            message: messageshow,
            buttonText: '',
            hideAfter: hideafterValue
        }
        return successSnackBar;
    }
    getDefaultErrorSnabarConfig(messageshow:string='Error Message',hideafterValue:number=1000) {
        let errorSnackBar = {
            type: 'error',
            message: messageshow,
            buttonText: '',
            hideAfter: hideafterValue
        }
        return errorSnackBar;
    }
    getDefaultWarningSnabarConfig(messageshow:string='Warning Message',hideafterValue:number=1000) {
        let warningSnackBar = {
            type: 'warning',
            message: messageshow,
            buttonText: '',
            hideAfter: hideafterValue,
            closeable : true,
            autoDismiss:false
        }
        return warningSnackBar;
    }
    getBulkActionActionsByRuleStatus(ruleStatus:string,disableActiveAction:boolean=false,disableInactiveAction:boolean=false)
    {
        let ruleStatusWithPerm: any[] = [];
        let message: string = 'Not Available For This Rule Status';
        switch (ruleStatus) {            
              case RewardRuleConstant.ACTIVESTATUS.toLowerCase():
                ruleStatusWithPerm.push({ action: RewardRuleConstant.DRAFT, disabledAction: true, disableMessage: message })
                ruleStatusWithPerm.push({ action: RewardRuleConstant.MAKEINACTIVE, disabledAction: disableInactiveAction })                
                ruleStatusWithPerm.push({ action: RewardRuleConstant.SENDFORAPPROVAL, disabledAction: true, disableMessage: message })          
                         
                break;
            case RewardRuleConstant.AWAITINGAPPROVAL.toLowerCase():
                ruleStatusWithPerm.push({ action: RewardRuleConstant.DRAFT, disabledAction: true, disableMessage: message })
                ruleStatusWithPerm.push({ action: RewardRuleConstant.MAKEACTIVE, disabledAction: disableActiveAction })                
                ruleStatusWithPerm.push({ action: RewardRuleConstant.MAKEINACTIVE, disabledAction: disableInactiveAction })                
                break;
            case RewardRuleConstant.DRAFT.toLowerCase():
                ruleStatusWithPerm.push({ action: RewardRuleConstant.MAKEACTIVE, disabledAction: true, disableMessage: message })
                ruleStatusWithPerm.push({ action: RewardRuleConstant.MAKEINACTIVE, disabledAction: disableInactiveAction })                
                ruleStatusWithPerm.push({ action: RewardRuleConstant.SENDFORAPPROVAL, disabledAction: false })                
                break;
            case RewardRuleConstant.INACTIVE.toLowerCase():
                ruleStatusWithPerm.push({ action: RewardRuleConstant.DRAFT, disabledAction: false })
                ruleStatusWithPerm.push({ action: RewardRuleConstant.MAKEACTIVE, disabledAction: true, disableMessage: message })
                ruleStatusWithPerm.push({ action: RewardRuleConstant.SENDFORAPPROVAL, disabledAction: false })                                
                break;
            default:
                break;
        }

        return ruleStatusWithPerm;
    }

    getDefaultCancelPopUpConfig() {
        return {
            crossIcon: true,
            popupTitleIcon: "at-popup-danger",
            title: "Are you sure you want to cancel?",
            body: "All your progress will be lost.",
          buttons: [
            {
              label: "Save as Draft",
              disabled: false,
              color: "secondary",
              show: true,
              actionType: "saveasdraft",
              id: "saveasdraft",
              type: "secondary",
              size: "medium"
            },
                {
                    label: "Yes",
                    disabled: false,
                    color: "primary",
                    show: true,
                    actionType: "cancel",
                    id: "cancel",
                    type: "primary",
                    size: "medium"
                }
            ],
            mobileButtonAlignment: "horizontal",
            projectedContent: false,
            popUpType: "Message"
        }
    }

    getDefaultbackPopUpConfig() {
        return {
            crossIcon: true,
            popupTitleIcon: "at-popup-danger",
            title: "Save your changes?",
            body: "Your changes will be lost if you don’t save them.",
          buttons: [
            {
              label: "Don't Save",
              disabled: false,
              color: "secondary",
              show: true,
              actionType: "discard",
              id: "discard",
              type: "secondary",
              size: "medium"
            },
                {
                    label: "Save",
                    disabled: false,
                    color: "primary",
                    show: true,
                    actionType: "save",
                    id: "save",
                    type: "primary",
                    size: "medium"
                }
            ],
            mobileButtonAlignment: "horizontal",
            projectedContent: false,
            popUpType: "Message"
        }
    }
    GetApplyText(value: any): string {
        let result: any = value;
        switch (value) {
            case RewardRuleConstant.ONEVERY:
                result = 'every'
                break;
            case RewardRuleConstant.MULTIPLIED:
                result = 'times'
                break;
            default:
                break;
        }
        return result;
    }

  getBucketEarningRewardPlainText(tempData: PreviewRewardRuleSingle): string {
    if (tempData != null && tempData != undefined) {
      let plainText: string = '';
      var bucketEarningrewardData: BucketEarningReward = tempData.rewards.bucketEarning;
      let ispointBucket: boolean = bucketEarningrewardData.currencySymbol === RewardRuleConstant.POINT ? true : false;
      if (tempData.rewards.bucketEarning.rewardApplicationMethod === RewardRuleConstant.MULTIPLIED) {
        if (bucketEarningrewardData.excluding != undefined && bucketEarningrewardData.excluding.length > 0) {
          plainText = `Player earns <span class='bold-text'>${this.getMultipltext(ispointBucket)}</span> in the <span class='bold-text'>${bucketEarningrewardData.accountName}</span> Bucket equal to 
                                    <span class='bold-text'>${bucketEarningrewardData.earningValue}</span> <span class='bold-text'>${this.GetApplyText(bucketEarningrewardData.rewardApplicationMethod)}</span> 
                                    <span class='bold-text'>${bucketEarningrewardData.varibaleDisplayName}</span>, excluding 
                                    <span class='bold-text'>(${this.formatWithAnd(bucketEarningrewardData.excludeDisplayNameList.join(', '))})</span> ${this.isInvalid(bucketEarningrewardData.reinvestmentRate)?'':this.reinveTextMultiplier(bucketEarningrewardData.reinvestmentRate)}<span class='bold-text'>${bucketEarningrewardData.isPendingEarning ? ', ' + bucketEarningrewardData.pendingHours + '</span> hours post rating.' : '.'}`
        }
        else {
          if (bucketEarningrewardData.variableName === RewardRuleConstant.TIMEPLAYEDVARIABLE) {
            plainText = `Player earns <span class='bold-text'>${this.getMultipltext(ispointBucket)}</span> in the <span class='bold-text'>${bucketEarningrewardData.accountName}</span> Bucket equal to 
                                <span class='bold-text'>${bucketEarningrewardData.earningValue}</span>                               
                                <span class='bold-text'>${this.GetApplyText(bucketEarningrewardData.rewardApplicationMethod)}</span> <span class='bold-text'>${bucketEarningrewardData.varibaleDisplayName}</span> ${this.isInvalid(bucketEarningrewardData.reinvestmentRate)?'':this.reinveTextMultiplier(bucketEarningrewardData.reinvestmentRate)}<span class='bold-text'>${bucketEarningrewardData.isPendingEarning ? ', ' + bucketEarningrewardData.pendingHours + '</span> hours post rating.' : '.'}`
          }
          else {
            plainText = `Player earns <span class='bold-text'>${this.getMultipltext(ispointBucket)}</span> in the <span class='bold-text'>${bucketEarningrewardData.accountName}</span> Bucket equal to 
                                                        <span class='bold-text'>${bucketEarningrewardData.earningValue}</span>
                                                        <span class='bold-text'>${this.GetApplyText(bucketEarningrewardData.rewardApplicationMethod)}</span> 
                                                        <span class='bold-text'>${bucketEarningrewardData.varibaleDisplayName}</span>     
                                                         ${this.isInvalid(bucketEarningrewardData.reinvestmentRate)?'':this.reinveTextMultiplier(bucketEarningrewardData.reinvestmentRate)}<span class='bold-text'>${bucketEarningrewardData.isPendingEarning ? ', ' + bucketEarningrewardData.pendingHours + '</span> hours post rating.' : '.'}`
          }
        }
      }
      else {
        if (bucketEarningrewardData.excluding != undefined && bucketEarningrewardData.excluding.length > 0) {
          plainText = `Player earns <span class='bold-text'>${this.getEarningvalueText(bucketEarningrewardData.earningValue,bucketEarningrewardData.currencySymbol,ispointBucket)}</span> 
                                in <span class='bold-text'>${bucketEarningrewardData.accountName} bucket</span> on 
                                <span class='bold-text'>${this.GetApplyText(bucketEarningrewardData.rewardApplicationMethod)}</span> 
                                <span class='bold-text'>$${bucketEarningrewardData.variableValue}</span> 
                                of <span class='bold-text'>${bucketEarningrewardData.varibaleDisplayName}</span>, excluding <span class='bold-text'>(${this.formatWithAnd(bucketEarningrewardData.excludeDisplayNameList.join(', '))})</span> 
                                ${this.isInvalid(bucketEarningrewardData.reinvestmentRate)?'':this.reinveText(bucketEarningrewardData.reinvestmentRate)}<span class='bold-text'>${bucketEarningrewardData.isPendingEarning ? ', ' + bucketEarningrewardData.pendingHours + '</span> hours post rating.' : '.'}`
        }
        else {
          if (bucketEarningrewardData.variableName === RewardRuleConstant.TIMEPLAYEDVARIABLE) {
            plainText = `Player earns <span class='bold-text'>${this.getEarningvalueText(bucketEarningrewardData.earningValue,bucketEarningrewardData.currencySymbol,ispointBucket)}</span>                                                          
                                        in <span class='bold-text'>${bucketEarningrewardData.accountName} bucket</span> on 
                                        <span class='bold-text'>${this.GetApplyText(bucketEarningrewardData.rewardApplicationMethod)}</span> 
                                        <span class='bold-text'>${bucketEarningrewardData.variableValue}</span> minutes of 
                                        <span class='bold-text'>${bucketEarningrewardData.varibaleDisplayName}</span> 
                                     ${this.isInvalid(bucketEarningrewardData.reinvestmentRate)?'':this.reinveText(bucketEarningrewardData.reinvestmentRate)}<span class='bold-text'>${bucketEarningrewardData.isPendingEarning ? ', ' + bucketEarningrewardData.pendingHours + '</span> hours post rating.' : '.'}`


          }
          else {
            plainText = `Player earns <span class='bold-text'>${this.getEarningvalueText(bucketEarningrewardData.earningValue,bucketEarningrewardData.currencySymbol,ispointBucket)}</span> in
                                <span class='bold-text'>${bucketEarningrewardData.accountName} bucket</span> on 
                                <span class='bold-text'>${this.GetApplyText(bucketEarningrewardData.rewardApplicationMethod)}</span> 
                                <span class='bold-text'>$${bucketEarningrewardData.variableValue}</span> 
                                of <span class='bold-text'>${bucketEarningrewardData.varibaleDisplayName}</span> 
                                ${this.isInvalid(bucketEarningrewardData.reinvestmentRate)?'':this.reinveText(bucketEarningrewardData.reinvestmentRate)}<span class='bold-text'>${bucketEarningrewardData.isPendingEarning ? ', ' + bucketEarningrewardData.pendingHours + '</span> hours post rating.' : '.'}`
          }
        }
      }
      return plainText;
    } else {
      return "";
    }
    }
    formatWithAnd(str: string): string {
        let parts = str.split(",").map(s => s.trim());
        if (parts.length == 1) return str;
        const last = parts.pop();
        return `${parts.join(", ")} and ${last}`;
    }
    getMultipltext(ispointBucket: boolean): string {
        return ispointBucket ? RewardRuleConstant.POINT + '(s)' : 'comp(s)'
    }
    getEarningvalueText(earningValue: number, currencySymbol: string, ispointBucket: boolean): string {
        let result: string = '';
        result = ispointBucket ? earningValue + ' ' + currencySymbol+'(s)' : currencySymbol + ' ' + earningValue+' dollars(s)';
        return result;
    }
    reinveText(reinvestmentRate: number):string {
       return '<span class=\'bold-text\'> at reinvestment rate of '+ reinvestmentRate + '%</span>';
    }
    reinveTextMultiplier(reinvestmentRate: number):string {
       return '<span class=\'bold-text\'> at a reinvestment rate of '+ reinvestmentRate + '%</span>';
    }

    isInvalid(value: any):boolean {
    return value==undefined || value==null || value=='';
  }
  getDefaultDropDownConfigWithParam(label:string,isRequired: boolean, multipleselection: boolean, showSearchInput: boolean, viewValue:string, value:string): IDropdownConfig {
      let defaultDropDownConfig: IDropdownConfig = {
        id: "",
        placeholder: "Select",
        label: label,
        multiple: multipleselection,
        extraLabel: isRequired ? "required" : "",
        valueSelector: {
          viewValue: viewValue,
          value: value
        },
        showSearch: showSearchInput,
        colorVariation: "gray",
        size: "medium",
        noResultFoundMessage: "No result found.",
        suffixIcon: "dropdown-icon"
      };
        return defaultDropDownConfig;
    }
    getDefaultInputConfig(label:string, isRequired:boolean, prefixTextValue: string|undefined): IInputFieldConfig {
        let defaultValue: IInputFieldConfig =
        {
          id: "",
          label: label,
          extraLabel: isRequired ? "required" : "",
          width: "100%",
          height: "44px",
          type: 'text',
          prefixText: prefixTextValue,
          value: '',
          size: 'medium',
          bgcolor: 'gray'
        }
        return defaultValue;
    }
    draftButtonTextModify(ruleStatus: string): string {
        let buttonText: string = '';
        switch (ruleStatus) {
            case RewardRuleConstant.AWAITINGAPPROVAL:
                buttonText = 'Save as Active'
                break;
            case RewardRuleConstant.DRAFT:
            case RewardRuleConstant.INACTIVE:
                buttonText = 'Save as Draft'
                break;
            default:
                break;
        }
        return buttonText;
    }
    cancelButtonTextModifyByRuleStatus(ruleStatus: string): string {
        let buttonText: string = 'Save Changes';
        return buttonText;
    }
    formatTag(tag: string): string {
    // Remove '@' if it exists
    const cleaned = tag.replace(/^@/, '');

    // Insert space before capital letters (except the first one)
    const spaced = cleaned.replace(/([a-z])([A-Z])/g, '$1 $2');

    return spaced;
  }

  formatTags(input: string): string {
  return input
    .split(',') // Split by comma to get individual tags
    .map(tag => tag.replace(/^@/, '') // Remove '@' from start
                   .replace(/([a-z])([A-Z])/g, '$1 $2')) // Add space in camel case
    .join(', '); // Join back with comma and space
}
    getMultiplierPreviewText(multiData: MultiPlierReward): string {
        let previewText: string = '';
        if (multiData.maxBaseEarning > 0) {
            previewText = `Player gets ${multiData.multiplier}x multiplier on their ${multiData.targetAccountDisplayName} based on earning in ${multiData.baseAccountDisplayName},
                           with Max Base Earning of ${multiData.maxBaseEarning}.`;
        }
        else if (multiData.maxBaseEarning > 0) {
            previewText = `Player gets ${multiData.multiplier}x multiplier on their ${multiData.targetAccountDisplayName} based on earning in ${multiData.baseAccountDisplayName},
                            with Max Base Earning of $${multiData.maxBaseEarning}.`;
        }
        else if (multiData.maxBaseEarning) {
            previewText = `Player gets ${multiData.multiplier}x multiplier on their ${multiData.targetAccountDisplayName} based on earning in ${multiData.baseAccountDisplayName}.`;
        }
        else {
            previewText = `Player gets ${multiData.multiplier}x multiplier on their ${multiData.targetAccountDisplayName} based on earning in ${multiData.baseAccountDisplayName}.`;
        }
        return previewText;
  }

  getPreviewTextForPeriodicAward(periodicAwardData: PeriodicAward, accountType: string,currencySymbol:string='dollars',onlyForTempPreview: boolean=false): string {
    var result: string = "";
    var amount: string = onlyForTempPreview ? `${periodicAwardData.amount}` : `<span class="bold-text">${periodicAwardData.amount}</span>`;
    var accountName: string = onlyForTempPreview ? `${periodicAwardData.accountName}` : `<span class="bold-text">${periodicAwardData.accountName}</span>`;
    var threshold: string = onlyForTempPreview ? `${periodicAwardData.threshold}` : `<span class="bold-text">${periodicAwardData.threshold}</span>`;
    var maxAwardCountPerDay: string = onlyForTempPreview ? `${periodicAwardData.maxPeriodicAwardCountPerDay}` : `<span class="bold-text">${periodicAwardData.maxPeriodicAwardCountPerDay}</span>`;
    var maxAwardCountPerPromotion: string = onlyForTempPreview ? `${periodicAwardData.maxPeriodicAwardCountPerPromotion}` : `<span class="bold-text">${periodicAwardData.maxPeriodicAwardCountPerPromotion}</span>`;
    var currencyText: string = accountType == 'Money' ? currencySymbol : accountType == 'Numeric' ? 'points' : '';
    var accType:boolean=accountType=='Money';
    let currencyTextLabelMultiplier:string=`${accType ? (currencyText + threshold).trim() : (threshold +' '+currencyText).trim()}`
    let currencyTextLabelFixed:string=`${accType ? (currencyText + amount).trim() : (amount +' '+currencyText).trim()}`
    if (periodicAwardData.isBucketEarningFixed) {      
      result = `Player gets ${currencyTextLabelFixed} of periodic award in
        ${accountName} bucket with threshold ${threshold}`
    } else {
      result = `Player gets ${amount} times multiplier on the threshold of ${currencyTextLabelMultiplier} in 
        ${accountName} bucket`
    }
    if (periodicAwardData.maxPeriodicAwardCountPerDay > 0) {
      result += ` with max periodic award count per day is ${maxAwardCountPerDay}`
    }
    if (periodicAwardData.maxPeriodicAwardCountPerPromotion > 0) {
      result += ` and max periodic award count per promotion is ${maxAwardCountPerPromotion}`
    }
    if (result != "")
      return result + '.';
    else
      return "";
  }

  createFooterConfig(formName: string, prefix: string, showBack = false): IFooter {
  const buttons = [];

  if (showBack) {
    buttons.push({
      label: "Back",
      ariaLabel: "Back Form",
      disabled: false,
      color: "secondary",
      show: true,
      actionType: `${prefix}-back`,
      form: formName,
      id: `${prefix}-back`,
      type: "secondary",
      size: "medium"
    });
  }

  buttons.push(
    {
      label: "Cancel",
      ariaLabel: "Cancel Form",
      disabled: false,
      color: "secondary",
      show: true,
      actionType: `${prefix}-cancel`,
      form: formName,
      id: `${prefix}-cancel`,
      type: "secondary",
      size: "medium"
    },
    {
      label: "Save & Next",
      ariaLabel: "Submit Form",
      disabled: false,
      color: "primary",
      show: true,
      actionType: `${prefix}-submit`,
      form: formName,
      id: `${prefix}-submit`,
      type: "primary",
      size: "medium"
    }
  );

  return { buttons };
  }

  toTitleCase(str: string): string {
    if (!str) return "";
    return str
      .trim()
      .toLowerCase()
      .replace(/\b\w/g, c => c.toUpperCase());
  }
}
