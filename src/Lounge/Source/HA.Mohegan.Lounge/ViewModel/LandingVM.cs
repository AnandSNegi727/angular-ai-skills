using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace HA.HALo.Lounge.Client.ViewModel
{
    public class LandingVM : INotifyPropertyChanged
    {
        string userID;
        public string UserID
        {
            get
            {
                return userID;
            }
            set
            {
                userID = value;
                RaisePropertyChanged("UserID");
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

        bool isOverridePermission;
        public bool IsOverridePermission
        {
            set
            {
                isOverridePermission = value;
                RaisePropertyChanged("IsOverrideVisible");
            }
        }

        public System.Windows.Visibility IsOverrideVisible
        {
            get
            {
                return isOverridePermission ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
            }
        }

        long locationID;
        public long LocationID
        {
            get
            {
                return locationID;
            }
            set
            {
                locationID = value;
                RaisePropertyChanged("LocationID");
            }
        }

        string locationName;
        public string LocationName
        {
            get
            {
                return locationName;
            }
            set
            {
                locationName = value;
                RaisePropertyChanged("LocationName");
            }
        }

        public string ACSCID { get; set; }

        public bool HasOverridePermission { get; set; }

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


        public event PropertyChangedEventHandler PropertyChanged;

        private void RaisePropertyChanged(string prop)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
            }
        }
    }
}
