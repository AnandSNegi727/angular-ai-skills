using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows.Media;
using HA.HALo.Lounge.Common.Entity;

namespace HA.HALo.Lounge.Client.ViewModel
{
    public class LoungeAccess : INotifyPropertyChanged
    {
        public void SetDefaults()
        {
            if (isUnCardedAccess)
            {
                CompedGuest = 1;
            }
            else
            {
                if (GamingCompedBalance > 0)
                {
                    CompedGuest = 1;
                }
                else
                {
                    ChargedGuest = 1;
                }
            }

            IsChargeActiveStart = true;
        }

        public LandingVM UserInfo { get; set; }

        decimal? creditPerGuest;
        public decimal? CreditPerGuest
        {
            get
            {
                return creditPerGuest;
            }
            set
            {
                creditPerGuest = value;
                RaisePropertyChanged("CreditPerGuest");
                RaisePropertyChanged("NeededCredit");
                RaisePropertyChanged("RemainingCredit");
                RaisePropertyChanged("RemainingCreditForeGround");
                RaisePropertyChanged("IsAdmitGuestEnable");
            }
        }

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

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public long PlayerID { get; set; }

        public long PlayerTierID { get; set; }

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

        int entriesPerDay;
        public int EntriesPerDay
        {
            set
            {
                entriesPerDay = value;
                RaisePropertyChanged("EntriesPerDayLabel");
                RaisePropertyChanged("ReasonCodeVisible");
                RaisePropertyChanged("IsAdmitGuestEnable");
            }
        }

        public string EntriesPerDayLabel
        {
            get
            {
                return string.Format("Daily Guests for {0}: {1}", tierDisplayText, entriesPerDay);
            }
        }

        public string EntriesRedeemedLabel
        {
            get
            {
                return string.Format("Daily Guests used Today: {0}", entriesRedeemed);
            }
        }

        int entriesRedeemed;
        public int EntriesRedeemed
        {
            set
            {
                entriesRedeemed = value;
                RaisePropertyChanged("EntriesRedeemedLabel");
                RaisePropertyChanged("ReasonCodeVisible");
                RaisePropertyChanged("IsAdmitGuestEnable");
            }
        }

        long choiceCreditBalance;
        public long ChoiceCreditBalance
        {
            get
            {
                return choiceCreditBalance;
            }
            set
            {
                choiceCreditBalance = value;
                RaisePropertyChanged("ChoiceCreditBalance");
                RaisePropertyChanged("RemainingCredit");
                RaisePropertyChanged("RemainingCreditForeGround");
                RaisePropertyChanged("IsAdmitGuestEnable");
            }
        }

        public decimal? NeededCredit
        {
            get
            {
                return creditPerGuest * chargedGuest;
            }
        }

        public decimal? RemainingCredit
        {
            get
            {
                return choiceCreditBalance - NeededCredit;
            }
        }

        public SolidColorBrush RemainingCreditForeGround
        {
            get
            {
                if (RemainingCredit < 0)
                {
                    return new SolidColorBrush(Colors.Red);
                }
                else
                {
                    return new SolidColorBrush(Colors.Black);
                }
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
                RaisePropertyChanged("NeededCredit");
                RaisePropertyChanged("TotalGuest");
                RaisePropertyChanged("RemainingCredit");
                RaisePropertyChanged("RemainingCreditForeGround");
                RaisePropertyChanged("IsAdmitGuestEnable");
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
                RaisePropertyChanged("ReasonCodeVisible");
                RaisePropertyChanged("IsAdmitGuestEnable");
            }
        }

        public bool IsChargeActiveStart { get; set; }

        bool isChargeActive = true;
        public bool IsChargeActive
        {
            get
            {
                return isChargeActive;
            }
            set
            {
                if (isChargeActive == false)
                {
                    isChargeActive = true;
                    isCompActive = false;
                    IsChargeActiveStart = true;
                    RaisePropertyChanged("IsChargeActive");
                    RaisePropertyChanged("IsCompActive");
                }
            }
        }

        public bool IsCompActiveStart { get; set; }

        bool isCompActive;
        public bool IsCompActive
        {
            get
            {
                return isCompActive;
            }
            set
            {
                if (isCompActive == false)
                {
                    isCompActive = true;
                    isChargeActive = false;
                    IsCompActiveStart = true;
                    RaisePropertyChanged("IsChargeActive");
                    RaisePropertyChanged("IsCompActive");
                }

            }
        }

        public int TotalGuest
        {
            get
            {
                return chargedGuest + compedGuest;
            }
        }

        public int GamingCompedBalance
        {
            get
            {
                if (IsFreeEntry)
                {
                    return (entriesPerDay - entriesRedeemed + 1);
                }
                else
                {
                    return (entriesPerDay - entriesRedeemed);
                }

            }
        }

        public int GamingComp
        {
            get
            {
                if (compedGuest > GamingCompedBalance)
                {
                    return GamingCompedBalance - (IsFreeEntry ? 1 : 0);
                }
                else
                {
                    return compedGuest - (IsFreeEntry ? 1 : 0);
                }

            }
        }

        public int NonGamingComp
        {
            get
            {
                if (compedGuest > GamingCompedBalance)
                {
                    return compedGuest - (GamingComp + (IsFreeEntry ? 1 : 0));
                }
                return 0;
            }
        }

        public bool IsNonGamingComped
        {
            get
            {
                return (compedGuest - GamingCompedBalance) > 0;
            }
        }

        public System.Windows.Visibility ReasonCodeVisible
        {
            get
            {
                return IsNonGamingComped ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
            }
        }

        string primaryGuestName;
        public string PrimaryGuestName
        {
            get
            {
                return primaryGuestName;
            }
            set
            {
                primaryGuestName = value;
                RaisePropertyChanged("PrimaryGuestName");
                RaisePropertyChanged("IsAdmitGuestEnable");
            }
        }

        string compororID;
        public string CompororID
        {
            get
            {
                return compororID;
            }
            set
            {
                compororID = value;
                RaisePropertyChanged("CompororID");
                RaisePropertyChanged("IsAdmitGuestEnable");
            }
        }

        LoungeReasonCode selectedReasonCode;
        public LoungeReasonCode SelectedReasonCode
        {
            get
            {
                return selectedReasonCode;
            }
            set
            {
                selectedReasonCode = value;
                RaisePropertyChanged("SelectedReasonCode");
                RaisePropertyChanged("IsAdmitGuestEnable");
            }
        }

        bool isUnCardedAccess;
        public bool IsUnCardedAccess
        {
            get
            {
                return isUnCardedAccess;
            }
            set
            {
                isUnCardedAccess = value;
                RaisePropertyChanged("IsUnCardedAccess");
                RaisePropertyChanged("IsAdmitGuestEnable");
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

        public bool IsAdmitGuestEnable
        {
            get
            {
                if (isUnCardedAccess)
                {
                    if (compedGuest == 0)
                    {
                        return false;
                    }
                }
                else
                {
                    if (ChargedGuest == 0 && CompedGuest == 0)
                    {
                        return false;
                    }
                }

                if (RemainingCredit < 0)
                {
                    return false;
                }

                if (ReasonCodeVisible == System.Windows.Visibility.Visible)
                {
                    if (selectedReasonCode == null || string.IsNullOrWhiteSpace(compororID))
                    {
                        return false;
                    }
                    if (isUnCardedAccess && string.IsNullOrWhiteSpace(primaryGuestName))
                    {
                        return false;
                    }
                }

                return true;
            }

        }

        public System.Windows.Visibility HideCardOnlyControls
        {
            get
            {
                return isUnCardedAccess ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible;
            }
        }

        public System.Windows.Visibility ShowPrimaryGuestName
        {
            get
            {
                return isUnCardedAccess ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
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

        string choiceDisplayText;
        public string ChoiceDisplayText
        {
            get
            {
                return choiceDisplayText;
            }
            set
            {
                choiceDisplayText = value;
                RaisePropertyChanged("ChoiceDisplayText");
            }
        }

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

    }


}

