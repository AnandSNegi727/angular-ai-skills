export class Configuretierrequest {
    ClubId:number;
    ClubActive:boolean;
    ClubName:string;
    ClubThreshold?:number;
    PropertyClubConfig:PropertyClubConfiguration;
    CreatedUpdatedBy:string;
    Extensions:any[]=[];
    UniqueIdentifier:string;
}
export class PropertyClubConfiguration
{
    InvitationOnly:boolean;
    Visible:boolean;
    SortOrder:number;
    AutoPromote:boolean;
    AutoDemote:boolean;
    DisplayExpiration:boolean;
    PrintExpirationDate:boolean;
    ATITierID:number;
    SecondarySystemCardLevel:string;
    SecondarySystemTierLevel:string;
    Extensions:any[]=[];
}