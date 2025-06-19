import { Component, EventEmitter, Input, OnInit, Output, ViewEncapsulation } from '@angular/core';
import { AbstractControl, FormArray, FormBuilder, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { MultiPlierReward, Reward, RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { environment } from 'src/environments/environment';
import { catchError, lastValueFrom, map, Observable, of, throwError } from 'rxjs';

import { DatePipe } from '@angular/common';
import { AuthService } from '@aristocrat/components/auth';
import { RewardruleService } from '../../services/rewardrule.service';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { RewardRuleConstant } from '../../shared/constants/rewardRuleConstant';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
import { Router } from '@angular/router';
import { ExternalService } from '../../services/external.service';
import { HttpErrorResponse } from '@angular/common/http';

//TODO
const StatusList = [
  { label: 'Daily Calendar', value: 'Daily Calendar' },
  { label: 'Daily Gaming', value: 'Daily Gaming' },
  { label: 'Weekly Calendar', value: 'Weekly Calendar' }
]

const basebucketview = [
  { label: 'Base Comp', value: '104' }
]

const targetbucketview = [
  { label: 'Bonus Comp', value: '103' }
]

@Component({
  selector: 'app-multiplierscreen',
  templateUrl: './multiplierscreen.component.html',
  styleUrls: ['./multiplierscreen.component.css'],
  providers: [RewardRuleHelper, DatePipe],
  encapsulation: ViewEncapsulation.None
})
export class MultiplierscreenComponent implements OnInit {

  // #region Public & private Members
  multiplierMaxLength: number = 9;
  customOptions = [{ label: "Bucket Earning", value: "1" }, { label: "Periodic Award", value: "2" }, { label: "Multiplier", value: "3" }];
  selectedRadioOption: string = "3";
  @Output() saveOverview = new EventEmitter<RewardRule>();
  @Output() backEligibility = new EventEmitter<void>();
  @Input() rewardRuleData: RewardRule = {} as RewardRule;
  snackbarConfig: any = {};
  errorSnackbarConfig: any = {};
  cancelPopupModelConfig: IPopUpDialogData;
  backPopupModelConfig: IPopUpDialogData;
  isAddDayWiseSchedule: boolean = false;
  isAddDayWiseSchedule1: boolean = false;
  tierCheckboxlabel: string = RewardRuleConstant.TIERCHECKBOXLABEL;

  multiplierPointConfig: IInputFieldConfig = {
    id: "inputField",
    size: "large",
    disabled: false,
    showError: false,
    control: new FormControl(),
  }
  maxBaseEarningConfig: IInputFieldConfig = {
    id: "inputField",
    size: "large",
    disabled: false,
    showError: false,
    control: new FormControl(),
  }
  earningTimeframeConfig: IDropdownConfig = {
    suffixIcon: "at-down",
    placeholder: "Select",
    dropdownControl: new FormControl(),
    valueSelector: {
      viewValue: "label",
      value: "value"
    },
    list: [...StatusList]
  }
  baseBucketViewConfig: IDropdownConfig = {
    suffixIcon: "at-down",
    placeholder: "Select",
    dropdownControl: new FormControl(),
    valueSelector: {
      viewValue: "label",
      value: "value"
    },
    list: [...basebucketview]
  }
  targetBucketView: IDropdownConfig = {
    suffixIcon: "at-down",
    placeholder: "Select",
    dropdownControl: new FormControl(),
    valueSelector: {
      viewValue: "label",
      value: "value"
    },
    list: [...targetbucketview]
  }

  dynamicVariables: { [key: string]: any } = {};
  rewardRuleMultiplierForm: FormGroup;
  private allActiveTiers: string[] = [];
  cancelButtonClick: boolean = false
  backButtonClick: boolean = false
  disabletierchlbox: boolean=true;
  // #endregion

  // #region constructor
  constructor(private rewardRuleService: RewardruleService,
    private rewaruleMultiplierBuilder: FormBuilder, public rewardruleHelper: RewardRuleHelper,
    public authService: AuthService, private router: Router,
    private externalService: ExternalService,) { }
  //#endregion

  //#region ngOnint
  ngOnInit() {
    this.snackbarConfig = this.rewardruleHelper.getDefaultSuccessSnabarConfig('Reward rule updated successfully !!!', 4000);
    this.errorSnackbarConfig = this.rewardruleHelper.getDefaultErrorSnabarConfig(RewardRuleConstant.GENERICERRORMESSAGE, 4000);
    this.cancelPopupModelConfig = this.rewardruleHelper.getDefaultCancelPopUpConfig();
    this.backPopupModelConfig = this.rewardruleHelper.getDefaultbackPopUpConfig();
    this.createFormControls();
    this.setControlDynamic();
  }
  // #endregion
  
  get tiercollection(): FormArray {
    return this.rewardRuleMultiplierForm.get(RewardRuleConstant.TIERCOLLECTION) as FormArray
  }

  // #region Private methods
  private createFormControls() {
    this.rewardRuleMultiplierForm = this.rewaruleMultiplierBuilder.group({
      multiplierpoint: ['', [Validators.required, Validators.maxLength(this.multiplierMaxLength)]],
      maxbaseearning: ['', [Validators.maxLength(this.multiplierMaxLength)]],
      earningtimeframe: [[], Validators.required],
      basebucket: [[], Validators.required],
      targetbucket: [[], Validators.required],
      tiercollection: this.rewaruleMultiplierBuilder.array([])
    });

    this.multiplierPointConfig.control = this.rewardRuleMultiplierForm.get('multiplierpoint') as FormControl;
    this.maxBaseEarningConfig.control = this.rewardRuleMultiplierForm.get('maxbaseearning') as FormControl;
    this.earningTimeframeConfig.dropdownControl = this.rewardRuleMultiplierForm.get('earningtimeframe') as FormControl;
    this.baseBucketViewConfig.dropdownControl = this.rewardRuleMultiplierForm.get('basebucket') as FormControl;
    this.targetBucketView.dropdownControl = this.rewardRuleMultiplierForm.get('targetbucket') as FormControl;
    this.rewardRuleMultiplierForm.get('earningtimeframe')?.valueChanges.subscribe((value: string) => {
    });   


    this.earningTimeframeConfig.dropdownControl.disable();
    this.rewardRuleMultiplierForm.get('maxbaseearning')?.valueChanges.subscribe((value: any) => {
      if (value.length > 0) {
        this.earningTimeframeConfig.dropdownControl?.enable();
        this.disabletierchlbox = false;
      }
      else if (value.length === 0) {
        this.earningTimeframeConfig.dropdownControl?.reset();
        this.earningTimeframeConfig.dropdownControl?.disable();
        this.disabletierchlbox = true;
        this.isAddDayWiseSchedule = false
      }
    }); 

  }
  private async setControlDynamic() {
    let urlname: string = `${environment.web_propertyeapi_url}BucketInfo`;
    const responsedata = this.externalService.GetAllData(urlname);
    const getallResponse = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { });
    if (getallResponse.result.single != undefined) {
      getallResponse.result.single.forEach((element: any) => {
        //this.baseBucketViewConfig.list?.push({ label: element.accountName, value: element.accountName });
        //this.targetBucketView.list?.push({ label: element.accountName, value: element.accountName });
      });
    }
    let urlname1: string = `${environment.web_propertyeapi_url}propertyinfo/clubranks`;
    const responsedata1 = this.externalService.GetAllData(urlname1);
    const getallResponse1 = await lastValueFrom(responsedata1).catch((error: HttpErrorResponse) => { });
    if (getallResponse1.result.single != undefined) {
      getallResponse1.result.single.forEach((element: any) => {
        this.allActiveTiers.push(element.clubName)
      });
    }
    for (let index = 0; index < this.allActiveTiers.length; index++) {
      const element = this.allActiveTiers[index];
      this.tiercollection.push(this.rewaruleMultiplierBuilder.group({
        day: element,
        isActive: [true],
        maxearning: ['']
      }))
    }
    this.addValidationInTierCollection();
  }
  private addValidationInTierCollection() {
    let d2 = this.getAllTiers()
    let d1 = this.rewardRuleMultiplierForm.get(RewardRuleConstant.TIERCOLLECTION) as FormArray;
    for (let index = 0; index < d2.length; index++) {
      let inputConfignew: IInputFieldConfig = {
        id: "inputField" + index + "",
        size: "large",
        disabled: false,
        showError: false,
        control: new FormControl(),
      }
      const element = d2[index];
      this.dynamicVariables[element] = inputConfignew;

      inputConfignew.control = d1.controls[index].get(RewardRuleConstant.MAXEARNINGCONTROL) as FormControl;
      if (this.isAddDayWiseSchedule) {
        d1.controls[index].get(RewardRuleConstant.MAXEARNINGCONTROL)?.valueChanges.subscribe((value: any) => { });
        inputConfignew.control.setValidators([Validators.required, Validators.maxLength(this.multiplierMaxLength)])
        inputConfignew.control.updateValueAndValidity();
      }
    }
  }
  private GetPointMultiplierData(): Reward {
    let rewardInstance: Reward = {} as Reward;
    rewardInstance.multiPlierReward = {} as MultiPlierReward
    rewardInstance.multiPlierReward.multiplierPoints = this.rewardRuleMultiplierForm.get('multiplierpoint')?.value;
    rewardInstance.multiPlierReward.maxBaseEarning = this.rewardRuleMultiplierForm.get('maxbaseearning')?.value;
    rewardInstance.multiPlierReward.earningTimeframe = this.rewardRuleMultiplierForm.get('earningtimeframe')?.value;
    rewardInstance.multiPlierReward.baseBucketViewId = this.rewardRuleMultiplierForm.get('basebucket')?.value;
    rewardInstance.multiPlierReward.targetBucketViewId = this.rewardRuleMultiplierForm.get('targetbucket')?.value;
    if (this.isAddDayWiseSchedule) {
      rewardInstance.multiPlierReward.defineForEachTier = true;
      rewardInstance.multiPlierReward.tierMultiplierDefinitionsValue = [];
      for (let index = 0; index < this.tiercollection.controls.length; index++) {
        const element = this.tiercollection.controls[index];
        let me = element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.value;
        rewardInstance.multiPlierReward.tierMultiplierDefinitionsValue.push({ tierId: 1, maxEarning: me })
      }
    }
    return rewardInstance;
  }
  private getAllTiers(): string[] {
    return this.allActiveTiers;
  }
  // #endregion

  // #region Public methods
  handleBaseBucketViewEvent(value: IDropdownEvent) {
    //TODO
  }
  handleTierChecked(event: any) {
    this.isAddDayWiseSchedule = event;
    for (let index = 0; index < this.tiercollection.controls.length; index++) {
      const element = this.tiercollection.controls[index];
      element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.setValue("");
      element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.clearValidators();
      element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.updateValueAndValidity();
      if (this.isAddDayWiseSchedule) {
        element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.valueChanges.subscribe((value: any) => { });
        element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.setValidators([Validators.required, Validators.maxLength(this.multiplierMaxLength)])
        element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.updateValueAndValidity();
      }
    }
    this.tiercollection.markAsPristine();
    this.tiercollection.markAsUntouched();
    this.tiercollection.updateValueAndValidity();
  }
  onSubmit()
  {
    if (this.rewardRuleMultiplierForm.valid) {
      var rewardRuleObj: RewardRule = {} as RewardRule;
      rewardRuleObj = this.rewardRuleData;
      var pointMultiplierData: Reward = {} as Reward;
      pointMultiplierData = this.GetPointMultiplierData()
      rewardRuleObj.reward = pointMultiplierData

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
          this.rewardRuleMultiplierForm.markAsPristine();
          this.rewardRuleMultiplierForm.markAsUntouched();
          this.rewardRuleMultiplierForm.updateValueAndValidity();
          (document.querySelector('#save-eligibility-snackbar-wrapper button') as HTMLElement).click();
          if (this.cancelButtonClick)
            this.router.navigate(['/rewardrulelist']);
          else if (this.backButtonClick)
            this.backEligibility.emit();
        },
        error: (err: any) => {
          if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
            this.authService.signout();
          }
          else if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
            if (err.error.errors?.length > 0) {
              this.errorSnackbarConfig.message = err.error.errors[0].detail;
            }
          }
          (document.querySelector('#error-eligibility-snackbar-wrapper button') as HTMLElement).click();
        }
      });

    }
    else {
      this.rewardRuleMultiplierForm.markAllAsTouched();
    }
  }
  backConfirmation(value: any) {
    switch (value?.Action) {
      case 'Cancel':
        break;
      case "Don't Save":
        this.backEligibility.emit();
        break;
      case 'Save':
        this.submitForm(false, true);
        break;
    }
  }
  submitForm(cancelButton: boolean, backButton: boolean) {
    this.cancelButtonClick = cancelButton;
    this.backButtonClick = backButton;
    this.onSubmit();
  }
  cancelConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        this.router.navigate(['/rewardrulelist']);
        break;
      case 'Save as Draft':
        this.submitForm(true, false);
        break;
    }
  }
  cancelFromEligibility() {
    (document.querySelector('#multiplier-cancel-button-modal button') as HTMLElement).click();
  }
  backFromEligibility() {
    if (this.rewardRuleMultiplierForm.dirty && this.rewardRuleMultiplierForm.touched) {
      (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
    } else {
      this.backEligibility.emit();
    }
  }  
  // #endregion
}
