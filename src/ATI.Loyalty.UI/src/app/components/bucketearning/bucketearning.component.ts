import { Component, EventEmitter, Input, Output, ViewEncapsulation } from '@angular/core';
import { AbstractControl, FormControl, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { IDropdownConfig } from '@aristocrat/components/atoms/dropdown';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { BucketEarningReward, Reward, RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { catchError, throwError } from 'rxjs';
import { environment } from 'src/environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { ExternalService } from '../../services/external.service';

//TODO:hardcode value will be removed
const appList1 = [
  { label: 'On Every', value: 'On Every' },
  { label: 'Multiplied', value: 'Multiplied' }
];
const appList2 = [
  { label: 'CashIn', value: 'Cashin' },
  { label: 'CoinIn', value: 'Coinin' },
  { label: 'Theoratical win', value: 'Theoraticalwin' },
  { label: 'Total Amount Spent', value: 'TotalAmountSpent' },
  { label: 'Actual win', value: 'Actualwin' },
  { label: 'Cal theo pct', value: 'Caltheopct' },
  { label: 'Time played', value: 'Timeplayed' },
  { label: 'Promotion Slot play', value: 'PromotionSlotplay' },
  { label: 'Hotel Total Amount', value: 'HotelTotalAmount' },
  { label: 'Marker Buy-In', value: 'MarkerBuyIn' },
];
const appList3 = [
  { label: 'None', value: 'None' },
  { label: 'Total Tip', value: 'TotalTip' },
  { label: 'Food Spend', value: 'FoodSpend' },
  { label: 'Total Amount Spent', value: 'TotalAmountSpent' },
  { label: 'Transport Spend', value: 'TransportSpend' },
  { label: 'Beverage Spend', value: 'BeverageSpend' },
  { label: 'Room Rent', value: 'RoomRent' },
  { label: 'Spa Spend', value: 'SpaSpend' },
  { label: 'Discounts', value: 'Discounts' },
  { label: 'Other amount', value: 'Otheramount' },
];

@Component({
  selector: 'app-bucketearning',
  templateUrl: './bucketearning.component.html',
  styleUrl: './bucketearning.component.css',
  providers: [RewardRuleHelper],
  encapsulation: ViewEncapsulation.None
})
export class BucketearningComponent {
  textareacontent: string = '';
  maxLengthDefault: number = 2;
  showLoader: any;
  showcustomformula: boolean = false;
  showApplyandValue: boolean = false;
  showvaraibleother: boolean = false
  earningplaintext: string = '';
  showwxclude: boolean = false;
  disbledPending: boolean = false;
  iscustomformula: boolean = false
  @Input() rewardRuleData: RewardRule = {} as RewardRule;
  @Output() savebucketearning = new EventEmitter<RewardRule>();
  @Output() backbucketearning = new EventEmitter<void>();
  previewclicked: boolean = false;
  isPending: boolean = false;
  isbaserule: boolean = false;
  clearvalueandvalidatorfromcontrol() {
    this.bucketTypeConfig.dropdownControl?.clearValidators();
    this.bucketTypeConfig.dropdownControl?.reset();
    this.bucketTypeConfig.dropdownControl?.disable();
    this.bucketTypeConfig.dropdownControl?.updateValueAndValidity();
    this.valueConfig.control?.reset();
    this.valueConfig.control?.updateValueAndValidity();
    this.applyAwardConfig.dropdownControl?.clearValidators();
    this.applyAwardConfig.dropdownControl?.reset();
    this.applyAwardConfig.dropdownControl?.updateValueAndValidity();
    this.varaibleConfig.dropdownControl?.clearValidators();
    this.varaibleConfig.dropdownControl?.reset();
    this.varaibleConfig.dropdownControl?.updateValueAndValidity();
    this.excludeConfig.dropdownControl?.clearValidators();
    this.excludeConfig.dropdownControl?.reset();
    this.excludeConfig.dropdownControl?.updateValueAndValidity();
    this.variableValueConfig.control?.clearValidators();
    this.variableValueConfig.control?.reset();
    this.variableValueConfig.control?.updateValueAndValidity();
    this.reinvestmentRate.control?.clearValidators();
    this.reinvestmentRate.control?.reset();
    this.reinvestmentRate.control?.updateValueAndValidity();
    this.earningplaintext = '';
    this.pendingHourConfig.control?.clearValidators();
    this.pendingHourConfig.control?.reset();
    this.pendingHourConfig.control?.updateValueAndValidity();
  }
  baseRuleClick($event: boolean) {
    this.isbaserule = $event;
  }
  pendingEarningClick($event: boolean) {
    this.isPending = $event;
    if (this.isPending) {
      this.pendingHourConfig.control?.setValidators([Validators.required]);
      this.pendingHourConfig.control?.updateValueAndValidity();
    }
    else {
      this.pendingHourConfig.control?.clearValidators();
      this.pendingHourConfig.control?.updateValueAndValidity();
    }
  }
  showPreviewText() {
    this.previewclicked = true;
    if (this.showwxclude) {
      this.earningplaintext = `Player earns ${this.reinvestmentRate.control?.value}% of $${this.valueConfig.control?.value} 
                            for ${this.applyAwardConfig.dropdownControl?.value}  ${this.variableValueConfig.control?.value} $ 
                            ${this.varaibleConfig.dropdownControl?.value} 
                            excluding ${this.excludeConfig.dropdownControl?.value.join(', ')} 
                            as ${this.bucketTypeConfig.dropdownControl?.value}`;
    }
    else {
      this.earningplaintext = `Player earns ${this.reinvestmentRate.control?.value}% of $${this.valueConfig.control?.value} 
                            for ${this.applyAwardConfig.dropdownControl?.value} ${this.variableValueConfig.control?.value} $
                             ${this.varaibleConfig.dropdownControl?.value}
                            as ${this.bucketTypeConfig.dropdownControl?.value}`;
    }
  }
  bucketTypeConfig: IDropdownConfig = {
    suffixIcon: "at-down",
    placeholder: "Select",
    dropdownControl: new FormControl(),
    valueSelector: {
      viewValue: "label",
      value: "value"
    },
    list: [],
  }
  applyAwardConfig: IDropdownConfig = {
    suffixIcon: "at-down",
    placeholder: "Select",
    dropdownControl: new FormControl(),
    valueSelector: {
      viewValue: "label",
      value: "value"
    },
    list: [...appList1],
  }
  varaibleConfig: IDropdownConfig = {
    suffixIcon: "at-down",
    placeholder: "Select",
    dropdownControl: new FormControl(),
    valueSelector: {
      viewValue: "label",
      value: "value"
    },
    list: [...appList2],
  }
  excludeConfig: IDropdownConfig = {
    suffixIcon: "at-down",
    placeholder: "Select",
    multiple: true,
    dropdownControl: new FormControl(),
    valueSelector: {
      viewValue: "label",
      value: "value"
    },
    list: [...appList3],
  }
  valueConfig: IInputFieldConfig = {
    id: "inputField",
    size: "small",
    disabled: false,
    showError: false,
    control: new FormControl()
  }
  pendingHourConfig: IInputFieldConfig = {
    id: "inputField",
    size: "small",
    disabled: false,
    showError: false,
    control: new FormControl()
  }
  variableValueConfig: IInputFieldConfig = {
    id: "inputField",
    size: "small",
    disabled: false,
    showError: false,
    prefixText: "$",
    control: new FormControl()
  }
  reinvestmentRate: IInputFieldConfig = {
    id: "inputField",
    size: "small",
    disabled: false,
    showError: false,
    prefixText: "%",
    control: new FormControl()
  }
  customFormulaTextConfig: IInputFieldConfig = {
    id: "custominputField",
    size: "small",
    disabled: false,
    showError: false,
    textArea: true,
    control: new FormControl()
  }
  constructor(private rewardRuleService: RewardruleService, private externalService: ExternalService) {
  }
  ngOnInit() {
    this.showLoader = true;
    this.Enableandapplyvalidator();

    let marketingMetaDataUrl: string = `${environment.web_marketingapi_url}metadata?user=${environment.loggedinusername}&domain=${environment.domainname}&$search=MultiplierEarningTimeframe,BucketView`;
    this.externalService.GetAllData(marketingMetaDataUrl).subscribe({
      next: (response: any) => {
        let getallResponse = response;
        if (getallResponse.result.single != undefined) {
          if (this.bucketTypeConfig.list?.length === 0) {
            getallResponse.result.single.baseBucketViewList.forEach((element: any) => {
              this.bucketTypeConfig.list?.push({ label: element.bucketViewDisplayName, value: element.accountName });
            });
          }
          this.showLoader = false;
        }
      },
      error: (err: any) => {
        this.showLoader = false;
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
        }
      }
    });
  }
  private Enableandapplyvalidator() {
    this.reinvestmentRate.control?.setValidators([Validators.pattern(/^\d+(\.\d+)?$/)]);
    this.reinvestmentRate.control?.updateValueAndValidity();
    this.bucketTypeConfig?.dropdownControl?.setValidators([Validators.required]);
    this.bucketTypeConfig?.dropdownControl?.enable();
    this.bucketTypeConfig?.dropdownControl?.updateValueAndValidity();
    this.bucketTypeConfig?.dropdownControl?.valueChanges.subscribe((value: any) => {
      if (value) {
        this.showApplyandValue = true;
        this.applyAwardConfig?.dropdownControl?.setValidators([Validators.required]);
        this.applyAwardConfig?.dropdownControl?.enable();
        this.applyAwardConfig?.dropdownControl?.updateValueAndValidity();
      }
      else {
        this.showApplyandValue = false;
        this.applyAwardConfig?.dropdownControl?.clearValidators();
        this.applyAwardConfig?.dropdownControl?.updateValueAndValidity();
      }
    });
    this.applyAwardConfig?.dropdownControl?.valueChanges.subscribe((value: any) => {
      if (value) {
        this.showvaraibleother = true;
        this.varaibleConfig.dropdownControl?.setValidators([Validators.required]);
        this.varaibleConfig.dropdownControl?.enable();
        this.varaibleConfig?.dropdownControl?.updateValueAndValidity();

        this.variableValueConfig.control?.setValidators([Validators.required]);
        this.variableValueConfig.control?.enable();
        this.variableValueConfig.control?.updateValueAndValidity();
      }
      else {
        this.showvaraibleother = false;
        this.varaibleConfig?.dropdownControl?.clearValidators();
        this.varaibleConfig?.dropdownControl?.updateValueAndValidity();

        this.variableValueConfig.control?.clearValidators();
        this.variableValueConfig.control?.updateValueAndValidity();

      }
    });
    this.varaibleConfig?.dropdownControl?.valueChanges.subscribe((value: any) => {
      if (value && value != 'Timeplayed') {
        this.variableValueConfig.prefixText = "$";
      }
      else if (value && value == 'Timeplayed') {
        this.variableValueConfig.prefixText = "Min";
      }

      if (value && value === 'TotalAmountSpent') {
        this.showwxclude = true;
        this.excludeConfig.dropdownControl?.setValidators([Validators.required]);
        this.excludeConfig.dropdownControl?.enable();
        this.excludeConfig.dropdownControl?.updateValueAndValidity();
      }
      else {
        this.showwxclude = false;
        this.excludeConfig.dropdownControl?.clearValidators();
        this.excludeConfig.dropdownControl?.updateValueAndValidity();
      }

    });
  }
  AllowOnlyNumeric(inputValue: any, ctrlname: IInputFieldConfig) {
    let value: any = this.getValueFromInput(inputValue)
    var control: FormControl = ctrlname.control as FormControl;
    control.setValue(value, {
      emitEvent: true,
      emitModelToViewChange: true
    });
  }
  getValueFromInput(inputValue: any): any {
    let value: any = inputValue
    value = value.replace(/\D/g, '');
    if (value.length > this.maxLengthDefault) {
      value = value.slice(0, this.maxLengthDefault);
    }
    return value;
  }
  submitbucketearning() {
    let valid: boolean = true;
    if (this.bucketTypeConfig.dropdownControl?.invalid) {
      valid = false;
      this.bucketTypeConfig.dropdownControl?.markAsTouched();
    }
    if (this.applyAwardConfig.dropdownControl?.invalid) {
      valid = false;
      this.applyAwardConfig.dropdownControl?.markAsTouched();
    }
    if (this.varaibleConfig.dropdownControl?.invalid) {
      valid = false;
      this.varaibleConfig.dropdownControl?.markAsTouched();
    }
    if (this.variableValueConfig.control?.invalid) {
      valid = false;
      this.variableValueConfig.control?.markAsTouched();
    }
    if (this.isPending && this.pendingHourConfig.control?.invalid) {
      valid = false;
      this.pendingHourConfig.control?.markAsTouched();
    }
    if (this.showwxclude && this.excludeConfig.dropdownControl?.invalid) {
      valid = false;
      this.excludeConfig.dropdownControl?.markAsTouched();
    }
    else if (valid == true) {
      this.showLoader = true;
      var rewardRuleObj: RewardRule = {} as RewardRule;
      rewardRuleObj = this.rewardRuleData;
      var bucketEarningData: Reward = {} as Reward;
      var bucketEarningReward: BucketEarningReward = {} as BucketEarningReward;
      bucketEarningReward.isBaseRule = this.isbaserule;
      bucketEarningReward.isPendingEarning = this.isPending;
      bucketEarningReward.customFormula = this.textareacontent;
      bucketEarningReward.pendingHours = this.pendingHourConfig.control?.value;
      bucketEarningReward.accountName = this.bucketTypeConfig.dropdownControl?.value,
        bucketEarningReward.earningValue = this.valueConfig.control?.value;
      bucketEarningReward.rewardApplicationMethod = this.applyAwardConfig.dropdownControl?.value;
      bucketEarningReward.variableName = this.varaibleConfig.dropdownControl?.value;
      if (this.showwxclude)
        bucketEarningReward.excluding = this.excludeConfig.dropdownControl?.value.join(',');
      bucketEarningReward.variableValue = this.variableValueConfig.control?.value;
      bucketEarningReward.reinvestmentRate = this.reinvestmentRate.control?.value;
      bucketEarningReward.isCustomFormula = this.iscustomformula;
      bucketEarningData.bucketEarningReward = bucketEarningReward;
      rewardRuleObj.reward = bucketEarningData;
      let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}`;
      this.rewardRuleService.putRewardRule(urlname, rewardRuleObj).pipe(
        catchError((error) => {
          return throwError(() => error);
        })
      ).subscribe({
        next: (res: RewardRuleResponse) => {
          this.showLoader = false;
          this.savebucketearning.emit(res?.result?.single[0]?.right);
        },
        error: (err: any) => {
          this.showLoader = false;
          if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          }
          else if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
            if (err.error.errors?.length > 0) {
            }
          }
          (document.querySelector('#error-multiplier-snackbar-wrapper button') as HTMLElement).click();
        }
      });
    }
  }
  backbuttonearning() {
    if (this.bucketTypeConfig.dropdownControl?.dirty && this.bucketTypeConfig.dropdownControl?.touched) {
      (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
    } else {
      this.backbucketearning.emit();
    }
  }
  customFormulaInput($event: any) {
    this.textareacontent = $event;
  }
  customFormulaClick($event: boolean) {
    this.iscustomformula = $event;
    this.showcustomformula = $event;
    this.disbledPending = $event;
    this.showApplyandValue = $event;
    this.isPending = !this.isPending ? false : !$event;
    this.isbaserule = !this.isbaserule ? false : !$event;
    if ($event) {
      this.clearvalueandvalidatorfromcontrol();
    }
    else {
      this.Enableandapplyvalidator();
    }
  }
  validateDecimalInput(event: any): void {
    let input = event;
    const regex = /^\d*\.?\dd{0,4}$/; // Allows digits and one optional decimal point
    if (input.length > 8) {
      input = input.slice(0, 8);
    }
    if (!regex.test(input)) {
      // Remove invalid characters or extra decimals
      const match = input.match(/^(\d*)(\.?)(\d{0,4})/);
      if (match) {
        input = match[1] + match[2] + match[3];
      } else {
        input = '';
      }
    }
    var control: FormControl = this.reinvestmentRate.control as FormControl;
    control.setValue(input, {
      emitEvent: true,
      emitModelToViewChange: true
    });
  }

}
