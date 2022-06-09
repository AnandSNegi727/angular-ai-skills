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
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Common.Shared.BusinessObjects.Univ;
using ATI.Loyalty.Common.Shared.Helpers;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlCompRatingEarningDetail.xaml
    /// </summary>
    public partial class uctlCompRatingEarningDetail : UserControl
    {
        bool canViewEarningDetail = false;
        CommonBusiness common = new CommonBusiness();

        public uctlCompRatingEarningDetail()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(uctlCompRatingEarningDetail_Loaded);
        }

        void uctlCompRatingEarningDetail_Loaded(object sender, RoutedEventArgs e)
        {
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VIEWEARNINGDETAIL");
            if (function != null)
            {
                canViewEarningDetail = true;
            }

            grdColCompPoint.HeaderText = App.DisplayComp.BucketName;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = System.Windows.Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlCompRatingEarningDetail CloseButton_Click -->" + ex.Message);
            }
        }
       
        /// <summary>
        /// Displays the rating specific data.
        /// </summary>
        /// <param name="transactionType">Type of the transaction.</param>
        /// <param name="ratingid">The ratingid.</param>
        /// <param name="RewardsRuleName">Name of the rewards rule.</param>
        private void DisplayRatingSpecificData(string transactionType, int ratingid, string RewardsRuleName)
        {

            RatingType ratingTypeResolved = EnumHelper.ResolveRatingTypeFromTransCode(transactionType);
            IEarningRatingDetail ratingDetail = UIHelper.GetRatingDataForRatingType(ratingTypeResolved, ratingid);
            if (ratingDetail != null)
            {
                if (canViewEarningDetail)
                {
                    txtFlexRuleName.Text = RewardsRuleName;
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

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlCompRatingEarningDetail.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlCompRatingEarningDetail UserControl_Unloaded -->" + ex.Message);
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
