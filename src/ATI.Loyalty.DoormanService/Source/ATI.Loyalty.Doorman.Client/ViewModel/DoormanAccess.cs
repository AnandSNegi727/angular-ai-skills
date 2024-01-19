using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Media;
using ATI.Loyalty.Doorman.Client.DoormanService;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Enums;

namespace ATI.Loyalty.Doorman.Client.ViewModel
{
    public class DoormanAccess : INotifyPropertyChanged
    {
        public void SetDefaults()
        {
            InputPlayerID = 0;
            AllowGuests = true;
            IsAdmitGuestEnable = true;
            GuestList = new List<string>();
            OverrideLogInfos = new List<OverrideLogInfo>();
        }

        public LandingVM UserInfo { get; set; }

        string playerFullName;
        public string PlayerFullName
        {
            get
            {
                return playerFullName;
            }
            set
            {
                playerFullName = value;
                RaisePropertyChanged("PlayerFullName");
            }
        }

        public long PlayerID { get; set; }

        public bool IsFreeEntry { get; set; }

        string universalPlayerID;
        public string UniversalPlayerID
        {
            get
            {
                return universalPlayerID;
            }
            set
            {
                universalPlayerID = value;
                RaisePropertyChanged("UniversalPlayerID");
            }
        }

        string birthDate;
        public string BirthDate
        {
            get
            {
                return string.Format("Date Of Birth: {0}", birthDate);
            }
            set
            {
                birthDate = value;
                RaisePropertyChanged("BirthDate");
            }
        }

        string playerTierName;
        public string PlayerTierName
        {
            get
            {
                return string.Format("{0}: {1}", tierDisplayText, playerTierName);
            }
            set
            {
                playerTierName = value;
                RaisePropertyChanged("PlayerTierName");
            }
        }

        decimal todaysTierPoint;
        public decimal TodaysTierPoint
        {
            get
            {
                return todaysTierPoint;
            }
            set
            {
                todaysTierPoint = value;
                RaisePropertyChanged("TodaysTierPointLabel");
            }
        }

        string tierDisplayText;
        public string TierDisplayText
        {
            get
            {
                return tierDisplayText;
            }
            set
            {
                tierDisplayText = value;
                RaisePropertyChanged("TierDisplayText");
            }
        }

        private int nTrips;
        public int NTrips
        {
            set
            {
                nTrips = value;
                RaisePropertyChanged("PointsEarnedInLastNTripsLabel");
            }
        }

        int pointsEarnedInLastNTrips;
        public int PointsEarnedInLastNTrips
        {
            set
            {
                pointsEarnedInLastNTrips = value;
                RaisePropertyChanged("PointsEarnedInLastNTripsLabel");
            }
        }

        public string PointsEarnedInLastNTripsLabel
        {
            get
            {
                return string.Format("Tier Points Earned in Last {0} Trips: {1:N0}", nTrips, pointsEarnedInLastNTrips);
            }
        }

        string lastTripDate;
        public string LastTripDate
        {
            set
            {
                lastTripDate = value;
                RaisePropertyChanged("LastTripDateLabel");
            }
        }

        public string LastTripDateLabel
        {
            get
            {
                return string.Format("Date of Last Trip: {0}", lastTripDate);
            }
        }

        int totalTripsWithoutPlay;
        public int TotalTripsWithoutPlay
        {
            set
            {
                totalTripsWithoutPlay = value;
                RaisePropertyChanged("TotalTripsWithoutPlayLabel");
            }
        }

        public string TotalTripsWithoutPlayLabel
        {
            get
            {
                return string.Format("Total Number of Trips Without Play: {0}", totalTripsWithoutPlay);
            }
        }

        public string EntriesPerDayLabel
        {
            get
            {
                return string.Format("Guests for {0}: {1}", tierDisplayText, entriesPerDay);
            }
        }

        public string EntriesRedeemedLabel
        {
            get
            {
                return string.Format("Guests used: {0}", entriesRedeemed);
            }
        }

        int entriesPerDay;
        public int EntriesPerDay
        {
            set
            {
                entriesPerDay = value;
                RaisePropertyChanged("EntriesPerDayLabel");
            }
        }

        int entriesRedeemed;
        public int EntriesRedeemed
        {
            set
            {
                entriesRedeemed = value;
                if (UserInfo != null && (!UserInfo.HasOverridePermission && (entriesRedeemed - entriesPerDay) > 0))
                {
                    AllowGuests = false;
                }

                RaisePropertyChanged("EntriesRedeemedLabel");
                RaisePropertyChanged("AllowGuests");
            }
        }


        int chargedGuest;
        public int ChargedGuest
        {
            get
            {
                return chargedGuest;
            }
            set
            {
                chargedGuest = value;
                RaisePropertyChanged("ChargedGuest");
                RaisePropertyChanged("TotalGuest");
            }
        }

        int compedGuest;
        public int CompedGuest
        {
            get
            {
                return compedGuest;
            }
            set
            {
                compedGuest = value;
                RaisePropertyChanged("CompedGuest");
                RaisePropertyChanged("TotalGuest");
                RaisePropertyChanged("CompedGuestBackGroundColor");
                RaisePropertyChanged("CompedGuestForeGroundColor");
            }
        }

        public Brush CompedGuestBackGroundColor
        {
            get
            {
                return CompedGuest > 0 ? new SolidColorBrush(Colors.Red) : new SolidColorBrush(Colors.White);
            }

        }

        public Brush CompedGuestForeGroundColor
        {
            get
            {
                return CompedGuest > 0 ? new SolidColorBrush(Colors.White) : new SolidColorBrush(Colors.Black);
            }

        }

        public int TotalGuest
        {
            get
            {
                return chargedGuest + compedGuest;
            }
        }

        //public int GamingCompedBalance
        //{
        //    get
        //    {
        //        if (IsFreeEntry)
        //        {
        //            return (entriesPerDay - entriesRedeemed + 1);
        //        }
        //        else
        //        {
        //            return (entriesPerDay - entriesRedeemed);
        //        }

        //    }
        //}

        //public int GamingComp
        //{
        //    get
        //    {
        //        if (compedGuest > GamingCompedBalance)
        //        {
        //            return GamingCompedBalance - (IsFreeEntry ? 1 : 0);
        //        }
        //        else
        //        {
        //            return compedGuest - (IsFreeEntry ? 1 : 0);
        //        }

        //    }
        //}

        //public int NonGamingComp
        //{
        //    get
        //    {
        //        if (compedGuest > GamingCompedBalance)
        //        {
        //            return compedGuest - (GamingComp + (IsFreeEntry ? 1 : 0));
        //        }
        //        return 0;
        //    }
        //}

        //public bool IsNonGamingComped
        //{
        //    get
        //    {
        //        return (compedGuest - GamingCompedBalance) > 0;
        //    }
        //}

        string userPassword;
        public string UserPassword
        {
            get
            {
                return userPassword;
            }
            set
            {
                userPassword = value;
                RaisePropertyChanged("UserPassword");
            }
        }

        bool isAllowOverride;
        public bool IsAllowOverride
        {
            get
            {
                return isAllowOverride;
            }
            set
            {
                isAllowOverride = value;
                RaisePropertyChanged("IsAllowOverride");
            }
        }

        bool isAdmitGuestEnable;
        public bool IsAdmitGuestEnable
        {
            get
            {
                return isAdmitGuestEnable;
            }
            set
            {
                isAdmitGuestEnable = value;
                RaisePropertyChanged("IsAdmitGuestEnable");
            }
        }

        DoormanProperty selectedPropCode;
        public DoormanProperty SelectedPropCode
        {
            get { return selectedPropCode; }
            set
            {
                selectedPropCode = value;
                RaisePropertyChanged("SelectedPropCode");
            }
        }

        int inputPlayerID;
        public int InputPlayerID
        {
            get { return inputPlayerID; }
            set
            {
                inputPlayerID = value;
                RaisePropertyChanged("KeyPlayerID");
            }
        }

        public string KeyPlayerID
        {
            get { return string.Format("{0:000000000}", inputPlayerID); }
        }

        public string GuestInputUniversalPlayerID
        {
            get
            {
                string guestId = string.Empty;
                using (DoormanServiceClient client = new DoormanServiceClient())
                {
                    bool result = false;
                    result = client.IsNineDigitOn();
                    if (result)
                        guestId = KeyPlayerID;
                    else
                        guestId = string.Format("{0}{1}", selectedPropCode.PropCode, KeyPlayerID);
                }
                return guestId;
            }
        }

        bool isNineDigitOn;
        public bool IsNineDigitOn
        {
            get { return isNineDigitOn; }
            set
            {
                isNineDigitOn = value;
                RaisePropertyChanged("IsNineDigitOnVisibility");
            }
        }
        public System.Windows.Visibility IsNineDigitOnVisibility
        {
            get
            {
                using (DoormanServiceClient client = new DoormanServiceClient())
                {
                    bool result = client.IsNineDigitOn();
                    return !result ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
                }
            }
        }

        string guestName;
        public string GuestName
        {
            get
            {
                return guestName;
            }
            set
            {
                guestName = value;
                RaisePropertyChanged("GuestName");
            }
        }

        string guestUniversalPlayerID;
        public string GuestUniversalPlayerID
        {
            get
            {
                return guestUniversalPlayerID;
            }
            set
            {
                guestUniversalPlayerID = value;
                RaisePropertyChanged("GuestUniversalPlayerID");
            }
        }

        bool allowGuests;
        public bool AllowGuests
        {
            get
            {
                return allowGuests;
            }
            set
            {
                allowGuests = value;
                RaisePropertyChanged("AllowGuests");
            }
        }

        public List<string> GuestList { get; set; }

        public List<OverrideLogInfo> OverrideLogInfos { get; set; }

        public string AdmitGuest(PlayerInfoResponse guestInfo)
        {
            string errorMessage = string.Empty;

            if (guestInfo == null)
            {
                errorMessage = Constants.PLAYER_NOT_FOUND;
            }
            else if (guestInfo.IsExcluded)
            {
                errorMessage = guestInfo.ExclusionDescription;

            }
            if (guestInfo.IsPlayerArchive)
            {
                errorMessage = Constants.PLAYER_IS_ARCHIVED;
            }
            else if (!guestInfo.Success)
            {
                errorMessage = Constants.PLAYER_NOT_FOUND;
            }
            else if (GuestList.Contains(guestInfo.UniversalPlayerID))
            {
                errorMessage = Constants.PLAYER_ALREADY_ADDED;
            }
            else
            {
                if (guestInfo.FreeEntry)
                {
                    GuestName = guestInfo.PlayerFullName;
                    GuestUniversalPlayerID = guestInfo.UniversalPlayerID;
                    //GuestList.Add(guestInfo.UniversalPlayerID);
                    InputPlayerID = 0;
                    EntriesRedeemed = entriesRedeemed;
                }
                else if (entriesRedeemed >= entriesPerDay && !UserInfo.HasOverridePermission)
                {
                    errorMessage = "LIMIT EXCEEDS";
                    AllowGuests = false;
                }
                else
                {
                    GuestName = guestInfo.PlayerFullName;
                    GuestUniversalPlayerID = guestInfo.UniversalPlayerID;
                    GuestList.Add(guestInfo.UniversalPlayerID);
                    InputPlayerID = 0;

                    EntriesRedeemed = entriesRedeemed + 1;
                    if (entriesRedeemed < entriesPerDay + 1)
                    {

                        ChargedGuest = chargedGuest + 1;
                    }
                    else
                    {
                        CompedGuest = compedGuest + 1;
                    }
                }
            }
            return errorMessage;
        }

        private List<PlayerTrip> _Trips = new List<PlayerTrip>();
        public List<PlayerTrip> Trips
        {
            get
            {
                return _Trips;
            }
            set
            {
                _Trips = value;
                RaisePropertyChanged("Trips");
            }
        }

        private List<PlayerTrip> _nonPlayTrips = new List<PlayerTrip>();
        public List<PlayerTrip> NonPlayTrips
        {
            get
            {
                return _nonPlayTrips;
            }
            set
            {
                _nonPlayTrips = value;
                RaisePropertyChanged("NonPlayTrips");
            }
        }

        private string _lossMessage;
        public string LossMessage
        {
            get
            {
                return _lossMessage;
            }
            set
            {
                _lossMessage = value;
                RaisePropertyChanged("LossMessage");
            }
        }

        private string _earnMessage;
        public string EarnMessage
        {
            get
            {
                return _earnMessage;
            }
            set
            {
                _earnMessage = value;
                RaisePropertyChanged("EarnMessage");
            }
        }

        private string _denialMessage;
        public string DenialReason
        {
            get
            {
                return _denialMessage;
            }
            set
            {
                _denialMessage = value;
                RaisePropertyChanged("DenialReason");
            }
        }

        private DenialReasonCode _denialReasonCode;
        public DenialReasonCode DenialReasonCode
        {
            get
            {
                return _denialReasonCode;
            }
            set
            {
                _denialReasonCode = value;
                RaisePropertyChanged("DenialReasonCode");
            }
        }

        private string _warningMessage;
        public string WarningMessage
        {
            get
            {
                return _warningMessage;
            }
            set
            {
                _warningMessage = value;
                RaisePropertyChanged("WarningMessage");
            }
        }

        long entryPrice; 
        public long EntryPrice
        {
            get
            {
                return entryPrice;
            }
            set
            {
                entryPrice = value;
                RaisePropertyChanged("EntryPrice");
            }
        }
        public int BucketId { get; set; }
        public int BucketViewId { get; set; }
        public string BucketName { get; set; }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        private void RaisePropertyChanged(string prop)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
            }
        }
        #endregion

        public int? GroupMasterID { get; set; }
    }


}

