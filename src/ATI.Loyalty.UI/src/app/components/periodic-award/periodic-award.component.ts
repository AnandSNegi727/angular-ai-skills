import { Component, EventEmitter, Input, Output } from '@angular/core';
import { AbstractControl, FormBuilder, FormControl, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { IDropdownConfig } from '@aristocrat/components/atoms/dropdown';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { PeriodicAward, Reward, RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { Router } from '@angular/router';
import { catchError, lastValueFrom, throwError } from 'rxjs';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { ExternalService } from '../../services/external.service';
import { RewardruleService } from '../../services/rewardrule.service';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { EnumRewardType, RewardRuleConstant } from '../../shared/constants/rewardRuleConstant';
import { HttpErrorResponse } from '@angular/common/http';
import { getUnauthorizedErrorMessage } from 'src/app/utils/unauthorized-error.util';

@Component({
  selector: 'app-periodic-award',
  templateUrl: './periodic-award.component.html',
  styleUrl: './periodic-award.component.css'
})
export class PeriodicAwardComponent {
  showPreview: boolean = false;
  previewText: string = "";
  selectedRadioOption: boolean = true;
  customOptions = [{ label: "Fixed", value: true }, { label: "Multiplier", value: false }];
  maxCountPerPromotionConfig: IInputFieldConfig;
  maxAwardCountPerDay: IInputFieldConfig;
  thresholdPointConfig: IInputFieldConfig;
  amountConfig: IInputFieldConfig;
  bucketTypeConfig: IDropdownConfig;
  periodicAwardForm: FormGroup;
  @Input() bucketTypeList: any[] | null;  
  @Input() errorSnackbarConfig: any = {};
  backPopUp: string = '#multiplier-back-button-modal button'
  @Input() rewardRuleData: RewardRule = {} as RewardRule;
  @Output() savePeriodicAward = new EventEmitter<RewardRule>();
  @Output() backPeriodicAward = new EventEmitter<any>();
  rewardRuleObj: RewardRule = {} as RewardRule;
  isShowPreviewText: boolean = false;
  labelForAmount: string = "Amount";
  labelForThreshold: string = "Threshold";
  labelForMaxAwardCountPerDay: string = "Max Periodic Award Count Per Day";
  labelForMaxAwardCountPerPromotion: string = "Max Periodic Award Count Per Promotion";
  labelForBucketType: string = "Bucket";
  bucketTypeErrorMessages: { [key: string]: any } = {};
  amountErrorMessages: { [key: string]: any } = {};
  thresholdPointErrorMessages: { [key: string]: any } = {};
  constructor(private rewardRuleService: RewardruleService, private externalService: ExternalService,
    private router: Router, public rewardruleHelper: RewardRuleHelper, private fb: FormBuilder) { }

  ngOnInit() {    
    if (!(this.bucketTypeList && this.bucketTypeList?.length > 0)) {
      this.getBucketTypeList();
    }
    this.periodicAwardForm = this.fb.group({
      limits: this.fb.group(
        {
          maxPeriodicAwardCountPerDay: [null],
          maxPeriodicAwardCountPerPromotion: [null]
        },
        { validators: this.maxCountValidator() }
      ),
      accountName: ['', Validators.required],
      isBucketEarningFixed: [true, Validators.required],
      amount: [null, [Validators.required, Validators.min(0)]],
      threshold: [null, Validators.required]
    });
    this.maxCountPerPromotionConfig = this.getInputFieldConfig(this.labelForMaxAwardCountPerPromotion, false);
    this.maxAwardCountPerDay = this.getInputFieldConfig(this.labelForMaxAwardCountPerDay, false);
    this.thresholdPointConfig = this.getInputFieldConfig(this.labelForThreshold, true);
    this.amountConfig = this.getAmountInputFieldConfig();
    this.bucketTypeConfig = this.getDropdownConfig(this.labelForBucketType);
    if (this.rewardRuleData?.ruleId > 0 && (this.rewardRuleData?.reward?.rewardType == RewardRuleConstant.PERIODICAWARD || this.rewardRuleData?.reward?.rewardType == EnumRewardType.PeriodicAward)) {
      this.patchPeriodicFormData();
    }
    this.periodicAwardForm.get('limits')?.get('maxPeriodicAwardCountPerPromotion')?.valueChanges.subscribe(value => {
      this.previewText = "";
    });
    this.periodicAwardForm.get('limits')?.get('maxPeriodicAwardCountPerDay')?.valueChanges.subscribe(value => {
      this.previewText = "";
    });
    this.periodicAwardForm.get('threshold')?.valueChanges.subscribe(value => {
      this.previewText = "";
    });
    this.periodicAwardForm.get('amount')?.valueChanges.subscribe(value => {
      this.previewText = "";
    });
    this.periodicAwardForm.get('accountName')?.valueChanges.subscribe(value => {
      this.previewText = "";
    });
    this.periodicAwardForm.get('isBucketEarningFixed')?.valueChanges.subscribe(value => {
      this.previewText = "";
    });
    this.bucketTypeErrorMessages = {
      required: 'Bucket Type is required.'
    };
    this.amountErrorMessages = {
      required: 'Amount is required.'
    };
    this.thresholdPointErrorMessages = {
      required: 'Threshold is required.'
    };

    this.ModifyLableInCaseOfMultiplier();
    this.setCurrencySymbol({type:'SELECT',data:{value:this.periodicAwardForm.get('accountName')?.value}});
  }
  private async getBucketTypeList() {
    let marketingMetaDataUrl: string = `${environment.web_marketingapi_url}metadata?user=${environment.loggedinusername}&domain=${environment.domainname}&$search=MultiplierEarningTimeframe,BucketView`;
    const responsedata = this.externalService.GetAllData(marketingMetaDataUrl);
    const getallResponse = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ? this.showUnauthorizedError(error) : null; });
    if (getallResponse.result.single != undefined) {
      this.bucketTypeList = getallResponse.result.single.baseBucketViewList;      
    }
  }

  patchPeriodicFormData() {
    this.selectedRadioOption = this.rewardRuleData?.reward?.periodicAward?.isBucketEarningFixed;
    this.periodicAwardForm.patchValue({
      limits: {
        maxPeriodicAwardCountPerDay: this.rewardRuleData?.reward?.periodicAward.maxPeriodicAwardCountPerDay,
        maxPeriodicAwardCountPerPromotion: this.rewardRuleData.reward.periodicAward.maxPeriodicAwardCountPerPromotion,
      },
      accountName: this.rewardRuleData.reward.periodicAward.accountName,
      isBucketEarningFixed: this.rewardRuleData.reward.periodicAward.isBucketEarningFixed,
      amount: this.rewardRuleData.reward.periodicAward.amount,
      threshold: this.rewardRuleData.reward.periodicAward.threshold
    });    
  }


  getInputFieldConfig(label: string, isRequired: boolean): IInputFieldConfig {
    return {
      id: "inputField",
      label: label,
      extraLabel: isRequired ? "required" : "",
      width: "100%",
      height: "44px",
      type: 'text',
      value: '',
      size: 'medium',
      bgcolor: 'gray'
    };
  }


  getAmountInputFieldConfig(): IInputFieldConfig {
    return {
      id: "inputField",
      label: "Amount",
      extraLabel: "required",
      width: "100%",
      height: "44px",
      type: 'text',
      prefixText: "",
      value: '',
      size: 'medium',
      bgcolor: 'gray'
    };
  }

  getDropdownConfig(label: string): IDropdownConfig {
    return {
      id: "dropdownField",
      placeholder: "Select",
      label: label,
      extraLabel: "required",
      valueSelector: {
        viewValue: "bucketViewDisplayName",
        value: "accountName"
      },
      showSearch: true,
      colorVariation: "gray",
      size: "medium",
      noResultFoundMessage: "No result found.",
      suffixIcon: "dropdown-icon"
    };
  }

  onChangeRadioOption() {    
    this.ModifyLableInCaseOfMultiplier();
    this.setCurrencySymbol({type:'SELECT',data:{value:this.periodicAwardForm.get('accountName')?.value}});
    this.periodicAwardForm.get('isBucketEarningFixed')?.setValue(this.selectedRadioOption);
    this.periodicAwardForm.get('isBucketEarningFixed')?.markAsTouched();
    this.periodicAwardForm.get('isBucketEarningFixed')?.markAsDirty();
  }

  private ModifyLableInCaseOfMultiplier() {
    if (!this.selectedRadioOption) {
      this.amountConfig.label = "Multiplier Amount";
      this.amountErrorMessages = {
        required: 'Multiplier Amount is required.'
      };
    }
    else {
      this.amountConfig.label = "Amount";
      this.amountErrorMessages = {
        required: 'Amount is required.'
      };
    }
  }

  setDataForSave(): boolean {
    this.periodicAwardForm.get('isBucketEarningFixed')?.setValue(this.selectedRadioOption);
    if (this.periodicAwardForm.valid) {
      this.isShowPreviewText = true;
      this.rewardRuleObj = {} as RewardRule;
      this.rewardRuleObj = this.rewardRuleData;
      this.rewardRuleObj.reward = {} as Reward;
      var periodicAwardObj: PeriodicAward = {} as PeriodicAward;
      const { limits, ...rest } = this.periodicAwardForm.value;
      periodicAwardObj = {...periodicAwardObj,...rest,...limits};
      this.rewardRuleObj.reward.rewardType = EnumRewardType.PeriodicAward;
      this.rewardRuleObj.reward.periodicAward = periodicAwardObj;
      this.rewardRuleObj.properties = this.rewardRuleObj.properties[0].split(',').map(str => str.trim());
      this.rewardRuleObj.extensions = [
        { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
        { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname }
      ]
      return true;
    } else {
      this.isShowPreviewText = false;
      this.periodicAwardForm.markAllAsTouched();
      this.periodicAwardForm.updateValueAndValidity();
      this.previewText = "";
      return false;
    }
  }

  onSubmit(iscancel: boolean, isback: boolean, isStepper: boolean | undefined) {
    var isFormValid:boolean = this.setDataForSave();
    if (this.rewardRuleObj?.ruleId > 0 && isFormValid) {
      let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}`;
      this.rewardRuleService.putRewardRule(urlname, this.rewardRuleObj).pipe(
        catchError((error) => {
          return throwError(() => error);
        })
      ).subscribe({
        next: (res: RewardRuleResponse) => {
          this.periodicAwardForm.markAsPristine();
          this.periodicAwardForm.markAsUntouched();
          this.periodicAwardForm.updateValueAndValidity();
          if (iscancel) {
            this.rewardRuleService.redirectToListPage();
          }
          else if (isback) {
            let backRouteDetails: any = { backCall: isback, rewardData: res?.result?.single[0]?.right, stepperClick: isStepper ? isStepper : undefined };
            this.backPeriodicAward.emit(backRouteDetails);
          }
          else {
            this.savePeriodicAward.emit(res?.result?.single[0]?.right);
          }
        },
        error: (err: any) => {
          if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
            this.showUnauthorizedError(err);
          }
          else if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
            if (err.error.errors?.length > 0) {
              this.errorSnackbarConfig.message = err.error.errors[0].detail;
            }
          }
          (document.querySelector('#error-multiplier-snackbar-wrapper button') as HTMLElement).click();
        }
      });
    }
  }

  enforcePositiveIntegerRule(controlName: any, event: any): void {
    let value = event.target.value;
    value = value.replace(/[^0-9]/g, '');
    const numericValue = parseInt(value, 10);
    if (!isNaN(numericValue) && numericValue > 0 && numericValue < 1000000000) {
      event.target.value = numericValue.toString();
    } else {
      event.target.value = '';
    }
    if (controlName && this.periodicAwardForm.controls[controlName]) {
      this.periodicAwardForm.controls[controlName].setValue(event.target.value, { emitEvent: true });
    }

    if (['maxPeriodicAwardCountPerDay', 'maxPeriodicAwardCountPerPromotion'].includes(controlName)) {
      this.periodicAwardForm.get('limits')?.updateValueAndValidity(); // re-run validator
    }
  }


  backFromPeriodicAward() {
    if (this.periodicAwardForm.dirty && this.periodicAwardForm.touched) {
      (document.querySelector(this.backPopUp) as HTMLElement).click();
    } else {
      this.backPeriodicAward.emit({ backCall: true });
    }
  }

  cancelFromPeriodicAward() {
    (document.querySelector('#eligibility-cancel-button-modal button') as HTMLElement).click();
  }

  getPreviewText() {
    this.setDataForSave();
    if (this.rewardRuleObj?.ruleId > 0 && this.isShowPreviewText) {
      if (this.rewardRuleObj?.reward?.periodicAward?.accountName != "") {        
        this.rewardRuleObj.reward.periodicAward.accountName = this.bucketTypeList?.find(x => x.accountName == this.rewardRuleObj?.reward?.periodicAward.accountName)?.bucketViewDisplayName;        
        var accountType = this.bucketTypeList?.find(x => x.bucketViewDisplayName == this.rewardRuleObj.reward.periodicAward.accountName)?.accountType;
        var currencySymbol = this.bucketTypeList?.find(x => x.bucketViewDisplayName == this.rewardRuleObj.reward.periodicAward.accountName)?. currencySymbol;
        this.previewText = this.rewardruleHelper.getPreviewTextForPeriodicAward(this.rewardRuleObj?.reward?.periodicAward, accountType,currencySymbol, true);
      }
    }
  }

  setCurrencySymbol(event: any) {
    if (event?.type === 'SELECT' && event?.data?.value != "" && event?.data?.value != undefined && event?.data?.value != null) {
      var filteredObj: any = this.bucketTypeList?.find(x => x.accountName === event?.data?.value);
      this.amountConfig.prefixText = this.thresholdPointConfig.prefixText = '';
      if (filteredObj?.accountType === RewardRuleConstant.MONEY && this.selectedRadioOption) {
        this.amountConfig.prefixText = filteredObj?.currencySymbol;
      }
      else if (this.selectedRadioOption) {
        this.amountConfig.prefixText = "";
      }
      if (filteredObj?.accountType === RewardRuleConstant.MONEY && !this.selectedRadioOption) {
        this.thresholdPointConfig.prefixText = filteredObj?.currencySymbol;
      }
      else if (!this.selectedRadioOption) {
        this.amountConfig.prefixText = "";
      }
    }
  }
  maxCountValidator(): ValidatorFn {
    return (formGroup: AbstractControl): ValidationErrors | null => {
      const period = formGroup.get('maxPeriodicAwardCountPerDay');
      const perPlayer = formGroup.get('maxPeriodicAwardCountPerPromotion');

      if (!period || !perPlayer) return null;

      if (period.invalid || perPlayer.invalid) return null;

      const val1 = +period.value;
      const val2 = +perPlayer.value;
      if (!isNaN(val1) && !isNaN(val2)) {
        if (val1 > 0 && val2 > 0) {
          if (val1 > val2) {
            return { maxCountInvalid: true };
          }
        }
      }
      return null;
    };
  }

  validateLabelsAgainstList(value: string, fullList: { label: string, value: string }[]): boolean {
    const labelSet = new Set(fullList.map(item => item.value));
    const hasAnyMatch = labelSet.has(value);
    return hasAnyMatch;
  }

  hasDirtyOrInvalidPeriodicAwardControls(): boolean {
    return Object.keys(this.periodicAwardForm.controls).some(controlName => {
      const control = this.periodicAwardForm.get(controlName);
      if (control) {
        return control.dirty || control.invalid;
      }
      return false;
    });
  }

  resetPeriodicAwardForm() {
    this.periodicAwardForm.reset();
    this.selectedRadioOption = true;
    this.previewText = "";
    this.isShowPreviewText = false;
  }
  get maxAwardCountPerDayControl(): FormControl {
    return this.periodicAwardForm.get('limits.maxPeriodicAwardCountPerDay') as FormControl;
  }
  get maxAwardCountPerPromotionControl(): FormControl {
    return this.periodicAwardForm.get('limits.maxPeriodicAwardCountPerPromotion') as FormControl;
  }

  getFormControl(controlName: string): FormControl {
    return this.periodicAwardForm.get(controlName) as FormControl;
  }

  private showUnauthorizedError(error: any): void {
    this.errorSnackbarConfig.message = getUnauthorizedErrorMessage(error);
    (document.querySelector('#error-multiplier-snackbar-wrapper button') as HTMLElement)?.click();
  }
}

