using System;
using System.ComponentModel;

namespace ATI.Loyalty.OfferImport.Entities
{
    public class ErrorLog
    {
        public string ErrorString { get; set; }
    }

    public class Errors : INotifyPropertyChanged
    {
        long _RunId;
        public long RunId
        {
            get
            {
                return _RunId;
            }
            set
            {
                _RunId = value;
                NotifyPropertyChanged("RunId");
            }
        }
        string _Origin;
        public string Origin
        {
            get
            {
                return _Origin;
            }
            set
            {
                _Origin = value;
                NotifyPropertyChanged("Origin");
            }
        }
        string _Comments;
        public string Comments
        {
            get
            {
                return _Comments;
            }
            set
            {
                _Comments = value;
                NotifyPropertyChanged("Comments");
            }
        }
        public string EmptyString { get { return string.Empty; } }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void NotifyPropertyChanged(String info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }
    }
}
