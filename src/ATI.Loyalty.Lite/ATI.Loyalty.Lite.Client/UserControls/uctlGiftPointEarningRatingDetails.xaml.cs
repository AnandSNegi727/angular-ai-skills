using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ATI.Loyalty.Common.Shared.BusinessObjects.Transaction;
using ATI.Loyalty.Common.Shared.BusinessObjects.Univ;
using ATI.Loyalty.Common.Shared.Helpers;
using HALo.SideCar.Client.Manager;
using HALo.SideCar.Client.Utilities;
using HALo.SideCar.Entity;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlGiftPointEarningRatingDetails.xaml
    /// </summary>
    public partial class uctlGiftPointEarningRatingDetails : UserControl
    {
        #region Private Fields
        bool canViewEarningDetail = false;
        ClientManager clientmanger;
        #endregion

        #region Private Constants

        private const string PRIZE_POPUP_HEADER = "INVENTORY CASH PRIZE DETAIL";
        private const string RATING_POPUP_HEADER = "INVENTORY CASH RATINGS";

        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="uctlGiftPointEarningRatingDetails"/> class.
        /// </summary>
        public uctlGiftPointEarningRatingDetails()
        {
            InitializeComponent();
            clientmanger = new ClientManager();
            this.Loaded += new RoutedEventHandler(uctlGiftPointEarningRatingDetails_Loaded);
        }

        /// <summary>
        /// Handles the Loaded event of the uctlGiftPointEarningRatingDetails control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        void uctlGiftPointEarningRatingDetails_Loaded(object sender, RoutedEventArgs e)
        {
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VIEWEARNINGDETAIL");
            if (function != null)
            {
                canViewEarningDetail = true;
            }

            grdColCompPoint.HeaderText = App.DisplayGiftPoints.BucketName;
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
                this.Visibility = System.Windows.Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlGiftPointEarningRatingDetails CloseButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Shows the detail.
        /// </summary>
        /// <param name="TierPointDetailId">The tier point detail identifier.</param>
        /// <param name="IsAdjusted">if set to <c>true</c> [is adjusted].</param>
        /// <param name="FlexRuleName">Name of the flex rule.</param>
        /// <returns></returns>
        public long ShowDetail(long TierPointDetailId, bool IsAdjusted, string FlexRuleName)
        {
            this.HidePanels();
            List<GiftPointEarningRating> GiftEarnings = null;
            try
            {
                this.HideMajorPanels();
                GiftEarnings = this.clientmanger.GetGiftPointDetailGetById(TierPointDetailId, IsAdjusted);
                if (GiftEarnings != null && GiftEarnings.Count > 0 && GiftEarnings[0].TransactionType != null)
                {
                    RatingType ratingTypeResolved;
                    TransactionTypeEnum transactionTypeResolved = EnumHelper.ResolveRatingTransTypeFromTransCode(GiftEarnings[0].TransactionType, out ratingTypeResolved);
                    NoTierPointHistory.Content = string.Empty;
                    switch (transactionTypeResolved)
                    {
                        case TransactionTypeEnum.Redemption:
                        case TransactionTypeEnum.Return:
                            {
                                PrizePanel.Visibility = Visibility.Visible;
                                this.FillBucketPrizeDetail(TierPointDetailId);
                            }
                            break;
                        default:
                            {
                                RatingPanel.Visibility = Visibility.Visible;
                                CompRatingEarningxamGrid.ItemsSource = GiftEarnings;
                                CompRatingEarningxamGrid.Visibility = Visibility.Visible;

                                this.DisplayRatingSpecificData(ratingTypeResolved, Convert.ToInt32(GiftEarnings[0].RatingId), FlexRuleName);
                            }
                            break;
                    }
                }
                else
                {
                    this.HidePanels();
                }
                ClientManager.logEvent(LogLevel.INFO, "uctlGiftPointEarningRatingDetails.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlGiftPointEarningRatingDetails UserControl_Loaded -->" + ex.ToString());
            }
            if (GiftEarnings == null) {
                return 0;
            }
            return GiftEarnings.Count;
        }

        private void HideMajorPanels()
        {
            CompRatingEarningxamGrid.ItemsSource = null;
            CompRatingEarningxamGrid.Visibility = Visibility.Collapsed;
            StRatingUpComingDetail.Visibility = Visibility.Collapsed;
            RatingPanel.Visibility = Visibility.Collapsed;
            PrizePanel.Visibility = Visibility.Collapsed;
            NoTierPointHistory.Content = "No Record Found";
        }



        /// <summary>
        /// Fills the bucket prize detail.
        /// </summary>
        /// <param name="TierPointDetailId">The tier point detail identifier.</param>
        private void FillBucketPrizeDetail(long TierPointDetailId)
        {
            DialogTitleLabel.Text = PRIZE_POPUP_HEADER;
            var prizeDetail = this.clientmanger.GetBucketPrizeDetailById(TierPointDetailId);
            txtBoxTransactionType.Text = prizeDetail.TransactionType;
            txtBoxTransactionDate.Text = prizeDetail.TransactionDate.ToString();
            txtBoxInventoryCash.Text = prizeDetail.InventoryCash.ToString();
            txtBoxIssuer.Text = prizeDetail.Issuer;
            txtBoxReason.Text = prizeDetail.Reason;
            txtBoxComments.Text = prizeDetail.Comments;
            txtBoxPrizeName.Text = prizeDetail.PrizeName;
            txtBoxPrizeActualCost.Text = prizeDetail.PrizeActualCost.ToString();
            txtBoxPrizeValue.Text = prizeDetail.PrizeValue.ToString();
        }



        /// <summary>
        /// Displays the rating specific data.
        /// </summary>
        /// <param name="ratingType">Type of the transaction.</param>
        /// <param name="ratingid">The ratingid.</param>
        /// <param name="FlexRuleName">Name of the flex rule.</param>
        private void DisplayRatingSpecificData(RatingType ratingType, int ratingid, string FlexRuleName)
        {
            DialogTitleLabel.Text = RATING_POPUP_HEADER;
            IEarningRatingDetail ratingDetail = UIHelper.GetRatingDataForRatingType(ratingType, ratingid);
            if (ratingDetail != null)
            {
                if (canViewEarningDetail)
                {
                    txtFlexRuleName.Text = FlexRuleName;
                }

                switch (ratingDetail.Type)
                {
                    case RatingType.Slots:
                        {
                            StRatingSlotDetail.Visibility = Visibility.Visible;
                            StRatingUpComingDetail.Visibility = Visibility.Visible;
                            FillRatingSlotDetail(ratingDetail as EarningRatingSlotDetail);
                        }
                        break;
                    case RatingType.Tables:
                        {
                            StRatingTableDetail.Visibility = Visibility.Visible;
                            StRatingUpComingDetail.Visibility = Visibility.Visible;
                            FillRatingTableDetail(ratingDetail as EarningRatingTableDetail);
                        }
                        break;
                    case RatingType.Retail:
                        {
                            StRatingDetail.Visibility = Visibility.Visible;
                            StRatingUpComingDetail.Visibility = Visibility.Visible;
                            FillRatingDetail(ratingDetail as EarningRetailRatingDetail);
                        }
                        break;
                    case RatingType.Hotel:
                        {
                            HotelRatingDetail.Visibility = Visibility.Visible;
                            StRatingUpComingDetail.Visibility = Visibility.Visible;
                            FillRatingHotelDetail(ratingDetail as EarningHotelRating);
                        }
                        break;
                    case RatingType.Parimutual:
                        {
                            ParimutuelRatingDetail.Visibility = Visibility.Visible;
                            StRatingUpComingDetail.Visibility = Visibility.Visible;
                            FillRatingParimutuelDetail(ratingDetail as EarningParimutuelRating);
                        }
                        break;
                    default:
                        {
                            this.HidePanels();
                        }
                        break;
                }
            }
            else
            {
                this.HidePanels();
            }
        }

        #region BindDetails

        /// <summary>
        /// Fills the rating hotel detail.
        /// </summary>
        /// <param name="firstRecord">The first record.</param>
        private void FillRatingHotelDetail(EarningHotelRating firstRecord)
        {
            txtHotelPlayerId.Text = firstRecord.PlayerId.ToString();
            txtHotelPropertyName.Text = firstRecord.PropertyName;
            txtHotelRatingType.Text = firstRecord.RatingType;
            txtHotelGameDate.Text = firstRecord.GameDate.ToString();
            txtHotelReservationID.Text = firstRecord.ReservationID;
            txtHotelEntertainmentAmount.Text = firstRecord.EntertainmentAmount.ToString();
            txtHotelTotalAmount.Text = firstRecord.TotalAmount.ToString();
            txtHotelBeverageAmount.Text = firstRecord.BeverageAmount.ToString();
            txtHotelFoodAmount.Text = firstRecord.FoodAmount.ToString();
            txtHotelMiscAmount.Text = firstRecord.MiscAmount.ToString();
            txtHotelRetailAmount.Text = firstRecord.RetailAmount.ToString();
            txtHotelRoomAmount.Text = firstRecord.RoomAmount.ToString();
            txtHotelTransportationAmount.Text = firstRecord.TransportationAmount.ToString();
            txtHotelSpaAmount.Text = firstRecord.SpaAmount.ToString();
        }

        /// <summary>
        /// Fills the rating parimutuel detail.
        /// </summary>
        /// <param name="firstRecord">The first record.</param>
        private void FillRatingParimutuelDetail(EarningParimutuelRating firstRecord)
        {
            txtParimutuelPlayerId.Text = firstRecord.PlayerId.ToString();
            txtParimutuelPropertyName.Text = firstRecord.PropertyName;
            txtParimutuelRatingType.Text = firstRecord.RatingType;
            txtParimutuelActualWin.Text = firstRecord.ParimutuelActualWin.ToString();
            txtParimutuelHandle.Text = firstRecord.ParimutuelHandle.ToString();
            txtParimutuelTheoWin.Text = firstRecord.ParimutuelTheoWin.ToString();
            txtParimutuelGames.Text = firstRecord.ParimutuelGames.ToString();
            txtParimutuelRFactor.Text = firstRecord.RFactor.ToString();
        }

        /// <summary>
        /// Fills the rating table detail.
        /// </summary>
        /// <param name="firstRecord">The first record.</param>
        private void FillRatingTableDetail(EarningRatingTableDetail firstRecord)
        {
            txtPlayerId.Text = Convert.ToString(firstRecord.PlayerId);
            txtPropertyName.Text = firstRecord.PropertyName;
            txtRatingType.Text = firstRecord.RatingType;
            txtGameDate.Text = Convert.ToString(firstRecord.GameDate);
            txtLocationID.Text = firstRecord.LocationID;
            txtGameID.Text = firstRecord.GameID;
            txtDeptID.Text = firstRecord.DeptID;
            txtAreaID.Text = firstRecord.AreaID;
            txtTimePlayed.Text = Convert.ToString(firstRecord.TimePlayed);
            txtMarkerBuyIn.Text = Convert.ToString(firstRecord.MarkerBuyIn);
            txtCpvBuyIn.Text = Convert.ToString(firstRecord.CpvBuyIn);
            txtOtherBuyIn.Text = Convert.ToString(firstRecord.OtherBuyIn);
            txtTotalBuyIn.Text = Convert.ToString(firstRecord.TotalBuyIn);
            txtCashBuyIn.Text = Convert.ToString(firstRecord.CashBuyIn);
            txtMoneyBuyIn.Text = Convert.ToString(firstRecord.MoneyBuyIn);
            txtChipIn.Text = Convert.ToString(firstRecord.ChipIn);
            txtChipOut.Text = Convert.ToString(firstRecord.ChipOut);
            txtRedeemCash.Text = Convert.ToString(firstRecord.RedeemCash);
            txtRedeemChip.Text = Convert.ToString(firstRecord.RedeemChip);
            txtRatedBy.Text = Convert.ToString(firstRecord.RatedBy);
            txtCalcTheoPct.Text = Convert.ToString(firstRecord.CalcTheoPct);
            txtTableAveBet.Text = Convert.ToString(firstRecord.TableAveBet);
            txtTableActualwin.Text = Convert.ToString(firstRecord.TableActualwin);
            txtTableTheoWin.Text = Convert.ToString(firstRecord.TableTheoWin);
        }

        /// <summary>
        /// Fills the rating slot detail.
        /// </summary>
        /// <param name="firstRecord">The first record.</param>
        private void FillRatingSlotDetail(EarningRatingSlotDetail firstRecord)
        {
            txtPlayerIdSlot.Text = Convert.ToString(firstRecord.PlayerId);
            txtPropertyNameSlot.Text = firstRecord.PropertyName;
            txtRatingTypeSlot.Text = firstRecord.RatingType;
            txtGameDateSlot.Text = Convert.ToString(firstRecord.GameDate);
            txtMachineID.Text = firstRecord.MachineID;
            txtGameIDSlot.Text = firstRecord.GameID;
            txtDenomId.Text = Convert.ToString(firstRecord.DenomId);
            txtTimePlayedSlot.Text = Convert.ToString(firstRecord.TimePlayed);
            txtEftIn.Text = Convert.ToString(firstRecord.EftIn);
            txtWatIn.Text = Convert.ToString(firstRecord.WatIn);
            txtPromoIn.Text = Convert.ToString(firstRecord.PromoIn);
            txtJackpotsWon.Text = Convert.ToString(firstRecord.JackpotsWon);
            txtTotalBuyInSlot.Text = Convert.ToString(firstRecord.TotalBuyIn);
            txtCalcTheoPctSlot.Text = Convert.ToString(firstRecord.CalcTheoPct);
            txtSlotAvgBet.Text = Convert.ToString(firstRecord.SlotAvgBet);
            txtSlotActualwin.Text = Convert.ToString(firstRecord.SlotActualwin);
            txtSlotTheoWin.Text = Convert.ToString(firstRecord.SlotTheoWin);
            txtThemeID.Text = firstRecord.ThemeID;
        }

        /// <summary>
        /// Fills the rating detail.
        /// </summary>
        /// <param name="firstRecord">The first record.</param>
        private void FillRatingDetail(EarningRetailRatingDetail firstRecord)
        {
            txtCheckNumber.Text = firstRecord.CheckNumber;
            txtRetailOutletID.Text = firstRecord.RetailOutletID;
            txtIssueEmployee.Text = firstRecord.IssueEmployee;
            txtStoreDescription.Text = firstRecord.StoreDescription;
            txtRoomAmount.Text = Convert.ToString(firstRecord.RoomAmount);
            txtFoodAmount.Text = Convert.ToString(firstRecord.FoodAmount);
            txtBeverageAmount.Text = Convert.ToString(firstRecord.BeverageAmount);
            txtTransportationAmount.Text = Convert.ToString(firstRecord.TransportationAmount);
            txtSpaAmount.Text = Convert.ToString(firstRecord.SpaAmount);
            txtRetailAmount.Text = Convert.ToString(firstRecord.RetailAmount);
            txtMiscAmount.Text = Convert.ToString(firstRecord.MiscAmount);
            txtTax.Text = Convert.ToString(firstRecord.Tax);
            txtTip.Text = Convert.ToString(firstRecord.Tip);
        }
        #endregion

        /// <summary>
        /// Handles the Unloaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlGiftPointEarningRatingDetails.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlGiftPointEarningRatingDetails UserControl_Unloaded -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Collapsed;
            StRatingTableDetail.Visibility = Visibility.Hidden;
            StRatingSlotDetail.Visibility = Visibility.Hidden;
            StRatingDetail.Visibility = Visibility.Hidden;
            HotelRatingDetail.Visibility = Visibility.Hidden;
            ParimutuelRatingDetail.Visibility = Visibility.Hidden;
        }

        /// <summary>
        /// Hides the panels.
        /// </summary>
        private void HidePanels()
        {
            StRatingTableDetail.Visibility = Visibility.Hidden;
            StRatingSlotDetail.Visibility = Visibility.Hidden;
            StRatingDetail.Visibility = Visibility.Hidden;
            StRatingUpComingDetail.Visibility = Visibility.Hidden;
            HotelRatingDetail.Visibility = Visibility.Hidden;
            ParimutuelRatingDetail.Visibility = Visibility.Hidden;
        }
    }
}
