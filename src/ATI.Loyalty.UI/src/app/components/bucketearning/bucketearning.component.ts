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
   originalVariableData: any[];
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
    list: [], 
    
    showSearchInput:true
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
    list: [],
  }
  valueConfig: IInputFieldConfig = {
    id: "inputField",
    size: "small",
    disabled: false,
    showError: false,
    prefixText: "$",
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
  ratingTypeKeyValues: { [key: string]: any } = {};
  bucketwithCurrencyKeyValues: { [key: string]: [string, string] } = {};
  variableKeyValues: { [key: string]: any } = {};
  variableKeyValuesnew: { [key: string]: [string, any[]] } = {};

  constructor(private rewardRuleService: RewardruleService, private externalService: ExternalService,
    private router: Router, public authService: AuthService) {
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
        const ratingTypeId = rewardRuleChangeData.currentValue.criteria.ruleCriterias
          .find((cond: any) => cond.includes('@RatingTypeID'))
          ?.split('=')[1]
          ?.trim();
        this.Initialize((ratingTypeId == undefined || ratingTypeId == null || ratingTypeId == '') ? 0 : ratingTypeId);
      }
    }
  }
  ngOnInit() {
    if (this.rewardRuleChangeBucketEarningData != undefined && this.rewardRuleChangeBucketEarningData != null) {
      this.Initialize();
    }
  }
  @HostListener('window:resize')
  onResize() {    
    this.paddingLeft = window.innerWidth > 1300 ? '0px' :this.applyAwardConfig.dropdownControl?.value === 'Multiplied' ? '0px' : this.showvariablevalue && !this.showwxclude?'0px': '17px';     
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
  private Initialize(ratingtypeid: number = 0) {
    let ratingTypeNameFromCriteria: string = ''
    this.showLoader = true;
    this.enableAndApplyValidatorinControl();
    let marketingMetaDataUrl: string = `${environment.web_marketingapi_url}metadata?user=${environment.loggedinusername}&domain=${environment.domainname}&$search=BucketView`;
    this.externalService.GetAllData(marketingMetaDataUrl).subscribe({
      next: (response: any) => {
        let getallResponse = response;
        this.bucketwithCurrencyKeyValues = {};
        if (getallResponse.result.single != undefined) {
          if (this.bucketTypeConfig.list?.length === 0) {
            getallResponse.result.single.baseBucketViewList.forEach((element: any) => {
              this.bucketTypeConfig.list?.push({ label: element.bucketViewDisplayName, value: element.accountName });
              this.bucketwithCurrencyKeyValues[element.accountName] = [element.accountType, element.currencySymbol];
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
    let ratingTypeUrl: string = `${environment.web_backendeapi_url}MetaData/GetAllRatingTypes`
    this.externalService.GetAllData(ratingTypeUrl).subscribe({
      next: (response: any) => {
        let getallResponse = response;
        this.variableKeyValues = {};
        this.variableKeyValuesnew = {};
        if (getallResponse.Result != undefined) {
          let result: any[] = getallResponse.Result;
          let ratingDetails: any = result.find(element => element.RatingTypeID === Number(ratingtypeid))
          ratingTypeNameFromCriteria = ratingDetails.RatingTypeName;
          let ratingAttributeUrl: string = `${environment.web_marketingapi_url}rewardrule/ratingattributes/${ratingTypeNameFromCriteria}`
          this.externalService.GetAllData(ratingAttributeUrl).subscribe({
            next: (response: any) => {
              let getallResponse = response;
              if (getallResponse.result.single != undefined) {
                let ratingAttributeDetails: any[] = getallResponse.result.single.ratingAttributes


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
            },
            error: (err: any) => {
              this.showLoader = false;
              if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
                this.authService.signout();
              }
            }
          });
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
  private enableAndApplyValidatorinControl() {
    this.reinvestmentRate.control?.setValidators([Validators.pattern(/^\d+(\.\d+)?$/)]);
    this.reinvestmentRate.control?.updateValueAndValidity();
    this.bucketTypeConfig?.dropdownControl?.setValidators([Validators.required]);
    this.bucketTypeConfig?.dropdownControl?.enable();
    this.bucketTypeConfig?.dropdownControl?.updateValueAndValidity();
    this.bucketTypeConfig?.dropdownControl?.valueChanges.subscribe((value: any) => {
      if (value) {
        this.showApplyandValue = true;
        this.valueConfig?.control?.setValidators([Validators.required]);
        this.valueConfig?.control?.reset();
        this.valueConfig?.control?.updateValueAndValidity();
         if (this.bucketwithCurrencyKeyValues[value][0] === RewardRuleConstant.MONEY) {
          this.valueConfig.prefixText = this.bucketwithCurrencyKeyValues[value][1];
        }
        else {
          this.valueConfig.prefixText = undefined;
        }
        this.applyAwardConfig?.dropdownControl?.setValidators([Validators.required]);
        this.applyAwardConfig?.dropdownControl?.reset();
        this.applyAwardConfig?.dropdownControl?.updateValueAndValidity();   
        
        this.varaibleConfig?.dropdownControl?.setValidators([Validators.required]);
        this.varaibleConfig?.dropdownControl?.reset();
        this.varaibleConfig?.dropdownControl?.updateValueAndValidity();   

        this.variableValueConfig.control?.reset();
        this.variableValueConfig.control?.updateValueAndValidity();

        if (this.showwxclude) {
          this.excludeConfig.dropdownControl?.reset();
          this.excludeConfig.dropdownControl?.updateValueAndValidity();
        }

        this.reinvestmentRate.control?.reset();
        this.reinvestmentRate.control?.updateValueAndValidity();
        this.earningplaintext='';
      }     
    });  

    this.applyAwardConfig?.dropdownControl?.valueChanges.subscribe((value: any) => {
      if (value) {
        this.varaibleConfig.dropdownControl?.clearValidators();
        this.varaibleConfig.dropdownControl?.setValidators([Validators.required]);
        this.varaibleConfig?.dropdownControl?.reset();
        this.varaibleConfig?.dropdownControl?.updateValueAndValidity();
        this.showwxclude = false;
        this.excludeConfig.dropdownControl?.clearValidators();
        this.excludeConfig.dropdownControl?.reset();
        this.excludeConfig.dropdownControl?.updateValueAndValidity();
        this.variableValueConfig.control?.clearValidators();
        this.showvaraibleother = true;
        this.reinvestmentRate.control?.reset();
        this.reinvestmentRate.control?.updateValueAndValidity();
        this.previewClickAlignment();
        if (value === RewardRuleConstant.ONEVERY) {          
          this.showvariablevalue = true;
          this.variableValueConfig.control?.setValidators([Validators.required]);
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
        if (exclusionList.length > 0) {
          exclusionList.forEach((element: any) => {
            this.excludeConfig.list?.push({ label: element.displayName, value: element.name });
          });
          this.showwxclude = true;
          this.excludeConfig.dropdownControl?.setValidators([Validators.required]);
          this.excludeConfig.dropdownControl?.reset();
          this.excludeConfig.dropdownControl?.updateValueAndValidity();                
        }
        else {
          this.showwxclude = false;
          this.excludeConfig.dropdownControl?.clearValidators();
          this.excludeConfig.dropdownControl?.reset();
          this.excludeConfig.dropdownControl?.updateValueAndValidity();
        }
        this.paddingLeft = window.innerWidth > 1300 ? '0px' :this.applyAwardConfig.dropdownControl?.value === 'Multiplied' ? '0px' : this.showvariablevalue && !this.showwxclude?'0px': '17px';   
        this.previewClickAlignment();
        
      }
      if (value && value != '@TimePlayed') {
        this.variableValueConfig.prefixText = "$";
        if (this.applyAwardConfig?.dropdownControl?.value === RewardRuleConstant.MULTIPLIED) {
          this.showvariablevalue = false;
          this.variableValueConfig.control?.clearValidators();
          this.variableValueConfig.control?.updateValueAndValidity();
        }
      }
      else if (value && value == '@TimePlayed') {
        this.variableValueConfig.prefixText = "Min";
        if (this.applyAwardConfig?.dropdownControl?.value == RewardRuleConstant.ONEVERY) {
          this.showvariablevalue = true;
          this.variableValueConfig.control?.setValidators([Validators.required]);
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
    this.reinvestmentRate.control?.valueChanges.subscribe((value: any) => { 
      this.earningplaintext='';
    });
  }
  private previewClickAlignment() {
    this.paddingNew = '18px 10px 10px 1px';
    this.margintop = '33px';
    if (this.applyAwardConfig?.dropdownControl?.value === 'Multiplied' && this.varaibleConfig.dropdownControl?.value === '@TotalAmountSpent') {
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
    this.showApplyandValue=false;
    this.showvariablevalue=false;
    this.showvaraibleother=false;
    this.showwxclude=false;
    this.textareacontent='';
  }
  baseRuleClick($event: boolean) {
    this.isbaserule = $event;
  }
  pendingEarningClick($event: boolean) {
    this.isPending = $event; 
    this.pendingHourConfig.control?.reset();  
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
    if (this.valueConfig.control?.invalid) {
      valid = false;
      this.valueConfig.control?.markAsTouched();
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
   
    if (valid) {
      this.buildPreviewPlainText();
    }
  }
  
  private buildPreviewPlainText() {
    let currencySymbol: string = 'point';
    if (this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][0] === RewardRuleConstant.MONEY) {
      currencySymbol = ''
    }

    let variableDisplayName:string=this.variableKeyValuesnew[this.varaibleConfig.dropdownControl?.value][0];
    let excludeName:any[]=this.variableKeyValuesnew[this.varaibleConfig.dropdownControl?.value][1];
    excludeName=excludeName.map(x=>x.displayName);  

    if (this.applyAwardConfig.dropdownControl?.value === RewardRuleConstant.MULTIPLIED) {
      if (this.showwxclude) {
        this.earningplaintext = `Player earns ${this.bucketTypeConfig.dropdownControl?.value} equal to 
                                  ${variableDisplayName} excluding ${excludeName.join(', ')} ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} by ${this.valueConfig.control?.value}
                                ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at '+this.reinvestmentRate.control?.value+'% reinvestment rate'}${this.isPending ? ' after ' + this.pendingHourConfig.control?.value + ' hours of rating.' : '.'}`;
      }
      else {
        if (this.varaibleConfig.dropdownControl?.value === '@TimePlayed') {
           this.earningplaintext = `Player earns ${this.bucketTypeConfig.dropdownControl?.value} equal to 
                                  ${variableDisplayName} ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} by ${this.valueConfig.control?.value}
                                ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at '+this.reinvestmentRate.control?.value+'% reinvestment rate'}${this.isPending ? ' after ' + this.pendingHourConfig.control?.value + ' hours of rating.' : '.'}`;
        }
        else {
               this.earningplaintext = `Player earns ${this.bucketTypeConfig.dropdownControl?.value} equal to 
                                  ${variableDisplayName} ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} by ${this.valueConfig.control?.value}                            
                                  ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at '+this.reinvestmentRate.control?.value+'% reinvestment rate'}${this.isPending ? ' after ' + this.pendingHourConfig.control?.value + ' hours of rating.' : '.'}`;
        }
      }

    }
    else {
      if (this.showwxclude) {
        this.earningplaintext = `Player earns ${this.valueConfig.control?.value} ${currencySymbol} ${this.bucketTypeConfig.dropdownControl?.value} on
                                    ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} ${this.variableValueConfig.prefixText}${this.variableValueConfig.control?.value}
                                    of ${ variableDisplayName} excluding ${excludeName.join(', ')} 
                                    ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at '+this.reinvestmentRate.control?.value+'% reinvestment rate'}${this.isPending ? ' after ' + this.pendingHourConfig.control?.value + ' hours of rating.' : '.'}`;
      }

      else {
        if (this.varaibleConfig.dropdownControl?.value === '@TimePlayed') {

          this.earningplaintext = `Player earns ${this.valueConfig.control?.value} ${currencySymbol}
                                    in ${this.bucketTypeConfig.dropdownControl?.value} on
                                    ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} 
                                    ${this.variableValueConfig.control?.value} minutes of
                                    time played ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at '+this.reinvestmentRate.control?.value+'% reinvestment rate'}${this.isPending ? ' after ' + this.pendingHourConfig.control?.value + ' hours of rating.' : '.'}`;
        }
        else {
          this.earningplaintext = `Player earns ${this.valueConfig.control?.value} ${currencySymbol} ${this.bucketTypeConfig.dropdownControl?.value} on
                                    ${this.GetApplyText(this.applyAwardConfig.dropdownControl?.value)} ${this.variableValueConfig.prefixText}${this.variableValueConfig.control?.value} 
                                    of ${variableDisplayName} 
                                    ${this.isInvalid(this.reinvestmentRate.control?.value)?'': 'at '+this.reinvestmentRate.control?.value+'% reinvestment rate'}${this.isPending ? ' after ' + this.pendingHourConfig.control?.value + ' hours of rating.' : '.'}`;
        }

      }
    }
  }
  isInvalid(value: any):boolean {
    return value==undefined || value==null || value=='';
  }
  GetApplyText(value: any): string {
    let result: any = value;
    switch (value) {
      case RewardRuleConstant.ONEVERY:
        result = 'every'
        break;
      case RewardRuleConstant.MULTIPLIED:
        result = 'multiplied'
        break;
      default:
        break;
    }
    return result;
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
  submitBucketEarning(iscancel: boolean, isback: boolean) {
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
      let currencySymbol: string = 'point';
      if (this.bucketwithCurrencyKeyValues[this.bucketTypeConfig.dropdownControl?.value][0] === RewardRuleConstant.MONEY) {
        currencySymbol = ''
      }
      let variableDisplayName: string = this.variableKeyValuesnew[this.varaibleConfig.dropdownControl?.value][0];
      let excludeName: any[] = this.variableKeyValuesnew[this.varaibleConfig.dropdownControl?.value][1];
      excludeName = excludeName.map(x => x.displayName);
      bucketEarningReward.varibaleDisplayName = variableDisplayName
      bucketEarningReward.currencySymbol = currencySymbol;
      bucketEarningReward.excludeDisplayNameList = excludeName;

      bucketEarningData.bucketEarningReward = bucketEarningReward;
      rewardRuleObj.reward = bucketEarningData;
      
      this.rewardRuleService.setTempData(rewardRuleObj);
      let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}`;
      this.rewardRuleService.putRewardRule(urlname, rewardRuleObj).pipe(
        catchError((error) => {
          return throwError(() => error);
        })
      ).subscribe({
        next: (res: RewardRuleResponse) => {
          this.showLoader = false;
          this.markPrestineAndUntouched();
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
  backButtonEarning() {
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
      this.enableAndApplyValidatorinControl();
      this.customFormulaTextConfig.control?.clearValidators();
      this.customFormulaTextConfig.control?.reset();
      this.customFormulaTextConfig.control?.updateValueAndValidity();
    }
  }
  validateDecimalInput(event: any,ctl:FormControl<any>|undefined): void {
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
  }
}
