export class Property {
  PropertyName: string;
  ParentPropertyName: string;
  PropertyDesc: string;
  Region: string
  CorpProp: string;
  CorpPropMsg: string;
  CalcTierPoints: string;
  CalcComps: string;
  CalcPoints: string;
  IncludeFreePlay: boolean;
  TimeZone: string;
  TimeZoneDiff: string;
  DayLightSavingEnabled:boolean;
  CompOnDAP: boolean;
  CompXchEnabled: boolean;
  CompXchContributeForeign: boolean;
  CompXchLevel: string;
  IsNonCasino: boolean;
  UniversalPromoMethod: string;
  OasisCasinoCode: string;
  S2sClientURL: string;
  ListenerServiceURL: string;
  ChildProperty: boolean;
  ZipCode: string;
  PropCode: string;
  IncludePromoPlayed: boolean;
  DiscretionaryCompsEnabled : boolean;
  correlationid?:string;
  ErrorMessage?:string;
  IsEdit?:boolean
}

export class Extension
{
  Name:string;
  Value:string;
}
