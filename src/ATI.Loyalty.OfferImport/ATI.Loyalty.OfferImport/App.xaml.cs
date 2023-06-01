using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Threading;
using System.Windows;

namespace ATI.Loyalty.OfferImport
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    /// <seealso cref="System.Windows.Application" />
    public partial class App : Application
    {
        /// <summary>
        /// The bulkcardprint
        /// </summary>
        private const string OFFERIMPORT = "Offer Import";
        /// <summary>
        /// The successfull
        /// </summary>
        private const string SUCCESSFULL = "Successful";
        /// <summary>
        /// Gets or sets the run identifier.
        /// </summary>
        /// <value>
        /// The run identifier.
        /// </value>
        public static long RunId { get; set; }

        /// <summary>
        /// Gets or sets the current user identifier.
        /// </summary>
        /// <value>
        /// The current user identifier.
        /// </value>
        public static string CurrentUserId { get; set; }
        /// <summary>
        /// Gets or sets the current domain.
        /// </summary>
        /// <value>
        /// The current domain.
        /// </value>
        public static string CurrentDomain { get; set; }

        /// <summary>
        /// Gets or sets the ad group list.
        /// </summary>
        /// <value>
        /// The ad group list.
        /// </value>
        public static string AdGroupList { get; set; }
        /// <summary>
        /// Gets or sets the user default property identifier.
        /// </summary>
        /// <value>
        /// The user default property identifier.
        /// </value>
        public static long UserDefaultPropId { get; set; }

        /// <summary>
        /// The m reset event
        /// </summary>
        private static ManualResetEvent _mResetEvent;

        /// <summary>
        /// The ip address
        /// </summary>
        public static string IpAddress { get; set; }

        /// <summary>
        /// Gets or sets the m reset event.
        /// </summary>
        /// <value>
        /// The m reset event.
        /// </value>
        public static ManualResetEvent MResetEvent
        {
            get
            {
                if (_mResetEvent == null)
                    _mResetEvent = new ManualResetEvent(false);
                return _mResetEvent;
            }
            set
            {
                _mResetEvent = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is new upload.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is new upload; otherwise, <c>false</c>.
        /// </value>
        public static bool IsNewUpload { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is upload cancel.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is upload cancel; otherwise, <c>false</c>.
        /// </value>
        public static bool IsUploadCancel { get; set; }

        /// <summary>
        /// Gets or sets the excel file path.
        /// </summary>
        /// <value>
        /// The excel file path.
        /// </value>
        public static string ExcelFilePath { get; set; }
        /// <summary>
        /// Gets or sets the name of the excel file.
        /// </summary>
        /// <value>
        /// The name of the excel file.
        /// </value>
        public static string ExcelFileName { get; set; }
        /// <summary>
        /// Gets or sets the batch identifier.
        /// </summary>
        /// <value>
        /// The batch identifier.
        /// </value>
        public static string BatchId { get; set; }
        /// <summary>
        /// Gets or sets the type of the update.
        /// </summary>
        /// <value>
        /// The type of the update.
        /// </value>
        public static string UpdateType { get; set; }
        /// <summary>
        /// Gets or sets the update type identifier.
        /// </summary>
        /// <value>
        /// The update type identifier.
        /// </value>
        public static long UpdateTypeId { get; set; }

        /// <summary>
        /// Gets or sets the batch start date.
        /// </summary>
        /// <value>
        /// The batch start date.
        /// </value>
        public static string BatchStartDate { get; set; }
        /// <summary>
        /// Gets or sets the batch end date.
        /// </summary>
        /// <value>
        /// The batch end date.
        /// </value>
        public static string BatchEndDate { get; set; }

        /// <summary>
        /// Gets or sets the processed count.
        /// </summary>
        /// <value>
        /// The processed count.
        /// </value>
        public static int ProcessedCount { get; set; }
        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        public static int TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the processed sheet count.
        /// </summary>
        /// <value>
        /// The processed sheet count.
        /// </value>
        public static int ProcessedSheetCount { get; set; }
        /// <summary>
        /// Gets the total sheet count.
        /// </summary>
        /// <value>
        /// The total sheet count.
        /// </value>
        public static int TotalSheetCount { get { return 7; } }
        /// <summary>
        /// Gets the total sheet count player upload.
        /// </summary>
        /// <value>
        /// The total sheet count player upload.
        /// </value>
        public static int TotalSheetCount_PlayerUpload { get { return 1; } }
        /// <summary>
        /// The lock string
        /// </summary>
        public const string LockString = "_lockThread";
        /// <summary>
        /// Gets or sets the LST error.
        /// </summary>
        /// <value>
        /// The LST error.
        /// </value>
        public static List<ErrorLog> LstError { get; set; }

        /// <summary>
        /// Gets or sets the sheet data set.
        /// </summary>
        /// <value>
        /// The sheet data set.
        /// </value>
        public static DataSet SheetDataSet { get; set; }

        /// <summary>
        /// Gets or sets the upload error list.
        /// </summary>
        /// <value>
        /// The upload error list.
        /// </value>
        public static List<UploadError> UploadErrorList { get; set; }

        public static bool IsConnectionStringFetched { get; set; }
        public static bool IsClientSecretDecrypted { get; set; }

        /// <summary>
        /// Gets the logo image.
        /// </summary>
        /// <value>
        /// The logo image.
        /// </value>
        public static string LogoImage
        {
            get { return ConfigurationManager.AppSettings["LOGOIMAGE"].ToString(); }
        }

        /// <summary>
        /// Gets the application mode.
        /// </summary>
        /// <value>
        /// The application mode.
        /// </value>
        public static string ApplicationMode
        {
            get { return ConfigurationManager.AppSettings["ApplicationMode"].ToString(); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is restrict transaction.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is restrict transaction; otherwise, <c>false</c>.
        /// </value>
        public static bool IsRestrictTransaction { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is dapoverride granted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is dapoverride granted; otherwise, <c>false</c>.
        /// </value>
        public static bool IsDAPOVERRIDEGranted { get; set; }
        public static bool IsPrivateOfferGranted { get; set; }
        public static bool IsAssignBulkPrivateOfferGranted { get; set; }

        private void Application_Exit(object sender, ExitEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(App.CurrentUserId))
                    AuthenticationDAL.USP_UC_L_OverrideLog_LoginResult(App.CurrentUserId, OFFERIMPORT, SUCCESSFULL, App.UserDefaultPropId, IpAddress, true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Application_Exit", "Application_Event", ex.ToString());
            }
        }
    }
}
