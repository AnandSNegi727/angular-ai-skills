using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows;

namespace ATI.Loyalty.Doorman.Client.ViewModel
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

        string domain;
        public string Domain
        {
            get
            {
                return domain;
            }
            set
            {
                domain = value;
                RaisePropertyChanged("Domain");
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

        private bool isLastDoormanEntryAllowed;
        public bool IsLastDoormanEntryAllowed
        {
             get
            {
                return isLastDoormanEntryAllowed;
            }
            set
            {
                isLastDoormanEntryAllowed = value;
                RaisePropertyChanged("IsLastDoormanEntryAllowed");
                RaisePropertyChanged("LastDoormanEntryAllowed");
                RaisePropertyChanged("LastDoormanEntryVisibility");
            }
        }


        public Visibility LastDoormanEntryVisibility
        {
            get { return (isLastDoormanEntryAllowed ? Visibility.Visible : Visibility.Collapsed); }            
        }

        string lastDoormanEntryAllowed;
        public string LastDoormanEntryAllowed
        {
            get
            {
                return lastDoormanEntryAllowed;
            }
            set
            {
                lastDoormanEntryAllowed = value;
                RaisePropertyChanged("LastDoormanEntryAllowed");
            }
        }

        public string ACSCID { get; set; }

        public bool HasOverridePermission { get; set; }

        public bool HasVoidNonPlayTripPermission { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        public string Password { get; set; }
        private void RaisePropertyChanged(string prop)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
            }
        }        
    }
}
