using System.Windows.Controls;
using HA.HALo.Lounge.Client.ViewModel;
using HA.HALo.Lounge.Common.Entity;
using System;
using HA.HALo.Lounge.Client.Model;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using HA.HALo.Lounge.Common.Constants;

namespace HA.HALo.Lounge.Client
{
    public delegate void CloseVoidLoungeBox();
    /// <summary>
    /// Interaction logic for CtrlProcessing.xaml
    /// </summary>
    public partial class ctrlVoidLounge : UserControl
    {
        public event CloseVoidLoungeBox OnClose;

        private PlayerInfoResponse playerInfo;
        private LoungeAccess loungeAccessObject { get; set; }
        private string UserId;
        private string Domain;

        private ObservableCollection<PlayerTrip> trips = new ObservableCollection<PlayerTrip>();

        public ctrlVoidLounge()
        {
            InitializeComponent();
        }

        public void Show(PlayerInfoResponse plInfo, LoungeAccess loungeAccessObj, string user, string dmn)
        {
            grdVoidLounge.IsEnabled = true;
            this.Visibility = System.Windows.Visibility.Visible;
            playerInfo = plInfo;
            loungeAccessObject = loungeAccessObj;
            UserId = user;
            Domain = dmn;
            gridPlayerInfo.DataContext = loungeAccessObject;
            GrdRuleDisplay.DataContext = loungeAccessObject;
            trips = new ObservableCollection<PlayerTrip>();
            foreach (PlayerTrip t in plInfo.NonPlayTrips)
                trips.Add(t);

            lvTrips.ItemsSource = trips;
            TripCountLabel.Text = playerInfo.VoidTripCountText;
        }

        private void btnVoidLoungeVisit_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            List<long> tripstoVoid = trips.Where(x => x.IsVoided == true).Select(x => x.TripNumber).ToList();

            if (tripstoVoid == null || tripstoVoid.Count == 0)
            {
                return;
            }

            //loungeAccessObject.DenialReason = string.Empty;
            //loungeAccessObject.Trips = null;

            CtrlOverride.Show("AUTHORIZATION REQUIRED", UserId, Domain, loungeAccessObject, null, LoungeConstants.VoidLoungeTripOverrideTypeID);
            grdVoidLounge.IsEnabled = false;
        }

        private void btnCancel_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            this.Visibility = System.Windows.Visibility.Collapsed;

            if (OnClose != null)
            {
                OnClose();
            }
        }

        private void CtrlOverride_OnOverride()
        {
            List<long> tripstoVoid = trips.Where(x => x.IsVoided == true).Select(x => x.TripNumber).ToList();

            Int64 reasonId = Convert.ToInt64(((LoungeReasonCode)CtrlOverride.cboReasonCode.SelectedItem).ID);
            var overrideLogInfo = new OverrideLogInfo
            {
                IpAddress = string.Empty,
                Comments = CtrlOverride.txtComment.Text,
                SupervisorLogin = UserId,
                LoginUserName = UserId,
                NewValue = string.Empty,
                OriginalValue = string.Empty,
                PlayerId = playerInfo.PlayerID,
                PropertyId = 0,
                CreatedBy = "LOUNGEAPP",
                TransactionId = 0,
                ReasonId = reasonId,
                PasswordUsed = 1,
                OverrideTypeId = LoungeConstants.VoidLoungeTripOverrideTypeID
            };

            foreach (var trip in trips.Where(x => x.IsVoided == true))
            {
                if (trip.TransactionId > 0)
                {
                    AdjustmentRequests adjustmentRequest = new AdjustmentRequests()
                    {
                        PlayerId = loungeAccessObject.PlayerID,
                        BucketId = loungeAccessObject.BucketId,
                        BucketViewId = loungeAccessObject.BucketViewId,
                        UserId = loungeAccessObject.UserInfo.UserID,
                        Password = loungeAccessObject.UserInfo.Password,
                        Domain = loungeAccessObject.UserInfo.Domain,
                        Balance = trip.TransactionAmount,
                        TripNumber = trip.TripNumber,
                        TransactionId = trip.TransactionId
                    };

                    LoungeModel.VoidLoungeEntry(adjustmentRequest, overrideLogInfo);
                }
                else
                {
                    LoungeModel.VoidTrips(tripstoVoid, overrideLogInfo);
                }


                this.Visibility = System.Windows.Visibility.Collapsed;

                if (OnClose != null)
                {
                    OnClose();
                }
                grdVoidLounge.IsEnabled = true;
            }
        }
            private void CtrlOverride_OnClose()
            {
                grdVoidLounge.IsEnabled = true;
            }
        }
    }
