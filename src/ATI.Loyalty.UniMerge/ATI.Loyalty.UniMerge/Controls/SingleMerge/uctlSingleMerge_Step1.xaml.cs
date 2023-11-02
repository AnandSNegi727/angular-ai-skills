using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Business;
using UniMerge.Common;
using UniMerge.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Windows;
using System.Windows.Controls;
using System.Reflection;
using ATI.Loyalty.UniMergeService.Shared.Entities;

namespace UniMerge.Controls.SingleMerge
{
    /// <summary>
    /// Interaction logic for uctlSingleMerge_Step1.xaml
    /// </summary>
    public partial class uctlSingleMerge_Step1 : UserControl
    {
        #region Variable Declaration
        private IUniMergeWebService _serviceClient = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlSingleMerge_Step1"/> class.
        /// </summary>
        public uctlSingleMerge_Step1()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>("IUniMergeService");
            _serviceClient = factory.CreateChannel();
            this.Loaded += uctlSingleMerge_Step1_Loaded;
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Handles the Loaded event of the uctlSingleMerge_Step1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void uctlSingleMerge_Step1_Loaded(object sender, RoutedEventArgs e)
        {
            if (!App.IsBack)
                App.SingleMerge = new UniMerge.Entities.SingleMergeDetail();

            this.DataContext = App.SingleMerge;
            App.SingleMerge.CurrentStep = 1;
            App.SingleMerge.IsUnMerge = false;
            App.IsBack = false;
        }

        /// <summary>
        /// Handles the OnClick event of the BtnSwapAccounts control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnSwapAccounts_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
                UniMerge.Entities.PlayerInfo temp = mergeDetail.SurvivorPlayer;
                mergeDetail.SurvivorPlayer = mergeDetail.VictimPlayer;
                mergeDetail.VictimPlayer = temp;
            }
            catch (Exception ex)
            {               
                _serviceClient.ErrorLog("BtnSwapAccounts_OnClick", "UniMerge.uctlSingleMerge_Step1", ex.ToString());
            }
        }

        #region Victim
        /// <summary>
        /// Handles the TextChanged event of the TxtVictimUniversalPlayerId control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
        private void TxtVictimUniversalPlayerId_TextChanged(object sender, TextChangedEventArgs e)
        {

            if (!string.IsNullOrEmpty(TxtVictimUniversalPlayerId.Text.Trim()) && !App.ConfigValues.AccountDigitConversion && TxtVictimUniversalPlayerId.Text.Trim().Length == 11)
            {
                BtnCancel.Focus();
                var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
                if (mergeDetail.VictimPlayer.IsPlayerLoaded) TxtSurvivorUniversalPlayerId.Focus();
                else
                {
                    TxtVictimUniversalPlayerId.Focus();
                    TxtVictimUniversalPlayerId.SelectionStart = TxtVictimUniversalPlayerId.Text.Length;
                }

            }
            else if (!string.IsNullOrEmpty(TxtVictimUniversalPlayerId.Text.Trim()) && App.ConfigValues.AccountDigitConversion && TxtVictimUniversalPlayerId.Text.Trim().Length == 9)
            {
                BtnCancel.Focus();
                var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
                if (mergeDetail.VictimPlayer.IsPlayerLoaded) TxtSurvivorUniversalPlayerId.Focus();
                else
                {
                    TxtVictimUniversalPlayerId.Focus();
                    TxtVictimUniversalPlayerId.SelectionStart = TxtVictimUniversalPlayerId.Text.Length;
                }
            }
        }

        /// <summary>
        /// Handles the OnLostFocus event of the TxtVictimUniversalPlayerId control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void TxtVictimUniversalPlayerId_OnLostFocus(object sender, RoutedEventArgs e)
        {
            BtnSearchVicitim_OnClick(sender, e);
        }

        /// <summary>
        /// Handles the OnClick event of the BtnSearchVicitim control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnSearchVicitim_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
                if (mergeDetail != null && !string.IsNullOrEmpty(TxtVictimUniversalPlayerId.Text) &&
                    TxtVictimUniversalPlayerId.Text != mergeDetail.VictimPlayer.UniversalPlayerId)
                {
                    SingleMergeDAL singleMergeDAL = new DAL.SingleMergeDAL();

                    string UVVictimPlayerID = TxtVictimUniversalPlayerId.Text.Trim();
                    string ExternalPlayerId = string.Empty;
                    mergeDetail.VictimPlayer.UniversalPlayerId = UVVictimPlayerID;

                    UVVictimPlayerID = singleMergeDAL.GetUniversalPlayerID(UVVictimPlayerID, out ExternalPlayerId);
                    
                    mergeDetail.VictimPlayer = singleMergeDAL.FindPlayer(UVVictimPlayerID);
                    mergeDetail.VictimPlayer.UniversalPlayerId = !string.IsNullOrEmpty(ExternalPlayerId) ? ExternalPlayerId : UVVictimPlayerID;
                }
            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("BtnSearchVicitim_OnClick", "UniMerge.uctlSingleMerge_Step1", ex.ToString());
            }
        }
        #endregion

        #region Survivor
        /// <summary>
        /// Handles the TextChanged event of the TxtSurvivorUniversalPlayerId control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
        private void TxtSurvivorUniversalPlayerId_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(TxtSurvivorUniversalPlayerId.Text.Trim()) && !App.ConfigValues.AccountDigitConversion && TxtSurvivorUniversalPlayerId.Text.Trim().Length == 11)
            {
                BtnCancel.Focus();
                var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
                if (mergeDetail.SurvivorPlayer.IsPlayerLoaded) BtnAction.Focus();
                else
                {
                    TxtSurvivorUniversalPlayerId.Focus();
                    TxtSurvivorUniversalPlayerId.SelectionStart = TxtSurvivorUniversalPlayerId.Text.Length;
                }
            }
            else if (!string.IsNullOrEmpty(TxtSurvivorUniversalPlayerId.Text.Trim()) && App.ConfigValues.AccountDigitConversion && TxtSurvivorUniversalPlayerId.Text.Trim().Length == 9)
            {
                BtnCancel.Focus();
                var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
                if (mergeDetail.SurvivorPlayer.IsPlayerLoaded)
                {
                    BtnAction.Focus();
                }
                else
                {
                    TxtSurvivorUniversalPlayerId.Focus();
                    TxtSurvivorUniversalPlayerId.SelectionStart = TxtSurvivorUniversalPlayerId.Text.Length;
                }
            }
        }

        /// <summary>
        /// Handles the OnLostFocus event of the TxtSurvivorUniversalPlayerId control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void TxtSurvivorUniversalPlayerId_OnLostFocus(object sender, RoutedEventArgs e)
        {
            BtnSearchSurvivor_OnClick(sender, e);
        }

        /// <summary>
        /// Handles the OnClick event of the BtnSearchSurvivor control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnSearchSurvivor_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
                if (mergeDetail != null && !string.IsNullOrEmpty(TxtSurvivorUniversalPlayerId.Text)
                    && TxtSurvivorUniversalPlayerId.Text != mergeDetail.SurvivorPlayer.UniversalPlayerId)
                {
                    SingleMergeDAL singleMergeDAL = new SingleMergeDAL();
                    string UVSurvivorPlayerID = TxtSurvivorUniversalPlayerId.Text.Trim();
                    string ExternalPlayerId = string.Empty;
                    mergeDetail.SurvivorPlayer.UniversalPlayerId = UVSurvivorPlayerID;

                    UVSurvivorPlayerID = singleMergeDAL.GetUniversalPlayerID(UVSurvivorPlayerID, out ExternalPlayerId);

                    mergeDetail.SurvivorPlayer = singleMergeDAL.FindPlayer(UVSurvivorPlayerID);
                    mergeDetail.SurvivorPlayer.UniversalPlayerId = !string.IsNullOrEmpty(ExternalPlayerId) ? ExternalPlayerId : UVSurvivorPlayerID;
                }
            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("BtnSearchSurvivor_OnClick", "UniMerge.uctlSingleMerge_Step1", ex.ToString());
            }
        }
        #endregion

        /// <summary>
        /// Handles the OnClick event of the BtnAction control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnAction_OnClick(object sender, RoutedEventArgs e)
        {
            LoggingManager.WriteInfo($"Call {nameof(BtnAction_OnClick)}.");
            if (ValidateIds())
            {
                LoggingManager.WriteInfo($"Validation success.");

                var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
                if (mergeDetail != null && mergeDetail.MergeEnquirySessionId == 0)
                {
                    try
                    {
                       LoggingManager.WriteInfo(String.Format("MergeInquirySessionId: N/A  Victim: {0} Survivor: {1} - Start Creating MergeInquirySessionId", mergeDetail.VictimPlayer.UniversalPlayerId, mergeDetail.SurvivorPlayer.UniversalPlayerId));

                        mergeDetail.MergeEnquirySessionId = _serviceClient.InsertMergeSessionValues("In Progress",
                                            mergeDetail.VictimPlayer.PlayerId,
                                            mergeDetail.SurvivorPlayer.PlayerId,
                                            App.CurrentUserId,
                                            App.UserDefaultPropId, DateTimeOffset.Now, -1, (Int64)CoreCommonEnums.ApplicationType.UniMerge, null);

                        LoggingManager.WriteInfo(String.Format("MergeInquirySessionId: {0} Victim: {1} Survivor: {2} - Created MergeInquirySessionId", mergeDetail.MergeEnquirySessionId, mergeDetail.VictimPlayer.PlayerId, mergeDetail.SurvivorPlayer.PlayerId));

                        if (mergeDetail.MergeEnquirySessionId > 0)
                        {
                            MergeTransactionDetail mrgTransactionDetail = new MergeTransactionDetail();
                            mrgTransactionDetail.MergeEnquirySessionId = mergeDetail.MergeEnquirySessionId;
                            mrgTransactionDetail.Action = "I";
                            mrgTransactionDetail.Status = "Pending";
                            mrgTransactionDetail.TransactionDateTime = DateTimeOffset.Now;
                            mrgTransactionDetail.CreatedBy = App.CurrentUserId;                           

                            long mergeActionID = InsertMergeAction(mrgTransactionDetail, App.UserDefaultPropId);

                            if (mergeActionID > 0)
                            {
                                while (true)
                                {
                                    List<MergeTransactionDetail> mergeTransactionDetail = _serviceClient.GetAllActiveTransactions(50, App.UserDefaultPropId, 'I', mergeDetail.MergeEnquirySessionId,null, null);

                                    if (mergeTransactionDetail != null
                                        && mergeTransactionDetail.FirstOrDefault() != null
                                        && mergeTransactionDetail.FirstOrDefault().Status.Equals("Success", StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        MergeUtlity.Redirect(this, Constants.UcSingleMergeStep2);
                                        return;
                                    }
                                    else if (mergeTransactionDetail != null
                                        && mergeTransactionDetail.FirstOrDefault() != null
                                        && mergeTransactionDetail.FirstOrDefault().Status.Equals("Failed", StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        LoggingManager.WriteInfo($"Merge Enquiry Failed.");
                                        MergeUtlity.ShowMessage("Merge Enquiry Failed");
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                LoggingManager.WriteError($"Error in Merge Enquiry insertion.");
                                MergeUtlity.ShowMessage("Error in Merge Enquiry insertion.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggingManager.WriteError($"BtnAction_OnClick UniMerge.uctlSingleMerge_Step1 {ex.ToString()} ");                        
                    }
                }
            }
        }

        /// <summary>
        /// Inserts the merge action.
        /// </summary>
        /// <param name="mrgTransactionDetail">The MRG transaction detail.</param>
        /// <param name="propertyID">The property identifier.</param>
        private long InsertMergeAction(MergeTransactionDetail mrgTransactionDetail, long propertyID)
        {
            long result = 0;
            try
            {
                result = _serviceClient.InsertUpdateMergeAction(mrgTransactionDetail, propertyID);

                if (result > 0)
                {
                    LoggingManager.WriteInfo(String.Format("MergeAction ID: {0} for MergeEnqurySessionID: {1} created successfully", result, mrgTransactionDetail.MergeEnquirySessionId));
                }
                else
                {
                    LoggingManager.WriteInfo(String.Format("MergeAction ID: {0} for MergeEnqurySessionID: {1} creation failed", result, mrgTransactionDetail.MergeEnquirySessionId));
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"InsertMergeAction {ex.ToString()}");
            }
            return result;
        }

        /// <summary>
        /// Validates the ids.
        /// </summary>
        /// <returns></returns>
        private bool ValidateIds()
        {
            LoggingManager.WriteInfo($"Call {nameof(ValidateIds)}.");
            //check to see if survivor has pending merge
            var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
            long universalPropertyId = _serviceClient.GetUniversalPropertyId();
            App.universalPropertyId = universalPropertyId;
            string createdBy = App.CurrentUserId;
            ValidationHelper helper = new ValidationHelper();
            string errorMessage = null;

            if (mergeDetail != null && mergeDetail.VictimPlayer != null && mergeDetail.SurvivorPlayer != null)
            {
                App.victimPlayerId = mergeDetail.VictimPlayer.PlayerId;
                App.survivorPlayerId = mergeDetail.SurvivorPlayer.PlayerId;

                #region Check for Valid Player 
                if (!helper.IsPlayerValid(mergeDetail.VictimPlayer.PlayerId, mergeDetail.VictimPlayer.UniversalPlayerId, out errorMessage, mergeDetail.SurvivorPlayer.PlayerId, mergeDetail.VictimPlayer.PlayerId))
                {
                    LoggingManager.WriteError($"{errorMessage}");
                    MergeUtlity.ShowMessage($"{errorMessage}");
                    return false;
                }

                if (!helper.IsPlayerValid(mergeDetail.SurvivorPlayer.PlayerId, mergeDetail.SurvivorPlayer.UniversalPlayerId, out errorMessage, mergeDetail.SurvivorPlayer.PlayerId, mergeDetail.VictimPlayer.PlayerId))
                {
                    LoggingManager.WriteError($"{errorMessage}");
                    MergeUtlity.ShowMessage($"{errorMessage}");
                    return false;
                }
                #endregion

                #region Same Player
                if (helper.IsSamePlayer(mergeDetail, out errorMessage))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion

                #region Victim Player
                if (helper.IsVictimPlayer(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, out errorMessage))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion

                #region Player Frozen
                if (helper.IsPlayerAccountFrozen(mergeDetail, out errorMessage))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion

                #region Player Group Frozen
                if (helper.IsPlayerHasFrozenGroup(mergeDetail, out errorMessage))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion  

                #region Credit or Limited Type
                // Check is SurvivorPlayer Credit or Limited type                
                if (helper.IsPlayerCreditOrLimited(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, out errorMessage))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion              

                #region Player Tier Expired
                if (helper.IsPlayerTierExpired(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, out errorMessage))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion

                #region Exclusion Plan based Player Restrictions
                if (helper.IsRestrictedAction(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, Restrictions.MergeAccount, out errorMessage, verifyVictimToo: true))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion

                #region Validate Merge
                if (!helper.IsMergeValidate(mergeDetail, out errorMessage))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion

                #region Player Has Wallet Account
                if (helper.PlayerWalletAccountExists(App.victimPlayerId,App.survivorPlayerId, out errorMessage))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion

                #region Victim and Survivor Players Are Linked Together
                if (helper.IsVictimPlayerLinkedToSurvivor(mergeDetail.VictimPlayer.PlayerId, mergeDetail.SurvivorPlayer.PlayerId, out errorMessage))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion

                #region Player Has An Active PBT Cash Account
                if (helper.HasActivePbtCashAccount(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, out errorMessage))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion

                #region Player Has A Frozen Oasis Account
                if (helper.HasFrozenOasisAccount(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, out errorMessage))
                {
                    LoggingManager.WriteError($" {errorMessage}.");
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion
            }
            else
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Handles the Click event of the BtnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            App.SingleMerge = new UniMerge.Entities.SingleMergeDetail();
            MergeUtlity.Redirect(this, Constants.UcHome);
        }
        #endregion
    }
}
