using System.Windows.Controls;
using ATI.Loyalty.Doorman.Client.ViewModel;
using ATI.Loyalty.Doorman.Common.Entity;
using System;
using ATI.Loyalty.Doorman.Client.Model;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using ATI.Loyalty.Doorman.Common.Constants;

namespace ATI.Loyalty.Doorman.Client
{
    public delegate void CloseVoidDoormanBox();
    /// <summary>
    /// Interaction logic for CtrlProcessing.xaml
    /// </summary>
    public partial class ctrlVoidDoorman : UserControl
    {
        public event CloseVoidDoormanBox OnClose;

        private PlayerInfoResponse playerInfo;
        private DoormanAccess DoormanAccessObject { get; set; }
        private string UserId;
        private string Domain;

        private ObservableCollection<PlayerTrip> trips = new ObservableCollection<PlayerTrip>();

        public ctrlVoidDoorman()
        {
            InitializeComponent();
        }

        public void Show(PlayerInfoResponse plInfo, DoormanAccess doormanAccessObj, string user, string dmn)
        {
            grdVoidDoorman.IsEnabled = true;
            this.Visibility = System.Windows.Visibility.Visible;
            playerInfo = plInfo;
            DoormanAccessObject = doormanAccessObj;
            UserId = user;
            Domain = dmn;
            gridPlayerInfo.DataContext = DoormanAccessObject;
            GrdRuleDisplay.DataContext = DoormanAccessObject;
            trips = new ObservableCollection<PlayerTrip>();
            foreach (PlayerTrip t in plInfo.NonPlayTrips)
                trips.Add(t);

            lvTrips.ItemsSource = trips;
            TripCountLabel.Text = playerInfo.VoidTripCountText;
        }

        private void btnVoidDoormanVisit_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            List<long> tripstoVoid = trips.Where(x => x.IsVoided == true).Select(x => x.TripNumber).ToList();

            if (tripstoVoid == null || tripstoVoid.Count == 0)
            {
                return;
            }

            //DoormanAccessObject.DenialReason = string.Empty;
            //DoormanAccessObject.Trips = null;

            CtrlOverride.Show("AUTHORIZATION REQUIRED", UserId, Domain, DoormanAccessObject, null, DoormanConstants.VoidDoormanTripOverrideTypeID);
            grdVoidDoorman.IsEnabled = false;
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

            Int64 reasonId = Convert.ToInt64(((DoormanReasonCode)CtrlOverride.cboReasonCode.SelectedItem).ID);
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
                CreatedBy = "DOORMANAPP",
                TransactionId = 0,
                ReasonId = reasonId,
                PasswordUsed = 1,
                OverrideTypeId = DoormanConstants.VoidDoormanTripOverrideTypeID
            };

            foreach (var trip in trips.Where(x => x.IsVoided == true))
            {
                if (trip.TransactionId > 0)
                {
                    AdjustmentRequests adjustmentRequest = new AdjustmentRequests()
                    {
                        PlayerId = DoormanAccessObject.PlayerID,
                        BucketId = DoormanAccessObject.BucketId,
                        BucketViewId = DoormanAccessObject.BucketViewId,
                        UserId = DoormanAccessObject.UserInfo.UserID,
                        Password = DoormanAccessObject.UserInfo.Password,
                        Domain = DoormanAccessObject.UserInfo.Domain,
                        Balance = trip.TransactionAmount,
                        TripNumber = trip.TripNumber,
                        TransactionId = trip.TransactionId
                    };

                    DoormanModel.VoidDoormanEntry(adjustmentRequest, overrideLogInfo);
                }
                else
                {
                    DoormanModel.VoidTrips(tripstoVoid, overrideLogInfo);
                }


                this.Visibility = System.Windows.Visibility.Collapsed;

                if (OnClose != null)
                {
                    OnClose();
                }
                grdVoidDoorman.IsEnabled = true;
            }
        }
            private void CtrlOverride_OnClose()
            {
                grdVoidDoorman.IsEnabled = true;
            }
        }
    }
