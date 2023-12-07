using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.ComponentModel;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class PlayerTrip : INotifyPropertyChanged
    {
        public long TripNumber { get; set; }

        public DateTime TripDate { get; set; }

        public string StrTripDate
        {
            get {
                return TripDate.ToShortDateString();
            }
        }

        public int TierPoints { get; set; }

        public bool DoormanVisit { get; set; }

        public bool IsOverride { get; set; }

        public string OveridedDoormanVisit
        {
            get
            {
                return string.Format("{0} {1}", DoormanVisit == true ? "Yes" : "No", IsOverride == true ? "(Override)" : "");
            }
        }

        public string TripDateString
        {
            get
            {
                return string.Format("{0}", TripDate.ToString("MM/dd/yyyy"));
            }
        }

        private bool isVoided;

        public bool IsVoided {
            get { return this.isVoided; }
            set 
            {
                if (this.isVoided != value)
                {
                    this.isVoided = value;
                    this.NotifyPropertyChanged("IsVoided");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propName)
        {
            if (this.PropertyChanged != null)
                this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
        }

        public decimal TransactionAmount { get; set; }
        public long TransactionId { get; set; }
    }
}
