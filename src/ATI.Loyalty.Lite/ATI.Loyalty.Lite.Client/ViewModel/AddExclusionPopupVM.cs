using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared.WPFCommonSupport.ViewModels;
using ATI.Loyalty.Lite.Client;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Lite.Entity;
namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public class AddExclusionPopupVM : ViewModelBase
    {
        #region private variables             
        private RelayCommand _closeCommand;
        private ObservableCollection<ExclusionPlan> _exclusionPlans;
        private string _selectedExclusionPlan;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private RelayCommand _saveCommand;
        private string _properties;
        private bool _isChecked;
        private Visibility _isAuthorisationBoxVisible;
        private string _errorText;
        private bool _isCommentReadOnly;
        private Visibility _isDescriptionVisible;
        private Visibility _isSubmitButtonVisible;
        private Visibility _isTransactionDateVisible;
        private bool _isExclusionPlanEnabled;
        private bool _isStartDateEnable;
        private bool _isEndDateEnable;
        private bool _isCheckedEnable;
        private bool _isNoEndDateRemoved;
        private string _description;
        private string _comment;
        private DateTime _transactionDate;
        private string _timePeriod;
        private long _timeValue = 0;
        private Visibility _selectedPlanNameVisibility;
        private string _selectedPlanName;
        private MultiSelectComboBoxViewModel exclusionPlanNameViewModel;
        private Visibility _confirmationPopupVisibility;
        private const string AddTitle = "CONFIGURABLE EXCLUSION - ADD";
        private const string ViewTitle = "CONFIGURABLE EXCLUSION - VIEW";
        private const string EditTitle = "CONFIGURABLE EXCLUSION - EDIT";
        public string DialogTitleLabel { get; set; }
        private readonly ClientManager _manager = new ClientManager();
        #endregion

        #region constructor
        public AddExclusionPopupVM()
        {
            this.ConfirmationPopupVisibility = Visibility.Collapsed;
            IsAuthorisationBoxVisible = Visibility.Hidden;
            List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(0, false, true, ClientManager.adGroups, Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
            exclusionPlans.Insert(0, new ExclusionPlan() { ExclusionPlanId = 0, ExclusionPlanName = "Select" });
            SelectedExclusionPlan = "0";
            ExclusionPlans = new ObservableCollection<ExclusionPlan>(exclusionPlans);
            this.PopulateExclusionPlanNames(new List<short>(), 0);
        }
        public AddExclusionPopupVM(long? exclusionId, long exclusionPlanNameId)
        {
            this.ConfirmationPopupVisibility = Visibility.Collapsed;
            IsAuthorisationBoxVisible = Visibility.Hidden;
            List<ExclusionPlan> exclusionPlans = new List<ExclusionPlan>();
            var selectedPlanNameIds = new List<short>();
            bool isEdit = false;
            bool isEnable = false;
            if (exclusionId != 0)
            {
                isEdit = ClientManager.IsEditExclusion;
                DialogTitleLabel = isEdit ? EditTitle : ViewTitle;
                exclusionPlans = _manager.GetPatronExclusions(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), DateTimeOffset.Now, ClientManager.adGroups, true, false);
                exclusionPlans.Insert(0, new ExclusionPlan() { ExclusionPlanId = 0, ExclusionPlanName = "Select" });
                SelectedExclusionPlan = exclusionId.ToString();
                var allrowsForSamePlanId = exclusionPlans.Where(x => x.ExclusionPlanId == exclusionId && x.ExclusionPlanNameId == exclusionPlanNameId).ToList<ExclusionPlan>();
                allrowsForSamePlanId.ForEach(x =>
                {
                    if (x.ExclusionPlanNameId > 0)
                    {
                        selectedPlanNameIds.Add(x.ExclusionPlanNameId ?? 0);
                    }
                });

                var plan = exclusionPlans.FirstOrDefault(x => x.ExclusionPlanId == exclusionId && x.ExclusionPlanNameId == exclusionPlanNameId);
                Comment = plan.Comment;
                Description = plan.ExclusionPlanDescription;
                if (DateTime.TryParseExact(plan.StartDate, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern, CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime startDate))
                {
                    SelectedStartDate = startDate.ToString(CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern);
                }
                if (DateTime.TryParseExact(plan.EndDate, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern, CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime endDate))
                {
                    SelectedEndDate = endDate.ToString(CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern);
                }
                TransactionDate = plan.TransactionDateTime;
                if (string.IsNullOrEmpty(SelectedEndDate) || SelectedEndDate == "NA")
                {
                    IsChecked = true;
                }
                ClientManager.ExclusionID = 0;
            }
            else
            {
                exclusionPlans = _manager.GetAllConfigurableExclusion(0, false, true, ClientManager.adGroups, Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                exclusionPlans.Insert(0, new ExclusionPlan() { ExclusionPlanId = 0, ExclusionPlanName = "Select" });
                SelectedExclusionPlan = "0";
                DialogTitleLabel = AddTitle;
                isEnable = true;
            }

            ExclusionPlans = new ObservableCollection<ExclusionPlan>(exclusionPlans);
            this.PopulateExclusionPlanNames(selectedPlanNameIds, exclusionPlanNameId);
            this.EnableControl(isEnable, isEdit);
        }
        #endregion

        #region Private Methods 
        private void PopulateExclusionPlanNames(List<short> exclusionPlanNameIds, long exclusionPlanNameId = 0, long? playerId = null, long? statusCodeId = null)
        {

            var planNames = _manager.GetExclusionPlanNames(playerId, statusCodeId);
            ObservableCollection<MultiSelectComboBoxItemViewModel> items = new ObservableCollection<MultiSelectComboBoxItemViewModel>();
            planNames.ForEach(x =>
            items.Add(
                new MultiSelectComboBoxItemViewModel()
                {
                    ItemDisplay = x.Name,
                    ItemId = x.Id,
                    IsSelected = exclusionPlanNameIds.Any(y => y == x.Id)
                }));

            this.ExclusionPlanNameViewModel = new MultiSelectComboBoxViewModel(items);

            if (exclusionPlanNameId > 0)
            {
                SelectedPlanName = items.FirstOrDefault(x => x.ItemId.Equals(exclusionPlanNameId))?.ItemDisplay;
            }
        }

        private void EnableControl(bool isEnable, bool isEdit)
        {
            IsStartDateEnable = IsEndDateEnable = IsCheckedEnable = isEnable || isEdit;
            IsCommentReadOnly = !(isEnable || isEdit);
            IsExclusionPlanEnabled = isEnable;
            this.ExclusionPlanNameViewModel.IsDropDownEnable = false;
            if (isEnable || isEdit)
            {
                IsSubmitButtonVisible = Visibility.Visible;
                IsDescriptionVisible = IsTransactionDateVisible = Visibility.Collapsed;
            }
            else
            {
                IsSubmitButtonVisible = Visibility.Collapsed;
                IsDescriptionVisible = IsTransactionDateVisible = Visibility.Visible;
            }
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper().Trim() == "SC_EXCLUSIONMODIFYDATES");
            if (function == null)
            {
                IsEndDateEnable = IsCheckedEnable = false;
            }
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
        private void ExecuteSave(object param)
        {
            ErrorText = string.Empty;
            DateTime startDate;
            DateTime endDate;
            DateTime.TryParseExact(SelectedStartDate, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern, CultureInfo.CurrentCulture, DateTimeStyles.None, out startDate);
            if (SelectedExclusionPlan == "0")
            {
                ErrorText = "Please select a valid Configurable Exclusion Plan Type.";
                return;
            }
            if (!string.IsNullOrEmpty(SelectedEndDate))
            {
                DateTime.TryParseExact(SelectedEndDate, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern, CultureInfo.CurrentCulture, DateTimeStyles.None, out endDate);
            }
            else
            {
                endDate = DateTime.MaxValue;
            }
            if (string.IsNullOrEmpty(SelectedStartDate))
            {
                ErrorText = String.Format(GlobalConstants.INVALID_DATE_FORMAT, "Start", CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern);
            }
            else if (!IsChecked && string.IsNullOrEmpty(SelectedEndDate))
            {
                ErrorText = String.Format(GlobalConstants.INVALID_DATE_FORMAT, "End", CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern);
            }
            else if (!string.IsNullOrEmpty(SelectedEndDate) && endDate.Date < startDate.Date)
            {
                ErrorText = "Start Date should be less than the End Date.";
            }
            else if (!IsChecked && endDate.Date < DateTime.Now.Date)
            {
                ErrorText = "End date has to be greater than today's date.";
            }
            if (string.IsNullOrEmpty(ErrorText))
            {
                var selectedPlan = this.ExclusionPlans.FirstOrDefault(x => x.ExclusionPlanId.GetValueOrDefault().ToString().Equals(this.SelectedExclusionPlan));
                if (selectedPlan != null)
                {
                    if (!DateTime.TryParseExact(selectedPlan.EndDate, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern, CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime oldEndDate))
                    {
                        oldEndDate = DateTime.MaxValue;
                    }

                    ClientManager.OverrideType = ClientManager.OverRideType.AddConfigExclusion;
                    IsAuthorisationBoxVisible = Visibility.Visible;
                }
            }
        }

        private string SetEndDate()
        {
            DateTime startDate;
            var endDate = DateTime.Now;
            var returnDate = string.Empty;
            if (_timeValue > 0 && !string.IsNullOrEmpty(_timePeriod))
            {
                startDate = Convert.ToDateTime(_startDate);
                const int weeks = 7;
                int timeValue = Convert.ToInt32(_timeValue);

                switch (((TimePeriod)Enum.Parse(typeof(TimePeriod), _timePeriod)))
                {
                    case TimePeriod.DD:
                        endDate = startDate.AddDays(timeValue);
                        break;
                    case TimePeriod.WK:
                        endDate = startDate.AddDays(weeks * timeValue);
                        break;
                    case TimePeriod.MM:
                        endDate = startDate.AddMonths(timeValue);
                        break;
                    case TimePeriod.YY:
                        endDate = startDate.AddYears(timeValue);
                        break;
                }
                endDate = endDate.AddDays(-1);
                if (endDate.Date < DateTime.Now.Date)
                {
                    returnDate = string.Empty;
                    ErrorText = "End Date should be greater than the Current Date";
                }
                else
                {
                    returnDate = endDate.ToString(CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern);
                    _endDate = endDate;
                    NotifyPropertyChanged("EndDateFilter");
                }
            }
            return returnDate;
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
        public string ErrorText
        {
            get
            {
                return _errorText;
            }
            set
            {
                _errorText = value;
                NotifyPropertyChanged("ErrorText");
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

        public string SelectedPlanName
        {
            get
            {
                return this._selectedPlanName;
            }
            set
            {
                _selectedPlanName = value;
                NotifyPropertyChanged("SelectedPlanName");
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
        public Visibility IsDescriptionVisible
        {
            get
            {
                return _isDescriptionVisible;
            }
            set
            {
                _isDescriptionVisible = value;
                NotifyPropertyChanged("IsDescriptionVisible");
            }
        }
        public Visibility IsTransactionDateVisible
        {
            get
            {
                return _isTransactionDateVisible;
            }
            set
            {
                _isTransactionDateVisible = value;
                NotifyPropertyChanged("IsTransactionDateVisible");
            }
        }
        public bool IsCommentReadOnly
        {
            get
            {
                return _isCommentReadOnly;
            }
            set
            {
                _isCommentReadOnly = value;
                NotifyPropertyChanged("IsCommentReadOnly");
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
                if (_isChecked)
                    _isNoEndDateRemoved = true;
                else
                    _isNoEndDateRemoved = false;
                _isChecked = value;
                NotifyPropertyChanged("IsChecked");
                NotifyPropertyChanged("SelectedEndDate");
                NotifyPropertyChanged("IsEndDateEnable");

            }
        }

        public string SelectedExclusionPlan
        {
            get
            {
                return _selectedExclusionPlan;
            }
            set
            {
                _selectedExclusionPlan = value;
                _endDate = null;
                _isChecked = false;
                _isNoEndDateRemoved = false;
                NotifyPropertyChanged("Properties");
                NotifyPropertyChanged("SelectedExclusionPlan");
                NotifyPropertyChanged("IsChecked");
                NotifyPropertyChanged("SelectedEndDate");
                this.PopulateExclusionPlanNames(new List<short>(), 0, Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), Convert.ToInt64(value));
                this.ExclusionPlanNameViewModel.IsDropDownEnable = true;
            }
        }
        public string Properties
        {
            get
            {
                StringBuilder properties = new StringBuilder();
                if (!string.IsNullOrEmpty(SelectedExclusionPlan))
                {
                    List<PropertyInfo> lstProperties = _manager.getPropertyList();
                    List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(Convert.ToInt64(SelectedExclusionPlan), true, true);
                    ExclusionPlan plan = exclusionPlans.FirstOrDefault(x => x.ExclusionPlanId == Convert.ToInt64(SelectedExclusionPlan));
                    if (plan != null)
                    {
                        _timePeriod = plan.TimePeriod;
                        _timeValue = plan.TimeValue;
                        List<string> propertyIds = plan.Property.Split(',').ToList();
                        foreach (string prop in propertyIds)
                        {
                            PropertyInfo propInfo = lstProperties.Where(x => x.PropertyId.ToString() == prop).FirstOrDefault();
                            if (propInfo != null)
                                properties.Append(propInfo.PropertyName + ",");
                        }
                    }
                }
                return properties.ToString().TrimEnd(new char[] { ',' });
            }
            set
            {
                _properties = value;
                NotifyPropertyChanged("Properties");
            }
        }
        public DateTime? StartDateFilter
        {
            get
            {

                return _startDate;
            }
            set
            {
                _startDate = value;
                _endDate = null;
                _isChecked = false;
                _isNoEndDateRemoved = false;
                NotifyPropertyChanged("StartDateFilter");
                NotifyPropertyChanged("SelectedStartDate");
                NotifyPropertyChanged("IsChecked");
                NotifyPropertyChanged("SelectedEndDate");

            }
        }
        public string SelectedStartDate
        {
            get
            {
                if (_startDate != null)
                    return _startDate.Value.ToString(CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern);

                return string.Empty;
            }
            set
            {
                if (value == null || !DateTime.TryParseExact(value, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern, CultureInfo.CurrentCulture, System.Globalization.DateTimeStyles.None, out DateTime startDate))
                {
                    _startDate = null;
                    return;
                }
                _startDate = startDate;
                NotifyPropertyChanged("SelectedEndDate");
            }
        }
        public DateTime? EndDateFilter
        {
            get { return _endDate; }
            set
            {
                _endDate = value;
                _isNoEndDateRemoved = false;
                NotifyPropertyChanged("EndDateFilter");
                NotifyPropertyChanged("SelectedEndDate");
            }
        }
        public string SelectedEndDate
        {
            get
            {
                ErrorText = string.Empty;
                if (IsChecked || _isNoEndDateRemoved)
                {
                    var endDate = DateTime.Now;
                    _endDate = new DateTime(endDate.Year, endDate.Month, 1);
                    NotifyPropertyChanged("EndDateFilter");
                    return string.Empty;
                }

                if (_endDate != null)
                    return _endDate.Value.ToString(CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern);

                if (_startDate != null)
                {
                    ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper().Trim() == "SC_EXCLUSIONMODIFYDATES");
                    if (!ClientManager.IsReadOnlyExclusion && function != null)
                        IsEndDateEnable = true;
                    else
                        IsEndDateEnable = false;

                    return SetEndDate();
                }
                return string.Empty;
            }
            set
            {
                if (string.IsNullOrEmpty(value) || value == "NA" || !DateTime.TryParseExact(value, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern, CultureInfo.CurrentCulture, System.Globalization.DateTimeStyles.None, out DateTime endDate))
                {
                    _endDate = null;
                    return;
                }
                _endDate = endDate;
                NotifyPropertyChanged("SelectedEndDate");
                NotifyPropertyChanged("IsEndDateEnable");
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
                _exclusionPlans = value;
                NotifyPropertyChanged("ExclusionPlans");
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



        public RelayCommand SaveCommand
        {
            get
            {
                if (_saveCommand == null)
                {
                    _saveCommand = new RelayCommand(ExecuteSave, ValidateSave);
                }
                return _saveCommand;
            }
            set
            {
                if (_saveCommand == value)
                {
                    return;
                }
                _saveCommand = value;
            }
        }
        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                _description = value;
                NotifyPropertyChanged("Description");

            }
        }
        public string Comment
        {
            get
            {
                return _comment;
            }
            set
            {
                _comment = value;
                NotifyPropertyChanged("Comment");

            }
        }
        public DateTime TransactionDate
        {
            get
            {
                return _transactionDate;
            }
            set
            {
                _transactionDate = value;
                NotifyPropertyChanged("TransactionDate");

            }
        }
        public bool IsStartDateEnable
        {
            get
            {
                return _isStartDateEnable;
            }
            set
            {
                _isStartDateEnable = value;
                NotifyPropertyChanged("IsStartDateEnable");
            }
        }
        public bool IsEndDateEnable
        {
            get
            {
                if (IsChecked || !IsCheckedEnable)
                {
                    _isEndDateEnable = false;
                }
                else
                {
                    _isEndDateEnable = true;
                }
                return _isEndDateEnable;
            }
            set
            {
                _isEndDateEnable = value;
                NotifyPropertyChanged("IsEndDateEnable");
            }
        }
        public bool IsCheckedEnable
        {
            get
            {
                return _isCheckedEnable;
            }
            set
            {
                _isCheckedEnable = value;
                NotifyPropertyChanged("IsEndDateEnable");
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
                _confirmationPopupVisibility = value;
                NotifyPropertyChanged("ConfirmationPopupVisibility");
            }
        }
        #endregion

    }
}
