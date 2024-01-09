using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.DataStore;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Business;
using UniMerge.Common;
using UniMerge.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel;
using System.Windows;
using System.Windows.Controls;

namespace UniMerge.Controls.UnMerge
{
    /// <summary>
    /// Interaction logic for Unmerge.xaml
    /// </summary>
    public partial class uctlUnmerge : UserControl
    {
        #region Variable Declaration
        private IUniMergeWebService _serviceClient = null;
        private long? mergeEnquirySessionID = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlUnmerge"/> class.
        /// </summary>
        public uctlUnmerge()
        {
            InitializeComponent();
            if (!App.IsBack)
                App.SingleMerge = new UniMerge.Entities.SingleMergeDetail();

            this.DataContext = App.SingleMerge;
            App.SingleMerge.CurrentStep = 1;
            App.SingleMerge.IsUnMerge = true;
            App.IsUnmergeTransaction = true;
            App.IsBack = false;

            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>("IUniMergeService");
            _serviceClient = factory.CreateChannel();
        }
        #endregion

        #region Private Methods

        /// <summary>
        /// Handles the Click event of the BtnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            MergeUtlity.Redirect(this, Constants.UcHome);
        }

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

        private void TxtSurvivorUniversalPlayerId_OnLostFocus(object sender, RoutedEventArgs e)
        {
            BtnSearchSurvivor_OnClick(sender, e);
        }

        private void BtnSearchSurvivor_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
                SingleMergeDAL singleMergeDAL = new SingleMergeDAL();

                if (mergeDetail != null && !string.IsNullOrEmpty(TxtSurvivorUniversalPlayerId.Text.Trim())
                    && TxtSurvivorUniversalPlayerId.Text != mergeDetail.SurvivorPlayer.UniversalPlayerId)
                {

                    string UVSurvivorPlayerID = TxtSurvivorUniversalPlayerId.Text.Trim();
                    string ExternalPlayerId = string.Empty;
                    mergeDetail.SurvivorPlayer.UniversalPlayerId = UVSurvivorPlayerID;

                    UVSurvivorPlayerID = singleMergeDAL.GetUniversalPlayerID(UVSurvivorPlayerID, out ExternalPlayerId);

                    mergeDetail.SurvivorPlayer = singleMergeDAL.FindPlayer(UVSurvivorPlayerID);
                    mergeDetail.SurvivorPlayer.UniversalPlayerId = !string.IsNullOrEmpty(ExternalPlayerId) ? ExternalPlayerId : UVSurvivorPlayerID;
                    if (mergeDetail.SurvivorPlayer.PlayerId != 0)
                    {
                        if (!string.IsNullOrEmpty(mergeDetail.SurvivorPlayer.UniversalPlayerId))
                        {
                            string UVVictimPlayerID = _serviceClient.GetVictimIDFromSurvivorID(mergeDetail.SurvivorPlayer.PlayerId);
                            string ExternalVictimPlayerId = string.Empty;
                            mergeDetail.VictimPlayer.UniversalPlayerId = UVVictimPlayerID;

                            UVVictimPlayerID = singleMergeDAL.GetUniversalPlayerID(UVVictimPlayerID, out ExternalVictimPlayerId);

                            mergeDetail.VictimPlayer = singleMergeDAL.FindPlayer(UVVictimPlayerID);
                            mergeDetail.VictimPlayer.UniversalPlayerId = !string.IsNullOrEmpty(ExternalVictimPlayerId) ? ExternalVictimPlayerId : UVVictimPlayerID;
                        }
                        if (mergeDetail.SurvivorPlayer.PlayerId > 0 && mergeDetail.VictimPlayer.PlayerId > 0)
                        {
                            GetMergeEnquirySessionDetails(mergeDetail.SurvivorPlayer.PlayerId, mergeDetail.VictimPlayer.PlayerId);
                        }
                        Validate();
                    }
                }

            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("BtnSearchSurvivor_OnClick", "UnMerge", ex.ToString());
            }
        }
        private void GetMergeEnquirySessionDetails(long survivorPlayerId, long victimPlayerID)
        {
            DataTable dt = new DataTable { TableName = "MergeStatus" };
            dt.Columns.Add(new DataColumn("MergeStatusID", typeof(string)));
            long totalRecords;
            List<MergeEnquiryHistory> lstmergeEnquirySessionID = _serviceClient.GetMergeSessionHistory(null, victimPlayerID, survivorPlayerId, null, null, null, dt, 3, out totalRecords, null, null);

            if (lstmergeEnquirySessionID != null && lstmergeEnquirySessionID.Any())
            {
                mergeEnquirySessionID = lstmergeEnquirySessionID[0].MergeEnquirySessionId;
            }
        }
        private bool Validate()
        {
            var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
            long universalPropertyId = _serviceClient.GetUniversalPropertyId();
            App.universalPropertyId = universalPropertyId;
            string createdBy = App.CurrentUserId;
            ValidationHelper helper = new ValidationHelper();
            string errorMessage = null;
            if (mergeDetail != null && mergeDetail.SurvivorPlayer != null)
            {
                App.survivorPlayerId = mergeDetail.SurvivorPlayer.PlayerId;
                #region Player has failed or no merge
                if (!helper.IsUnMergeValidate(mergeDetail, out errorMessage, "I", mergeEnquirySessionID))
                {
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion
                #region Player Deceased
                if (!helper.IsPlayerValid(mergeDetail.SurvivorPlayer.PlayerId, mergeDetail.SurvivorPlayer.UniversalPlayerId, out errorMessage, mergeDetail.SurvivorPlayer.PlayerId, mergeDetail.VictimPlayer.PlayerId, "I",mergeEnquirySessionID))
                {
                    LoggingManager.WriteError($"{errorMessage}.");
                    MergeUtlity.ShowMessage($"{errorMessage}.");
                    return false;
                }
                #endregion

                #region Victim Player            
                if (mergeDetail.SurvivorPlayer.IsPlayerVictim)
                {
                    errorMessage = String.Format(ATI.Loyalty.UniMerge.Properties.Resources.PlayerVictimMessage, mergeDetail.SurvivorPlayer.UniversalPlayerId);
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion

                #region Player Frozen
                List<PlayerPromoAccount> players = new List<PlayerPromoAccount>();
                players.Add(new PlayerPromoAccount() { PlayerId = mergeDetail.SurvivorPlayer.PlayerId, UniversalPlayerId = mergeDetail.SurvivorPlayer.UniversalPlayerId });
                players = _serviceClient.FreezePlayerPromoAccount(players, App.UserDefaultPropId, App.CurrentUserId, ATI.Loyalty.Common.Shared.CoreCommonEnums.BucketType.Promo, false);
                errorMessage = null;
                foreach (PlayerPromoAccount player in players)
                {
                    if (player.Frozen)
                    {
                        errorMessage = String.Format(ATI.Loyalty.UniMerge.Properties.Resources.AccountFrozenMessage, player.UniversalPlayerId);
                        _serviceClient.InsertMergeFailedForValidation(mergeDetail.VictimPlayer.PlayerId,
                                                            mergeDetail.SurvivorPlayer.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            errorMessage, -1, (Int16)CoreCommonEnums.ApplicationType.UniMerge, "I", mergeEnquirySessionID);
                        MergeUtlity.ShowMessage(errorMessage);
                        return false;
                    }
                }
                #endregion

                #region Player Group Frozen
                bool IsSurvivorHasFrozenGroup = _serviceClient.IsPlayerHasFrozenGroup(mergeDetail.SurvivorPlayer.PlayerId);
                errorMessage = null;
                if (IsSurvivorHasFrozenGroup)
                {
                    errorMessage = String.Format(ATI.Loyalty.UniMerge.Properties.Resources.GroupFrozenMessage, mergeDetail.SurvivorPlayer.UniversalPlayerId);
                    _serviceClient.InsertMergeFailedForValidation(mergeDetail.VictimPlayer.PlayerId,
                                                        mergeDetail.SurvivorPlayer.PlayerId,
                                                        App.CurrentUserId,
                                                        App.UserDefaultPropId,
                                                        errorMessage, -1, (Int16)CoreCommonEnums.ApplicationType.UniMerge, "I", mergeEnquirySessionID);
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion      

                #region Credit or Limited Type
                mergeDetail.SurvivorPlayer.IsCredit = _serviceClient.GetPlayerFlagTypes(mergeDetail.SurvivorPlayer.PlayerId).Contains(PlayerFlagType.Credit.GetDescription());
                mergeDetail.SurvivorPlayer.IsLimited = _serviceClient.GetPlayerFlagTypes(mergeDetail.SurvivorPlayer.PlayerId).Contains(PlayerFlagType.CreditLimited.GetDescription());

                if (mergeDetail.SurvivorPlayer.IsCredit || mergeDetail.SurvivorPlayer.IsLimited)
                {
                    if (!App.CanMergeCreditLimitedPlayer)
                    {
                        errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.CreditAndLimitedErrorMessage_Unmerge;
                        MergeUtlity.ShowMessage(errorMessage);
                        return false;
                    }
                }
                #endregion                

                #region Player Tier Expired
                if (_serviceClient.PlayerTierExpired(Convert.ToInt64(mergeDetail.SurvivorPlayer.PlayerId)))
                {
                    errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.ExpiredTierMessage;
                    MergeUtlity.ShowMessage(errorMessage);
                    return false;
                }
                #endregion


                #region Exclusion Plan based Player Restrictions
                if (helper.IsRestrictedAction(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, Restrictions.UnMerge, out errorMessage,mergeAction: "I", mergeSessionId: mergeEnquirySessionID,verifyVictimToo:true))
                {
                    LoggingManager.WriteError($"{errorMessage}.");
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

        #endregion

        private void BtnAction_Click(object sender, RoutedEventArgs e)
        {
            if (Validate())
            {
                long totalRecords = 0;
                var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
                if (mergeDetail != null)
                {
                    try
                    {
                        LoggingManager.WriteInfo(String.Format("MergeInquirySessionId: N/A  Victim: {0} Survivor: {1} - Start Creating MergeInquirySessionId for UnMerge", mergeDetail.VictimPlayer.UniversalPlayerId, mergeDetail.SurvivorPlayer.UniversalPlayerId));
                        DataTable dt = new DataTable { TableName = "MergeStatus" };
                        dt.Columns.Add(new DataColumn("MergeStatusID", typeof(string)));
                        if (!mergeEnquirySessionID.HasValue || mergeEnquirySessionID <= 0)
                        {
                            List<MergeEnquiryHistory> lstmergeEnquirySessionID = _serviceClient.GetMergeSessionHistory(null, mergeDetail.VictimPlayer.PlayerId, mergeDetail.SurvivorPlayer.PlayerId, null, null, null, dt, 3, out totalRecords, null, null);

                            if (lstmergeEnquirySessionID != null && lstmergeEnquirySessionID.Any())
                            {
                                mergeEnquirySessionID = lstmergeEnquirySessionID[0].MergeEnquirySessionId;
                            }
                        }
                        mergeDetail.MergeEnquirySessionId = _serviceClient.InsertMergeSessionValues("Unmerge In Progress",
                                            mergeDetail.VictimPlayer.PlayerId,
                                            mergeDetail.SurvivorPlayer.PlayerId,
                                            App.CurrentUserId,
                                            App.UserDefaultPropId, DateTimeOffset.Now, -1, (Int64)CoreCommonEnums.ApplicationType.UniMerge, mergeEnquirySessionID);

                        LoggingManager.WriteInfo(String.Format("MergeInquirySessionId: {0} Victim: {1} Survivor: {2} - Created MergeInquirySessionId for UnMerge", mergeDetail.MergeEnquirySessionId, mergeDetail.VictimPlayer.PlayerId, mergeDetail.SurvivorPlayer.PlayerId));

                        if (mergeDetail.MergeEnquirySessionId > 0)
                        {
                            MergeTransactionDetail mrgTransactionDetail = new MergeTransactionDetail();
                            mrgTransactionDetail.MergeEnquirySessionId = mergeDetail.MergeEnquirySessionId;
                            mrgTransactionDetail.Action = "D";
                            mrgTransactionDetail.Status = "Pending";
                            mrgTransactionDetail.TransactionDateTime = DateTimeOffset.Now;

                            long mergeActionID = InsertMergeAction(mrgTransactionDetail, App.UserDefaultPropId);

                            if (mergeActionID > 0)
                            {
                                while (true)
                                {
                                    List<MergeTransactionDetail> mergeTransactionDetail = _serviceClient.GetAllActiveTransactions(50, App.UserDefaultPropId, 'D', mergeDetail.MergeEnquirySessionId, null, null);

                                    if (mergeTransactionDetail != null
                                        && mergeTransactionDetail.FirstOrDefault() != null
                                        && mergeTransactionDetail.FirstOrDefault().Status.Equals("Success", StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        MergeUtlity.Redirect(this, Constants.UcUnmergeProperty);
                                        return;
                                    }
                                    else if (mergeTransactionDetail != null
                                        && mergeTransactionDetail.FirstOrDefault() != null
                                        && mergeTransactionDetail.FirstOrDefault().Status.Equals("Failed", StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        MergeUtlity.ShowMessage("Merge Enquiry Failed for UnMerge");
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                MergeUtlity.ShowMessage("Error in Merge Enquiry insertion for UnMerge.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _serviceClient.ErrorLog("BtnAction_OnClick", "UnMerge", ex.ToString());
                    }
                }
            }
        }

        private long InsertMergeAction(MergeTransactionDetail mrgTransactionDetail, long propertyID)
        {
            long result = 0;
            try
            {
                result = _serviceClient.InsertUpdateMergeAction(mrgTransactionDetail, propertyID);

                if (result > 0)
                {
                    LoggingManager.WriteInfo(String.Format("MergeAction ID: {0} for MergeEnqurySessionID: {1} created successfully for UnMerge", result, mrgTransactionDetail.MergeEnquirySessionId));
                }
                else
                {
                    LoggingManager.WriteInfo(String.Format("MergeAction ID: {0} for MergeEnqurySessionID: {1} creation failed for UnMerge", result, mrgTransactionDetail.MergeEnquirySessionId));
                }
            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("InsertMergeAction", "InsertMergeAction", ex.ToString());
            }
            return result;
        }
    }
}
