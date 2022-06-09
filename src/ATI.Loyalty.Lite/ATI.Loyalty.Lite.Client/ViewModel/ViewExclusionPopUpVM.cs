using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using Prism.Mvvm;
using ATI.Loyalty.Lite.Entity;
namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public class ViewExclusionPopUpVM : BindableBase
    {
        #region Private Variables
        private RelayCommand _addCommand;
        private RelayCommand _closeCommand;
        private RelayCommand _removeCommand;
        private RelayCommand _viewCommand;
        private RelayCommand _editCommand;
        private ObservableCollection<ExclusionPlan> _exclusionPlans;
        private Visibility _isAddVisible;
        private long _exclusionPlanID;
        private short _exclusionPlanNameID;
        private bool _isChecked;
        private Visibility _isAuthorisationBoxVisible;
        private Visibility _confirmationPopupVisibility;
        #endregion

        #region constructor
        public ViewExclusionPopUpVM()
        {
            this.ConfirmationPopupVisibility = Visibility.Collapsed;
            ClientManager manager = new ATI.Loyalty.Lite.Client.Manager.ClientManager();
            IsAuthorisationBoxVisible = Visibility.Collapsed;
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper().Trim() == "SC_ADDCONFIGUREDEXCLUSIONPLAYER");

            if (!ClientManager.IsReadOnlyExclusion && function != null)
                IsAddVisible = Visibility.Visible;
            else
                IsAddVisible = Visibility.Collapsed;

            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper().Trim() == "SC_REMOVECONFIGUREDEXCLUSIONPLAYER");
            List<ExclusionPlan> lstPlans = manager.GetPatronExclusions(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), DateTimeOffset.Now, ClientManager.adGroups, true, false);
            if (ClientManager.IsReadOnlyExclusion || function == null)
            {
                lstPlans.ForEach(x =>
                {
                    x.IsRemovable = false;
                    x.IsViewButtonVisible = ClientManager.IsReadOnlyExclusion;
                });
            }

            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper().Trim() == "SC_EXCLUSIONMODIFYDATES");
            if (!ClientManager.IsReadOnlyExclusion)
            {
                lstPlans.ForEach(x =>
                {
                    x.IsEditButtonVisible = (function != null ? true : false);
                    x.IsViewButtonVisible = false;
                });
            }
            ExclusionPlans = new ObservableCollection<ExclusionPlan>(lstPlans);

        }
        #endregion

        #region Private Methods

        private void ExecuteView(object param)
        {
            if (param != null)
            {
                var plan = param as ExclusionPlan;
                ClientManager.ExclusionID = plan.ExclusionPlanId.GetValueOrDefault();
                ClientManager.ExclusionPlanNameID = plan.ExclusionPlanNameId ?? 0;
                ClientManager.IsEditExclusion = false;
                UIHelper.RemoveAndLoadComponent(App.InnerGrid, UIHelper.ManageAddPlayerExclusions);
            }
        }
        private void ExecuteRemove(object param)
        {
            if (param != null)
            {
                var plan = param as ExclusionPlan;
                ExclusionPlanID = plan.ExclusionPlanId.GetValueOrDefault();
                ExclusionPlanNameID = plan.ExclusionPlanNameId.GetValueOrDefault();
                ClientManager.ConfirmUpdateMessage = $"remove exclusion plan";
                this.ConfirmationPopupVisibility = Visibility.Visible;
            }
        }
        private void ExecuteEdit(object param)
        {
            if (param != null)
            {
                var plan = param as ExclusionPlan;
                ClientManager.ExclusionID = plan.ExclusionPlanId.GetValueOrDefault();
                ClientManager.ExclusionPlanNameID = plan.ExclusionPlanNameId ?? 0;
                ClientManager.IsEditExclusion = true;
                UIHelper.RemoveAndLoadComponent(App.InnerGrid, UIHelper.ManageAddPlayerExclusions);
            }
        }
        private bool ValidateView(object param)
        {
            return true;
        }
        private bool ValidateRemove(object param)
        {
            return true;
        }
        private bool ValidateEdit(object param)
        {
            return true;
        }
        private void ExecuteClose(object param)
        {
            try
            {
                UIHelper.RemoveComponent(App.InnerGrid);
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

        private bool ValidateAdd(object param)
        {
            return true;
        }

        private void ExecuteAdd(object param)
        {
            ClientManager.IsEditExclusion = false;
            UIHelper.RemoveAndLoadComponent(App.InnerGrid, UIHelper.ManageAddPlayerExclusions);
        }
        #endregion

        #region Public Methods
        public Visibility IsAuthorisationBoxVisible
        {
            get
            {
                return _isAuthorisationBoxVisible;
            }
            set
            {
                this.SetProperty<Visibility>(ref this._isAuthorisationBoxVisible, value);
            }
        }

        public long ExclusionPlanID
        {
            get
            {
                return
                    _exclusionPlanID;
            }
            set
            {
                this.SetProperty<long>(ref this._exclusionPlanID, value);
            }
        }

        public short ExclusionPlanNameID
        {
            get
            {
                return
                    _exclusionPlanNameID;
            }
            set
            {
                this.SetProperty<short>(ref this._exclusionPlanNameID, value);
            }
        }

        public bool IsChecked
        {
            get
            {
                return _isChecked;
            }
            set
            {
                this.SetProperty<bool>(ref this._isChecked, value);
            }
        }
        public Visibility IsAddVisible
        {
            get
            {
                return _isAddVisible;
            }
            set
            {
                this.SetProperty<Visibility>(ref this._isAddVisible, value);
            }
        }
        public ObservableCollection<ExclusionPlan> ExclusionPlans
        {
            get
            {
                return _exclusionPlans;
            }
            set
            {
                this.SetProperty<ObservableCollection<ExclusionPlan>>(ref this._exclusionPlans, value);
            }
        }
        public RelayCommand AddCommand
        {
            get
            {
                if (_addCommand == null)
                {
                    _addCommand = new RelayCommand(ExecuteAdd, ValidateAdd);
                }
                return _addCommand;
            }
            set
            {
                if (_addCommand == value)
                {
                    return;
                }
                _addCommand = value;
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

        public RelayCommand ViewCommand
        {
            get
            {
                if (_viewCommand == null)
                {
                    _viewCommand = new RelayCommand(ExecuteView, ValidateView);
                }
                return _viewCommand;
            }
            set
            {
                if (_viewCommand == value)
                {
                    return;
                }
                _viewCommand = value;
            }
        }

        public RelayCommand RemoveCommand
        {
            get
            {
                if (_removeCommand == null)
                {
                    _removeCommand = new RelayCommand(ExecuteRemove, ValidateRemove);
                }
                return _removeCommand;
            }
            set
            {
                if (_removeCommand == value)
                {
                    return;
                }
                _removeCommand = value;
            }
        }

        public RelayCommand EditCommand
        {
            get
            {
                if (_editCommand == null)
                {
                    _editCommand = new RelayCommand(ExecuteEdit, ValidateEdit);
                }
                return _editCommand;
            }
            set
            {
                if (_editCommand == value)
                {
                    return;
                }
                _editCommand = value;
            }
        }

        public Visibility ConfirmationPopupVisibility
        {
            get
            {
                return this._confirmationPopupVisibility;
            }
            set
            {
                this.SetProperty<Visibility>(ref this._confirmationPopupVisibility, value);
            }
        }
        #endregion

    }
}
