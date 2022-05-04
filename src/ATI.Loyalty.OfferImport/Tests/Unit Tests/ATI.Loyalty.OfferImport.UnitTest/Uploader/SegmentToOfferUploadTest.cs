using Microsoft.VisualStudio.TestTools.UnitTesting;
using ATI.Loyalty.OfferImport.Entities;
using ATI.Loyalty.OfferImport.Logging;
using ATI.Loyalty.OfferImport.Uploader;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;

namespace ATI.Loyalty.OfferImport.UnitTest.Uploader
{
    [TestClass]
    public class SegmentToOfferUploadTest
    {
        private SegmentToOfferUploader _segmentToOfferUploader = null;
        // Segment
        private string SegmentName = "Segment Name";
        private string AssociatedCampaign = "Associated Campaign #";

        //Campaign
        private string CampaignNo = "Campaign #";
        private string CampaignName = "Campaign Name";
        private string CampaignCode = "Campaign Code";
        private string Status = "New";
        private string ProgramType = "Program Type";
        private string ProgramSubtype = "Program Subtype";
        private string Visible_Before_Days = "Visible Before Days";
        private string ReminderType = "Reminder Type";
        private string Distribution_Channel = "Distribution Channel";
        private string Budget_Allocated = "Budget Allocated";
        private string Estimated_Revenue = "Estimated Revenue";
        private string Overhead_Per_Day = "Overhead Per Day";
        private string Print_Per_Piece = "Print Per Piece";
        private string Postage_Per_Piece = "Postage Per Piece";
        private string Gaming_Tax_Rate = "Gaming Tax Rate";
        private string Miscellaneous_Costs = "Miscellaneous Costs";
        private string Notes = "Notes";
        private string Start_Date = "Start Date";
        private string End_Time = "End Time";

        // Segment To Offer 
        private const string ASSOCIATED_OFFER = "Associated Offers";

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _segmentToOfferUploader = new SegmentToOfferUploader();
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _segmentToOfferUploader = null;
        }
        #endregion

        #region Test Method
        [TestMethod]
        public void Execute_Check_SegmentToOffer_ClubbedError()
        {
            // Arrange
            App.SheetDataSet = GetOfferUpload_InValidData();
            LoggingManager.WriteToDefaultLog = (object value, TraceEventType severity) => { };
            App.UploadErrorList = new List<UploadError>();
            //Act
            _segmentToOfferUploader.ValidateUpload(App.SheetDataSet.Tables["SegmentToOffer"]);

            // Assert
            Assert.AreEqual(1, App.UploadErrorList.Count);


        }

        [TestMethod]
        public void Execute_Check_SegmentToOffer_ValidData()
        {
            // Arrange
            App.SheetDataSet = GetOfferUpload_ValidData();
            LoggingManager.WriteToDefaultLog = (object value, TraceEventType severity) => { };
            App.UploadErrorList = new List<UploadError>();
            //Act
            _segmentToOfferUploader.ValidateUpload(App.SheetDataSet.Tables["SegmentToOffer"]);

            // Assert
            Assert.AreEqual(0, App.UploadErrorList.Count);


        }
        #endregion

        private DataSet GetOfferUpload_InValidData()
        {
            DataSet dsOfferUpload = new DataSet();
            DataTable dtCampaign = GetMasterCampaign(new Campaign() { CampaignID = 1, CampaignName = "Test1", CampaignCode = "ABCDEF91", BudgetAllocated = 100, DistributionChannel = "Test", EstimatedRevenue = 120, MiscellaneousCosts = 140, CampaignStatus = "New", Notes = "Test", OverheadPerDay = 50, GamingTaxRate = 20, PostagePerPiece = 30, PrintPerPiece = 5, ProgramType = "Type1", ProgramSubType = "Sub Type 1", CampaignStartDate = Convert.ToDateTime("1/3/2022"), CampaignEndDate = Convert.ToDateTime("12/30/2122"), CreatedBy = "UT User", VisibleBeforeDays = 10, ReminderType = "Test" });
            DataTable dtSegment = GetMasterSegment(new Segments() { SegmentName = "SEG1", AssociatedCampaign = "1" });
            DataTable dtOffer = GetOfferMasterData(new OffersMaster(), false);
            List<SegmentOffer> lstSegmentOffer = new List<SegmentOffer>();

            SegmentOffer segmnentOffer1 = new SegmentOffer { Segment = "SEG1", AssociatedOffers = "1" };
            SegmentOffer segmnentOffer2 = new SegmentOffer { Segment = "SEG1", AssociatedOffers = "2" };
            SegmentOffer segmnentOffer3 = new SegmentOffer { Segment = "SEG1", AssociatedOffers = "3" };

            lstSegmentOffer.Add(segmnentOffer1);
            lstSegmentOffer.Add(segmnentOffer2);
            lstSegmentOffer.Add(segmnentOffer3);

            DataTable dtSegmentOffer = GetSegmentToOfferMaster(lstSegmentOffer);
            dsOfferUpload.Tables.Add(dtCampaign);
            dsOfferUpload.Tables.Add(dtSegment);
            dsOfferUpload.Tables.Add(dtOffer);
            dsOfferUpload.Tables.Add(dtSegmentOffer);
            return dsOfferUpload;
        }

        private DataSet GetOfferUpload_ValidData()
        {
            DataSet dsOfferUpload = new DataSet();
            DataTable dtCampaign = GetMasterCampaign(new Campaign() { CampaignID = 1, CampaignName = "Test1", CampaignCode = "ABCDEF91", BudgetAllocated = 100, DistributionChannel = "Test", EstimatedRevenue = 120, MiscellaneousCosts = 140, CampaignStatus = "New", Notes = "Test", OverheadPerDay = 50, GamingTaxRate = 20, PostagePerPiece = 30, PrintPerPiece = 5, ProgramType = "Type1", ProgramSubType = "Sub Type 1", CampaignStartDate = Convert.ToDateTime("1/3/2022"), CampaignEndDate = Convert.ToDateTime("12/30/2122"), CreatedBy = "UT User", VisibleBeforeDays = 10, ReminderType = "Test" });
            DataTable dtSegment = GetMasterSegment(new Segments() { SegmentName = "SEG1", AssociatedCampaign = "1" });
            DataTable dtOffer = GetOfferMasterData(new OffersMaster(), true);
            List<SegmentOffer> lstSegmentOffer = new List<SegmentOffer>();

            SegmentOffer segmnentOffer1 = new SegmentOffer { Segment = "SEG1", AssociatedOffers = "1" };
            SegmentOffer segmnentOffer2 = new SegmentOffer { Segment = "SEG1", AssociatedOffers = "2" };
            SegmentOffer segmnentOffer3 = new SegmentOffer { Segment = "SEG1", AssociatedOffers = "3" };

            lstSegmentOffer.Add(segmnentOffer1);
            lstSegmentOffer.Add(segmnentOffer2);
            lstSegmentOffer.Add(segmnentOffer3);

            DataTable dtSegmentOffer = GetSegmentToOfferMaster(lstSegmentOffer);
            dsOfferUpload.Tables.Add(dtCampaign);
            dsOfferUpload.Tables.Add(dtSegment);
            dsOfferUpload.Tables.Add(dtOffer);
            dsOfferUpload.Tables.Add(dtSegmentOffer);
            return dsOfferUpload;
        }



        #region Segment To Offer Data
        private DataTable GetSegmentToOfferMaster(List<SegmentOffer> segmentOffer)
        {
            DataTable dtSegmentToOffer = new DataTable("SegmentToOffer");
            dtSegmentToOffer.Columns.Add(SegmentName, typeof(string));
            dtSegmentToOffer.Columns.Add(ASSOCIATED_OFFER, typeof(double));
            foreach (var segment in segmentOffer)
            {
                DataRow dr = dtSegmentToOffer.NewRow();
                dr[SegmentName] = segment.Segment;
                dr[ASSOCIATED_OFFER] = segment.AssociatedOffers;
                dtSegmentToOffer.Rows.Add(dr);
            }
            return dtSegmentToOffer;
        }

        private DataTable GetMasterSegment(Segments segments)
        {
            DataTable dtMasterSegment = new DataTable("Segment");
            dtMasterSegment.Columns.Add(new DataColumn(SegmentName, typeof(string)));
            dtMasterSegment.Columns.Add(new DataColumn(AssociatedCampaign, typeof(string)));
            DataRow dr = dtMasterSegment.NewRow();
            dr[SegmentName] = segments.SegmentName;
            dr[AssociatedCampaign] = segments.AssociatedCampaign;
            dtMasterSegment.Rows.Add(dr);
            return dtMasterSegment;
        }

        private DataTable GetMasterCampaign(Campaign campaign)
        {
            DataTable dtMasterCampaign = new DataTable("Campaigns");

            dtMasterCampaign.Columns.Add(new DataColumn(CampaignNo, typeof(string)));
            dtMasterCampaign.Columns.Add(new DataColumn(CampaignName, typeof(string)));
            dtMasterCampaign.Columns.Add(new DataColumn(CampaignCode, typeof(string)));
            dtMasterCampaign.Columns.Add(new DataColumn(Status, typeof(string)));
            dtMasterCampaign.Columns.Add(new DataColumn(ProgramType, typeof(string)));
            dtMasterCampaign.Columns.Add(new DataColumn(ProgramSubtype, typeof(string)));
            dtMasterCampaign.Columns.Add(new DataColumn(Visible_Before_Days, typeof(long)));
            dtMasterCampaign.Columns.Add(new DataColumn(ReminderType, typeof(string)));
            dtMasterCampaign.Columns.Add(new DataColumn(Distribution_Channel, typeof(string)));
            dtMasterCampaign.Columns.Add(new DataColumn(Budget_Allocated, typeof(double)));
            dtMasterCampaign.Columns.Add(new DataColumn(Estimated_Revenue, typeof(double)));
            dtMasterCampaign.Columns.Add(new DataColumn(Overhead_Per_Day, typeof(double)));
            dtMasterCampaign.Columns.Add(new DataColumn(Print_Per_Piece, typeof(double)));
            dtMasterCampaign.Columns.Add(new DataColumn(Postage_Per_Piece, typeof(double)));
            dtMasterCampaign.Columns.Add(new DataColumn(Gaming_Tax_Rate, typeof(double)));
            dtMasterCampaign.Columns.Add(new DataColumn(Miscellaneous_Costs, typeof(double)));
            dtMasterCampaign.Columns.Add(new DataColumn(Notes, typeof(string)));
            dtMasterCampaign.Columns.Add(new DataColumn(Start_Date, typeof(DateTime)));
            dtMasterCampaign.Columns.Add(new DataColumn(End_Time, typeof(DateTime)));

            DataRow dr = dtMasterCampaign.NewRow();
            dr[CampaignNo] = campaign.CampaignID;
            dr[CampaignName] = campaign.CampaignName;
            dr[CampaignCode] = campaign.CampaignCode;
            dr[Status] = campaign.CampaignStatus;
            dr[ProgramType] = campaign.ProgramType;
            dr[ProgramSubtype] = campaign.ProgramSubType;
            dr[Visible_Before_Days] = campaign.VisibleBeforeDays;
            dr[ReminderType] = campaign.ReminderType;
            dr[Distribution_Channel] = campaign.DistributionChannel;
            dr[Budget_Allocated] = campaign.BudgetAllocated;
            dr[Estimated_Revenue] = campaign.EstimatedRevenue;
            dr[Overhead_Per_Day] = campaign.OverheadPerDay;
            dr[Print_Per_Piece] = campaign.PrintPerPiece;
            dr[Postage_Per_Piece] = campaign.PostagePerPiece;
            dr[Gaming_Tax_Rate] = campaign.GamingTaxRate;
            dr[Miscellaneous_Costs] = campaign.MiscellaneousCosts;
            dr[Notes] = campaign.Notes;
            dr[Start_Date] = campaign.CampaignStartDate;
            dr[End_Time] = campaign.CampaignEndDate;
            dtMasterCampaign.Rows.Add(dr);
            return dtMasterCampaign;
        }

        private DataTable GetOfferMasterData(OffersMaster offerMaster, bool isValid = true)
        {
            DataTable dtMasterOffer = CreateOfferTable();

            for (int i = 0; i < 3; i++)
            {
                DataRow drMasterOffer = dtMasterOffer.NewRow();
                drMasterOffer["Offer #"] = i + 1;
                drMasterOffer["Offer Name"] = string.IsNullOrEmpty(offerMaster.OfferName) ? "Promo_Offer" : offerMaster.OfferName;
                drMasterOffer["Property/Property Group"] = string.IsNullOrEmpty(offerMaster.Property) ? "Property 1" : offerMaster.Property;
                drMasterOffer["Offer Type"] = string.IsNullOrEmpty(offerMaster.OfferType) ? "Promo" : offerMaster.OfferType;
                drMasterOffer["Sub Type"] = string.IsNullOrEmpty(offerMaster.OfferSubType) ? "Promo" : offerMaster.OfferSubType;
                drMasterOffer["Value"] = offerMaster.Amount == null ? "100" : offerMaster.Amount.ToString();
                drMasterOffer["Valid From Date"] = offerMaster.AvailableStartDate == null ? "2/1/2018" : offerMaster.AvailableStartDate.ToString();
                drMasterOffer["Valid From Time"] = offerMaster.AvailableStartTime == null ? "8:00 AM" : offerMaster.AvailableStartTime.ToString();
                drMasterOffer["Visible Before Days"] = offerMaster.VisibleBeforeDays == null ? "10" : offerMaster.AvailableStartTime.ToString();
                drMasterOffer["Valid To Date"] = offerMaster.AvailableEndDate == null ? "2/5/2018" : offerMaster.AvailableEndDate.ToString();
                drMasterOffer["Valid to Time"] = offerMaster.AvailableEndTime == null ? "11:58 AM" : offerMaster.AvailableEndTime.ToString();
                drMasterOffer["Valid Days"] = string.IsNullOrEmpty(offerMaster.ValidDays) ? "Sunday;Monday;Wednesday;Thursday;Friday" : offerMaster.ValidDays;
                drMasterOffer["Printable"] = offerMaster.Printable == null ? "N" : (offerMaster.Printable.Value ? "Y" : "N");
                drMasterOffer["Reservable"] = offerMaster.Reservable == null ? "N" : (offerMaster.Reservable.Value ? "Y" : "N");
                drMasterOffer["Paritally Redeemable"] = offerMaster.AllowPartialRedemption == null ? "Y" : (offerMaster.AllowPartialRedemption.Value ? "Y" : "N");
                drMasterOffer["Description"] = string.IsNullOrEmpty(offerMaster.Description) ? "Promo Offer" : offerMaster.Description;
                drMasterOffer["Alternate Description"] = string.IsNullOrEmpty(offerMaster.ShortDescription) ? "Promo Offer" : offerMaster.ShortDescription;
                drMasterOffer["Disclaimer"] = string.IsNullOrEmpty(offerMaster.Disclaimer) ? "Promo Disclaimer" : offerMaster.Disclaimer;
                drMasterOffer["Distribution Channel"] = string.IsNullOrEmpty(offerMaster.DistributionChannel) ? "Text" : offerMaster.DistributionChannel;
                drMasterOffer["Billing Department"] = string.IsNullOrEmpty(offerMaster.BillingDepartment) ? "ATI" : offerMaster.BillingDepartment;
                drMasterOffer["Expiration Date"] = offerMaster.ExpirationDate == null ? "2/4/2018" : offerMaster.ExpirationDate.ToString();
                drMasterOffer["Expiration Time"] = offerMaster.ExpirationTime == null ? "7:59 AM" : offerMaster.ExpirationTime.ToString();
                drMasterOffer["General Offer"] = offerMaster.GeneralOffer == null ? "N" : (offerMaster.GeneralOffer.Value ? "Y" : "N");
                drMasterOffer["Require Offer Redemption"] = offerMaster.ReqOfferRedemption == null ? "Y" : (offerMaster.ReqOfferRedemption.Value ? "Y" : "N");
                drMasterOffer["Get Amount"] = offerMaster.GetAmount == null ? "100" : offerMaster.GetAmount.ToString(); ;
                drMasterOffer["General Offer Barcode"] = string.IsNullOrEmpty(offerMaster.GeneralOfferBarcode) ? "XXX" : offerMaster.GeneralOfferBarcode;
                drMasterOffer["Revenue Center Group Mapping"] = string.IsNullOrEmpty(offerMaster.RevenueCenterGroupMapping) ? "100" : offerMaster.RevenueCenterGroupMapping;
                drMasterOffer["Event Code"] = string.IsNullOrEmpty(offerMaster.EventCode) ? "XXX" : offerMaster.EventCode;
                drMasterOffer["Expiry Days/Hours"] = string.IsNullOrEmpty(offerMaster.ExpiryDays.ToString()) ? "1" : offerMaster.ExpiryDays.ToString();
                drMasterOffer["Expiry Type (D/H)"] = string.IsNullOrEmpty(offerMaster.ExpirationType.ToString()) ? "D" : offerMaster.ExpirationType.ToString();
                if (!isValid)
                    drMasterOffer["Is Private"] = i % 2 == 0 ? "Y" : "N";
                else
                    drMasterOffer["Is Private"] = "Y";
                dtMasterOffer.Rows.Add(drMasterOffer);
            }
            return dtMasterOffer;
        }

        private DataTable CreateOfferTable()
        {
            DataTable dtMasterOffer = new DataTable("Offers");
            dtMasterOffer.Columns.Add(new DataColumn("Offer #", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Offer Name", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Property/Property Group", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Offer Type", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Sub Type", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Value", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Valid From Date", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Valid From Time", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Visible Before Days", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Valid To Date", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Valid to Time", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Valid Days", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Printable", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Reservable", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Paritally Redeemable", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Is Kiosk", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Description", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Alternate Description", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Disclaimer", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Distribution Channel", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Billing Department", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Expiration Date", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Expiration Time", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("General Offer", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Require Offer Redemption", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Get Amount", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("General Offer Barcode", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Revenue Center Group Mapping", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Event Code", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Expiry Days/Hours", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Expiry Type (D/H)", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Is Private", typeof(string)));
            return dtMasterOffer;
        }
        #endregion
    }
}
