using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using HALo.SideCar.Entity;
using HALo.SideCar.Client.Manager;
using HALo.SideCar.Client.Utilities;
using ATI.Loyalty.Common.Shared.BusinessObjects.Univ;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Common.Shared.Helpers;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlChoiceCompTransactions.xaml
    /// </summary>
    public partial class uctlStatusPointEarningRatingDetail : UserControl
    {

        bool canViewEarningDetail = false;
        public uctlStatusPointEarningRatingDetail()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(uctlStatusPointEarningRatingDetail_Loaded);
        }

        void uctlStatusPointEarningRatingDetail_Loaded(object sender, RoutedEventArgs e)
        {
            grdColTierPoint.HeaderText = App.DisplayTierPoint.BucketName;
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VIEWEARNINGDETAIL");
            if (function != null)
            {
                canViewEarningDetail = true;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = System.Windows.Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusPointEarningRatingDetail CloseButton_Click -->" + ex.Message);
            }
        }

        public long CashBackPointID { get; set; }

        /// <summary>
        /// Shows the detail.
        /// </summary>
        /// <param name="TierPointDetailId">The tier point detail identifier.</param>
        /// <returns></returns>
        public long ShowDetail(long TierPointDetailId)
        {
            this.HidePanels();
            List<TierPointEarningRating> cashbackEarnings = null;
            try
            {
                ClientManager clientmanger = new ClientManager();
                cashbackEarnings = clientmanger.GetTierPointDetailGetById(TierPointDetailId);
                if (cashbackEarnings != null && cashbackEarnings.Count > 0)
                {
                    TierPointEarningRatingxamGrid.ItemsSource = cashbackEarnings;
                    TierPointEarningRatingxamGrid.Visibility = Visibility.Visible;
                    NoTierPointHistory.Content = "";

                    if (canViewEarningDetail == true)
                    {
                        lblFlexRuleName.Text = cashbackEarnings[0].FlexRuleName;
                    }

                    if (cashbackEarnings[0].TransactionType != null)
                    {
                        this.DisplayRatingSpecificData(cashbackEarnings[0].TransactionType, Convert.ToInt32(cashbackEarnings[0].RatingId));
                    }
                }
                else
                {
                    this.HidePanels();
                    TierPointEarningRatingxamGrid.ItemsSource = null;
                    TierPointEarningRatingxamGrid.Visibility = Visibility.Hidden;
                    NoTierPointHistory.Content = "No Record Found";
                }
                ClientManager.logEvent(LogLevel.INFO, "uctlStatusPointEarningRatingDetail.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusPointEarningRatingDetail UserControl_Loaded -->" + ex.ToString());
            }
            if (cashbackEarnings == null)
            {
                return 0;
            }
            return cashbackEarnings.Count;
        }

        /// <summary>
        /// Displays the rating specific data.
        /// </summary>
        /// <param name="transactionType">Type of the transaction.</param>
        /// <param name="ratingid">The ratingid.</param>
        private void DisplayRatingSpecificData(string transactionType, int ratingid)
        {
            RatingType ratingTypeResolved = EnumHelper.ResolveRatingTypeFromTransCode(transactionType);
            IEarningRatingDetail ratingDetail = UIHelper.GetRatingDataForRatingType(ratingTypeResolved, ratingid);
            if (ratingDetail != null)
            {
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


        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlStatusPointEarningRatingDetail.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusPointEarningRatingDetail UserControl_Unloaded -->" + ex.Message);
            }

        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Collapsed;
            StRatingTableDetail.Visibility = Visibility.Hidden;
            StRatingSlotDetail.Visibility = Visibility.Hidden;
            StRatingDetail.Visibility = Visibility.Hidden;
        }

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
