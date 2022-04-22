using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows;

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

        private bool isLastLoungEntryAllowed;
        public bool IsLastLoungEntryAllowed
        {
             get
            {
                return isLastLoungEntryAllowed;
            }
            set
            {
                isLastLoungEntryAllowed = value;
                RaisePropertyChanged("IsLastLoungEntryAllowed");
                RaisePropertyChanged("LastLoungEntryAllowed");
                RaisePropertyChanged("LastLoungEntryVisibility");
            }
        }


        public Visibility LastLoungEntryVisibility
        {
            get { return (isLastLoungEntryAllowed ? Visibility.Visible : Visibility.Collapsed); }            
        }

        string lastLoungEntryAllowed;
        public string LastLoungEntryAllowed
        {
            get
            {
                return lastLoungEntryAllowed;
            }
            set
            {
                lastLoungEntryAllowed = value;
                RaisePropertyChanged("LastLoungEntryAllowed");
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
