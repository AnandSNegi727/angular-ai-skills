using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Threading;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Transactions;
using GiftPointsRedemptionClient.Entities;
using GiftPointsRedemptionClient.Logging;
using ATI.Loyalty.Common.Business.System.Configuration;
using Shared = ATI.Loyalty.Common.Shared;

namespace GiftPointsRedemptionClient
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        #region Global Variable Declaration
        public static AwardPurchasesDetail ObjAwardPurchasesDetail { get; set; }
        public static string EncryptionKey { get; set; }
        public static int BadPinLimit { get; set; }
        public static List<BucketViewInfo> objBucketViews { get; set; }
        public static List<BucketViewPropertyBucketBalance> objBucketBalances { get; set; }
        public static long PropertyId { get; set; }

		public const string InventoryCashCheckout = "Inventory Cash Checkout";
        public static bool  IsConnectionStringFetched { get; set; }
        #endregion

        /// <summary>
        /// Application Startup
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void App_OnStartup(object sender, StartupEventArgs e)
        {
            AppDomain.CurrentDomain.UnhandledException +=
                  new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
            ConfigurationBLL configurationBLL = new ConfigurationBLL(Shared.GlobalConstants.OasisLoyaltyDB);
            PropertyId = configurationBLL.GetPropertyIdFromCode(CardSwipeConfig.CorpProp);
        }

        /// <summary>
        /// Log Unhandled exception
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void App_OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            e.Handled = true;
            LoggingManager.LogEvent(LogLevel.Error, e.Exception);
        }

        /// <summary>
        /// Log Unhandled exception
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            LoggingManager.LogEvent(LogLevel.Error, ex);
        }
        public static string CurrencySymbol { get { return System.Globalization.RegionInfo.CurrentRegion.CurrencySymbol; } }
    }
}
