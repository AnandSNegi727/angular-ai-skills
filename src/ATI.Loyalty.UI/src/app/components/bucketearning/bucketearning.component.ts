import { Component, EventEmitter, HostListener, Input, Output, SimpleChanges, ViewEncapsulation } from '@angular/core';
import { AbstractControl, FormControl, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { IDropdownConfig } from '@aristocrat/components/atoms/dropdown';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { BucketEarningReward, Reward, RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { catchError, lastValueFrom, throwError } from 'rxjs';
import { environment } from 'src/environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { ExternalService } from '../../services/external.service';
import { Router } from '@angular/router';
import { EnumRewardType, RewardRuleConstant } from 'src/app/shared/constants/rewardRuleConstant';
import { AuthService } from '@aristocrat/components/auth';
import { HttpErrorResponse } from '@angular/common/http';

const applyRewardList = [
  { label: 'On Every', value: 'On Every' },
  { label: 'Multiplied', value: 'Multiplied' }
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
  @Output() backbucketearning = new EventEmitter<any>();
  @Input() errorSnackbarConfig: any = {};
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
  originalVariableData: any[];
  backPopUp:string='#multiplier-back-button-modal button'

  bucketTypeConfig: IDropdownConfig; 
  applyAwardConfig: IDropdownConfig;
  varaibleConfig: IDropdownConfig;
  excludeConfig: IDropdownConfig;
  valueConfig: IInputFieldConfig; 
  pendingHourConfig: IInputFieldConfig;
  variableValueConfig: IInputFieldConfig;
  reinvestmentRate: IInputFieldConfig;
  customFormulaTextConfig: IInputFieldConfig;

  ratingTypeKeyValues: { [key: string]: number }|undefined = undefined;
  bucketwithCurrencyKeyValues: { [key: string]: [string, string,string] } = {};
  variableKeyValues: { [key: string]: any } = {};
  variableKeyValuesnew: { [key: string]: [string, any[]] } = {};
  reinvestgreaterthanzero: boolean=false;
  isStepperClick:boolean|undefined=undefined;
  editResponseData: RewardRule;

  constructor(private rewardRuleService: RewardruleService, private externalService: ExternalService,
    private router: Router, public authService: AuthService,public rewardruleHelper: RewardRuleHelper) {
      this.setConfig();
  }
  setConfig() {
    this.bucketTypeConfig = this.rewardruleHelper.getDefaultDropDownConfigWithParam();
    this.applyAwardConfig = this.rewardruleHelper.getDefaultDropDownConfigWithParam(applyRewardList);
    this.varaibleConfig = this.rewardruleHelper.getDefaultDropDownConfigWithParam([], false, true);
    this.excludeConfig = this.rewardruleHelper.getDefaultDropDownConfigWithParam([], true, false);
    this.excludeConfig.showSelectAll=true;
    this.valueConfig = this.rewardruleHelper.getDefaultInputConfig(RewardRuleConstant.DOLLARPREFIXTEXT,false)
    this.pendingHourConfig = this.rewardruleHelper.getDefaultInputConfig(undefined,false)
    this.variableValueConfig = this.rewardruleHelper.getDefaultInputConfig(RewardRuleConstant.DOLLARPREFIXTEXT,false)
    this.reinvestmentRate=this.rewardruleHelper.getDefaultInputConfig(RewardRuleConstant.PERCENTAGEPREFIXTEXT,false);
    this.customFormulaTextConfig = this.rewardruleHelper.getDefaultInputConfig(undefined,true)    
  }
  ngOnChanges(changes: SimpleChanges) {
    if (changes[RewardRuleConstant.REWARDRULECHNAGEDATATEXT]) {
      let rewardRuleChangeData = changes[RewardRuleConstant.REWARDRULECHNAGEDATATEXT]
      if (!this.rewardRuleService.isEditOrCopyModeEnable()) {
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
          const ratingTypeId: any = rewardRuleChangeData.currentValue.criteria.ruleCriterias
            .find((cond: any) => cond.includes(RewardRuleConstant.RATINGTYPEIDCRITERIATEXT))
            ?.split('=')[1]
            ?.trim();

          this.ratingTypeKeyValues = {};
          this.ratingTypeKeyValues['RatingType'] = Number(ratingTypeId);
          this.Initialize((ratingTypeId == undefined || ratingTypeId == null || ratingTypeId == '') ? 0 : ratingTypeId);
        }
        else if (this.ratingTypeKeyValues != undefined && rewardRuleChangeData.currentValue.criteria != null &&
          rewardRuleChangeData.currentValue.reward != null &&
          rewardRuleChangeData.currentValue.reward.bucketEarningReward == null) {
          const ratingTypeId: any = rewardRuleChangeData.currentValue.criteria.ruleCriterias
            .find((cond: any) => cond.includes(RewardRuleConstant.RATINGTYPEIDCRITERIATEXT))
            ?.split('=')[1]
            ?.trim();

          if (this.ratingTypeKeyValues['RatingType'] != ratingTypeId) {
            this.ratingTypeKeyValues['RatingType'] = Number(ratingTypeId);
            this.Initialize((ratingTypeId == undefined || ratingTypeId == null || ratingTypeId == '') ? 0 : ratingTypeId);
          }
        }
      }
      else if (rewardRuleChangeData.currentValue.criteria != null &&
        rewardRuleChangeData.currentValue.reward != null &&
        (rewardRuleChangeData.currentValue.reward.bucketEarningReward != null)) {
        const editRatingTypeId: any = this.editResponseData?.criteria.ruleCriterias
          .find((cond: any) => cond.includes(RewardRuleConstant.RATINGTYPEIDCRITERIATEXT))
          ?.split('=')[1]
          ?.trim();

        const ratingTypeId: any = rewardRuleChangeData.currentValue.criteria.ruleCriterias
          .find((cond: any) => cond.includes(RewardRuleConstant.RATINGTYPEIDCRITERIATEXT))
          ?.split('=')[1]
          ?.trim();

        if (editRatingTypeId != ratingTypeId) {
          this.editModeProcessInBucketEarningForm();
        }
      }
      else if (rewardRuleChangeData.currentValue.criteria != null &&
        rewardRuleChangeData.currentValue.reward != null &&
        (rewardRuleChangeData.currentValue.reward.bucketEarningReward == null || rewardRuleChangeData.currentValue.reward.bucketEarningReward == undefined)) {
        const runAsync = async () => {
          let ruleid: number;
          let ruleDetails: any;
          let rulestatus: string;

          if (this.rewardRuleData != undefined && this.rewardRuleData != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
            ruleid = this.rewardRuleData.ruleId;
            rulestatus = RewardRuleConstant.DRAFT;
          }
          else {
            ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromLocalStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
            ruleid = ruleDetails.ruleId;
            rulestatus = ruleDetails.ruleStatus;
          }

          let marketingMetaDataUrl: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;
          const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
          const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
            error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
              this.authService.signout() : null;
          });
          if (getallResponse.result.single != undefined) {
            this.editResponseData = {} as RewardRule
            this.editResponseData = getallResponse.result.single;
            this.editResponseData.ruleStatus = rulestatus;
          }
        };
        runAsync().then(() => {
          if (this.editResponseData.reward.bucketEarningReward == undefined || this.editResponseData.reward.bucketEarningReward == null) {
            const ratingTypeId: any = rewardRuleChangeData.currentValue.criteria.ruleCriterias
              .find((cond: any) => cond.includes(RewardRuleConstant.RATINGTYPEIDCRITERIATEXT))
              ?.split('=')[1]
              ?.trim();

            this.Initialize((ratingTypeId == undefined || ratingTypeId == null || ratingTypeId == '') ? 0 : ratingTypeId);
          }
        });

      }    
      
    }
  }
  ngOnInit() {
    if (this.rewardRuleChangeBucketEarningData != undefined && this.rewardRuleChangeBucketEarningData != null) {
      const ratingTypeId: any = this.rewardRuleData.criteria.ruleCriterias
        .find((cond: any) => cond.includes(RewardRuleConstant.RATINGTYPEIDCRITERIATEXT))
        ?.split('=')[1]
        ?.trim();
      this.Initialize(ratingTypeId);
    }
    if (this.rewardRuleService.isEditOrCopyModeEnable()) {
      this.editModeProcessInBucketEarningForm();
    }
  }
  @HostListener('window:resize')
  onResize() { 
    this.previewClickAlignment();
  }
  searchDropdownItems(event: any) {
    const text = event?.data.trim().toLowerCase();
    if (text === '') {
      this.varaibleConfig.list = this.originalVariableData;
    } else {
      this.varaibleConfig.list = this.originalVariableData?.filter(item =>
        item.label.toLowerCase().includes(text)
      ) ?? [];
    }
  }
 
  private async Initialize(ratingtypeid: number = 0) {
    let ratingTypeNameFromCriteria: string = ''
    this.showLoader = true;
    this.iscustomformula = false;
    this.showcustomformula = false;
    this.disbledPending = false;
    this.clearvalueandvalidatorfromcontrol();
    this.enableAndApplyValidatorinControl();
    let marketingMetaDataUrl: string = `${environment.web_marketingapi_url}metadata?user=${environment.loggedinusername}&domain=${environment.domainname}&$search=BucketView`;
    const responsedata = this.externalService.GetAllData(marketingMetaDataUrl);
    const getallResponse = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ? this.authService.signout() : null; });
    if (getallResponse.result.single != undefined) {
      if (this.bucketTypeConfig.list?.length === 0) {
        getallResponse.result.single.baseBucketViewList.forEach((element: any) => {
          this.bucketTypeConfig.list?.push({ label: element.bucketViewDisplayName, value: element.accountName });
          this.bucketwithCurrencyKeyValues[element.accountName] = [element.accountType, element.currencySymbol, element.bucketViewDisplayName];
        });
      }
    }    

    let ratingTypeUrl: string = `${environment.web_backendeapi_url}MetaData/GetAllRatingTypes`
    const resultData=this.externalService.GetAllData(ratingTypeUrl);
    const getallResponse1 = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => { error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ? this.authService.signout() : null; });
    this.variableKeyValues = {};
    this.variableKeyValuesnew = {};
    if (getallResponse1.Result != undefined) {
      let result: any[] = getallResponse1.Result;
      let ratingDetails: any = result.find(element => element.RatingTypeID === Number(ratingtypeid))
      ratingTypeNameFromCriteria = ratingDetails?.RatingTypeName;
      let ratingAttributeUrl: string = `${environment.web_marketingapi_url}rewardrule/ratingattributes/${ratingTypeNameFromCriteria}`
      const d3 = this.externalService.GetAllData(ratingAttributeUrl);

      const d4 = await lastValueFrom(d3).catch((error: HttpErrorResponse) => { error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ? this.authService.signout() : null; });
      if (d4.result.single != undefined) {
        let ratingAttributeDetails: any[] = d4.result.single.ratingAttributes;
        ratingAttributeDetails = ratingAttributeDetails.sort((a, b) => {
          if (a.displayName < b.displayName) {
            return -1; // a comes before b
          }
          if (a.displayName > b.displayName) {
            return 1; // a comes after b
          }
          return 0; // names are equal
        });

        this.varaibleConfig.list = []
        this.originalVariableData = [];
        if (this.varaibleConfig.list?.length === 0) {
          ratingAttributeDetails.forEach((element: any) => {
            this.varaibleConfig.list?.push({ label: element.displayName, value: element.name });
            this.variableKeyValues[element.name] = element.excludedAttributes
            this.variableKeyValuesnew[element.name] = [element.displayName, element.excludedAttributes];
          });
          this.originalVariableData = this.varaibleConfig.list ?? [];

        }
        this.showLoader = false;
      }
    }    
  }
 minValueValidator(min: number): ValidatorFn {
     return (control: AbstractControl): ValidationErrors | null => {
       const value: any = (control.value === '' || control.value === undefined || control.value === null) ? '' : Number(control.value);
       if (value === '') {
         return null;
       }
       else if (isNaN(value)) {
         return { minValue: { requiredMin: min, actual: control.value } };
       }
       else {
         return value <= min ? { minValue: { requiredMin: min, actual: value } } : null;
       }
     };
   }

  private enableAndApplyValidatorinControl() {
    let editMode=this.rewardRuleService.isEditOrCopyModeEnable();
    this.reinvestmentRate.control?.setValidators([Validators.pattern(/^\d+(\.\d+)?$/)]);
    this.reinvestmentRate.control?.updateValueAndValidity();
    this.bucketTypeConfig?.dropdownControl?.setValidators([Validators.required]);
    this.bucketTypeConfig?.dropdownControl?.enable();
    this.bucketTypeConfig?.dropdownControl?.updateValueAndValidity();
    this.bucketTypeConfig?.dropdownControl?.valueChanges.subscribe((value: any) => {
      if (value) {
        this.showApplyandValue = true;
        this.valueConfig.prefixText = undefined;
        this.valueConfig?.control?.setValidators([Validators.required,this.minValueValidator(0)]);
        if (!editMode)
          this.valueConfig?.control?.reset();
        this.valueConfig?.control?.updateValueAndValidity();        
         if (this.bucketwithCurrencyKeyValues[value]!=undefined && this.bucketwithCurrencyKeyValues[value].length>0 && this.bucketwithCurrencyKeyValues[value][0] === RewardRuleConstant.MONEY) {
          this.valueConfig.prefixText = this.getprefixText(this.bucketwithCurrencyKeyValues[value][1]);          
        }
        else {
          this.valueConfig.prefixText = undefined;
        }
        this.applyAwardConfig?.dropdownControl?.setValidators([Validators.required]);
        if (!editMode)
          this.applyAwardConfig?.dropdownControl?.reset();
        this.applyAwardConfig?.dropdownControl?.updateValueAndValidity();   
        
        this.varaibleConfig?.dropdownControl?.setValidators([Validators.required]);
        if (!editMode)
          this.varaibleConfig?.dropdownControl?.reset();
        this.varaibleConfig?.dropdownControl?.updateValueAndValidity();   

        this.variableValueConfig.prefixText = undefined;
        if (!editMode)
          this.variableValueConfig.control?.reset();
        this.variableValueConfig.control?.updateValueAndValidity();

        if (this.showwxclude) {
          if (!editMode)
            this.excludeConfig.dropdownControl?.reset();
          this.excludeConfig.dropdownControl?.updateValueAndValidity();
        }
        this.reinvestmentRate.control?.clearValidators();
        if (!editMode)
          this.reinvestmentRate.control?.reset();
        this.reinvestmentRate.control?.updateValueAndValidity();
        this.earningplaintext='';        
      }     
    });  

    this.applyAwardConfig?.dropdownControl?.valueChanges.subscribe((value: any) => {
      if (value) {
        this.varaibleConfig.dropdownControl?.clearValidators();
        this.varaibleConfig.dropdownControl?.setValidators([Validators.required]);
        if (!editMode)
          this.varaibleConfig?.dropdownControl?.reset();
        this.varaibleConfig?.dropdownControl?.updateValueAndValidity();                
        if (!editMode) {
          this.showwxclude = false;
          this.excludeConfig.dropdownControl?.reset();
        }

        this.excludeConfig.dropdownControl?.updateValueAndValidity();
        this.variableValueConfig.control?.clearValidators();
        this.showvaraibleother = true;
        this.reinvestmentRate.control?.clearValidators();
        if (!editMode)
          this.reinvestmentRate.control?.reset();
        this.reinvestmentRate.control?.updateValueAndValidity();
        this.reinvestmentRate?.control?.setValidators([this.minValueValidator(0)]);
        if (!editMode)
          this.reinvestmentRate.control?.reset();
        this.reinvestmentRate?.control?.updateValueAndValidity();
        this.variableValueConfig.prefixText = undefined;
        this.previewClickAlignment();
        if (value === RewardRuleConstant.ONEVERY) {          
          this.showvariablevalue = true;
          this.variableValueConfig.control?.setValidators([Validators.required]);
          if (!editMode)
            this.variableValueConfig.control?.reset();
          this.variableValueConfig.control?.updateValueAndValidity();         
        }
        else {         
          this.showvariablevalue = false; 
          this.variableValueConfig.control?.reset();
          this.variableValueConfig.control?.updateValueAndValidity();        
          this.paddingLeft = '0px';          
        }
        this.earningplaintext='';
      }    
    });

    this.varaibleConfig?.dropdownControl?.valueChanges.subscribe((value: any) => {
      if (value) {
        let exclusionList: any[] = this.variableKeyValues[value];
        this.excludeConfig.list = [];
        if (exclusionList!=undefined && exclusionList.length > 0) {
          exclusionList.forEach((element: any) => {
            this.excludeConfig.list?.push({ label: element.displayName, value: element.name });
          });
          this.showwxclude = true;
          if (!editMode)
            this.excludeConfig.dropdownControl?.reset();
          this.excludeConfig.dropdownControl?.updateValueAndValidity();                
        }
        else {
          this.showwxclude = false;          
          this.excludeConfig.dropdownControl?.reset();
          this.excludeConfig.dropdownControl?.updateValueAndValidity();
        }
        this.paddingLeft = window.innerWidth > 1300 ? '0px' :this.applyAwardConfig.dropdownControl?.value === 'Multiplied' ? '0px' : this.showvariablevalue && !this.showwxclude?'0px': '17px';   
        this.previewClickAlignment();        
      }
      if (value && value != RewardRuleConstant.TIMEPLAYEDVARIABLE) {
        this.variableValueConfig.prefixText = this.getprefixText(RewardRuleConstant.DOLLARPREFIXTEXT);
        if (this.applyAwardConfig?.dropdownControl?.value === RewardRuleConstant.MULTIPLIED) {
          this.showvariablevalue = false;
          this.variableValueConfig.control?.clearValidators();
          this.variableValueConfig.control?.updateValueAndValidity();
        }
        else {
          this.showvariablevalue = true;
          this.variableValueConfig.control?.setValidators([Validators.required, this.minValueValidator(0)]);
          if (!editMode)
            this.variableValueConfig.control?.reset();
          this.variableValueConfig.control?.updateValueAndValidity();
        }

      }
      else if (value && value == RewardRuleConstant.TIMEPLAYEDVARIABLE) {
        this.variableValueConfig.prefixText = RewardRuleConstant.MINPREFIXTEXT;
        if (this.applyAwardConfig?.dropdownControl?.value == RewardRuleConstant.ONEVERY) {
          this.showvariablevalue = true;
          this.variableValueConfig.control?.setValidators([Validators.required, this.minValueValidator(0)]);
          if (!editMode)
            this.variableValueConfig.control?.reset();
          this.variableValueConfig.control?.updateValueAndValidity();
        }
        else {
          this.showvariablevalue = false;
          this.variableValueConfig.control?.clearValidators();
          this.variableValueConfig.control?.reset();
          this.variableValueConfig.control?.updateValueAndValidity();
          this.paddingLeft = '0px';
        }
      }
      this.earningplaintext='';      
    });

    this.valueConfig.control?.valueChanges.subscribe((value: any) => {
      this.earningvaluerequired = false;
      this.earningplaintext='';      
    });
    [this.variableValueConfig, this.reinvestmentRate, this.pendingHourConfig].forEach(cfg => cfg.control?.valueChanges.subscribe(() => this.earningplaintext = ''));
  }
  getprefixText(inputValue: string): string {
    let output:string=inputValue;
    switch (inputValue) {
      case RewardRuleConstant.DOLLARPREFIXTEXT:
        output = ' $';
        break;
      default:        
        break;
    }
    return output;
  }
  private previewClickAlignment() {
    this.margintop = '44px';
    if (this.applyAwardConfig?.dropdownControl?.value === RewardRuleConstant.MULTIPLIED && this.varaibleConfig.dropdownControl?.value === RewardRuleConstant.TOTALAMOUNTSPENT) {     
      this.margintop = window.innerWidth > 1300 ? '44px' : '5px';
    }
  }
  clearvalueandvalidatorfromcontrol() {
    [
      this.bucketTypeConfig.dropdownControl,
      this.valueConfig.control,
      this.applyAwardConfig.dropdownControl,
      this.varaibleConfig.dropdownControl,      
      this.variableValueConfig.control,
      this.reinvestmentRate.control,
      this.pendingHourConfig.control,
    ].forEach(ctrl => {
      ctrl?.clearValidators();
      ctrl?.reset();
      ctrl?.updateValueAndValidity();
    });
    this.bucketTypeConfig.dropdownControl?.disable();

    Object.assign(this, {
      earningplaintext: '',
      isPending: false,
      showApplyandValue: false,
      showvariablevalue: false,
      showvaraibleother: false,
      showwxclude: false,
      textareacontent: '',
      isbaserule: false
    });
  }
  baseRuleClick($event: boolean) {
    this.isbaserule = $event;
  }
  pendingEarningClick($event: boolean) {
    this.isPending = $event; 
    this.pendingHourConfig.control?.reset();  
    if (this.isPending) {
      this.pendingHourConfig.control?.setValidators([Validators.required,this.minValueValidator(0)]);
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
    [
      this.valueConfig.control,
      this.bucketTypeConfig.dropdownControl,
      this.applyAwardConfig.dropdownControl,
      this.varaibleConfig.dropdownControl,
      this.variableValueConfig.control,
      this.isPending ? this.pendingHourConfig.control : null,      
      this.reinvestmentRate.control,
      this.iscustomformula ? this.customFormulaTextConfig.control : null
    ].forEach(ctrl => {
      if (ctrl?.invalid) {
        valid = false;
        ctrl.markAsTouched();
      }
    });
    if (valid) {
      this.buildPreviewPlainText();
    }
  }
  
  private buildPreviewPlainText() {
    let currencySymbol: string = RewardRuleConstant.POINT;
    if (this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][0] === RewardRuleConstant.MONEY) {
      currencySymbol = this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][1];
    }
    let ispointBucket: boolean = currencySymbol === RewardRuleConstant.POINT ? true : false;
    let variableDisplayName:string=this.variableKeyValuesnew[this.varaibleConfig.dropdownControl?.value][0];
    let excludeName:any[]=this.variableKeyValuesnew[this.varaibleConfig.dropdownControl?.value][1];  
    if (this.showwxclude && this.excludeConfig.dropdownControl?.value != null && this.excludeConfig.dropdownControl?.value.length > 0) {
      const filterValues = this.excludeConfig.dropdownControl?.value.join(',');
      const filteredItems = excludeName.filter(item => filterValues.includes(item.name));
      excludeName = filteredItems.map(x => x.displayName);
    }
    if (this.applyAwardConfig.dropdownControl?.value === RewardRuleConstant.MULTIPLIED) {
      if (this.showwxclude && this.excludeConfig.dropdownControl?.value != null && this.excludeConfig.dropdownControl?.value.length > 0) {
        this.earningplaintext = `Player earns ${this.rewardruleHelper.getMultipltext(ispointBucket)} in the ${this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][2]} Bucket equal to 
                                  ${this.valueConfig.control?.value} ${this.rewardruleHelper.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} ${variableDisplayName}, excluding (${this.rewardruleHelper.formatWithAnd(excludeName.join(', '))})                                  
                                  ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at a reinvestment rate of '+this.reinvestmentRate.control?.value+'%'}${this.isPending ? ', ' + this.pendingHourConfig.control?.value + ' hours post rating.' : '.'}`;
      }
      else {
        if (this.varaibleConfig.dropdownControl?.value === RewardRuleConstant.TIMEPLAYEDVARIABLE) {
          this.earningplaintext = `Player earns ${this.rewardruleHelper.getMultipltext(ispointBucket)} in the ${this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][2]} Bucket equal to 
                                  ${this.valueConfig.control?.value} ${this.rewardruleHelper.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} ${variableDisplayName}
                                  ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at a reinvestment rate of '+this.reinvestmentRate.control?.value+'%'}${this.isPending ? ', ' + this.pendingHourConfig.control?.value + ' hours post rating.' : '.'}`;
        }
        else {
          this.earningplaintext = `Player earns ${this.rewardruleHelper.getMultipltext(ispointBucket)} in the ${this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][2]} Bucket equal to 
                                        ${this.valueConfig.control?.value} ${this.rewardruleHelper.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} ${variableDisplayName}                             
                                        ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at a reinvestment rate of '+this.reinvestmentRate.control?.value+'%'}${this.isPending ? ', ' + this.pendingHourConfig.control?.value + ' hours post rating.' : '.'}`;
        }
      }
    }
    else {
      if (this.showwxclude && this.excludeConfig.dropdownControl?.value != null && this.excludeConfig.dropdownControl?.value.length > 0) {
        this.earningplaintext = `Player earns ${this.getValueConfigText(this.valueConfig.control?.value)} in ${this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][2]} bucket on
                                    ${this.rewardruleHelper.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} ${this.variableValueConfig.prefixText}${this.variableValueConfig.control?.value}
                                    of ${ variableDisplayName}, excluding (${this.rewardruleHelper.formatWithAnd(excludeName.join(', '))}) 
                                    ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at reinvestment rate of '+this.reinvestmentRate.control?.value+'%'}${this.isPending ? ', ' + this.pendingHourConfig.control?.value + ' hours post rating.' : '.'}`;
      }

      else {
        if (this.varaibleConfig.dropdownControl?.value === RewardRuleConstant.TIMEPLAYEDVARIABLE) {
          this.earningplaintext = `Player earns ${this.getValueConfigText(this.valueConfig.control?.value)}
                                    in ${this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][2]} bucket on
                                    ${this.rewardruleHelper.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} 
                                    ${this.variableValueConfig.control?.value} minutes of
                                    ${variableDisplayName} ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at reinvestment rate of '+this.reinvestmentRate.control?.value+'%'}${this.isPending ? ', ' + this.pendingHourConfig.control?.value + ' hours post rating.' : '.'}`;
        }
        else {
          this.earningplaintext = `Player earns ${this.getValueConfigText(this.valueConfig.control?.value)} in ${this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][2]} bucket on
                                    ${this.rewardruleHelper.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} ${this.variableValueConfig.prefixText}${this.variableValueConfig.control?.value} 
                                    of ${variableDisplayName} 
                                    ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at reinvestment rate of '+this.reinvestmentRate.control?.value+'%'}${this.isPending ? ', ' + this.pendingHourConfig.control?.value + ' hours post rating.' : '.'}`;
        }
      }
    }
  }
  getValueConfigText(configValue: number,): string {
    let result: string = '';
    let currSymbol: string;
    let bucketWithCurrency = this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value];
    let isPointBucket = bucketWithCurrency[0] == RewardRuleConstant.MONEY ? false : true;
    if (bucketWithCurrency[0] === RewardRuleConstant.MONEY) {
      currSymbol = bucketWithCurrency[1];
    }
    else {
      currSymbol = RewardRuleConstant.POINT
    }
    result = isPointBucket ? configValue + ' ' + currSymbol+'(s)' : currSymbol + ' ' + configValue+' dollars(s)';
    return result;
  }

  isInvalid(value: any):boolean {
    return value==undefined || value==null || value=='';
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
  submitBucketEarning(iscancel: boolean, isback: boolean,isStepper:boolean|undefined) {
    try {
      let valid: boolean = true;
      if (this.bucketTypeConfig.dropdownControl?.invalid) {
        valid = false;
        this.bucketTypeConfig.dropdownControl?.markAsTouched();
      }
      if (this.valueConfig.control?.invalid) {
        valid = false;
        this.valueConfig.control?.markAsTouched();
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
      if (this.reinvestmentRate.control?.invalid) {
        valid = false;
        this.reinvestmentRate.control?.markAsTouched();
      }
      if (this.showcustomformula && (this.textareacontent == undefined || this.textareacontent === '' || this.textareacontent === null)) {
        valid = false;
        this.showcustomformulaerror = true;
      }
      else if (valid == true) {
        this.showLoader = true;
        var rewardRuleObj: RewardRule = {} as RewardRule;
        if (!this.rewardRuleService.isEditOrCopyModeEnable() && (this.rewardRuleData.reward == undefined || this.rewardRuleData.reward == null)) {
          rewardRuleObj = this.settingRewardRuleObj(rewardRuleObj, iscancel, isback);
          this.saveFinalBucketEarning(rewardRuleObj, iscancel, isback, isStepper);
        }
        else {
          const runAsync = async () => {
            let { ruleid, rulestatus }: { ruleid: number; rulestatus: string; } = this.getRuleIdAndStatus();
            let marketingMetaDataUrl: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;
            const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
            const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
              error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
                this.authService.signout() : null;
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
            this.rewardRuleData.criteria = this.editResponseData.criteria           

            rewardRuleObj = this.settingRewardRuleObj(rewardRuleObj, iscancel, isback);

            this.saveFinalBucketEarning(rewardRuleObj, iscancel, isback, isStepper);


          })
        }

      }
    } catch (error) {
      this.showLoader = false;
      (document.querySelector('#error-multiplier-snackbar-wrapper button') as HTMLElement).click();
    }
  }
  private getRuleIdAndStatus() {
    let ruleid: number;
    let ruleDetails: any;
    let rulestatus: string;

    if (this.rewardRuleData != undefined && this.rewardRuleData != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
      ruleid = this.rewardRuleData.ruleId;
      rulestatus = RewardRuleConstant.DRAFT;
    }
    else {
      ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromLocalStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]));
      ruleid = ruleDetails.ruleId;
      rulestatus = ruleDetails.ruleStatus;
    }
    return { ruleid, rulestatus };
  }

  private settingRewardRuleObj(rewardRuleObj: RewardRule, iscancel: boolean, isback: boolean) {
    rewardRuleObj = this.rewardRuleData;
    var bucketEarningData: Reward = {} as Reward;
    var bucketEarningReward: BucketEarningReward = {} as BucketEarningReward;
    bucketEarningReward.isBaseRule = this.isbaserule;
    bucketEarningReward.isPendingEarning = this.isPending;
    bucketEarningReward.customFormula = this.textareacontent;
    bucketEarningReward.pendingHours = this.pendingHourConfig.control?.value;

    bucketEarningReward.earningValue = this.valueConfig.control?.value;
    //?.replace(/,/g, '');
    bucketEarningReward.rewardApplicationMethod = this.applyAwardConfig.dropdownControl?.value;
    bucketEarningReward.variableName = this.varaibleConfig.dropdownControl?.value;
    if (this.showwxclude && this.excludeConfig.dropdownControl?.value != null && this.excludeConfig.dropdownControl?.value.length > 0)
      bucketEarningReward.excluding = this.excludeConfig.dropdownControl?.value.join(',');
    bucketEarningReward.variableValue = this.variableValueConfig.control?.value;
    bucketEarningReward.reinvestmentRate = this.reinvestmentRate.control?.value;
    bucketEarningReward.isCustomFormula = this.iscustomformula;
    if (!this.iscustomformula) {
      let currencySymbol: string = RewardRuleConstant.POINT;
      if (this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][0] === RewardRuleConstant.MONEY) {
        currencySymbol = this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][1];
      }
      let variableDisplayName: string = this.variableKeyValuesnew[this.varaibleConfig.dropdownControl?.value][0];
      let excludeName: any[] = this.variableKeyValuesnew[this.varaibleConfig.dropdownControl?.value][1];
      if (this.showwxclude && this.excludeConfig.dropdownControl?.value != null && this.excludeConfig.dropdownControl?.value.length > 0) {
        const filterValues = bucketEarningReward.excluding;
        const filteredItems = excludeName.filter(item => filterValues.includes(item.name));
        excludeName = filteredItems.map(x => x.displayName);
        bucketEarningReward.excludeDisplayNameList = excludeName;
      }
      bucketEarningReward.varibaleDisplayName = variableDisplayName;
      bucketEarningReward.currencySymbol = currencySymbol;
    }
    bucketEarningReward.accountName = this.bucketTypeConfig.dropdownControl?.value;
    bucketEarningData.bucketEarningReward = bucketEarningReward;
    rewardRuleObj.reward = bucketEarningData;
    rewardRuleObj.reward.rewardType =EnumRewardType.BucketEarning;

    if (this.rewardRuleService.isEditOrCopyModeEnable()) {
      rewardRuleObj.extensions = [
        { name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: this.editResponseData.ruleStatus },
        { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
        { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname },
      ];
    } else {
      rewardRuleObj.extensions = [
        { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
        { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname },
        { name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: RewardRuleConstant.DRAFT }
      ]
    }
    if (!iscancel && !isback) {
      let rewardRuleObjPreview = JSON.parse(JSON.stringify(rewardRuleObj));
      this.rewardRuleService.setTempData(rewardRuleObjPreview);
    }
    return rewardRuleObj;
  }

  private saveFinalBucketEarning(rewardRuleObj: RewardRule, iscancel: boolean, isback: boolean, isStepper: boolean | undefined) {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}`;
    this.rewardRuleService.putRewardRule(urlname, rewardRuleObj).pipe(
      catchError((error) => {
        return throwError(() => error);
      })
    ).subscribe({
      next: (res: RewardRuleResponse) => {
        this.showLoader = false;
        this.markPrestineAndUntouched();
        if (iscancel) {
          this.router.navigate(['/rewardrulelist']);
        }
        else if (isback) {
          this.rewardRuleChangeBucketEarningData = res?.result?.single[0]?.right;
          let backRouteDetails: any = { backCall: isback, rewardData: res?.result?.single[0]?.right, stepperClick: isStepper ? isStepper : undefined };
          this.backbucketearning.emit(backRouteDetails);
        }
        else {
          let earningResponse: any = res?.result?.single[0]?.right;
          if (this.bucketTypeConfig.dropdownControl?.value != undefined && this.bucketTypeConfig.dropdownControl?.value != null)
            earningResponse.reward.bucketEarningReward.accountName = this.bucketTypeConfig.dropdownControl?.value;
          this.savebucketearning.emit(earningResponse);
        }
      },
      error: (err: any) => {
        this.showLoader = false;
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

  backButtonEarning() {
    if ((this.bucketTypeConfig.dropdownControl?.dirty && this.bucketTypeConfig.dropdownControl?.touched) ||(this.valueConfig.control?.dirty && this.valueConfig.control?.touched)
       || (this.applyAwardConfig.dropdownControl?.dirty && this.applyAwardConfig.dropdownControl?.touched)
       || (this.varaibleConfig.dropdownControl?.dirty && this.varaibleConfig.dropdownControl?.touched) || (this.excludeConfig.dropdownControl?.dirty && this.excludeConfig.dropdownControl?.touched)
       || (this.variableValueConfig.control?.dirty && this.variableValueConfig.control?.touched)
    ) {
      (document.querySelector(this.backPopUp) as HTMLElement).click();
    }
    else {
      this.backbucketearning.emit({backCall:true});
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
    }
    else {
      this.enableAndApplyValidatorinControl();    
    }
  }
  validateDecimalInput(event: any,ctl:FormControl<any>|undefined): void {
    let input = event;
    const regex = /^\d*\.?\dd{0,4}$/; 
    if (input.length > 9) {
      input = input.slice(0, 9);
    }
    if (!regex.test(input)) {
      const match = input.match(/^(\d*)(\.?)(\d{0,4})/);
      if (match) {
        input = match[1] + match[2] + match[3];
      } else {
        input = '';
      }
    }
    var control: FormControl = ctl as FormControl; 
     control.setValue(input.replace(/,/g, ''), {
      emitEvent: false,
      emitModelToViewChange: false
    });
    control.updateValueAndValidity();
  }
  validateDecimalInputForReinvestment(event: any,ctl:FormControl<any>|undefined): void {
    let input = event;
    const regex = /^\d*\.?\dd{0,4}$/; 
    if (input.length > 8) {
      input = input.slice(0, 8);
    }

    if (input.length == 4 && !input.includes('.')) {
      input = input.slice(0, 3);
    }
    else if (!regex.test(input)) {
      const match = input.match(/^(\d*)(\.?)(\d{0,4})/);
      if (match) {
        input = match[1] + match[2] + match[3];
      } else {
        input = '';
      }
    }
    var control: FormControl = ctl as FormControl; 
     control.setValue(input, {
      emitEvent: false,
      emitModelToViewChange: false
    });
    control.updateValueAndValidity();
  }
  markPrestineAndUntouched() {
    this.bucketTypeConfig.dropdownControl?.markAsPristine();
    this.bucketTypeConfig.dropdownControl?.markAsUntouched();
    this.valueConfig.control?.markAsPristine();
    this.valueConfig.control?.markAsUntouched();
    this.applyAwardConfig.dropdownControl?.markAsPristine();
    this.applyAwardConfig.dropdownControl?.markAsUntouched();
    this.varaibleConfig.dropdownControl?.markAsPristine();
    this.varaibleConfig.dropdownControl?.markAsUntouched();
    this.excludeConfig.dropdownControl?.markAsPristine();
    this.excludeConfig.dropdownControl?.markAsUntouched();
    this.variableValueConfig.control?.markAsPristine();
    this.variableValueConfig.control?.markAsUntouched();
    if (this.isPending) {
      this.pendingHourConfig.control?.markAsPristine();
      this.pendingHourConfig.control?.markAsUntouched();
    }
    this.reinvestmentRate.control?.markAsPristine();
    this.reinvestmentRate.control?.markAsUntouched();
  }
  
  public async editModeProcessInBucketEarningForm() {
    try {
      let ruleid: number;
      let ruleDetails: any;
      let rulestatus: string;

      if (this.rewardRuleData != undefined && this.rewardRuleData != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
        ruleid = this.rewardRuleData.ruleId;
        rulestatus = RewardRuleConstant.DRAFT;
      }
      else {
        ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromLocalStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
        ruleid = ruleDetails.ruleId;
        rulestatus = ruleDetails.ruleStatus;
      }

      let marketingMetaDataUrl: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;
      const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
      const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
        error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
          this.authService.signout() : null;
      });

      if (getallResponse.result.single != undefined) {
        this.editResponseData = getallResponse.result.single;
        this.editResponseData.ruleStatus = rulestatus;
        if (this.editResponseData.reward != null && this.editResponseData.reward.rewardType === RewardRuleConstant.BUCKETEARNING) {
          this.editResponseData.reward.rewardType = EnumRewardType.BucketEarning;
        }
        if (this.editResponseData.criteria != undefined && this.editResponseData.criteria != null) {
          const ratingTypeId: any = this.editResponseData.criteria.ruleCriterias
            .find((cond: any) => cond.includes(RewardRuleConstant.RATINGTYPEIDCRITERIATEXT))
            ?.split('=')[1]
            ?.trim();

          await this.Initialize(ratingTypeId);

          let bucketEarningAward = this.editResponseData.reward.bucketEarningReward;
          if (bucketEarningAward != undefined && bucketEarningAward != null) {
            if (bucketEarningAward.isCustomFormula) {
              this.iscustomformula = true;
              this.showcustomformula = true;
              this.textareacontent = bucketEarningAward.customFormula;
              this.disbledPending = true;
              this.bucketTypeConfig.dropdownControl?.disable();
            }
            else {
              this.bucketTypeConfig.dropdownControl?.setValue(bucketEarningAward.accountName)
              this.valueConfig.control?.setValue(bucketEarningAward.earningValue)
              this.applyAwardConfig.dropdownControl?.setValue(bucketEarningAward.rewardApplicationMethod)
              this.varaibleConfig.dropdownControl?.setValue(bucketEarningAward.variableName)
              this.variableValueConfig.control?.setValue(bucketEarningAward.variableValue)
              this.reinvestmentRate.control?.setValue(bucketEarningAward.reinvestmentRate)

              if (bucketEarningAward.isPendingEarning) {
                this.pendingHourConfig.control?.setValue(bucketEarningAward.pendingHours)
                this.isPending = bucketEarningAward.isPendingEarning
              }
              this.showwxclude = false;
              if (this.editResponseData.reward.bucketEarningReward.excluding != null && this.editResponseData.reward.bucketEarningReward.excluding != undefined) {
                this.showwxclude = true;
                let d1: any[] = []
                this.editResponseData.reward.bucketEarningReward.excluding.split(',').forEach(x => {
                  d1.push(x.trim())
                })
                this.excludeConfig.dropdownControl?.setValue(d1)
              }
            }
            this.isbaserule = bucketEarningAward.isBaseRule;
          }
        }
      }

    } catch (error) {
    }
  }

  hasDirtyOrInvalidBucketEarningControls(): boolean {
    const checks = [
      this.bucketTypeConfig.dropdownControl,
      this.valueConfig.control,
      this.applyAwardConfig.dropdownControl,
      this.varaibleConfig.dropdownControl,
      this.variableValueConfig.control,
      this.isPending ? this.pendingHourConfig.control : null,      
      this.reinvestmentRate.control,
    ];

    if (checks.some(ctrl => ctrl?.dirty || ctrl?.invalid)) {
      return true;
    }
    if (this.showcustomformula && !this.textareacontent) {
      return true;
    } 

    return false;
  }

}
