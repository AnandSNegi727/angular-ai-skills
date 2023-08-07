using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.Common.Shared;
using System;
using System.Windows;
using System.Windows.Threading;


namespace ATI.Loyalty.BulkUpdateUtility
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    /// <seealso cref="System.Windows.Application" />
    public partial class App : Application
    {
        /// <summary>
        /// Gets or sets the current user identifier.
        /// </summary>
        /// <value>
        /// The current user identifier.
        /// </value>
        public static string CurrentUserID { get; set; }
        /// <summary>
        /// Gets or sets the current domain.
        /// </summary>
        /// <value>
        /// The current domain.
        /// </value>
        public static string CurrentDomain { get; set; }

        /// <summary>
        /// Gets or sets the main window of the application.
        /// </summary>
        public static new MainWindow MainWindow { get; set; }

        /// <summary>
        /// Gets or sets the clock.
        /// </summary>
        /// <value>
        /// The clock.
        /// </value>
        public static DispatcherTimer clock { get; set; }
        /// <summary>
        /// Gets or sets the time difference.
        /// </summary>
        /// <value>
        /// The time difference.
        /// </value>
        public static TimeSpan timeDifference { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [bulk update done].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [bulk update done]; otherwise, <c>false</c>.
        /// </value>
        public static bool bulkUpdateDone { get; set; }
        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        /// <value>
        /// The start time.
        /// </value>
        public static DateTime startTime { get; set; }

        /// <summary>
        /// Gets or sets the user default property identifier.
        /// </summary>
        /// <value>
        /// The user default property identifier.
        /// </value>
        public static long UserDefaultPropId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is restrict transaction.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is restrict transaction; otherwise, <c>false</c>.
        /// </value>
        public static bool IsRestrictTransaction { get; set; }

        /// <summary>
        /// Gets or sets the user logged-in user adgroups
        /// </summary>
        public static string ADGroups { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is dapoverride granted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is dapoverride granted; otherwise, <c>false</c>.
        /// </value>
        public static bool IsDAPOVERRIDEGranted { get; set; }


        public static int UserIdForApi { get; set; }
        public static bool IsConnectionStringFetched { get; set; }
        public static bool IsClientSecretDecrypted { get; set; }

        public static UC_X_Property UniverseProperty { get; set; }
        public static bool IsPrivateAwardUpload { get; set; }
        public static bool IsPrivateAwardAssignGranted { get; set; }
        public static bool IsEditCreditAccountGranted { get; set; }

        /// <summary>
        /// Handles the Exit event of the Application control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExitEventArgs"/> instance containing the event data.</param>
        private void Application_Exit(object sender, ExitEventArgs e)
        {
            try
            {
                BulkUpdateDAL.usp_UC_L_OverrideLog_LoginResult(CurrentUserID, "Successful", App.UserDefaultPropId, true);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occured at Application_Exit :: {ex}");
            }
        }

    }
}
