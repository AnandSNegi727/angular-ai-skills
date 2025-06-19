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
  isTierEnabled: boolean = false;  
  tierCheckboxlabel: string = RewardRuleConstant.TIERCHECKBOXLABEL;

  multiplierPointConfig: IInputFieldConfig = {
    id: "inputField",
    size: "large",
    disabled: false,
    showError: false,
    control: new FormControl(),
    allowOnlyIntegers:true
  }
  maxBaseEarningConfig: IInputFieldConfig = {
    id: "inputField",
    size: "large",
    disabled: false,
    showError: false,
    control: new FormControl(),
    allowOnlyIntegers:true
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
  disabletierchlbox: boolean = true;
  dynamicTierList: { [key: string]: any } = {};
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

    this.multiplierPointConfig.control = this.rewardRuleMultiplierForm.get(RewardRuleConstant.MULTIPLIERPOINTCONTROL) as FormControl;
    this.maxBaseEarningConfig.control = this.rewardRuleMultiplierForm.get(RewardRuleConstant.MAXBASEEARNINGCONTROL) as FormControl;
    this.earningTimeframeConfig.dropdownControl = this.rewardRuleMultiplierForm.get(RewardRuleConstant.EARNINGTIMEFRAMECONTROL) as FormControl;
    this.baseBucketViewConfig.dropdownControl = this.rewardRuleMultiplierForm.get(RewardRuleConstant.BASEBUCKETCONTROL) as FormControl;
    this.targetBucketView.dropdownControl = this.rewardRuleMultiplierForm.get(RewardRuleConstant.TARGETBUCKETCONTROL) as FormControl;
    this.rewardRuleMultiplierForm.get(RewardRuleConstant.EARNINGTIMEFRAMECONTROL)?.valueChanges.subscribe((value: string) => {
    });
    this.earningTimeframeConfig.dropdownControl.disable();
    this.rewardRuleMultiplierForm.get(RewardRuleConstant.MAXBASEEARNINGCONTROL)?.valueChanges.subscribe((value: any) => {
      if (value.length > 0) {
        this.earningTimeframeConfig.dropdownControl?.enable();
        this.disabletierchlbox = false;
      }
      else if (value.length === 0) {
        this.earningTimeframeConfig.dropdownControl?.reset();
        this.earningTimeframeConfig.dropdownControl?.disable();
        this.disabletierchlbox = true;
        this.isTierEnabled = false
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
        this.dynamicTierList[element.clubName]=element.clubId
        this.allActiveTiers.push(element.clubName)
      });
    }
    for (let index = 0; index < this.allActiveTiers.length; index++) {
      const element = this.allActiveTiers[index];
      this.tiercollection.push(this.rewaruleMultiplierBuilder.group({
        tierName: element,        
        maxearning: ['']
      }))
    } 

    this.addValidationInTierCollection();
  }
  private addValidationInTierCollection() {
    let tiers = this.getAllTiers()   
    let tiercollectionControlData = this.rewardRuleMultiplierForm.get(RewardRuleConstant.TIERCOLLECTION) as FormArray;
    for (let index = 0; index < tiers.length; index++) {
      let inputConfignew: IInputFieldConfig = {
        id: "inputField" + index + "",
        size: "large",
        disabled: false,
        showError: false,
        allowOnlyIntegers:true,        
        control: new FormControl(),
      }
      inputConfignew.control = tiercollectionControlData.controls[index].get(RewardRuleConstant.MAXEARNINGCONTROL) as FormControl;
      const element = tiers[index];
      this.dynamicVariables[element] = inputConfignew;
    }
  }
  private GetPointMultiplierData(): Reward {
    let rewardInstance: Reward = {} as Reward;
    rewardInstance.multiPlierReward = {} as MultiPlierReward
    rewardInstance.multiPlierReward.multiplierPoints = Number(this.rewardRuleMultiplierForm.get(RewardRuleConstant.MULTIPLIERPOINTCONTROL)?.value);
    rewardInstance.multiPlierReward.maxBaseEarning = Number(this.rewardRuleMultiplierForm.get(RewardRuleConstant.MAXBASEEARNINGCONTROL)?.value);
    rewardInstance.multiPlierReward.earningTimeframe = this.rewardRuleMultiplierForm.get(RewardRuleConstant.EARNINGTIMEFRAMECONTROL)?.value;
    rewardInstance.multiPlierReward.baseBucketViewId = Number(this.rewardRuleMultiplierForm.get(RewardRuleConstant.BASEBUCKETCONTROL)?.value);
    rewardInstance.multiPlierReward.targetBucketViewId =Number(this.rewardRuleMultiplierForm.get(RewardRuleConstant.TARGETBUCKETCONTROL)?.value);
    rewardInstance.multiPlierReward.defineForEachTier = false;
    if (this.isTierEnabled && rewardInstance.multiPlierReward.maxBaseEarning>0) {
      rewardInstance.multiPlierReward.defineForEachTier = true;
      rewardInstance.multiPlierReward.tierMultiplierDefinitionsValue = [];
      for (let index = 0; index < this.tiercollection.controls.length; index++) {
        const element = this.tiercollection.controls[index];
        let tierMaxEarning = element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.value;

        if (tierMaxEarning === '' || tierMaxEarning == undefined) {
          tierMaxEarning = rewardInstance.multiPlierReward.maxBaseEarning
        }

        let tierName = element.get(RewardRuleConstant.TIERNAMECONTROL)?.value;        
        rewardInstance.multiPlierReward.tierMultiplierDefinitionsValue.push({ tierId: Number(this.dynamicTierList[tierName]), maxEarning: tierMaxEarning })
      }
    }
    return rewardInstance;
  }
  private getAllTiers(): string[] {
    return this.allActiveTiers;
  }
  private getPlayerEligibilityTiers(tierIds: string): number[] | undefined {
    let d1: number[] | undefined = undefined;

    if (tierIds != undefined && tierIds != '') {
      let d2: string[] = tierIds.split('OR')
      let d3: number[] = [];      
      for (let index = 0; index < d2.length; index++) {
        const element = d2[index];
        d3.push(Number(element.split('=')[1].trim()))
      }
    }

    return d1;
  }
  // #endregion

  // #region Public methods
  handleBaseBucketViewEvent(value: IDropdownEvent) {
    //TODO
  }
  handleTierChecked(event: any) {
    this.isTierEnabled = event;
    for (let index = 0; index < this.tiercollection.controls.length; index++) {
      const element = this.tiercollection.controls[index];
      element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.setValue("");    
      element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.clearValidators();
      element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.updateValueAndValidity();     
    }

    this.tiercollection.markAsPristine();
    this.tiercollection.markAsUntouched();
    this.tiercollection.updateValueAndValidity();   
  }
  onSubmit() {    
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
          (document.querySelector('#save-multiplier-snackbar-wrapper button') as HTMLElement).click();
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
          (document.querySelector('#error-multiplier-snackbar-wrapper button') as HTMLElement).click();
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
