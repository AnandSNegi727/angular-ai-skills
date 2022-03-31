using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace HA.HALo.Lounge.Common.Entity
{
    public class LoungeProperty : INotifyPropertyChanged
    {
        string _PropCode;
        public string PropCode
        {
            get
            {
                return _PropCode;
            }
            set
            {
                _PropCode = value;
                RaisePropertyChanged("PropCode");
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
