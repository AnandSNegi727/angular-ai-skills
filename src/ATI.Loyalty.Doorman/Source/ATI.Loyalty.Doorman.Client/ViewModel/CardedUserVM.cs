using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace ATI.Mohegan.Doorman.ViewModel
{
    public class CardedUserVM : INotifyPropertyChanged
    {
        string playerName;
        public string PlayerName
        {
            get
            {
                return playerName;
            }
            set
            {
                playerName = value;
                RaisePropertyChanged("PlayerName");
            }
        }

        string playerID;
        public string PlayerID
        {
            get
            {
                return playerID;
            }
            set
            {
                playerID = value;
                RaisePropertyChanged("PlayerID");
            }
        }

        string playerTier;
        public string PlayerTier
        {
            get
            {
                return playerTier;
            }
            set
            {
                playerTier = value;
                RaisePropertyChanged("PlayerTier");
            }
        }

        int dailyGuestLimit;
        public int DailyGuestLimit
        {
            get
            {
                return dailyGuestLimit;
            }
            set
            {
                dailyGuestLimit = value;
                RaisePropertyChanged("DailyGuestLimit");
            }
        }

        int guestToday;
        public int GuestToday
        {
            get
            {
                return guestToday;
            }
            set
            {
                guestToday = value;
                RaisePropertyChanged("GuestToday");
            }
        }

        int availableCredit;
        public int AvailableCredit
        {
            get
            {
                return availableCredit;
            }
            set
            {
                availableCredit = value;
                RaisePropertyChanged("AvailableCredit");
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

    public class CardedUserList
    {
        public List<CardedUserVM> PlayerList { get; set; }

        public CardedUserList()
        {
            PlayerList = new List<CardedUserVM>
            {
                new CardedUserVM{PlayerName="PETER GRIFFIN", PlayerID="IX000123456", PlayerTier="BottomTier", DailyGuestLimit=4, GuestToday=1, AvailableCredit=300},
                new CardedUserVM{PlayerName="DARRYLL PLEASANT", PlayerID="IX000435543", PlayerTier="BottomTier", DailyGuestLimit=0, GuestToday=0, AvailableCredit=100},
                new CardedUserVM{PlayerName="JON WOLFE", PlayerID="IX000999333", PlayerTier="BottomTier", DailyGuestLimit=2, GuestToday=0, AvailableCredit=600}
            };
        }
    }
}
