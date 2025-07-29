import { Component, EventEmitter, HostListener, Input, Output, SimpleChanges, ViewEncapsulation } from '@angular/core';
import { FormControl, Validators } from '@angular/forms';
import { IDropdownConfig } from '@aristocrat/components/atoms/dropdown';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { BucketEarningReward, Reward, RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { catchError, throwError } from 'rxjs';
import { environment } from 'src/environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { ExternalService } from '../../services/external.service';
import { Router } from '@angular/router';
import { RewardRuleConstant } from 'src/app/shared/constants/rewardRuleConstant';
import { AuthService } from '@aristocrat/components/auth';

//TODO:hardcode value will be removed
const applyRewardList = [
  { label: 'On Every', value: 'On Every' },
  { label: 'Multiplied', value: 'Multiplied' }
];
const variableList = [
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
const excludeVaraibleList = [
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
  maxLengthDefault: number = 15;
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
  showvariablevalue: boolean = false;
  rewardRuleChangeBucketEarningData: any;
  paddingLeft: string = '0px'
  showcustomformulaerror: boolean = false;
  reinvestmentRateValuerequired: boolean = false;
  earningvaluerequired: boolean = false;
  paddingNew: string = '18px 10px 10px 1px'
  margintop: string = '33px'
  @HostListener('window:resize')
  onResize() {
    this.paddingLeft = window.innerWidth > 1300 ? '0px' : '17px';
    if (this.applyAwardConfig?.dropdownControl?.value === 'Multiplied') {
      this.paddingLeft = '0px';
    }
    if (this.showvaraibleother && this.showvariablevalue) {
      this.paddingLeft = '0px';
    }
    if (this.showvaraibleother && this.showvariablevalue && this.showwxclude) {
      this.paddingLeft = '0px';
    }
    this.previewClickAlignment();
  }
  private previewClickAlignment() {
    this.paddingNew = '18px 10px 10px 1px';
    this.margintop = '33px';
    if (this.applyAwardConfig?.dropdownControl?.value === 'Multiplied' && this.varaibleConfig.dropdownControl?.value == 'TotalAmountSpent') {
      this.paddingNew = window.innerWidth > 1300 ? '18px 10px 10px 1px' : '18px 10px 10px 22px';
      this.margintop = window.innerWidth > 1300 ? '33px' : '-15px';
    }
  }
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
    let valid: boolean = true;

    if (this.valueConfig.control?.value == undefined || this.valueConfig.control?.value == '') {
      valid = false;
      this.earningvaluerequired = true;
    }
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
    if (this.iscustomformula && this.customFormulaTextConfig.control?.invalid) {
      valid = false;
      this.customFormulaTextConfig.control?.markAsTouched();
    }
    if (this.reinvestmentRate.control?.value == undefined || this.reinvestmentRate.control?.value === '') {
      valid = false;
      this.reinvestmentRateValuerequired = true;
    }

    if (valid) {
      if (this.applyAwardConfig.dropdownControl?.value === 'Multiplied') {
        if (this.showwxclude) {
          this.earningplaintext = `Player earns ${this.valueConfig.control?.value} 
                           ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} of                           
                            ${this.varaibleConfig.dropdownControl?.value} 
                            excluding ${this.excludeConfig.dropdownControl?.value.join(', ')} 
                            in ${this.bucketTypeConfig.dropdownControl?.value} bucket at ${this.reinvestmentRate.control?.value}% `;
        }
        else {

          if (this.varaibleConfig.dropdownControl?.value === 'Timeplayed') {
            this.earningplaintext = `Player earns ${this.valueConfig.control?.value} 
                            ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} of
                            ${this.varaibleConfig.dropdownControl?.value} 
                              ${this.variableValueConfig.control?.value}  ${this.variableValueConfig.prefixText}
                            in ${this.bucketTypeConfig.dropdownControl?.value} bucket at ${this.reinvestmentRate.control?.value}%`;
          }
          else {
            this.earningplaintext = `Player earns ${this.valueConfig.control?.value} 
                            ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} 
                              ${(this.variableValueConfig.control?.value === '' || this.variableValueConfig.control?.value == undefined || this.variableValueConfig.control?.value == null) ? '' : this.variableValueConfig.control?.value}
                             ${this.varaibleConfig.dropdownControl?.value} 
                            in ${this.bucketTypeConfig.dropdownControl?.value} bucket at ${this.reinvestmentRate.control?.value}%`;
          }
        }

      }
      else {

        if (this.showwxclude) {
          this.earningplaintext = `Player earns ${this.reinvestmentRate.control?.value}% of ${this.valueConfig.control?.value}$
                                    in ${this.bucketTypeConfig.dropdownControl?.value} bucket for
                                    ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} 
                                    ${this.variableValueConfig.control?.value + '' + this.variableValueConfig.prefixText} of
                                    ${this.varaibleConfig.dropdownControl?.value} excluding ${this.excludeConfig.dropdownControl?.value.join(', ')} `;
        }
        else {
          if (this.varaibleConfig.dropdownControl?.value === 'Timeplayed') {
            this.earningplaintext = `Player earns ${this.reinvestmentRate.control?.value}% of ${this.valueConfig.control?.value}$
                                    in ${this.bucketTypeConfig.dropdownControl?.value} bucket for
                                    ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} 
                                    ${this.variableValueConfig.control?.value + ' ' + this.variableValueConfig.prefixText} of
                                    ${this.varaibleConfig.dropdownControl?.value}`;
          }
          else {
            this.earningplaintext = `Player earns ${this.reinvestmentRate.control?.value}% of ${this.valueConfig.control?.value}$
                                    in ${this.bucketTypeConfig.dropdownControl?.value} bucket for
                                    ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} 
                                    ${this.variableValueConfig.control?.value + '' + this.variableValueConfig.prefixText} of
                                    ${this.varaibleConfig.dropdownControl?.value}`;
          }

        }
      }
    }

  }
  GetApplyText(value: any): string {
    let result: any = value;

    switch (value) {
      case 'On Every':
        result = 'every'
        break;
      case 'Multiplied':
        result = 'times'
        break;
      default:
        break;
    }

    return result;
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
    list: [...applyRewardList],
  }
  varaibleConfig: IDropdownConfig = {
    suffixIcon: "at-down",
    placeholder: "Select",
    dropdownControl: new FormControl(),
    valueSelector: {
      viewValue: "label",
      value: "value"
    },
    list: [...variableList],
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
    list: [...excludeVaraibleList],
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
    allowOnlyIntegers: true,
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
  ratingTypeKeyValues: { [key: string]: any } = {};
  constructor(private rewardRuleService: RewardruleService, private externalService: ExternalService,
    private router: Router,public authService: AuthService) {
  }
  ngOnInit() {
    if (this.rewardRuleChangeBucketEarningData != undefined && this.rewardRuleChangeBucketEarningData != null) {
      this.Initialize();
    }
  }
  private Initialize() {
    this.showLoader = true;
    this.Enableandapplyvalidator();
    let marketingMetaDataUrl: string =`${environment.web_marketingapi_url}metadata?user=${environment.loggedinusername}&domain=${environment.domainname}&$search=MultiplierEarningTimeframe,BucketView`
    this.externalService.GetAllData(marketingMetaDataUrl).subscribe({
      next: (response: any) => {
        let getallResponse = response;
        if (getallResponse.result.single != undefined) {
          if (this.bucketTypeConfig.list?.length === 0) {
            getallResponse.result.single.baseBucketViewList.forEach((element: any) => {
              this.bucketTypeConfig.list?.push({ label: element.bucketViewDisplayName, value: element.accountName });
            });
          }
        }
      },
      error: (err: any) => {
        this.showLoader = false;
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.authService.signout();
        }
      }
    });
    let marketingMetaDataUrl1: string = `${environment.web_marketingapi_url}rewardrule/criteria`
    this.externalService.GetAllData(marketingMetaDataUrl1).subscribe({
      next: (response: any) => {
        let getallResponse = response;
        if (getallResponse.result.single != undefined) {
          let ratingTypeData: any = getallResponse.result.single.find((x: any) => x.category === 'Rating Type')
          let ratingTypeCollection: any = ratingTypeData.categoryDetails[0].dataValue;
          if (ratingTypeCollection != null && ratingTypeCollection != undefined) {
            for (let index = 0; index < ratingTypeCollection.length; index++) {
              const element = ratingTypeCollection[index];
              this.ratingTypeKeyValues[element.UniqueID] = element.Value;
            }
            this.showLoader = false;
          }
        }
      },
      error: (err: any) => {
        this.showLoader = false;
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.authService.signout();
        }
      }
    });
  }
  ngOnChanges(changes: SimpleChanges) {
    if (changes[RewardRuleConstant.REWARDRULECHNAGEDATATEXT]) {
      let rewardRuleChangeData = changes[RewardRuleConstant.REWARDRULECHNAGEDATATEXT]
      if (rewardRuleChangeData.currentValue != undefined && rewardRuleChangeData.currentValue != null &&
        rewardRuleChangeData.currentValue.reward != null &&
        rewardRuleChangeData.currentValue.reward.bucketEarningReward != null) {
        this.rewardRuleChangeBucketEarningData = rewardRuleChangeData.currentValue.reward.bucketEarningReward;       
      }

      if (rewardRuleChangeData.currentValue.criteria != null &&
        rewardRuleChangeData.currentValue.reward != null &&
        rewardRuleChangeData.currentValue.reward.bucketEarningReward == null
        && (this.rewardRuleChangeBucketEarningData == undefined || this.rewardRuleChangeBucketEarningData == null)
      ) {
        this.Initialize();       
        // const ratingTypeId = rewardRuleChangeData.currentValue.criteria.ruleCriterias
        //   .find((cond:any) => cond.includes('@RatingTypeID'))
        //   ?.split('=')[1]
        //   ?.trim();
        //   console.log(ratingTypeId);
      }
    }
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
      if (value && value === 'On Every') {
        this.showvaraibleother = true;
        this.showvariablevalue = true;
        this.varaibleConfig.dropdownControl?.setValidators([Validators.required]);
        this.varaibleConfig?.dropdownControl?.reset();
        this.varaibleConfig?.dropdownControl?.updateValueAndValidity();

        this.variableValueConfig.control?.setValidators([Validators.required]);
        this.variableValueConfig.control?.reset();
        this.variableValueConfig.control?.updateValueAndValidity();

        this.reinvestmentRate.control?.reset();
        this.reinvestmentRate.control?.updateValueAndValidity();
      }
      else if (value && value === 'Multiplied') {
        this.showvaraibleother = true;
        this.showvariablevalue = false;
        this.varaibleConfig.dropdownControl?.setValidators([Validators.required]);
        this.varaibleConfig?.dropdownControl?.reset();
        this.varaibleConfig?.dropdownControl?.updateValueAndValidity();

        this.variableValueConfig.control?.clearValidators();
        this.variableValueConfig.control?.updateValueAndValidity();

        this.reinvestmentRate.control?.reset();
        this.reinvestmentRate.control?.updateValueAndValidity();
        this.paddingLeft = '0px';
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
        if (this.applyAwardConfig?.dropdownControl?.value === 'Multiplied') {
          this.showvariablevalue = false;
          this.variableValueConfig.control?.clearValidators();
          this.variableValueConfig.control?.updateValueAndValidity();
        }
      }
      else if (value && value == 'Timeplayed') {
        this.variableValueConfig.prefixText = "Min";
        if (this.applyAwardConfig?.dropdownControl?.value == 'Multiplied' || this.applyAwardConfig?.dropdownControl?.value == 'On Every') {
          this.showvariablevalue = true;
          this.variableValueConfig.control?.setValidators([Validators.required]);
          this.variableValueConfig.control?.reset();
          this.variableValueConfig.control?.updateValueAndValidity();
        }
        else {
          this.showvariablevalue = false;
          this.variableValueConfig.control?.clearValidators();
          this.variableValueConfig.control?.updateValueAndValidity();
        }
      }
      if (value && value === 'TotalAmountSpent') {
        this.showwxclude = true;
        this.excludeConfig.dropdownControl?.setValidators([Validators.required]);
        this.excludeConfig.dropdownControl?.enable();
        this.excludeConfig.dropdownControl?.updateValueAndValidity();
        this.paddingLeft = window.innerWidth > 1300 ? '0px' :
          this.applyAwardConfig.dropdownControl?.value === 'Multiplied' ? '0px' : '17px';
        this.previewClickAlignment();
      }
      else {
        this.showwxclude = false;
        this.excludeConfig.dropdownControl?.clearValidators();
        this.excludeConfig.dropdownControl?.reset();
        this.excludeConfig.dropdownControl?.updateValueAndValidity();
        this.paddingLeft = '0px';
      }
    });
    this.valueConfig.control?.valueChanges.subscribe((value: any) => {
      this.earningvaluerequired = false;
    });
    this.reinvestmentRate.control?.valueChanges.subscribe((value: any) => {      
      this.reinvestmentRateValuerequired = false;
    });
  }
  AllowOnlyNumeric(inputValue: any, ctrlname: IInputFieldConfig, maxlength: number = this.maxLengthDefault) {
    let value: any = this.getValueFromInput(inputValue, maxlength)
    var control: FormControl = ctrlname.control as FormControl;
    control.setValue(value, {
      emitEvent: true,
      emitModelToViewChange: true
    });
  }
  getValueFromInput(inputValue: any, maxLength: number = this.maxLengthDefault): any {
    let value: any = inputValue
    value = value.replace(/\D/g, '');
    if (value.length > maxLength) {
      value = value.slice(0, maxLength);
    }
    return value;
  }
  submitbucketearning(iscancel: boolean, isback: boolean) {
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
    if (this.iscustomformula && this.customFormulaTextConfig.control?.invalid) {
      valid = false;
      this.customFormulaTextConfig.control?.markAsTouched();
    }
    if (this.showcustomformula && (this.textareacontent == undefined || this.textareacontent === '')) {
      valid = false;
      this.showcustomformulaerror = true;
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
          this.markcontrolpresitineanduntouchedaftersave();
          if (iscancel)
            this.router.navigate(['/rewardrulelist']);
          else if (isback)
            this.backbucketearning.emit();
          else
            this.savebucketearning.emit(res?.result?.single[0]?.right);
        },
        error: (err: any) => {
          this.showLoader = false;
          if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
            this.authService.signout();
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
    }
    else if (this.applyAwardConfig.dropdownControl?.dirty && this.applyAwardConfig.dropdownControl?.touched) {
      (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
    }
    else if (this.varaibleConfig.dropdownControl?.dirty && this.varaibleConfig.dropdownControl?.touched) {
      (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
    }
    else if (this.excludeConfig.dropdownControl?.dirty && this.excludeConfig.dropdownControl?.touched) {
      (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
    }
    else if (this.variableValueConfig.control?.dirty && this.variableValueConfig.control?.touched) {
      (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
    }
    else {
      this.backbucketearning.emit();
    }
  }
  customFormulaInput($event: any) {
    this.textareacontent = $event;
    if ($event != undefined && $event != '')
      this.showcustomformulaerror = false;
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
      this.customFormulaTextConfig.control?.setValidators([Validators.required]);
      this.customFormulaTextConfig.control?.reset();
      this.customFormulaTextConfig.control?.updateValueAndValidity();
    }
    else {
      this.Enableandapplyvalidator();
      this.customFormulaTextConfig.control?.clearValidators();
      this.customFormulaTextConfig.control?.reset();
      this.customFormulaTextConfig.control?.updateValueAndValidity();
    }
  }
  validateDecimalInput(event: any): void {
    let input = event;
    const regex = /^\d*\.?\dd{0,4}$/; 
    if (input.length > 8) {
      input = input.slice(0, 8);
    }
    if (!regex.test(input)) {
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
  markcontrolpresitineanduntouchedaftersave() {
    this.bucketTypeConfig.dropdownControl?.markAsPristine();
    this.bucketTypeConfig.dropdownControl?.markAsUntouched();
    this.applyAwardConfig.dropdownControl?.markAsPristine();
    this.applyAwardConfig.dropdownControl?.markAsUntouched();
    this.varaibleConfig.dropdownControl?.markAsPristine();
    this.varaibleConfig.dropdownControl?.markAsUntouched();
    this.excludeConfig.dropdownControl?.markAsPristine();
    this.excludeConfig.dropdownControl?.markAsUntouched();
    this.variableValueConfig.control?.markAsPristine();
    this.variableValueConfig.control?.markAsUntouched();
  }
}
