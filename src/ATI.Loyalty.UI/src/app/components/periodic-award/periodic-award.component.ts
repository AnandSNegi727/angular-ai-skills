import { Component, EventEmitter, Input, Output } from '@angular/core';
import { AbstractControl, FormBuilder, FormControl, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { IDropdownConfig } from '@aristocrat/components/atoms/dropdown';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { PeriodicAward, Reward, RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { Router } from '@angular/router';
import { AuthService } from '@aristocrat/components/auth';
import { catchError, throwError } from 'rxjs';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { ExternalService } from '../../services/external.service';
import { RewardruleService } from '../../services/rewardrule.service';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { EnumRewardType, RewardRuleConstant } from '../../shared/constants/rewardRuleConstant';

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
  @Input() bucketTypeMasterList: any[] | null;
  backPopUp: string = '#multiplier-back-button-modal button'
  @Input() rewardRuleData: RewardRule = {} as RewardRule;
  @Output() savePeriodicAward = new EventEmitter<RewardRule>();
  @Output() backPeriodicAward = new EventEmitter<any>();
  constructor(private rewardRuleService: RewardruleService, private externalService: ExternalService,
    private router: Router, public authService: AuthService, public rewardruleHelper: RewardRuleHelper, private fb: FormBuilder) { }

  ngOnInit() {
    console.log("rewardRuleData:", this.rewardRuleData);
    this.periodicAwardForm = this.fb.group({
      limits: this.fb.group(
        {
          maxCountPerPeriod: [null],
          maxCountPerRuleForEachPlayer: [null]
        },
        { validators: this.maxCountValidator() }
      ),
      accountName: ['', Validators.required],
      isBucketEarningFixed: [true, Validators.required],
      amount: [null, [Validators.required, Validators.min(0)]],
      threshold: [null, Validators.required]
    });
    this.maxCountPerPromotionConfig = this.getInputFieldConfig(this.periodicAwardForm.get('limits')?.get('maxCountPerRuleForEachPlayer') as FormControl);
    this.maxAwardCountPerDay = this.getInputFieldConfig(this.periodicAwardForm.get('limits')?.get('maxCountPerPeriod') as FormControl);
    this.thresholdPointConfig = this.getInputFieldConfig(this.periodicAwardForm.get('threshold') as FormControl);
    this.amountConfig = this.getAmountInputFieldConfig(this.periodicAwardForm.get('amount') as FormControl);
    this.bucketTypeConfig = this.getDropdownConfig(this.periodicAwardForm.get('accountName') as FormControl);
    this.bucketTypeConfig.list = this.bucketTypeList;
    if (this.rewardRuleData?.ruleId > 0 && this.rewardRuleService.isEditOrCopyModeEnable()) {
      this.patchPeriodicFormData();
      this.selectedRadioOption = this.rewardRuleData?.reward?.periodicAward?.isBucketEarningFixed;
      this.getPreviewText();
    }
  }

  patchPeriodicFormData() {
    this.periodicAwardForm.patchValue({
      limits: {
        maxCountPerPeriod: this.rewardRuleData?.reward?.periodicAward.maxCountPerPeriod,
        maxCountPerRuleForEachPlayer: this.rewardRuleData.reward.periodicAward.maxCountPerRuleForEachPlayer,
      },
      accountName: this.rewardRuleData.reward.periodicAward.accountName,
      isBucketEarningFixed: this.rewardRuleData.reward.periodicAward.isBucketEarningFixed,
      amount: this.rewardRuleData.reward.periodicAward.amount,
      threshold: this.rewardRuleData.reward.periodicAward.threshold
    });
  }

  getInputFieldConfig(control: FormControl) {
    return {
      id: "inputField",
      size: "large",
      disabled: false,
      showError: false,
      control: control,
    };
  }


  getAmountInputFieldConfig(control: FormControl) {
    return {
      id: "inputField",
      size: "large",
      prefixText: "",
      disabled: false,
      showError: false,
      control: control,
    };
  }

  getDropdownConfig(control: FormControl) {
    return {
      id: "dropdownField",
      suffixIcon: "at-down",
      placeholder: "Select",
      dropdownControl: control,
      multiple: false,
      showSearch: false,
      showSelectAll: false,
      showSearchInput: true,
      valueSelector: {
        viewValue: "label",
        value: "value"
      },
      list: []
    };
  }

  onSubmit(iscancel: boolean, isback: boolean, isStepper: boolean | undefined) {
    this.periodicAwardForm.get('isBucketEarningFixed')?.setValue(this.selectedRadioOption)
    if (this.periodicAwardForm.valid) {
      var rewardRuleObj: RewardRule = {} as RewardRule;
      rewardRuleObj = this.rewardRuleData;
      rewardRuleObj.reward = {} as Reward;
      var periodicAwardObj: PeriodicAward = {} as PeriodicAward;
      const { limits, ...rest } = this.periodicAwardForm.value;
      periodicAwardObj = {...periodicAwardObj,...rest,...limits};
      rewardRuleObj.reward.rewardType = EnumRewardType.PeriodicAward;
      rewardRuleObj.reward.periodicAward = periodicAwardObj;
      rewardRuleObj.extensions = [
        { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
        { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname }
      ]
      let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}`;
      this.rewardRuleService.putRewardRule(urlname, rewardRuleObj).pipe(
        catchError((error) => {
          return throwError(() => error);
        })
      ).subscribe({
        next: (res: RewardRuleResponse) => {
          this.periodicAwardForm.markAsPristine();
          this.periodicAwardForm.markAsUntouched();
          this.periodicAwardForm.updateValueAndValidity();
          if (iscancel) {
            this.router.navigate(['/rewardrulelist']);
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
            this.authService.signout();
          }
          else if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
            if (err.error.errors?.length > 0) {
            }
          }
          (document.querySelector('#error-multiplier-snackbar-wrapper button') as HTMLElement).click();
        }
      });
    } else {
      this.periodicAwardForm.markAllAsTouched();
      this.periodicAwardForm.updateValueAndValidity();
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

    if (['maxCountPerPeriod', 'maxCountPerRuleForEachPlayer'].includes(controlName)) {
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

  hasDirtyOrInvalidPeriodicAwardControls(): boolean {
    if (this.periodicAwardForm.dirty && this.periodicAwardForm.touched) return true;
    return false;
  }

  cancelFromPeriodicAward() {
    (document.querySelector('#eligibility-cancel-button-modal button') as HTMLElement).click();
  }

  getPreviewText() {
    var result: string = "";
    this.previewText = "";
    if (this.periodicAwardForm.valid) {
      if (this.selectedRadioOption) {
        result = `Player gets ${this.periodicAwardForm.get('amount')?.value} dollars of periodic award in
        ${this.periodicAwardForm.get('accountName')?.value} bucket with threshold ${this.periodicAwardForm.get('threshold')?.value}`
      } else {
        result = `Player gets ${this.periodicAwardForm.get('amount')?.value} times periodic award multiplier in
        ${this.periodicAwardForm.get('accountName')?.value} bucket with threshold ${this.periodicAwardForm.get('threshold')?.value}`
      }
      if (this.periodicAwardForm.get('limits')?.get('maxCountPerPeriod')?.value > 0) {
        result += ` and max award count per day is ${this.periodicAwardForm.get('limits')?.get('maxCountPerRuleForEachPlayer')?.value}`
      }
      if (this.periodicAwardForm.get('limits')?.get('maxCountPerRuleForEachPlayer')?.value > 0) {
        result += ` and max award count per promotion is ${this.periodicAwardForm.get('limits')?.get('maxCountPerPeriod')?.value}`
      }
      this.previewText = result + '.';
    } else {
      this.periodicAwardForm.markAllAsTouched();
      this.periodicAwardForm.updateValueAndValidity();
      this.previewText = "";
    }
  }

  setCurrencySymbol(event: any) {
    if (event?.data?.value != "") {
      var filteredObj: any = this.bucketTypeMasterList?.find(x => x.accountName === event?.data?.value);
      console.log("filteredObj:", filteredObj);
      if (filteredObj?.accountType === "Money") {
        this.amountConfig.prefixText = filteredObj?.currencySymbol;
      } else {
        this.amountConfig.prefixText = "";
      }
    }
  }
  maxCountValidator(): ValidatorFn {
    return (formGroup: AbstractControl): ValidationErrors | null => {
      const period = formGroup.get('maxCountPerPeriod');
      const perPlayer = formGroup.get('maxCountPerRuleForEachPlayer');

      if (!period || !perPlayer) return null;

      if (period.invalid || perPlayer.invalid) return null;

      const val1 = +period.value;
      const val2 = +perPlayer.value;

      if (!isNaN(val1) && !isNaN(val2) && val1 > val2) {
        return { maxCountInvalid: true };
      }

      return null;
    };
  }
}
