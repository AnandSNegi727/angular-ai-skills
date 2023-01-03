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
    public class PlayerUploaderTest
    {
        #region Private Variable
        private PlayerUploader _uploader = null;
        private const string PlayerId = "Player ID";
        private string SegmentName = "Segment Name";








        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _uploader = new PlayerUploader();
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _uploader = null;
        }
        #endregion

        #region Test Methods
        [TestMethod]
        public void Execute_When_PlayerOffer_IsValid()
        {
            //Arrange           
            LoggingManager.WriteToDefaultLog = (object value, TraceEventType severity) => { };
            App.UploadErrorList = new List<UploadError>();

            //Act
            DataTable dt = GetPlayerOfferUpload_Valid();
            _uploader.ValidateUpload(dt);

            //Assert
            Assert.AreEqual(0, App.UploadErrorList.Count);
        }

        [TestMethod]
        public void Execute_When_PlayerOffer_IsInValid()
        {
            //Arrange           
            LoggingManager.WriteToDefaultLog = (object value, TraceEventType severity) => { };
            App.UploadErrorList = new List<UploadError>();

            //Act
            DataTable dt = GetPlayerOfferUpload_InValid();
            _uploader.ValidateUpload(dt);

            //Assert
            Assert.AreEqual(2, App.UploadErrorList.Count);
        }

        #endregion

        #region Private Methods

        private DataTable GetPlayerOfferUpload_Valid()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Segment Name", typeof(string));
            dt.Columns.Add("Player ID", typeof(string));

            DataRow dr = dt.NewRow();
            dr[SegmentName] = "SEG1";
            dr[PlayerId] = "UX1111000000";
            dt.Rows.Add(dr);
            dr = dt.NewRow();
            dr[SegmentName] = "SEG2";
            dr[PlayerId] = "UX1111000001";
            dt.Rows.Add(dr);
            dr = dt.NewRow();
            dr[SegmentName] = "SEG3";
            dr[PlayerId] = "UX1111000002";
            dt.Rows.Add(dr);

            return dt;

        }

        private DataTable GetPlayerOfferUpload_InValid()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(SegmentName, typeof(string));
            dt.Columns.Add(PlayerId, typeof(string));

            DataRow dr = dt.NewRow();
            dr[SegmentName] = " ";
            dr[PlayerId] = "UX1111000000";
            dt.Rows.Add(dr);
            dr = dt.NewRow();
            dr[SegmentName] = "SEG2";
            dr[PlayerId] = " ";
            dt.Rows.Add(dr);
            dr = dt.NewRow();
            dr[SegmentName] = "SEG3";
            dr[PlayerId] = "UX1111000002";
            dt.Rows.Add(dr);

            return dt;

        }
        #endregion





    }
}
