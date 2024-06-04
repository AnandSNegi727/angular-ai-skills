export class ConfigureTierBonusRequest {
    AccountName:string;
    Bonus:number;
    TierId:number;
    TierBonusID:number;
    IsNoExpiration:boolean;
    GamingDays:number;
    TierName:string;
    Extensions:any[]=[];
    PropertyCode:string;
    BucketViewDisplayName:string;    
}
