export interface GroupResponse {
  CorrelationId: string
  IsSuccess: boolean
  ModelType: string
  Result: Group
}

export interface Group {
  GroupMasterID: number
  GroupName: string
  GroupTypeName: any
  GroupTypeID: string
  StartDate: string
  EndDate: string
  Active: boolean
  GroupAddress: GroupAddress
  GroupAttributesJson: string
  GroupProperties: number[]
  GroupHosts: any[]
  UserID: any
  MenuID: any
  ContactName: any
  GroupAttribute: GroupAttribute
  CreatedBy: any
  CreatedDTO: any
  UpdatedBy: any
  UpdatedDTO: any
  InterfaceID: number
  IsGroupAdded: any
  CorpProps: any
  GroupExpired: any
}

export interface GroupAddress {
  Address1: any
  Address2: any
  Address3: any
  ZipCode: any
  CityCodeID: any
  StateCodeID: any
  CountryCodeID: any
}

export interface GroupAttribute {
  Website: any
  Note: any
  Description: string
  Status: any
}
