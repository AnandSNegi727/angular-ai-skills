using System;
using System.Collections.ObjectModel;
using BatchEnrollCardPrint.Common;
using BatchEnrollCardPrint.DAL;
using BatchEnrollCardPrint.Entities;
using BatchEnrollCardPrint.Utility;
using System.Windows;

namespace BatchEnrollCardPrint.ViewModel
{
    public class ConfigViewModel : BindableBase
    {
        public ConfigViewModel()
        {
            //Command Binding
            //Save = new RelayCommand(cmd => this._Save(), cmd => true);
            Cancel = new RelayCommand(cmd => this._Cancel(), cmd => true);
            ConfigInfo = ConfigDAL.Get("CARDBATCH_CONFIG");
        }

        //Entity Change Notifier
        private ConfigInfo _configInfo;
        public ConfigInfo ConfigInfo
        {
            get { return this._configInfo; }
            set { SetProperty(ref this._configInfo, value); }
        }

        //Commands
        public RelayCommand Save { get; set; }
        public RelayCommand Cancel { get; set; }

        public ObservableCollection<States> StateList
        {
            get
            {
                if (App.StatesList != null)
                {
                    var _out = new ObservableCollection<States>(App.StatesList);
                    return _out;
                }
                return null;
            }
        }

        private void _Cancel()
        {
            App.ConfigValues = App.PrintViewModel.PrintBatch.ConfigInfo = ConfigInfo = ConfigDAL.Get("CARDBATCH_CONFIG");
        }
    }
}
