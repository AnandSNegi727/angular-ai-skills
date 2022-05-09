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
	public class SegmentUploaderTest
	{
		private SegmentUploader _segmentsUploader = null;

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

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _segmentsUploader = new SegmentUploader();
        }
		#endregion

		#region Test CleanUp
		/// <summary>
		/// Cleanups this instance.
		/// </summary>
		[TestCleanup]
        public void Cleanup()
        {
            _segmentsUploader = null;
        }
		#endregion

		#region Test Methods

        [TestMethod]
        public void Execute_When_SegmentData_IsValid()
		{
            // Arrange
			DataTable dtMasterSegment = GetMasterSegment(new Segments() {  SegmentName = "Segment Test1", AssociatedCampaign = "1" });
            LoggingManager.WriteToDefaultLog = (object value, TraceEventType severity) => { };
            App.UploadErrorList = new List<UploadError>();
            //Act
            _segmentsUploader.ValidateUpload(dtMasterSegment);

            //Assert
            Assert.AreEqual(0, App.UploadErrorList.Count);
        }

        [TestMethod]
        public void Execute_When_SegmentData_IsInvalid()
        {
            // Arrange
            DataTable dtMasterSegment = GetMasterSegment(new Segments() { AssociatedCampaign = "1" });
            LoggingManager.WriteToDefaultLog = (object value, TraceEventType severity) => { };
            App.UploadErrorList = new List<UploadError>();
            //Act
            _segmentsUploader.ValidateUpload(dtMasterSegment);

            //Assert
            Assert.AreEqual(1, App.UploadErrorList.Count);
        }
        #endregion


        #region Privare Methods

        public DataTable GetMasterSegment(Segments segments)
		{
            DataTable dtMasterSegment = new DataTable("Segment");
            
            DataSet dsMasterSegment = new DataSet();
			dsMasterSegment.Tables.Add(GetMasterCampaign(new Campaign() { CampaignID = 1, CampaignName = "Test1", CampaignCode = "ABCDEF91", BudgetAllocated = 100, DistributionChannel = "Test", EstimatedRevenue = 120, MiscellaneousCosts = 140, CampaignStatus = "New", Notes = "Test", OverheadPerDay = 50, GamingTaxRate = 20, PostagePerPiece = 30, PrintPerPiece = 5, ProgramType = "Type1", ProgramSubType = "Sub Type 1", CampaignStartDate = Convert.ToDateTime("1/3/2022"), CampaignEndDate = Convert.ToDateTime("12/30/2122"), CreatedBy = "UT User", VisibleBeforeDays = 10, ReminderType = "Test"  }));
            
			dtMasterSegment.Columns.Add(new DataColumn(SegmentName, typeof(string)));
            dtMasterSegment.Columns.Add(new DataColumn(AssociatedCampaign, typeof(string)));

            DataRow dr = dtMasterSegment.NewRow();
            dr[SegmentName] = segments.SegmentName;
            dr[AssociatedCampaign] = segments.AssociatedCampaign;
            dtMasterSegment.Rows.Add(dr);
            dsMasterSegment.Tables.Add(dtMasterSegment);
            App.SheetDataSet = dsMasterSegment;

            return dtMasterSegment;
        }

        public DataTable GetMasterCampaign(Campaign campaign)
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
        #endregion


    }
}
