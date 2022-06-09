using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{

    /// <summary>
    /// Interaction logic for uctlConfirmationBox.xaml
    /// </summary>
    /// <seealso cref="System.Windows.Controls.UserControl" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class uctlVerifyReassign : UserControl
    {
        /// <summary>
        /// The client manager
        /// </summary>
        ClientManager clientManager = new ClientManager();
        /// <summary>
        /// 
        /// </summary>
        public delegate void statusConfirmed();
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlVerifyReassign"/> class.
        /// </summary>
        public uctlVerifyReassign()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Handles the Loaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BucketNameLabel.Content = ClientManager.oveflowEarningStatus.Bucket;

                EarningLabel.Content = ClientManager.oveflowEarningStatus.FormattedAmount;
                BindBuckets();
                BucketNameComboBox.SelectedIndex = 0;
                BucketNameComboBox_OnSelectionChanged(null, null);
                ClientManager.logEvent(LogLevel.INFO, "uctlStatusPointEarnings.xaml UserControl_Loaded");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOverFlowEarnings UserControl_Loaded -->" + ex.Message);
            }
        }
        /// <summary>
        /// Binds the buckets.
        /// </summary>
        private void BindBuckets()
        {
            List<BucketConversion> bucketConversions = new List<BucketConversion>();
            var ds = clientManager.BucketConversion_GetByBucketProperty(ClientManager.oveflowEarningStatus.BucketViewId, ClientManager.oveflowEarningStatus.PropertyId);
            if (ds != null && ds.Tables.Count > 0)
            {
                var dt = ds.Tables[0];
                List<long> adGroupIds = clientManager.GetAdgroupIds();
                List<BucketViewAdGroup> lstbucketViewADGroup = new List<BucketViewAdGroup>();
                foreach (long adGroupId in adGroupIds)
                {
                    lstbucketViewADGroup.AddRange(clientManager.GetAllBucketViewADGroup(adGroupId));
                }


                lstbucketViewADGroup = lstbucketViewADGroup.Where(x => x.IsActive).ToList();
                foreach (DataRow dr in dt.Rows)
                {
                    if (lstbucketViewADGroup?.Where(x => x.BucketViewId == Convert.ToInt64(dr["BucketViewId"])).FirstOrDefault() == null)
                        dr.Delete();
                }
                dt.AcceptChanges();
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    bucketConversions.Add(new BucketConversion { ID = Convert.ToInt64(row["BucketConversionID"]), BucketViewName = row["BucketViewDisplayName"].ToString(), Ratio = Convert.ToDecimal(row["Ratio"]), BucketViewID= Convert.ToInt32(row["BucketViewID"]) });
                }

                if (bucketConversions != null && bucketConversions.Any())
                {
                    BucketNameComboBox.ItemsSource = bucketConversions;
                    BucketNameComboBox.DisplayMemberPath = "BucketViewName";
                    BucketNameComboBox.SelectedValuePath = "BucketViewID";                
                }

                else
                {
                    if (bucketConversions.Count == 0)
                    {
                        LBLNoBucketAvailable.Visibility = Visibility.Visible;
                        YesButton.IsEnabled = false;
                    }
                }
                ClientManager.ReassignData = bucketConversions;
            }
        }
        /// <summary>
        /// Handles the Unloaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlStatusPointEarnings.xaml UserControl_Unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOverFlowEarnings UserControl_Unloaded -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the CloseButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManageOverFlowEarnings);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlConfirmationBox CloseButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the YesButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.AssignedTo = BucketNameComboBox.Text;

                ADGroupFunctions function;
                function =
                    ClientManager.allowedPermissions.Find(
                        a => a.ADGroupFunctionDesc.ToUpper() == "SC_REASSIGNOVERFLOWRATING");
                if (function != null)
                {
                    ClientManager.ConfirmUpdateMessage = "reassign this earning?";
                    ClientManager.ConfirmTitleMessage = "VERIFY REASSIGN";
                    ConfirmBox.Visibility = Visibility.Visible;
                }
                else
                {


                    MessageBox.Show("User Don't have permission to reassign this earning.");

                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlConfirmationBox CloseButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the CancelButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManageOverFlowEarnings);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlConfirmationBox CloseButton_Click -->" + ex.Message);
            }
        }


        /// <summary>
        /// Handles the OnSelectionChanged event of the BucketNameComboBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void BucketNameComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedConversionItem = ClientManager.ReassignData.Where(x => x.BucketViewID == Convert.ToInt16(BucketNameComboBox.SelectedValue)).FirstOrDefault();
            if(selectedConversionItem != null)
            {
                var ratio = selectedConversionItem.Ratio;
                short precision = 1;

                var bucketView = ClientManager.BucketViewInfoCollection?.Where(x => x.Id == Convert.ToInt16(BucketNameComboBox.SelectedValue)).FirstOrDefault();
                var bucketInfo = ClientManager.BucketInfoCollection?.Where(x => x.ID == bucketView?.BucketInfo.FirstOrDefault()?.Id).FirstOrDefault();
                precision = bucketInfo != null ? bucketInfo.DataPrecision : precision;

                EarningTLabel.Content = FormatAmount(Convert.ToString((ratio * ClientManager.oveflowEarningStatus.Amount)), string.Empty, precision);
                EarningRatioLabel.Content = Convert.ToString(decimal.Round(ratio, 2));
                var bucketConversionId = selectedConversionItem.ID;
                ClientManager.ConversionRatio = ratio;
                ClientManager.BucketConversionId = bucketConversionId;
            }            
        }
        protected string FormatAmount(object amount, object symbol, object precision)
        {
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;

            if (value >= 0)
            {
                formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            }
            else
            {
                value = -value;
                formattedAmount = string.Format("({0}{1})", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            }
            return formattedAmount;
        }
        /// <summary>
        /// Completeds the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        private void Completed(IAsyncResult result)
        {
            try
            {
                ClientManager.Insertcompleted();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer Completed -->" + ex.Message);
            }

        }
        /// <summary>
        /// Confirms the box user confirmed.
        /// </summary>
        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.OverflowEarningsReassign;
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Authorizations the box user confirmed.
        /// </summary>
        private void AuthorizationBox_UserConfirmed()
        {
            try
            {
                ClientManager.oveflowEarningStatus.Bucket = BucketNameComboBox.Text;
                ClientManager.oveflowEarningStatus.FormattedAmount = EarningTLabel.Content.ToString();
                Ati.Buckets.Models.Messages.Request.EarningRequestMessage requestMessage = new Ati.Buckets.Models.Messages.Request.EarningRequestMessage();
                requestMessage.Amount = ClientManager.ConversionRatio * ClientManager.oveflowEarningStatus.Amount;
                requestMessage.BucketViewId = (int)BucketNameComboBox.SelectedValue;
                requestMessage.PlayerId = ClientManager.AccountDetails.PlayerId;
                requestMessage.PropertyId = ClientManager.oveflowEarningStatus.PropertyId;
                requestMessage.DefaultPropertyId = ClientManager.PropertyID;
                requestMessage.UserId = ClientManager.LoggedInUserId;
                requestMessage.PropertyGroupList = ClientManager.oveflowEarningStatus.PropertyId.ToString();
                requestMessage.TransactionTypeId = TransactionTypesEnum.Earning;
                requestMessage.InterfaceId = InterfacesEnum.LoyaltyLite;
                requestMessage.RuleID = ClientManager.oveflowEarningStatus.RuleId;
                requestMessage.RatingID = ClientManager.oveflowEarningStatus.RatingID;
                requestMessage.GamingDate = ClientManager.oveflowEarningStatus.GamingDate;
                requestMessage.RatingType = ClientManager.oveflowEarningStatus.TransactionType.ToString();
                requestMessage.TransactionDTO = DateTimeOffset.Parse(ClientManager.oveflowEarningStatus.TransactionDTO.ToString());
                requestMessage.TransactionDateTime = Convert.ToDateTime(ClientManager.oveflowEarningStatus.TransactionDateTime);
                requestMessage.IsReinstateOrReassign = true;
                requestMessage.EarningTypeName = ClientManager.oveflowEarningStatus.EarningTypeName.ToString().Trim();
                requestMessage.UserIp = null;
                requestMessage.Comments = null;
                requestMessage.OverrideTypeId = null;
                requestMessage.PasswordUsed = null;
                requestMessage.ReasonID = null;
                requestMessage.ReasonID = ClientManager.ConfirmReasonCodeId;
                requestMessage.PasswordUsed = ClientManager.ValidatePasswordEntered;
                requestMessage.Comments = ClientManager.ValidateComments;
                requestMessage.OverrideTypeId = (long)ClientManager.OverrideType;
                requestMessage.IsReassign = true;
                string errorMessage = clientManager.EarningOverflow_ReinstateOrReassign(ClientManager.AccountDetails.PlayerId, requestMessage);
                if (string.IsNullOrEmpty(errorMessage))
                {
                    AuthorizationBox.Visibility = Visibility.Hidden;
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ConfirmReassign);
                    clientManager.UpdateEarningStatus(ClientManager.oveflowEarningStatus.TransactionID, false, ClientManager.BucketConversionId, ClientManager.PropertyID);
                }
                else
                {
                    AuthorizationBox.Visibility = Visibility.Hidden;
                    MessageBox.Show(errorMessage, "ERROR!");
                }
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function in uctlLinkPlayer.xaml");
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the ConfirmBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (ConfirmBox.Visibility == Visibility.Visible)
                {
                    //DialogPanel.IsEnabled = false;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEdidPendingEarningStatus ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the AuthorizationBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (AuthorizationBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = false;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }
    }
}
