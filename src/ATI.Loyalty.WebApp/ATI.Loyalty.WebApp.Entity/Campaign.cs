using System;
using Entity;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class CampaignCodes
    {
        public long CampaignId { get; set; }
        public string CampaignCode { set; get; }
        public string CampaignName { set; get; }
        public long CampaignStatus { set; get; }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public long ProperityList { set; get; }
        public Campaign Campaign { set; get; }
        public List<CampaignBCOPackage> BCOPackages { get; set; }
    }
    public class OfferDetailsBySegment
    {
        public string OfferType { get; set; }
        public string OfferDescription { get; set; }
        public string AlternateDescription { get; set; }
        public DateTime LocalStartDateTime { get; set; }
        public DateTime LocalEndDateTime { get; set; }
        public string Rewards { get; set; }
        public long NoOffRedeemed { set; get; }
        public string Printable { set; get; }      
        public string Status { get; set; }
    }
    public class UpdatePlayerOfferStatus
    {
        public string PlayerId { get; set; }
        public long MasterOfferId { get; set; }
        public DateTime TranctionDate { get; set; }       
        public string OfferStatus { get; set; }
    }
 
    public class PlyersOfferByMasterOfferId
    {
        public string  PlayerId { get; set; }
        public string PlayerOfferBarCodeValue { get; set; }
        public string OfferCode { get; set; }
        public string OfferType { get; set; }
        public string OfferDescription { get; set; }
        public string Rewards { get; set; }
        public DateTime StartDateTime { set; get; }
        public DateTime EndDateTime { set; get; }
        public DateTime ExternallyViewableStartDateTime { set; get; }
        public DateTime ExternallyViewableStartDateEndDateTime { set; get; }
        public Decimal Amount { get; set; }
        public string Status { get; set; }
    }

    [Serializable]
    public class CampaignBCOPackage
    {
        public long PackageId { get; set; }
        public long CampaignId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Disclaimer { get; set; }
        public DateTime? StartDate { set; get; }
        public DateTime? EndDate { set; get; }
        public DateTime? DisplayStartDate { set; get; }
        public DateTime? DisplayEndDate { set; get; }
        public string FriendlyDate { get; set; }
        public string Mode { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool? Active { get; set; }
        public bool IsEnable { get; set; }
    }
}
