using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared.WPFCommonSupport.ViewModels;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public class PushPlayerEnrollmentVM : ViewModelBase
    {
        #region private variables             
        private RelayCommand _closeCommand;
        private Visibility _isAuthorisationBoxVisible;
        private Visibility _isSubmitButtonVisible;
        private bool _isExclusionPlanEnabled;
        private Visibility _selectedPlanNameVisibility;
        private MultiSelectComboBoxViewModel exclusionPlanNameViewModel;        
        private readonly ClientManager _manager = new ClientManager();
        #endregion

        #region constructor
        public PushPlayerEnrollmentVM()
        {
            this.PopulateExclusionPlanNames();

            foreach (var item in this.ExclusionPlanNameViewModel.DropDownItems)
            {
                item.PropertyChanged += Item_PropertyChanged;
            }

        }

        #endregion

        #region Private Methods 

        private void Item_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            _isSubmitButtonVisible = (this.ExclusionPlanNameViewModel.DropDownItems.Any(i => i.IsSelected)) ? Visibility.Visible : Visibility.Collapsed;
            IsSubmitButtonVisible = _isSubmitButtonVisible;
        }


        private void PopulateExclusionPlanNames()
        {

            var pushEnrollmentData = _manager.GetPushEnrollmentData(ClientManager.objPlayerSearch.UniversalPlayerId);
            var pushProperties = pushEnrollmentData.Properties;
            ObservableCollection<MultiSelectComboBoxItemViewModel> items = new ObservableCollection<MultiSelectComboBoxItemViewModel>();
            pushProperties.ForEach(x =>
            items.Add(
                new MultiSelectComboBoxItemViewModel()
                {
                    ItemDisplay = x.PropertyName,
                    ItemId = x.PropertyID
                }));

            this.ExclusionPlanNameViewModel = new MultiSelectComboBoxViewModel(items);

        }

        private void ExecuteClose(object param)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent(App.InnerGrid, UIHelper.ManagePlayerExclusions);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, System.Reflection.MethodBase.GetCurrentMethod().Name + ex.Message);
            }
        }
        private bool ValidateClose(object param)
        {
            return true;
        }

        private bool ValidateSave(object param)
        {
            return true;
        }

       
        #endregion

        #region Public Methods

        public MultiSelectComboBoxViewModel ExclusionPlanNameViewModel
        {
            get { return this.exclusionPlanNameViewModel; }
            set
            {
                this.exclusionPlanNameViewModel = value;
                NotifyPropertyChanged("ExclusionPlanNameViewModel");
            }
        }

        public bool IsExclusionPlanEnabled
        {
            get
            {
                return _isExclusionPlanEnabled;
            }
            set
            {
                _isExclusionPlanEnabled = value;
                NotifyPropertyChanged("IsExclusionPlanEnabled");
            }
        }
        public Visibility IsAuthorisationBoxVisible
        {
            get
            {
                return _isAuthorisationBoxVisible;
            }
            set
            {
                _isAuthorisationBoxVisible = value;
                NotifyPropertyChanged("IsAuthorisationBoxVisible");
            }
        }
        public Visibility SelectedPlanNameVisibility
        {
            get
            {
                return _selectedPlanNameVisibility;
            }
            set
            {
                _selectedPlanNameVisibility = value;
                NotifyPropertyChanged("SelectedPlanNameVisibility");
            }
        }

        public Visibility IsSubmitButtonVisible
        {
            get
            {
                return _isSubmitButtonVisible;
            }
            set
            {
                _isSubmitButtonVisible = value;
                NotifyPropertyChanged("IsSubmitButtonVisible");
            }
        }
      
        public RelayCommand CloseCommand
        {
            get
            {
                if (_closeCommand == null)
                {
                    _closeCommand = new RelayCommand(ExecuteClose, ValidateClose);
                }
                return _closeCommand;
            }
            set
            {
                if (_closeCommand == value)
                {
                    return;
                }
                _closeCommand = value;
            }
        }
        #endregion

    }
}
