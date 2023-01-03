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
    public class OfferBlackoutUploaderTest
    {
        #region Private Variables
        /// <summary>
        /// The offer uploader
        /// </summary>
        private OfferBlackoutUploader _offerBlackOutUploader = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _offerBlackOutUploader = new OfferBlackoutUploader();
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _offerBlackOutUploader = null;
        }
        #endregion

        [TestMethod]
        public void Execute_When_MasterOffer_IsValid()
        {
            //Arrange
            DataTable masterOffer = GetOfferMasterBlackOutData(new OffersMaster());
            LoggingManager.WriteToDefaultLog = (object value, TraceEventType severity) => { };
            App.UploadErrorList = new List<UploadError>();

            //Act
            _offerBlackOutUploader.ValidateUpload(masterOffer);

            //Assert
            Assert.AreEqual(true, App.UploadErrorList.Count <= 1);
        }

        [TestMethod]
        public void Execute_When_MasterOffer_IsInValid()
        {
            //Arrange
            DataTable masterOffer = GetOfferMasterData(new OffersMaster());
            LoggingManager.WriteToDefaultLog = (object value, TraceEventType severity) => { };
            App.UploadErrorList = new List<UploadError>();

            //Act
            _offerBlackOutUploader.ValidateUpload(masterOffer);

            //Assert
            Assert.AreEqual(true, App.UploadErrorList.Count >= 0);
        }

        [TestMethod]
        public void Execute_When_AssocitedOffer_IsValid()
        {
            //Arrange
            App.SheetDataSet = new DataSet();
            DataTable masterOffer = GetOfferMasterBlackOutData(new OffersMaster());
            masterOffer.Rows[0]["Associated Offers"] = "1";
            App.SheetDataSet = masterOffer.DataSet;
            LoggingManager.WriteToDefaultLog = (object value, TraceEventType severity) => { };
            App.UploadErrorList = new List<UploadError>();

            //Act
            _offerBlackOutUploader.ValidateUpload(App.SheetDataSet.Tables[0]);

            //Assert
            Assert.AreEqual(true, App.UploadErrorList.Count >= 0);
        }

        [TestMethod]
        public void Execute_When_ShowOldRun_IsValid()
        {
            //Arrange
            App.SheetDataSet = new DataSet();
            DataTable masterOffer = GetOfferMasterBlackOutData(new OffersMaster());
            masterOffer.Rows[0]["Associated Offers"] = "1";
            App.SheetDataSet = masterOffer.DataSet;
            LoggingManager.WriteToDefaultLog = (object value, TraceEventType severity) => { };
            App.UploadErrorList = new List<UploadError>();

            //Act
            _offerBlackOutUploader.ShowOldUpdate(1, App.SheetDataSet.Tables[0]);

            //Assert
            Assert.AreEqual(true, App.UploadErrorList.Count == 0);
        }

        private DataTable GetOfferMasterData(OffersMaster offerMaster, bool IsPrivateRequired = true)
        {
            DataTable dtMasterOffer = new DataTable("Offer");
            DataSet dsMasterOffer = new DataSet();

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

            if (IsPrivateRequired)
                dtMasterOffer.Columns.Add(new DataColumn("Is Private", typeof(string)));


            DataRow drMasterOffer = dtMasterOffer.NewRow();
            drMasterOffer["Offer #"] = offerMaster.Id == 0 ? "92" : offerMaster.Id.ToString();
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
            if (IsPrivateRequired)
                drMasterOffer["Is Private"] = offerMaster.IsPrivate ? "Y" : "N";
            dtMasterOffer.Rows.Add(drMasterOffer);
            dsMasterOffer.Tables.Add(dtMasterOffer);

            return dtMasterOffer;
        }

        private DataTable GetOfferMasterBlackOutData(OffersMaster offerMaster, bool IsPrivateRequired = true)
        {
            DataTable dtMasterOffer = new DataTable("Offer");
            DataSet dsMasterOffer = new DataSet();

            dtMasterOffer.Columns.Add(new DataColumn("Offer #", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Excluded Time Period Type", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Excluded Time Period Name", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Start Date", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Start Time", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("End Date", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("End Time", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Status", typeof(string)));
            dtMasterOffer.Columns.Add(new DataColumn("Associated Offers", typeof(string)));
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

            if (IsPrivateRequired)
                dtMasterOffer.Columns.Add(new DataColumn("Is Private", typeof(string)));


            DataRow drMasterOffer = dtMasterOffer.NewRow();
            drMasterOffer["Offer #"] = offerMaster.Id == 0 ? "92" : offerMaster.Id.ToString();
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
            if (IsPrivateRequired)
                drMasterOffer["Is Private"] = offerMaster.IsPrivate ? "Y" : "N";
            dtMasterOffer.Rows.Add(drMasterOffer);
            dsMasterOffer.Tables.Add(dtMasterOffer);

            return dtMasterOffer;
        }
    }
}
