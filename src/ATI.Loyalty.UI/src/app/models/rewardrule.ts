import { IDropdownConfig } from "@aristocrat/components/atoms/dropdown";
import { BaseResponse, IndexedPage } from "./common";
import { IDatePickerConfig } from "@aristocrat/components/atoms/date-picker";
import { IInputFieldConfig } from "@aristocrat/components/atoms/input-field";


export type RewardRuleListResponse = BaseResponse<RewardRuleListResult>;
export type DynamicControlsResponse = BaseResponse<ControlsResult>;
export type Properties = BaseResponse<PropertiesResult>;
export type RewardRuleResponse = BaseResponse<RewardRuleResult>;
export type PreviewRewardRuleResponse = BaseResponse<PreviewRewardRuleResult>;

export interface RewardRuleListSearchFilter {
  ruleName: string;
  RewardRuleStatusNames: string[];
  startDate: string;
  endDate: string;
  isTopPaginationConfigRequired: boolean;
  rewardType: RewardType | null;
}
export interface RewardRuleListResult {
  modelType: string;
  single: RewardRuleListSingle[];
  indexedPage: IndexedPage;
}

export interface RewardRuleListSingle {
  state: string;
  right: RewardRuleListRight[];
  left: any;
}

export interface RewardRuleListRight {
  ruleId: number;
  ruleName: string;
  ruleStatus: string;
  rewardRuleStartDateTime: string;
  rewardRuleEndDateTime: string;
  properties: string[];
  propertyNames: string;
  state:string;
  label: string;
  isGroupAndRewardEarningRule: boolean;
}

export interface PropertiesResult {
  modelType: string;
  single: PropertySingle[];
  indexedPage: IndexedPage;
}

export interface PropertySingle {
  propertyProfile: PropertyProfile;
  propertyAddresses: any;
  propertyCapabilities: any;
  propertyDepartments: any;
  propertyJobCodes: any;
  propertyAccounts: any;
  propertyTags: any;
  propertyAttributes: any;
  propertyGeographics: any;
  propertyClubs: any;
  propertyGroups: any;
  propertyCompLocs: any;
  propertyCompItems: any;
  propertyCompPurposes: any;
  propertyAreas: any;
  propertyZones: any;
  propertySections: any;
  propertyGames: any;
  propertyThemes: any;
  propertyPaytables: any;
  propertyMultiGroups: any;
  propertyJunkets: any;
  propertyJunketReps: any;
  propertyPrograms: any;
  propertyChipSets: any;
  propertyShifts: any;
  propertyCeqs: any;
  propertyCalculations: any;
  extensions: Extension[];
}

export interface PropertyProfile {
  propertyName: string;
  foreignSupport: boolean;
  currencyCode: string;
  localeCode: string;
  timeZone: string;
  endOfDay: string;
  egmLocFormat: string;
  kioskLocFormat: string;
  cageLocFormat: string;
  tableLocFormat: string;
  signLocFormat: string;
  propertyType: string;
  brandId: string;
  brandName: string;
  brandOperator: string;
  openingDate: string;
  closingDate: string;
  startingTime: string;
  endingTime: string;
  size: number;
  sizeUom: string;
  occupancy: number;
  revenueClass: string;
  gpsLatitude: number;
  gpsLongitude: number;
  physWorldMktId: string;
  physCountryMktId: string;
  physStateProvMktId: string;
  physCityMktId: string;
  physDistrictMktId: string;
  logWorldMktId: string;
  logCountryMktId: string;
  logStateProvMktId: string;
  logCityMktId: string;
  logDistrictMktId: string;
  accountingId: string;
  webSite: string;
  photoLink: string;
  buildingLink: string;
  floorLink: string;
  governmentLink: string;
  ipSchemaLink: string;
  systemAccessLink: string;
  propertyActive: boolean;
  parentPropertyName: string;
  propertyDesc: string;
  region: string;
  corpProp: string;
  corpPropMsg: string;
  calcTierPoints: boolean;
  calcComps: boolean;
  calcPoints: boolean;
  includeFreePlay: boolean;
  timeZoneDiff: number;
  updatedBy: string;
  dayLightSavingEnabled: boolean;
  compOnDAP: boolean;
  compXchEnabled: boolean;
  discretionaryCompsEnabled: boolean;
  compXchContributeForeign: boolean;
  compXchLevel: string;
  isNonCasino: boolean;
  universalPromoMethod: string;
  oasisCasinoCode: string;
  s2sClientURL: string;
  listenerServiceURL: string;
  childProperty: boolean;
  zipCode: string;
  propCode: string;
  includePromoPlayed: boolean;
  extensions: any[];
}
export interface RewardRuleResult {
  modelType: string;
  single: RewardRuleSingle[];
  indexedPage: IndexedPage;
}

export interface RewardRuleSingle {
  state: string;
  right: RewardRule;
  left: any;
}

export interface RewardRule {
  ruleId: number;
  ruleName: string;
  properties: string[];
  rewardRuleStartDateTime: string;
  rewardRuleEndDateTime: string;
  activationSchedule: ActivationSchedule[];
  rewardRuleRestrictions: RewardRuleRestriction[];
  playerEligibility: PlayerEligibility;
  criteria: Criteria;
  reward: Reward;
  extensions: Extension[];
  ruleStatus:string;
  RewardType:string;
  isGroupAndRewardEarningRule: boolean;
}

export interface ActivationSchedule {
  day: string;
  startTime: string;
  endTime: string;
}

export interface RewardRuleRestriction {
  ruleBlackOutId: number;
  restrictionStartDateTime: string;
  restrictionEndDateTime: string;
}

export interface PlayerEligibility {
  meetsAllConditions: boolean;
  playerEligibilityCriterias: string[];
}

export interface Criteria {
  meetsAllConditions: boolean;
  ruleCriterias: string[];
}

export interface Reward {
  bucketEarningReward: BucketEarningReward;
  multiPlierReward: MultiPlierReward;
  periodicAward: PeriodicAward;
  rewardType:string;
}

export interface PeriodicAward {
  accountName: string;
  isBucketEarningFixed: boolean;
  amount: number;
  threshold: number;
  maxPeriodicAwardCountPerPromotion: number;
  maxPeriodicAwardCountPerDay: number;
}

export interface BucketEarningReward {
  isBaseRule: boolean;
  isPendingEarning: boolean;
  pendingHours: number;
  accountName: string;
  earningValue: number;
  rewardApplicationMethod: string;
  variableName: string;
  excluding:string;
  variableValue:number;
  reinvestmentRate:number;
  isCustomFormula:boolean;
  customFormula: string;
  currencySymbol:string;
  varibaleDisplayName:string;
  excludeDisplayNameList:string[]
}

export interface MultiPlierReward {
  multiplier: number;
  maxBaseEarning: number;
  baseAccountName: string;
  targetAccountName: string;
  defineForEachTier: boolean;
  tierMultiplierDefinitionsValue: TierMultiplierDefinitionsValue[];
  baseAccountDisplayName?:string;
  targetAccountDisplayName?:string;
}

export interface TierMultiplierDefinitionsValue {
  tierName: string;
  maxEarning: number;
}



export interface ControlsResult {
  modelType: string
  single: ControlsSingle[]
  indexedPage: any
}
export interface ControlsSingle {
  category: string
  categoryDetails: CategoryDetail[]
}

export interface CategoryDetail {
  name: string
  displayName: string
  controlType: string
  datatype?: string
  controlSortOrder: string
  dataValue?: DataValue[]
  dataValueCustom: any[] | null
  dropdownConfig: IDropdownConfig
  inputConfig: IInputFieldConfig
  dtConfig: IDatePickerConfig
  isChecked: boolean
}

export interface DataValue {
  UniqueID: string
  Value: string
  StartDate?: string
  EndDate?: string
  Active?: string
  PropertyIDs?: string
  CorpProps?: string
}
export interface EnrollmentOtherConfigurationResponse {
  CorrelationId: string
  IsSuccess: boolean
  ModelType: string
  Result: EnrollmentOtherConfiguration[]
}

export interface EnrollmentOtherConfiguration {
  EnrollmentOtherCriteriaID: number
  EnableContactPreference: boolean
  EnablePrintCard: boolean
  PromptDefault: boolean
  DefaultCount: number
  PromptUserDefined: boolean
  DisplaySSN: boolean
  EnableDuplicateCheck: boolean
  DisablePOBox: boolean
  DefaultEnrollmentCountry: any
  EnableTempAddress: boolean
  MinEnrollmentAge: number
  ExceptionCount: number
  POBox: string
  CreatedBy: string
  DefaultOptIn: boolean
  MaxActiveCards: number
  MaxActiveCardsNoLimit: boolean
  MenuId: number
  UserId: number
  enrollmentException: EnrollmentException[]
  IsConfigUI: boolean
  Extensions: any[]
}

export interface EnrollmentException {
  EnrollmentExceptionID: number
  PropertyID: number
  CorpProp: string
  Age: number
  Active: boolean
  CreatedBy: string
  Extensions: any[]
}
export interface RewardRuleStatus {
  ruleStatus: RuleStatus[]
  extensions: Extension[]
}

export interface RuleStatus {
  ruleid: number
  RewardRuleStatus: string
}

export interface Extension {
  name: string
  type: string
  value: string
}
export interface PreviewRewardRuleResult {
  modelType: string
  single: PreviewRewardRuleSingle
  indexedPage: any
}
export interface PreviewRewardRuleSingle {
  overviewSchedule: OverviewScheduleModel;
  meetAnyPreAction: boolean;
  playerEligibilities: PlayerEligibilityModel[];
  meetAnyRuleFormula: boolean;
  criterias: RuleCriteriaModel[];
  reward: RewardModel;
  isGroupAndRewardEarningRule: boolean;
}

export interface OverviewScheduleModel {
  ruleName: string;
  schedule: string;
  properties: string;
  activeOnDays: string;
  dayWiseSchedules: DayWiseSchedule[];
  restrictionPeriods: RestrictionPeriod[];
}

export interface RestrictionPeriod {
  startDateTime: string;
  endDateTime: string;
}

export interface DayWiseSchedule {
  day: string;
  startTime: string;
  endTime: string;
}

export interface PlayerEligibilityModel {
  eligibilityName: string;
  eligibilityValue: string;
}

export interface RuleCriteriaModel {
  criteriaComponentName: string;
  criteria: CriteriaModel[];
}

export interface RewardModel {
  rewardType: string;
  bucketEarning: BucketEarningReward;
  periodicAward: PeriodicAward;
  multiplier: MultiplierModel;
}

export interface MultiplierModel {
  multiplierPlainText: string;
  multiplierTierEarning: MultiplierTierEarningModel[];
}

export interface MultiplierTierEarningModel {
  tierName: string;
  maxEarning: string;
}
export interface CriteriaModel {
  criteriaName: string;
  criteriaValue: string;
}
export enum RewardType {
  Unknown = 'Unknown',
  BucketEarning = 'BucketEarning',
  PeriodicAward = 'PeriodicAward',
  Multiplier = 'Multiplier'
}
