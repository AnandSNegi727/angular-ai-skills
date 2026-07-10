import { Component, EventEmitter, Input, OnChanges, OnInit, Output, SimpleChange, SimpleChanges, ViewChild, ViewEncapsulation } from '@angular/core';
import { AbstractControl, FormArray, FormBuilder, FormControl, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { BucketEarningReward, MultiPlierReward, PeriodicAward, Reward, RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { environment } from 'src/environments/environment';
import { catchError, lastValueFrom, Observable, throwError } from 'rxjs';
import { AuthService } from '@aristocrat/components/auth';
import { RewardruleService } from '../../services/rewardrule.service';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { EnumRewardType, RewardRuleConstant } from '../../shared/constants/rewardRuleConstant';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
import { Router } from '@angular/router';
import { ExternalService } from '../../services/external.service';
import { HttpErrorResponse } from '@angular/common/http';
import { BucketearningComponent } from '../bucketearning/bucketearning.component';
import { PeriodicAwardComponent } from '../periodic-award/periodic-award.component';
import { IFooter, IFooterEvent } from '@aristocrat/components/organisms/shell/footer';
import { getUnauthorizedErrorMessage } from 'src/app/utils/unauthorized-error.util';

@Component({
  selector: 'app-multiplierscreen',
  templateUrl: './multiplierscreen.component.html',
  styleUrls: ['./multiplierscreen.component.css'],
  providers: [RewardRuleHelper],
  encapsulation: ViewEncapsulation.None
})
export class MultiplierscreenComponent implements OnInit, OnChanges {

  // #region Public & private Members
  bucketTypeList: any[] | null;
  targetbucketTypeList: any[] | null;
  bucketTypeMasterList: any[] | null;
  multiplierMaxLength: number = 9;
  customOptions = [{ label: "Bucket Earning", value: "1" }, { label: "Periodic Award", value: "2" }, { label: "Multiplier", value: "3" }];
  selectedRadioOptionCtrl = new FormControl(RewardRuleConstant.SELECTBUCKETEARNING);
  @Output() savemultiplier = new EventEmitter<RewardRule>();
  @Output() backMultiplier = new EventEmitter<any>();
  @Output() confirmNavigation = new EventEmitter<boolean>();
  @Output() savedAfterPopup = new EventEmitter<{ saved: boolean, isvalid?: string }>();
  @Input() rewardRuleData: RewardRule = {} as RewardRule;
  propertyProfiles: Observable<any[]>;
  snackbarConfig: any = {};
  errorSnackbarConfig: any = {};
  cancelPopupModelConfig: IPopUpDialogData;
  backPopupModelConfig: IPopUpDialogData;
  tierCheckboxlabel: string = RewardRuleConstant.TIERCHECKBOXLABEL;
  multiplierPointErrorMessages: { [key: string]: any } = {};
  multiplierPointConfig: IInputFieldConfig = {
    id: "multiplierPointConfig",
    label: "Multiplier",
    extraLabel: "required",
    width: "100%",
    height: "44px",
    type: "text",
    value: "string",
    size: "medium",
    bgcolor: "gray"
  }
  maxBaseEarningErrorMessages: { [key: string]: any } = {};
  maxBaseEarningConfig: IInputFieldConfig = {
    id: "maxBaseEarningConfig",
    label: "Max Base Earning",
    width: "100%",
    height: "44px",
    type: "text",
    value: "string",
    size: "medium",
    bgcolor: "gray"
  }
  maxAwardCountPerDayErrorMessages: { [key: string]: any } = {};
  maxAwardCountPerDayConfig: IInputFieldConfig = {
    id: "maxAwardCountPerDayConfig",
    label: "Max Award Count Per Day",
    width: "100%",
    height: "44px",
    type: "text",
    value: "string",
    size: "medium",
    bgcolor: "gray"
  }
  baseBucketViewErrorMessages: { [key: string]: any } = {};
  baseBucketViewConfig: IDropdownConfig = {
    id: "baseBucketViewConfig",
    placeholder: "Select",
    label: "Base Bucket",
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
  }
  targetBucketViewErrorMessages: { [key: string]: any } = {};
  targetBucketView: IDropdownConfig = {
    id: "targetBucketView",
    placeholder: "Select",
    label: "Target Bucket",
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
  }
  dynamicVariables: { [key: string]: any } = {};
  rewardRuleMultiplierForm: FormGroup;
  private allActiveTiers: any[] = [];
  cancelButtonClick: boolean = false
  backButtonClick: boolean = false
  dynamicTierList: { [key: string]: any } = {};
  isStepperClick:boolean|undefined=undefined;
  isBackRoute:boolean=false;
  @ViewChild(BucketearningComponent) childComponent!: BucketearningComponent;
  @ViewChild(PeriodicAwardComponent) periodicAwardChildComponent!: PeriodicAwardComponent;
  multiplierplaintext: string = '';
  rewardTypeChangePopupModelConfig: IPopUpDialogData;
  shouldShowRewardTypeChangePopup: boolean = false;
  currentSelectedRewardType = new FormControl(RewardRuleConstant.SELECTBUCKETEARNING);
  footerConfig: IFooter;
  multiplierValue = RewardRuleConstant.SELECTMULTIPLIER;
  periodicAwardValue = RewardRuleConstant.SELECTPERIODICAWARD;
  bucketEarningValue = RewardRuleConstant.SELECTBUCKETEARNING;
  // #endregion

  // #region constructor
  constructor(private rewardRuleService: RewardruleService,
    private rewaruleMultiplierBuilder: FormBuilder, public rewardruleHelper: RewardRuleHelper,
    public authService: AuthService, private router: Router,
    private externalService: ExternalService,) { }
  //#endregion

  //#region ngOnint and ngOnChanges
  ngOnInit() {
    this.footerConfig = this.rewardruleHelper.createFooterConfig("form", "rewards", true); 
    this.snackbarConfig = this.rewardruleHelper.getDefaultSuccessSnabarConfig('Reward rule updated successfully !!!', 4000);
    this.errorSnackbarConfig = this.rewardruleHelper.getDefaultErrorSnabarConfig(RewardRuleConstant.GENERICERRORMESSAGE, 0);
    this.cancelPopupModelConfig = this.rewardruleHelper.getDefaultCancelPopUpConfig();
    this.backPopupModelConfig = this.rewardruleHelper.getDefaultbackPopUpConfig();
    this.rewardTypeChangePopupModelConfig = this.rewardruleHelper.getDefaultCancelPopUpConfig();
    this.rewardTypeChangePopupModelConfig.title = 'Are you sure you want to continue changing the reward type?'
    this.rewardTypeChangePopupModelConfig.body = ''
    if (this.rewardTypeChangePopupModelConfig.buttons != undefined) {
      this.rewardTypeChangePopupModelConfig.buttons[0].label = 'No'
      this.rewardTypeChangePopupModelConfig.buttons[1].label = 'Yes'
    }
    this.createFormControls();
    if ((this.rewardRuleData?.reward?.rewardType == RewardRuleConstant.MULTIPLIER || this.rewardRuleData?.reward?.rewardType == EnumRewardType.Multiplier) || this.rewardRuleService.isEditOrCopyModeEnable()) {
      this.setControlDynamic();
    }
    this.baseBucketViewErrorMessages = {
      required: 'Base Bucket is required.'
    };
    this.targetBucketViewErrorMessages = {
      required: 'Target Bucket is required.'
    };
    this.multiplierPointErrorMessages = {
      required: 'Multiplier is required.',
      minValue: 'Multiplier should be greater than 0.'
    };
    this.maxBaseEarningErrorMessages = {
      minValue: 'Max Base Earning should be greater than 0.'
    };
    this.maxAwardCountPerDayErrorMessages = {
      minValue: 'Max Award Count Per Day should be greater than 0.'
    };
  }
  ngOnChanges(changes: SimpleChanges) {
    if (changes[RewardRuleConstant.REWARDRULECHNAGEDATATEXT]) {
      let rewardRuleChangeData = changes[RewardRuleConstant.REWARDRULECHNAGEDATATEXT]
      if (rewardRuleChangeData.currentValue.reward?.rewardType != null) {
        this.shouldShowRewardTypeChangePopup = true;
      }
      if (rewardRuleChangeData.currentValue.reward != undefined && rewardRuleChangeData.currentValue.reward != null
        && rewardRuleChangeData.currentValue.reward.multiPlierReward != null && rewardRuleChangeData.currentValue.reward.multiPlierReward != undefined
        && rewardRuleChangeData.currentValue.reward.multiPlierReward.tierMultiplierDefinitionsValue != null && rewardRuleChangeData.currentValue.reward.multiPlierReward.tierMultiplierDefinitionsValue != undefined
      ) {
        this.setControlDynamic([], rewardRuleChangeData.currentValue.reward.multiPlierReward)
      }
      else if (rewardRuleChangeData.currentValue.playerEligibility != null) {
        if (rewardRuleChangeData.currentValue.playerEligibility.meetsAllConditions) {
          if (rewardRuleChangeData.currentValue.playerEligibility.playerEligibilityCriterias.length > 0) {
            let myString = rewardRuleChangeData.currentValue.playerEligibility.playerEligibilityCriterias[RewardRuleConstant.TIERINDEX];
            const index: number | undefined = myString.indexOf(RewardRuleConstant.TIERFILTERTEXT);
            if (index != undefined && index > -1) {
              let getTierFromEligibility = this.getPlayerEligibilityTiers(myString)
              this.setControlDynamic(getTierFromEligibility, '')
            }
            else {
              this.setControlDynamic();
            }
          }
        } else {
          this.setControlDynamic();
        }
      }
    }
  }
  // #endregion  
  // #region Private methods
  private createFormControls() {
    this.rewardRuleMultiplierForm = this.rewaruleMultiplierBuilder.group({
      isTierEnabled:[false],
      multiplierpoint: ['', [Validators.required, Validators.maxLength(this.multiplierMaxLength)]],
      maxbaseearning: ['', [Validators.maxLength(this.multiplierMaxLength)]],
      maxawardcountperday: [''],
      basebucket: ['', Validators.required],
      targetbucket: ['', Validators.required],
      tiercollection: this.rewaruleMultiplierBuilder.array([])
    });
    this.rewardRuleMultiplierForm.get('isTierEnabled')?.disable();
    this.rewardRuleMultiplierForm.get(RewardRuleConstant.MAXBASEEARNINGCONTROL)?.valueChanges.subscribe((value: any) => {
      if (value != null && value != undefined) {
        if (value.length > 0) {
          this.rewardRuleMultiplierForm.get('isTierEnabled')?.enable();
          if (this.rewardRuleMultiplierForm.get("isTierEnabled")?.value) {
            for (let index = 0; index < this.tiercollection.controls.length; index++) {
              const element = this.tiercollection.controls[index];
              element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.clearValidators();
              element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.updateValueAndValidity();
              const existingValidators = element.validator ? [element.validator] : [];
              element.setValidators([...existingValidators, this.minValueValidatorForTiermaxEarning(RewardRuleConstant.DEFAULTMINVALUE), this.maxValueValidator()])
              this.clearPreviewTextByTier(element);
              element.updateValueAndValidity();
            }
          }
        }
        else if (value.length === 0) {
          this.rewardRuleMultiplierForm.get('isTierEnabled')?.disable();
          this.rewardRuleMultiplierForm.get("isTierEnabled")?.setValue(false);
        }
      }
      this.multiplierplaintext='';
    });

    [
      RewardRuleConstant.MULTIPLIERPOINTCONTROL,
      RewardRuleConstant.MAXAWARDCOUNTPERDAYCONTROL
    ].forEach(control => {
      this.rewardRuleMultiplierForm.get(control)?.valueChanges.subscribe(() => {
        this.multiplierplaintext = '';
      });
    });

    var multiplierPointControl: FormControl = this.rewardRuleMultiplierForm.get(RewardRuleConstant.MULTIPLIERPOINTCONTROL) as FormControl
    var maxBaseEarningControl: FormControl = this.rewardRuleMultiplierForm.get(RewardRuleConstant.MAXBASEEARNINGCONTROL) as FormControl
    var maxAwardCountPerDayControl: FormControl = this.rewardRuleMultiplierForm.get(RewardRuleConstant.MAXAWARDCOUNTPERDAYCONTROL) as FormControl


    const existingValidatorsMpoint = multiplierPointControl.validator ? [multiplierPointControl.validator] : [];
    multiplierPointControl.setValidators([
      ...existingValidatorsMpoint,
      this.minValueValidator(RewardRuleConstant.DEFAULTMINVALUE)
    ]);
    const existingValidators = maxBaseEarningControl.validator ? [maxBaseEarningControl.validator] : [];
    maxBaseEarningControl.setValidators([
      ...existingValidators,
      this.minValueValidator(RewardRuleConstant.DEFAULTMINVALUE)
    ]);

    const existingValidatorsForMaxCountPerDay = maxAwardCountPerDayControl.validator ? [maxAwardCountPerDayControl.validator] : [];
    maxAwardCountPerDayControl.setValidators([
      ...existingValidatorsForMaxCountPerDay,
      this.minValueValidator(RewardRuleConstant.DEFAULTMINVALUE)
    ]);

  }  

  async bindTargetBucketByBaseBucketViewId(value: string) {
    if (value != null && value != '') {
      let urlname: string = `${environment.web_marketingapi_url}metadata?user=${environment.loggedinusername}&domain=${environment.domainname}&baseBucketAccountName=${value}`;
      const responsedata = this.externalService.GetAllData(urlname);
      this.targetbucketTypeList=[];
      const getallResponse = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ? this.showUnauthorizedError(error) : null; });
      if (getallResponse.result.single != undefined) {
        this.targetbucketTypeList = getallResponse.result.single.targetBucketViewList;
      }
    }
  }
  private async setControlDynamic(tierids: number[] = [], tiercoll: any = '') {
    await this.setControls(tiercoll, tierids);
    if ((this.rewardRuleData?.reward?.rewardType == RewardRuleConstant.MULTIPLIER || this.rewardRuleData?.reward?.rewardType == EnumRewardType.Multiplier) || this.rewardRuleService.isEditOrCopyModeEnable())
      this.editModeProcessInMultiplierForm();
  }
  private async setControls(tiercoll: any='', tierids: number[]=[]) {
    let marketingMetaDataUrl: string = `${environment.web_marketingapi_url}metadata?user=${environment.loggedinusername}&domain=${environment.domainname}&$search=MultiplierEarningTimeframe,BucketView`;
    const responsedata = this.externalService.GetAllData(marketingMetaDataUrl);
    const getallResponse = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ? this.showUnauthorizedError(error) : null; });
    if (getallResponse.result.single != undefined) {
      this.bucketTypeList = getallResponse.result.single.baseBucketViewList;         
    }
    let tierDataUrl: string = `${environment.web_propertyeapi_url}propertyinfo/clubranks`;
    const tierDataResponse = this.externalService.GetAllData(tierDataUrl);
    const tierDataResult = await lastValueFrom(tierDataResponse).catch((error: HttpErrorResponse) => { error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ? this.showUnauthorizedError(error) : null; });
    let tierResponse = tierDataResult.result.single.filter((X: any) => X.clubActive === true);
    this.allActiveTiers = [];
    if (tierResponse != undefined) {
      if (this.rewardRuleData?.playerEligibility?.meetsAllConditions) {
        if (tiercoll != '' && tiercoll.tierMultiplierDefinitionsValue.length > 0) {
          tierResponse.forEach((element: any) => {
            let d1 = tiercoll.tierMultiplierDefinitionsValue.find((x: any) => x.tierName === element.clubName);
            if (d1 != undefined) {
              this.dynamicTierList[element.clubName] = element.clubId;
              this.allActiveTiers.push({ tierName: element.clubName, maxEarning: d1.maxEarning });
            }
          });
        }
        else if (tierids.length > 0) {
          tierResponse.forEach((element: any) => {
            if (tierids.includes(element.clubId)) {
              this.dynamicTierList[element.clubName] = element.clubId;
              this.allActiveTiers.push({ tierName: element.clubName, maxEarning: '' });
            }
          });
        }
        else {
          this.rewardRuleMultiplierForm.get("isTierEnabled")?.setValue(false);
          tierResponse.forEach((element: any) => {
            this.dynamicTierList[element.clubName] = element.clubId;
            this.allActiveTiers.push({ tierName: element.clubName, maxEarning: '' });
          });
        }
      } else {
        tierResponse.forEach((element: any) => {
          let d1 = tiercoll.tierMultiplierDefinitionsValue?.find((x: any) => x.tierName === element.clubName);
          if (d1 != undefined) {
            this.dynamicTierList[element.clubName] = element.clubId;
            this.allActiveTiers.push({ tierName: element.clubName, maxEarning: d1.maxEarning });
          } else {
            this.dynamicTierList[element.clubName] = element.clubId;
            this.allActiveTiers.push({ tierName: element.clubName, maxEarning: '' });
          }
        });
      }
    }
    let tiercollectionControlData = this.rewardRuleMultiplierForm.get(RewardRuleConstant.TIERCOLLECTION) as FormArray;
    tiercollectionControlData.controls = [];
    this.rewardRuleMultiplierForm.get(RewardRuleConstant.TIERCOLLECTION)?.updateValueAndValidity();
    for (let index = 0; index < this.allActiveTiers.length; index++) {
      const element = this.allActiveTiers[index];
      this.tiercollection.push(this.rewaruleMultiplierBuilder.group({
        tierName: element.tierName,
        maxearning: [element.maxEarning]
      }));
    }
    this.addValidationInTierCollection();
  }

  private addValidationInTierCollection() {
    let tiers = this.getAllTiers()
    let tiercollectionControlData = this.rewardRuleMultiplierForm.get(RewardRuleConstant.TIERCOLLECTION) as FormArray;
    for (let index = 0; index < tiers.length; index++) {
      let inputConfignew: IInputFieldConfig = {
        id: "inputField" + index + "",
        label: "Max Earning",
        width: "100%",
        height: "44px",
        type: "text",
        value: "string",
        size: "medium",
        bgcolor: "gray"
      }
      if (tiercollectionControlData.controls[index] != undefined) {
       // inputConfignew.control = tiercollectionControlData.controls[index].get(RewardRuleConstant.MAXEARNINGCONTROL) as FormControl;
        const element: any = tiers[index];
        this.dynamicVariables[element.tierName] = inputConfignew;
        const tiermaxEarningCtrl = this.tiercollection.controls[index];
        tiermaxEarningCtrl.get(RewardRuleConstant.MAXEARNINGCONTROL)?.clearValidators();
        tiermaxEarningCtrl.get(RewardRuleConstant.MAXEARNINGCONTROL)?.updateValueAndValidity();
        const existingValidators = tiermaxEarningCtrl.validator ? [tiermaxEarningCtrl.validator] : [];
        tiermaxEarningCtrl.setValidators([...existingValidators, this.minValueValidatorForTiermaxEarning(RewardRuleConstant.DEFAULTMINVALUE), this.maxValueValidator()])
        this.clearPreviewTextByTier(tiermaxEarningCtrl);
        tiermaxEarningCtrl.updateValueAndValidity();
      }
    }
  }
  private GetPointMultiplierData(): Reward {
    let maxbaseEarning: number = Number(this.rewardRuleMultiplierForm.get(RewardRuleConstant.MAXBASEEARNINGCONTROL)?.value);
    let maxCountPerDay: number = Number(this.rewardRuleMultiplierForm.get(RewardRuleConstant.MAXAWARDCOUNTPERDAYCONTROL)?.value);
    let rewardInstance: Reward = {} as Reward;
    rewardInstance.multiPlierReward = {} as MultiPlierReward
    rewardInstance.multiPlierReward.multiplier = Number(this.rewardRuleMultiplierForm.get(RewardRuleConstant.MULTIPLIERPOINTCONTROL)?.value);
    if (maxbaseEarning > 0) {
      rewardInstance.multiPlierReward.maxBaseEarning = maxbaseEarning;
    }
    rewardInstance.multiPlierReward.baseAccountName = this.rewardRuleMultiplierForm.get(RewardRuleConstant.BASEBUCKETCONTROL)?.value;
    rewardInstance.multiPlierReward.targetAccountName = this.rewardRuleMultiplierForm.get(RewardRuleConstant.TARGETBUCKETCONTROL)?.value;
    rewardInstance.multiPlierReward.defineForEachTier = false;
    if (this.rewardRuleMultiplierForm.get("isTierEnabled")?.value && maxbaseEarning > 0) {
      rewardInstance.multiPlierReward.defineForEachTier = true;
      rewardInstance.multiPlierReward.tierMultiplierDefinitionsValue = [];
      for (let index = 0; index < this.tiercollection.controls.length; index++) {
        const element = this.tiercollection.controls[index];
        let tierMaxEarning = element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.value;
        if (tierMaxEarning === '' || tierMaxEarning == undefined) {
          tierMaxEarning = rewardInstance.multiPlierReward.maxBaseEarning
        }
        let tierName = element.get(RewardRuleConstant.TIERNAMECONTROL)?.value;
        rewardInstance.multiPlierReward.tierMultiplierDefinitionsValue.push({ tierName: tierName, maxEarning: tierMaxEarning })
      }
    }
    return rewardInstance;
  }
  private getAllTiers(): string[] {
    return this.allActiveTiers;
  }
  private getPlayerEligibilityTiers(tierIds: string): number[] | undefined {
    let extractedTierIds: number[] | undefined = [];
    if (tierIds != undefined && tierIds != '') {
      let tierSplit: string[] = tierIds.split('OR')
      for (let index = 0; index < tierSplit.length; index++) {
        const element = tierSplit[index];
        extractedTierIds.push(Number(element.split('=')[1].trim()))
      }
    }
    return extractedTierIds;
  }
  // #endregion
  // #region Public methods
  handleBaseBucketViewEvent(dropDownSelectedValue: IDropdownEvent) {
    this.multiplierplaintext='';
    if (dropDownSelectedValue.type === 'SELECT')
      this.bindTargetBucketByBaseBucketViewId(dropDownSelectedValue.data.value);
  }
  handleTierChecked(event: any) {
    const control = this.rewardRuleMultiplierForm.get('isTierEnabled');
    control?.setValue(event);
    control?.markAsTouched();
    control?.markAsDirty();
    for (let index = 0; index < this.tiercollection.controls.length; index++) {
      const element = this.tiercollection.controls[index];
      if (this.rewardRuleMultiplierForm.get('isTierEnabled')?.value) {
        let maxbaseearningControl = this.rewardRuleMultiplierForm.get(RewardRuleConstant.MAXBASEEARNINGCONTROL) as FormControl;
        element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.setValue(maxbaseearningControl.value);
      }
      else {
        element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.setValue('');
      }
      element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.clearValidators();
      element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.updateValueAndValidity();
      const existingValidators = element.validator ? [element.validator] : [];
      element.setValidators([...existingValidators, this.minValueValidatorForTiermaxEarning(RewardRuleConstant.DEFAULTMINVALUE), this.maxValueValidator()])
      this.clearPreviewTextByTier(element);
      element.updateValueAndValidity();
    }
    this.tiercollection.markAsPristine();
    this.tiercollection.markAsUntouched();
    this.tiercollection.updateValueAndValidity();
  }
  onSubmit(iscancel: boolean, isback: boolean) {
    if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTBUCKETEARNING) {
      this.childComponent.submitBucketEarning(iscancel, isback,this.isStepperClick);
    }
    else if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTPERIODICAWARD) {
      this.periodicAwardChildComponent.onSubmit(iscancel, isback, this.isStepperClick);
    }
    else if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTMULTIPLIER) {
      if (this.rewardRuleMultiplierForm.valid) {

        var rewardRuleObj: RewardRule = {} as RewardRule;         

        if (!this.rewardRuleService.isEditOrCopyModeEnable() && (this.rewardRuleData.reward == undefined || this.rewardRuleData.reward == null)) {          
          rewardRuleObj = this.rewardRuleData;
          var pointMultiplierData: Reward = {} as Reward;
          pointMultiplierData = this.GetPointMultiplierData();
          pointMultiplierData.rewardType = EnumRewardType.Multiplier;
          rewardRuleObj.reward = pointMultiplierData
          rewardRuleObj.extensions = [
            { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
            { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname }
          ]

          this.saveFinalMultiplier(rewardRuleObj, iscancel, isback);
        }
        else
        {
          const runAsync = async () => {
            let ruleid: number;
            let ruleDetails: any;
            let rulestatus: string;
            if (this.rewardRuleData != undefined && this.rewardRuleData != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
              ruleid = this.rewardRuleData.ruleId;
              rulestatus = RewardRuleConstant.DRAFT;
            }
            else {
              ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromSessionStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
              ruleid = ruleDetails.ruleId;
              rulestatus = ruleDetails.ruleStatus;
            }

            let marketingMetaDataUrl: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;
            const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
            const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
              error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
                this.showUnauthorizedError(error) : null;
            });
            if (getallResponse.result.single != undefined) {
              this.editResponseData = {} as RewardRule
              this.editResponseData = getallResponse.result.single;
              this.editResponseData.ruleStatus = rulestatus;
            }
          };
          runAsync().then(() => {
            this.rewardRuleData.activationSchedule = this.editResponseData.activationSchedule
            this.rewardRuleData.properties = this.editResponseData.properties[0].split(',').map(str => str.trim())
            this.rewardRuleData.ruleName = this.editResponseData.ruleName
            this.rewardRuleData.ruleId = this.editResponseData.ruleId
            this.rewardRuleData.rewardRuleRestrictions = this.editResponseData.rewardRuleRestrictions
            this.rewardRuleData.rewardRuleStartDateTime = this.editResponseData.rewardRuleStartDateTime
            this.rewardRuleData.rewardRuleEndDateTime = this.editResponseData.rewardRuleEndDateTime
            this.rewardRuleData.playerEligibility = this.editResponseData.playerEligibility

            rewardRuleObj = this.rewardRuleData;
            this.rewardRuleData.criteria = this.editResponseData.criteria

            var pointMultiplierData: Reward = {} as Reward;
            pointMultiplierData = this.GetPointMultiplierData();
            pointMultiplierData.rewardType =  EnumRewardType.Multiplier;

            rewardRuleObj.reward = pointMultiplierData
            rewardRuleObj.extensions = [
              { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
              { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname }
            ]
            rewardRuleObj.extensions.push({ name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: this.editResponseData.ruleStatus });           

            this.saveFinalMultiplier(rewardRuleObj, iscancel, isback);
          });          
        }

      }
      else {
        this.rewardRuleMultiplierForm.markAllAsTouched();
      }
    }
  }
  private saveFinalMultiplier(rewardRuleObj: RewardRule, iscancel: boolean, isback: boolean) {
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
        if (iscancel)
          this.rewardRuleService.redirectToListPage();
        else if (isback) {
          let backRouteDetails: any = { backCall: isback, rewardData: res?.result?.single[0]?.right, stepperClick: this.isStepperClick ? this.isStepperClick : undefined };
          this.backMultiplier.emit(backRouteDetails);
        }
        else
          this.savemultiplier.emit(res?.result?.single[0]?.right);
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

  backConfirmation(value: any) {
    switch (value?.Action?.actionType) {
      case '':
        this.isStepperClick=undefined;
        this.isBackRoute = false;
        this.savedAfterPopup.emit({ saved: false });
        break;
      case "dontSave":
        this.rewardRuleMultiplierForm.markAsPristine();
        this.rewardRuleMultiplierForm.markAsUntouched();
        this.rewardRuleMultiplierForm.updateValueAndValidity();
        if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTMULTIPLIER) {
          this.editModeProcessInMultiplierForm().then(x => {
            this.backMultiplier.emit({backCall:this.isBackRoute,stepperClick:this.isStepperClick});            
            this.isBackRoute = false;
            this.isStepperClick=undefined;
          })
        }
        if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTBUCKETEARNING) {
          this.childComponent.editModeProcessInBucketEarningForm().then(x => {
            this.backMultiplier.emit({backCall:this.isBackRoute,stepperClick:this.isStepperClick});
            this.isBackRoute = false;
            this.isStepperClick=undefined;
          }
          )
        }
        if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTPERIODICAWARD) {
          if (this.rewardRuleData?.ruleId > 0 && (this.rewardRuleData?.reward?.rewardType == RewardRuleConstant.PERIODICAWARD || this.rewardRuleData?.reward?.rewardType == EnumRewardType.PeriodicAward)) {
            this.periodicAwardChildComponent.patchPeriodicFormData();
          } else {
            this.periodicAwardChildComponent.resetPeriodicAwardForm();
          }
          this.periodicAwardChildComponent.periodicAwardForm.markAsPristine();
          this.periodicAwardChildComponent.periodicAwardForm.markAsUntouched();
          this.periodicAwardChildComponent.periodicAwardForm.updateValueAndValidity();
          this.backMultiplier.emit({ backCall: this.isBackRoute, stepperClick: this.isStepperClick });
          this.isBackRoute = false;
          this.isStepperClick = undefined;
        }  
        break;
      case 'save':
        if (this.rewardRuleMultiplierForm.invalid && this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTMULTIPLIER) {
          this.rewardRuleMultiplierForm.markAllAsTouched();
          this.isStepperClick=undefined;
          this.savedAfterPopup.emit({ saved: false, isvalid: 'invalid' });
        } else {
          this.onSubmit(false, true);
          this.savedAfterPopup.emit({ saved: true });
        }
        this.isBackRoute = false;
        break;
      case '':
        this.isBackRoute = false;
        this.isStepperClick=undefined;
        this.savedAfterPopup.emit({ saved: false });
        break;
    }
  }
  cancelConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        this.rewardRuleService.redirectToListPage();
        break;
      case this.cancelButtonPopUpLabel == undefined ? 'Save as Draft' : this.cancelButtonPopUpLabel:
        this.onSubmit(true, false)
        break;
    }
  }
  cancelFromEligibility() {
    (document.querySelector('#multiplier-cancel-button-modal button') as HTMLElement).click();
  }
  backFromEligibility() {
    this.isBackRoute = true;
    this.isStepperClick = undefined;
    if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTBUCKETEARNING) {
      if (this.childComponent.hasDirtyOrInvalidBucketEarningControls()) {
        this.isBackRoute = true;
        (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
      }
      else {
        this.backMultiplier.emit({backCall:this.isBackRoute});
        this.isBackRoute = false;
      }
    }
    else if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTPERIODICAWARD) {
      if (this.periodicAwardChildComponent.hasDirtyOrInvalidPeriodicAwardControls()) {
        this.isBackRoute = true;
        (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
      }
      else {
        this.backMultiplier.emit({ backCall: this.isBackRoute });
        this.isBackRoute = false;
      }
    }
    else if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTMULTIPLIER) {
      const hasUnsavedChanges = this.hasDirtyOrInvalidMultiplierControls();
      if (hasUnsavedChanges || this.rewardRuleMultiplierForm.touched) {
        this.isBackRoute = true;
        (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
      } else {
        this.backMultiplier.emit({backCall:this.isBackRoute});
        this.isBackRoute = false;
      }
    }
  }
  public checkDirtyAndConfirmNavigation() {
    if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTMULTIPLIER && (this.hasDirtyOrInvalidMultiplierControls() || this.rewardRuleMultiplierForm.touched)) {
      (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
      this.isStepperClick=true;
      this.confirmNavigation.emit(false);
      return false
    }
    else if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTPERIODICAWARD && this.periodicAwardChildComponent.hasDirtyOrInvalidPeriodicAwardControls()) {
      (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
      this.isStepperClick = true;
      this.confirmNavigation.emit(false);
      return false
    }
    else if (this.selectedRadioOptionCtrl.value == RewardRuleConstant.SELECTBUCKETEARNING && this.childComponent.hasDirtyOrInvalidBucketEarningControls()) {
      (document.querySelector('#multiplier-back-button-modal button') as HTMLElement).click();
      this.isStepperClick=true;
      this.confirmNavigation.emit(false);
      return false
    }
    else {
      this.confirmNavigation.emit(true);
      return true;
    }
  }

  private hasDirtyOrInvalidMultiplierControls(): boolean {
    return Object.keys(this.rewardRuleMultiplierForm.controls).some(controlName => {
      const control = this.rewardRuleMultiplierForm.get(controlName);
      if (control) {
        return control.dirty || control.invalid;
      }
      return false;
    });
  }

  AllowOnlyNumeric(inputValue: any, ctName: string) {
    let value: any = this.getValueFromInput(inputValue)
    var control: FormControl = this.rewardRuleMultiplierForm?.get(ctName) as FormControl;
    control.setValue(value, {
      emitEvent: true,
      emitModelToViewChange: true
    });
  }
  AllowOnlyNumericInMaxEarning(inputValue: any, maxearningControl: AbstractControl<any, any>) {
    let value: any = this.getValueFromInput(inputValue)
    var control: FormControl = maxearningControl?.get(RewardRuleConstant.MAXEARNINGCONTROL) as FormControl;
    control.setValue(value, {
      emitEvent: true,
      emitModelToViewChange: true
    });
  }
  getValueFromInput(inputValue: any): any {
    let value: any = inputValue
    value = value.replace(/\D/g, '');
    if (value.length > this.multiplierMaxLength) {
      value = value.slice(0, this.multiplierMaxLength);
    }
    return value;
  }
  minValueValidator(min: number): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value: any = control.value === '' ? '' : Number(control.value);
      if (value === '') {
        return null;
      }
      else if (isNaN(value)) {
        return { minValue: { requiredMin: min, actual: control.value } };
      }
      else {
        return value < min ? { minValue: { requiredMin: min, actual: value } } : null;
      }
    };
  }
  minValueValidatorForTiermaxEarning(min: number): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value: any = control.value.maxearning === '' ? '' : Number(control.value.maxearning);
      if (value === '') {
        return null;
      }
      else if (isNaN(value)) {
        return { minValue: { requiredMin: min, actual: control.value.maxearning } };
      }
      else {
        return value < min ? { minValue: { requiredMin: min, actual: value } } : null;
      }
    };
  }
  maxValueValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      let max: any;
      let maxBaseEarningCtrl = this.rewardRuleMultiplierForm.get(RewardRuleConstant.MAXBASEEARNINGCONTROL) as FormControl;
      max = maxBaseEarningCtrl.value;
      const value: any = control.value.maxearning === '' ? '' : Number(control.value.maxearning);
      if (value === '') {
        return null;
      }
      else if (isNaN(value)) {
        return { maxValue: { requiredMax: max, actual: control.value.maxearning } };
      }
      else {
        return value > max ? { maxValue: { requiredMax: max, actual: value } } : null;
      }
    };
  }
  getControlName(field: any) {
    let earningControl = this.rewardRuleMultiplierForm?.get(`${field}`) as FormControl;
    return earningControl;
  }
  getTierMaxEarningCtrName(controlValue: any | null) {
    var control: FormControl = controlValue?.get(RewardRuleConstant.MAXEARNINGCONTROL) as FormControl;
    return controlValue;
  }
  get tiercollection(): FormArray {
    return this.rewardRuleMultiplierForm.get(RewardRuleConstant.TIERCOLLECTION) as FormArray
  }
  backBucketEarning(data:any) {
    this.backMultiplier.emit({backCall:data.backCall,rewardData:data.rewardData,stepperClick:data.stepperClick});
  }
  saveBucketEarning($event: RewardRule) {
    this.savemultiplier.emit($event);
  }
  backPeriodicAward(data: any) {
    this.backMultiplier.emit({ backCall: data.backCall, rewardData: data.rewardData, stepperClick: data.stepperClick });
  }
  savePeriodicAward($event: RewardRule) {
    this.savemultiplier.emit($event);
  }

  rewardTypeChangeConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        switch (this.rewardRuleData?.reward?.rewardType) {
          case RewardRuleConstant.PERIODICAWARD: case RewardRuleConstant.BUCKETEARNING: case EnumRewardType.BucketEarning:
            this.resetMultiplierForm();
            break;
        }
        this.selectedRadioOptionCtrl.setValue(this.currentSelectedRewardType.value);
        this.shouldShowRewardTypeChangePopup = false;
        break;
      case "Dialog Opened":
        return;
      default:
        this.currentSelectedRewardType.setValue(this.selectedRadioOptionCtrl.value);
        break;
    }
  }

  onChangeRadioOption(value: any) {
    if (this.shouldShowRewardTypeChangePopup) {
      (document.querySelector('#reward-type-change-modal button') as HTMLElement).click();
    } else {
      this.selectedRadioOptionCtrl.setValue(this.currentSelectedRewardType.value);
      switch (this.selectedRadioOptionCtrl.value) {
        case "1":
          break;
        case "2":
          break;
        case "3":
          if (this.rewardRuleData?.reward?.rewardType == RewardRuleConstant.MULTIPLIER || this.rewardRuleData?.reward?.rewardType == EnumRewardType.Multiplier) {
            this.ngOnInit();
          } else {
            this.resetMultiplierForm();
          }
          break;
      }
    }
  }

  editResponseData: RewardRule;
  cancelButtonPopUpLabel:string|undefined=undefined; 
  async editModeProcessInMultiplierForm() {
    try {
      let ruleid:number;
      let ruleDetails:any;
      let rulestatus:string;

      if (this.rewardRuleData != undefined && this.rewardRuleData != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
        ruleid = this.rewardRuleData.ruleId;
        rulestatus = RewardRuleConstant.DRAFT;
      }
      else {
        ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromSessionStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
        ruleid = ruleDetails.ruleId;
        rulestatus = ruleDetails.ruleStatus;
      }

      let marketingMetaDataUrl: string =`${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;

      const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
      const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
        error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
          this.showUnauthorizedError(error) : null;
      });
      if (getallResponse.result.single != undefined) {
        this.editResponseData = getallResponse.result.single;
        this.editResponseData.ruleStatus = rulestatus;
        if (this.cancelPopupModelConfig.buttons != undefined) {
          this.cancelPopupModelConfig.buttons[0].label = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus)
          this.cancelButtonPopUpLabel = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus)
        }
        let multiplierReward = this.editResponseData.reward.multiPlierReward;
        let periodicAward = this.editResponseData.reward.periodicAward;
        this.rewardRuleData = this.editResponseData;
        if (multiplierReward != null && multiplierReward != undefined) {
          this.selectedRadioOptionCtrl.setValue(RewardRuleConstant.SELECTMULTIPLIER);
          this.currentSelectedRewardType.setValue(this.selectedRadioOptionCtrl.value);
          this.rewardRuleMultiplierForm.get('multiplierpoint')?.setValue(multiplierReward.multiplier)
          this.rewardRuleMultiplierForm.get('basebucket')?.setValue(multiplierReward.baseAccountName)
          this.bindTargetBucketByBaseBucketViewId(multiplierReward.baseAccountName).then(x => {
            if ((this.rewardRuleData?.reward?.rewardType == RewardRuleConstant.MULTIPLIER || this.rewardRuleData?.reward?.rewardType == EnumRewardType.Multiplier) || this.rewardRuleService.isEditOrCopyModeEnable()) {
              let multiplierReward = this.editResponseData.reward.multiPlierReward;
              this.rewardRuleMultiplierForm.get('targetbucket')?.setValue(multiplierReward.targetAccountName)
            }
          })

          this.rewardRuleMultiplierForm.get('isTierEnabled')?.disable();

          if (multiplierReward.maxBaseEarning != null && multiplierReward.maxBaseEarning != undefined) {
            this.rewardRuleMultiplierForm.get('isTierEnabled')?.enable();
            this.rewardRuleMultiplierForm.get('maxbaseearning')?.setValue(multiplierReward.maxBaseEarning)
          }
          


          this.rewardRuleMultiplierForm.get('isTierEnabled')?.setValue(false);
          if (multiplierReward.defineForEachTier && multiplierReward.tierMultiplierDefinitionsValue != undefined && multiplierReward.tierMultiplierDefinitionsValue != null &&
            multiplierReward.tierMultiplierDefinitionsValue.length > 0) {
            this.rewardRuleMultiplierForm.get('isTierEnabled')?.setValue(true);
            const tierColl = this.tiercollection as FormArray;
            const ctrlData: any[] = [];
            tierColl.controls.forEach(element => {
              ctrlData.push(element)
            });
            const d1 = tierColl.controls.length;
            for (let index = 0; index < d1; index++) {
              const element = ctrlData[index];
              let dayvalue: any = element.get('tierName')?.value;
              let ctrlValue = multiplierReward.tierMultiplierDefinitionsValue.filter(x => x.tierName === dayvalue)

              if ((ctrlValue == undefined || ctrlValue.length == 0)) {
                if (this.rewardRuleData?.playerEligibility?.meetsAllConditions) {
                  let removeControl = tierColl.controls.findIndex(x => x.get('tierName')?.value == dayvalue)
                  this.tiercollection.removeAt(removeControl)
                } else {
                  element.get('maxearning')?.setValue(multiplierReward.maxBaseEarning)
                  this.clearPreviewTextByTier(element);
                }
              }
              else {
                element.get('maxearning')?.setValue(ctrlValue[0].maxEarning)
                this.clearPreviewTextByTier(element);
              }
            }
          }
        }
        else if (periodicAward != null && periodicAward != undefined) {
          this.selectedRadioOptionCtrl.setValue(RewardRuleConstant.SELECTPERIODICAWARD);
          this.currentSelectedRewardType.setValue(this.selectedRadioOptionCtrl.value);
        }
        else {
          this.selectedRadioOptionCtrl.setValue(RewardRuleConstant.SELECTBUCKETEARNING);
          this.currentSelectedRewardType.setValue(this.selectedRadioOptionCtrl.value);
        }
      }
    } catch (error) {
      if (this.authService.isAuthenticated()) {
        this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
        (document.querySelector('#error-multiplier-snackbar-wrapper button') as HTMLElement).click();
      }
    }
  }
  showPreviewText() {
    var rewardRuleObj: RewardRule = {} as RewardRule;

    if (this.rewardRuleMultiplierForm.valid) {
      rewardRuleObj = this.rewardRuleData;
      var pointMultiplierData: Reward = {} as Reward;
      pointMultiplierData = this.GetPointMultiplierData();
      pointMultiplierData.rewardType = EnumRewardType.Multiplier;
      rewardRuleObj.reward = pointMultiplierData

      let targetDisplayName = this.targetbucketTypeList?.find(x => x.accountName == pointMultiplierData.multiPlierReward?.targetAccountName)?.bucketViewDisplayName;
      pointMultiplierData.multiPlierReward!.targetAccountDisplayName = targetDisplayName;
      let baseDisplayName = this.bucketTypeList?.find(x => x.accountName == pointMultiplierData.multiPlierReward?.baseAccountName)?.bucketViewDisplayName;
      pointMultiplierData.multiPlierReward!.baseAccountDisplayName = baseDisplayName;

      this.multiplierplaintext = this.rewardruleHelper.getMultiplierPreviewText(pointMultiplierData.multiPlierReward);

    }
    else {
      this.rewardRuleMultiplierForm.markAllAsTouched();
    }
  }
  handleTargetBucketViewEvent(dropDownSelectedValue: IDropdownEvent) {
    this.multiplierplaintext='';    
  }
  private clearPreviewTextByTier(element: AbstractControl<any, any>) {
    element.get(RewardRuleConstant.MAXEARNINGCONTROL)?.valueChanges.subscribe((tiermaxEarningValue: any) => {
      this.multiplierplaintext = '';
    });
  }
  private resetMultiplierForm() {
    this.rewardRuleMultiplierForm.reset();
    this.rewardRuleMultiplierForm.markAsPristine();
    this.rewardRuleMultiplierForm.markAsUntouched();
    this.rewardRuleMultiplierForm.updateValueAndValidity();
    this.rewardRuleMultiplierForm.get('isTierEnabled')?.setValue(false);
    this.rewardRuleMultiplierForm.get('isTierEnabled')?.disable();
    this.createFormControls();
    if ((this.rewardRuleData?.reward?.rewardType == RewardRuleConstant.MULTIPLIER || this.rewardRuleData?.reward?.rewardType == EnumRewardType.Multiplier) || this.rewardRuleService.isEditOrCopyModeEnable()) {
      if (this.editResponseData.reward != undefined && this.editResponseData.reward != null
        && this.editResponseData.reward.multiPlierReward != null && this.editResponseData.reward.multiPlierReward != undefined) {
        this.setControls(this.editResponseData.reward.multiPlierReward, []);
      }
      else if (this.editResponseData.playerEligibility != null) {
        if (this.editResponseData.playerEligibility.playerEligibilityCriterias.length > 0) {
          let myString = this.editResponseData.playerEligibility.playerEligibilityCriterias[RewardRuleConstant.TIERINDEX];
          const index: number | undefined = myString.indexOf(RewardRuleConstant.TIERFILTERTEXT);
          if (index != undefined && index > -1) {
            let getTierFromEligibility = this.getPlayerEligibilityTiers(myString);
            this.setControls('', getTierFromEligibility);
          }
          else {
            this.setControls();
          }
        }
        else {
          this.setControls();
        }
      }
    }
    else {
      let myString = this.rewardRuleData.playerEligibility.playerEligibilityCriterias[RewardRuleConstant.TIERINDEX];
      const index: number | undefined = myString?.indexOf(RewardRuleConstant.TIERFILTERTEXT);
      if (index != undefined && index > -1) {
        let getTierFromEligibility = this.getPlayerEligibilityTiers(myString);
        this.setControls('', getTierFromEligibility);
      }
      else {
        this.setControls();
      }
    }
  }

  get isTierEnableControl(): FormControl {
    return this.rewardRuleMultiplierForm.get('isTierEnabled') as FormControl;
  }

  isTierEnableValue(): boolean {
    return this.rewardRuleMultiplierForm.get('isTierEnabled')?.value
  }

  isTierDisabledValue(): boolean | undefined {
    return this.rewardRuleMultiplierForm.get('isTierEnabled')?.disabled;
  }
  handleRewardsFooterClick(event: IFooterEvent) {
    switch (event?.button?.actionType) {
      case 'rewards-submit':
        this.onSubmit(false, false);
        break;
      case 'rewards-cancel':
        this.cancelFromEligibility();
        break;
      case 'rewards-back':
        this.backFromEligibility();
        break;
    }
  }

  getFormControl(controlName: string): FormControl {
    return this.rewardRuleMultiplierForm.get(controlName) as FormControl;
  }

  private showUnauthorizedError(error: any): void {
    this.errorSnackbarConfig.message = getUnauthorizedErrorMessage(error);
    (document.querySelector('#error-multiplier-snackbar-wrapper button') as HTMLElement)?.click();
  }
  // #endregion
}

