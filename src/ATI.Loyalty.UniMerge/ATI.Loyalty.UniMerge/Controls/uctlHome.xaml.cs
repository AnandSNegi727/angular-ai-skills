using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using QuickMerge.Common;
using System;
using System.ServiceModel;
using System.Windows;
using System.Windows.Controls;

namespace QuickMerge.Controls
{
    /// <summary>
    /// Interaction logic for uctlHome.xaml
    /// </summary>
    public partial class uctlHome : UserControl
    {
        #region Private Variables
        private IUniMergeWebService _serviceClient = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlHome"/> class.
        /// </summary>
        public uctlHome()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();

            if (App.CanMergeInquiry)
            {
                SingleMergeButton.IsEnabled = true;
                if (App.CanMergeMassOperation)
                    BulkMergeButton.IsEnabled = true;
                else
                    BulkMergeButton.IsEnabled = false;
                if (App.CanUnmerge)
                {
                    UnmergeButton.IsEnabled = true;
                    btnViewPastUnMerges.IsEnabled = true;
                }
                  
                else
                {
                    UnmergeButton.IsEnabled = false;
                    btnViewPastUnMerges.IsEnabled = false;
                }
                   
            }
            else
            {
                SingleMergeButton.IsEnabled = false;
                BulkMergeButton.IsEnabled = false;
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Handles the Click event of the SingleMergeButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void SingleMergeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.IsBack = false;
                MergeUtlity.Redirect(this, Constants.UcSingleMergeStep1);
                LoggingManager.WriteInfo("================== Start Single Merge =======================================");
            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("SingleMergeButton_Click", "QuickMerge.uctlHome", ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the BulkMergeButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BulkMergeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.IsBack = false;
                MergeUtlity.Redirect(this, Constants.UC_BULK_MERGE);
                LoggingManager.WriteInfo("================== Start Bulk Merge =======================================");
            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("BulkMergeButton_Click", "QuickMerge.uctlHome", ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the UnmergeButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UnmergeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.IsBack = false;
                MergeUtlity.Redirect(this, Constants.UC_UNMERGE);
                LoggingManager.WriteInfo("================== Start Unmerge =======================================");
            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("UnmergeButton_Click", "QuickMerge.uctlHome", ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnViewPastMerges control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnViewPastMerges_Click(object sender, RoutedEventArgs e)
        {
            App.IsBack = false;
            App.IsFailedMerge = false;
            App.IsMassMerge = false;
            App.IsUnmergeTransaction = false;
            MergeUtlity.Redirect(this, Constants.MergeHistorySession);
        }

        /// <summary>
        /// Handles the Click event of the btnViewFailedMerges control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnViewFailedMerges_Click(object sender, RoutedEventArgs e)
        {
            App.IsBack = false;
            App.IsFailedMerge = true;
            App.IsMassMerge = false;
            App.IsUnmergeTransaction = false;
            MergeUtlity.Redirect(this, Constants.MergeHistorySession);
        }

        /// <summary>
        /// Handles the Click event of the btnViewPastUnMerges control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnViewPastUnMerges_Click(object sender, RoutedEventArgs e)
        {
            App.IsBack = false;
            App.IsFailedMerge = false;
            App.IsMassMerge = false;
            App.IsUnmergeTransaction = true;
            MergeUtlity.Redirect(this, Constants.UC_PASTUNMERGEDETAILS);
        }
        #endregion
    }
}
