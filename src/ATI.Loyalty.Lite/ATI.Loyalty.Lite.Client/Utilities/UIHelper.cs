using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.Univ;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client;
using System.Windows.Media;

namespace ATI.Loyalty.Lite.Client.Utilities
{
    public static class UIHelper
    {
        public const string ADJUSTBUCKETVALUE = @"UserControls\uctlAdjustBucketValue.xaml";
        public const string ADJUSTPLAYERSTATUS = @"UserControls\uctlAdjustPlayerStatus.xaml";
        public const string LINKPLAYER = @"UserControls\uctlLinkPlayer.xaml";
        public const string UNLINKPLAYER = @"UserControls\uctlUnlinkPlayer.xaml";        
        public const string STATUSHISTORY = @"Usercontrols\uctlStatusHistory.xaml";
        public const string STATUSPOINTEARNINGS = @"Usercontrols\uctlStatusPointEarnings.xaml";
        public const string GIFTSPOINTEARNINGS = @"Usercontrols\uctlGiftPointEarnings.xaml";
        public const string PATRONMATCH = @"Usercontrols\uctlPatronMatch.xaml";
        public const string MESSAGEBOX = @"UserControls\uctlMessageBox.xaml";
        public const string PLAYERINFORMATIONSYNC = @"Usercontrols\uctlPlayerInformationSync.xaml";
        public const string BALANCEEXPIRATIONEXCEPTION = @"Usercontrols\uctlBalanceExpirationException.xaml";
        public const string BALANCEEXPIRATIONEXCEPTIONPOPUP = @"Usercontrols\uctlBalaceExpirationException_PopUp.xaml";
        public const string PUSHPLAYERENROLLMENT = @"Usercontrols\uctlPushPlayerEnrollment.xaml";
        public const string MANAGEPLAYERINTEREST = @"Usercontrols\uctlPlayerInterests.xaml";
        public const string PLAYERCOMMENT = @"Usercontrols\uctlPlayerComment.xaml";
        public const string PLAYERPROMOTION = @"Usercontrols\uctlPlayerPromotion.xaml";
        public const string ALLPROMOTION = @"Usercontrols\uctlAllPromotion.xaml";
        public const string PROMOTION = @"Usercontrols\uctlPromotion.xaml";
        public const string PROMOTIONEVENTPICKX = @"Usercontrols\uctlPromotionEventPickX.xaml";
        public const string PROMOTIONEVENT = @"Usercontrols\uctlPromotionEvent.xaml";
        public const string PROMOTIONEVENTPRIZE = @"Usercontrols\uctlPromotionEventPrize.xaml";
        public const string PLAYERHOSTS = @"Usercontrols\uctlPlayerHosts.xaml";
        public const string HOTELSTAY = @"Usercontrols\uctlHotelReservation.xaml";
        public const string PLAYERHOSTDETAIL = @"Usercontrols\uctlPlayerHostDetail.xaml";
        public const string PLAYERDAPPLANS = @"Usercontrols\uctlPlayerDAPPlans.xaml";
        public const string CHOICECOMPTRANSACTIONS = @"Usercontrols\uctlChoiceCompTransactions.xaml";
        public const string DISCRETIONARYCOMPTRANSACTIONS = @"Usercontrols\uctlDiscretionaryComps.xaml";
        public const string UNASSIGNEDPROMOTIONEVENTS = @"Usercontrols\uctlPromotionUnAssignedEvents.xaml";
        public const string PLAYEROFFERS = @"Usercontrols\uctlPlayerAssignedOffers.xaml";
        public const string OFFERREDEEMBYBARCODE = @"Usercontrols\uctlOfferRedeemByBarcode.xaml";
        public const string ALLOFFERS = @"Usercontrols\uctlAllOffers.xaml";
        public const string OFFERDETAILS = @"Usercontrols\uctlOfferDetails.xaml";
        public const string OFFERRESTRICTIONS = @"Usercontrols\uctlOfferRestrictions.xaml";
        public const string PLAYEROPTINS = @"Usercontrols\uctlPlayerOptins.xaml";
        public const string MESSAGEBOXOFFERS = @"UserControls\uctlMessageBoxOffers.xaml";
        public const string PLAYERRUNNINGBALANCE = @"UserControls\uctlRunningBalances.xaml";
        public const string CASHBACKEARNINGHISTORY = @"UserControls\uctlPlayerEarnings.xaml";
        public const string ISSUECOMP = @"UserControls\uctlIssueComp.xaml";
        public const string OPTIN = @"UserControls\uctlOptin.xaml";
        public const string PLAYERINTERESTS = @"Usercontrols\uctlPlayerInterests.xaml";
        public const string REDEEMOFFER = @"Usercontrols\uctlRedeemOffer.xaml";
        public const string PLAYEROFFERDETAILS = @"Usercontrols\uctlPlayerOfferDetails.xaml";
        public const string REDEEMCOMP = @"Usercontrols\uctlRedeemComp.xaml";
        public const string ViewPendingEarnings = @"Usercontrols\uctlPendingEarning.xaml";
        public const string EditPendingEarningStatus = @"Usercontrols\uctlEditPendingEarningStatus.xaml";
        public const string FlagIncompleteProfilePopUp = @"Usercontrols\uctlFlagIncompleteProfilePopUp.xaml";
        public const string FlagDoNotContactPopUp = @"Usercontrols\uctlFlagDoNotContactPopUp.xaml";
        public const string FlagDeceasedPlayerPopUp = @"Usercontrols\uctlFlagDeceasedPlayerPopUp.xaml";

        public const string OverFlowEarnings = @"Usercontrols\uctlOverFlowEarnings.xaml";
        public const string VerifyReinstate = @"Usercontrols\uctlVerifyReinstate.xaml";
        public const string ConfirmReinstat = @"Usercontrols\uctlConfirmReinstate.xaml";
        public const string VerifyReassign = @"Usercontrols\uctlVerifyReassign.xaml";
        public const string ConfirmReassign = @"Usercontrols\uctlConfirmReassign.xaml";

        public const string ManageOverFlowEarnings = @"Usercontrols\uctlManageOverflowEarnings.xaml";

        public const string PrintPlayerCard = @"Usercontrols\uctlPrintPlayerCard.xaml";

        public const string BucketAwards = @"Usercontrols\uctlBucketAwards.xaml";
        public const string BucketAwardDetail = @"Usercontrols\uctlBucketAwardsDetails.xaml";
        public const string BucketNotAssignedAward = @"Usercontrols\uctlNotAssignedBucketAwards.xaml";
        public const string PointTransactions = @"Usercontrols\uctlPointTransactions.xaml";
        public const string BucketAwardBlackout = @"Usercontrols\uctlBucketAwardBlackout.xaml";
        public const string ManagePlayerContactInformation = @"Usercontrols\uctlManagePlayerContactInformation.xaml";
        public const string UpdateContactInfoEmailPopup = @"Usercontrols\uctlUpdateContactInfoEmailPopup.xaml";
        public const string UpdateContactInfoPhonePopup = @"Usercontrols\uctlUpdateContactInfoPhonePopup.xaml";
        public const string UpdateContactInfoSMSPopup = @"Usercontrols\uctlUpdateContactInfoSMSPopup.xaml";
        public const string UpdateContactInfoSocialPopup = @"Usercontrols\uctlUpdateContactInfoSocialPopup.xaml";
        public const string UpdateContactInfoAddressPopup = @"Usercontrols\uctlUpdateContactInfoAddressPopup.xaml";
        public const string PlayerGuestPreferences = @"Usercontrols\uctlPlayerGuestPreferences.xaml";
        public const string EnrollPlayer = @"Usercontrols\uctlEnrollPlayer.xaml";
        public const string CancelEnrollPlayerPopup = @"Usercontrols\uctlCancelCurrentEnrollment_NotificationPopup.xaml";
        public const string PossibleDuplicateAccount = @"Usercontrols\uctlPlayerPossibleDuplicateAccount.xaml";
        public const string ViewPatronAccount = @"Usercontrols\uctlViewPatronAccount.xaml";
        public const string EnrollSuccess = @"Usercontrols\uctlEnrollPlayer_succesPopup.xaml";
        public const string PrintEnrollPlayerCard = @"Usercontrols\uctlEnrollPlayer_PrintCard.xaml";
        public const string IDExpiredPopup = @"Usercontrols\uctlIdExpiredPopup.xaml";
        public const string TempAccountPopup = @"Usercontrols\uctlTempAccountPopup.xaml";
        public const string TempAddressPopup = @"Usercontrols\uctlFlagPlayerTempAddress.xaml";
        public const string ChangePasswordPopup = @"Usercontrols\uctlChangePassword.xaml";
        public const string EventBlocks = @"Usercontrols\uctlEventBlocks.xaml";
        public const string AddPatrontoEvent = @"Usercontrols\uctlAddPatrontoEvent.xaml";
        public const string LimitedPopup = @"Usercontrols\uctlFlagPlayerLT.xaml";
        public const string CreditPopup = @"Usercontrols\uctlFlagPlayerCR.xaml";
        public const string PBTCashPopup = @"Usercontrols\uctlFlagPlayerPC.xaml";
        public const string FOPopUp = @"Usercontrols\uctlFlagPlayerFO.xaml";
        public const string TrPopUP = @"Usercontrols\uctlFlagPlayerTR.xaml";
		public const string PlayerPropertyDAPPlans = @"Usercontrols\uctlPropertyDapPlans.xaml";
        public const string UserTransactionLog = @"Usercontrols\uctlUserTransactionLog_Popup.xaml";
        public const string PlayerTransactionLog = @"Usercontrols\uctlPlayerTransactionLog_Popup.xaml";
        public const string LinkEncoreAccount = @"Usercontrols\uctlLinkEncoreAccount_Popup.xaml";
        public const string ConfirmEncoreNumber = @"UserControls\uctlConfirmEncoreNumber.xaml";
        public const string PromoTransactions = @"Usercontrols\uctlPromoTransactions.xaml";
        public const string PromoTransactionDetail = @"Usercontrols\uctlPromoTransactionDetail.xaml";
        public const string PlayerSearchShortcut = @"Usercontrols\uctlPlayerSearchShortcut.xaml";
        public const string EventTicketPickUp = @"Usercontrols\uctlEventTicketPickUp.xaml";
        public const string ADDRESETPIN = @"Usercontrols\uctlAddPlayerPin.xaml";        
        public const string DashboardProfitability = @"Usercontrols\uctlProfitability.xaml";
        public const string ManagePlayerExclusions = @"Usercontrols\uctlViewExclusionPopUp.xaml";
        public const string ManageAddPlayerExclusions = @"Usercontrols\uctlAddExclusionPopUp.xaml";
        public const string PlayerArchivalStatus = @"Usercontrols\uctlPlayerArchivalStatus_Popup.xaml";
        public const string PlayerTransactions = @"UserControls\uctlPlayerTransactions.xaml";
        public const string CompItemSearch = @"UserControls\uctlCompItemSearchGrid.xaml";
        public const string BucketBalancePopup = @"UserControls\uctlBucketBalance_PopUp.xaml";
        public const string IdVerification = @"Usercontrols\ucPlayerVerification_Popup.xaml";
        public const string ViewPlayerGroups = @"Usercontrols\uctlPlayerGroups.xaml";
        public const string PlayerGroupsFlagTypePopup = @"Usercontrols\uctlFlagPlayerGroupParticipationTypePopup.xaml";
        public const string ContactVerificationPopup = @"Usercontrols\uctlContactVerification.xaml";
        public const string MobileAccountPopup =  @"Usercontrols\uctlFlagMobileAccountPopUp.xaml";
        public const string TransationArchivingPopup = @"Usercontrols\uctlFlagTransationArchivingPopup.xaml";
        public const string BucketBalanceExpiration = @"Usercontrols\uctlFlagBucketBalanceExpirationPopup.xaml";
        /// <summary>
        /// The player frozen account
        /// </summary>
        public const string PlayerFrozenAccount = @"Usercontrols\uctlPlayerFrozenAccount.xaml";
        /// <summary>
        /// The player frozen account
        /// </summary>
        public const string PlayerFrozenGroups = @"Usercontrols\uctlPlayerFrozenGroups.xaml";

        #region Grid Constants

        public const int PopUpGridHeaderHeight = 29;
        public const int PopUpGridRowHeight = 26;
        
        #endregion
        
        public static void LoadComponent(DependencyObject dependencyObject1, string xamlElement)
        {
            try
            {

                DependencyObject dependencyObject = dependencyObject1;
                if (dependencyObject is Grid)
                {
                    Grid grdParent = (Grid)dependencyObject;
                    UserControl usrCntrl = (UserControl)System.Windows.Application.LoadComponent(new Uri(xamlElement, System.UriKind.RelativeOrAbsolute));
                    grdParent.Children.Add(usrCntrl);
                    grdParent.Visibility = Visibility.Visible;
                }
            }
            catch (Exception)
            {
            }

        }

        #region RemoveComponent -  For Removing an user control from  a parent grid

        public static void RemoveComponent(DependencyObject dependencyObject1)
        {
            try
            {
                DependencyObject dependencyObject = dependencyObject1;
                if (dependencyObject is Grid)
                {
                    Grid grdParent = (Grid)dependencyObject;
                    if (grdParent.Children != null)
                    {

                        grdParent.Visibility = Visibility.Hidden;
                        //if (grdParent.Children.Count > 1)
                        //{
                        //    grdParent.Children.RemoveAt(grdParent.Children.Count - 1);
                        //}
                        grdParent.Children.Clear();

                    }

                }
            }
            catch (Exception)
            {
            }

        }

        public static void RemoveCommentComponent(DependencyObject dependencyObject1)
        {
            try
            {
                DependencyObject dependencyObject = dependencyObject1;
                if (dependencyObject is Grid)
                {
                    Grid grdParent = (Grid)dependencyObject;
                    if (grdParent.Children != null)
                    {
                        if (grdParent.Children.Count > 1)
                        {
                            grdParent.Children.RemoveAt(grdParent.Children.Count - 1);
                        }
                        else
                        {
                            grdParent.Children.Clear();
                        }
                    }

                }
            }
            catch (Exception)
            {
            }
        }

        #endregion

        #region RemoveAndLoadComponent  -   For Removing an user control and loading another one inside a parent grid   - updated on 2012 Mar 09
        public static void RemoveAndLoadComponent(DependencyObject dependencyObject1, string xamlElement)
        {
            try
            {
                DependencyObject dependencyObject = dependencyObject1;
                if (dependencyObject is Grid)
                {
                    Grid grdParent = (Grid)dependencyObject;
                    if (grdParent.Children != null)
                    {
                        for (int i = (grdParent.Children.Count - 1); i >= 0; i--)
                        {
                            grdParent.Children.RemoveAt(i);
                        }
                    }
                    grdParent.Children.Clear();
                    UserControl usrCntrl = (UserControl)System.Windows.Application.LoadComponent(new System.Uri(xamlElement, System.UriKind.RelativeOrAbsolute));
                    grdParent.Children.Add(usrCntrl);
                }
            }
            catch (Exception)
            {
            }
        }
        #endregion

        #region Rating Data Display On Earning Tabs

        /// <summary>
        /// Gets the type of the rating data for rating.
        /// </summary>
        /// <param name="ratingType">Type of the rating.</param>
        /// <param name="ratingId">The rating identifier.</param>
        /// <returns></returns>
        public static IEarningRatingDetail GetRatingDataForRatingType(RatingType ratingType, int ratingId)
        {
            ClientManager manager = new ClientManager();
            IEarningRatingDetail ratingDetail = null;
            switch (ratingType)
            {
                case RatingType.Slots:
                    {
                        ratingDetail = manager.GetEarningSlotRatingById(ratingId).FirstOrDefault();
                    }
                    break;
                case RatingType.Tables:
                    {
                        ratingDetail = manager.GetEarningTableRatingsById(ratingId).FirstOrDefault();
                    }
                    break;
                case RatingType.Retail:
                    {
                        ratingDetail = manager.GetEarningRetailRatingById(ratingId).FirstOrDefault();
                    }
                    break;
                case RatingType.Hotel:
                    {
                        ratingDetail = manager.GetEarningHotelRatingById(ratingId).FirstOrDefault();
                    }
                    break;
                case RatingType.Parimutual:
                    {
                        ratingDetail = manager.GetEarningParimutuelRatingById(ratingId).FirstOrDefault();
                    }
                    break;
                default:
                    break;
            }

            if (ratingDetail != null)
            {
                ratingDetail.Type = ratingType;
            }

            return ratingDetail;
        }




        #endregion

        #region Restriction and Exclusion Specific Methods


        /// <summary>
        /// Determines whether [is restricted action] [the specified restriction].
        /// </summary>
        /// <param name="restriction">The restriction.</param>
        /// <param name="exclusionPlanName">Name of the exclusion plan.</param>
        /// <param name="hasDapOverridePermission">The has dap override permission.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is restricted action] [the specified restriction]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsRestrictedAction(Restrictions restriction, out string exclusionPlanName, bool? hasDapOverridePermission = null, string universalPlayerId = null)
        {
            bool isRestricted = false;
            ClientManager manager = new ClientManager();
            PlayerRestriction playerRestriction = manager.GetPlayerRestriction(ClientManager.PropertyID, universalPlayerId ?? ClientManager.objPlayerSearch.UniversalPlayerId, restriction, hasDapOverridePermission.GetValueOrDefault(ClientManager.HasDapOverridePermissionGranted));
            exclusionPlanName = playerRestriction.ExclusionPlan?.ExclusionPlanName;
            if (playerRestriction.IsRestricted)
            {
                isRestricted = true;
            }

            return isRestricted;
        }

        /// <summary>
        /// Validates the player restriction.
        /// </summary>
        /// <param name="restriction">The restriction.</param>
        /// <param name="parent">The parent.</param>
        /// <param name="hasDapOverridePermission">The has dap override permission.</param>
        /// <param name="showError">if set to <c>true</c> [show error].</param>
        /// <returns></returns>
        public static bool ValidatePlayerRestriction(Restrictions restriction, DependencyObject parent, bool? hasDapOverridePermission = null, bool showError = true)
        {
            return UIHelper.ValidatePlayerRestriction(restriction, ClientManager.objPlayerSearch.UniversalPlayerId, parent, hasDapOverridePermission, showError);
        }


        /// <summary>
        /// Validates the player restriction.
        /// </summary>
        /// <param name="restriction">The restriction.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="parent">The parent.</param>
        /// <param name="hasDapOverridePermission">The has dap override permission.</param>
        /// <param name="showError">if set to <c>true</c> [show error].</param>
        /// <returns></returns>
        public static bool ValidatePlayerRestriction(Restrictions restriction, string universalPlayerId, DependencyObject parent, bool? hasDapOverridePermission = null, bool showError = true)
        {
            bool isRestricted = false;
            ClientManager manager = new ClientManager();
            PlayerRestriction playerRestriction = manager.GetPlayerRestriction(ClientManager.PropertyID, universalPlayerId, restriction, hasDapOverridePermission.GetValueOrDefault(ClientManager.HasDapOverridePermissionGranted));
            if (playerRestriction.IsRestricted)
            {
                isRestricted = true;
                if (showError)
                {
                    App.getMessage("DAPPlDeny");
                    ClientManager.Message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction?.ExclusionPlan?.ExclusionPlanName);
                    UIHelper.LoadComponent(parent, UIHelper.MESSAGEBOX); 
                }
            }

            return isRestricted;
        }

        /// <summary>
        /// Clears the restriction cache.
        /// </summary>
        /// <returns></returns>
        public static bool ClearRestrictionCache()
        {
            ClientManager manager = new ClientManager();
            return manager.ClearPlayerRestrictionCache(ClientManager.PropertyID, ClientManager.objPlayerSearch.UniversalPlayerId);
        }
        #endregion
        
        public static FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            if (count < 1)
                return null;

            FrameworkElement fe;

            for (int i = 0; i < count; i++)
            {
                fe = VisualTreeHelper.GetChild(parent, i) as FrameworkElement;
                if (fe != null)
                {
                    if (fe.Name == name)
                        return fe;

                    fe = GetDescendantFromName(fe, name);
                    if (fe != null)
                        return fe;
                }
            }

            return null;
        }
    }
}

