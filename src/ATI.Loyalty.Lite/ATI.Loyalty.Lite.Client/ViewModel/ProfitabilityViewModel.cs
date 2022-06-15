using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using Prism.Mvvm;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public class ProfitabilityViewModel : BindableBase
    {
        #region Private variables
        private ObservableCollection<ExpenseRevenue> _expenseList;
        private ObservableCollection<ExpenseRevenue> _revenueList;
        private ObservableCollection<CheckedListVM> _properties;
        private Visibility _cutomDateInputVisibility;
        private string _revenue;
        private string _expense;
        private string _profitability;
        private string _revenueToolTip;
        private string _expenseToolTip;
        private string _profitabilityToolTip;
        private RelayCommand _getCommand;
        private RelayCommand _closeCommand;
        private bool _isDropDownOpen;
        private ObservableCollection<CheckedListVM> _userDataSource;
        private Dictionary<int, string> _timeFrame;
        private string _tripDetailText;
        private KeyValuePair<int, string> _selectedTimeFrame;
        private readonly ClientManager _manager;
        private DateTime? _startDateTime;
        private DateTime? _endDateTime;
        private DateTime _maxDate;
        private string _errorMessage;
        private bool _isLinkedPlayerDetail;
        private PlayerProfitabilityData _playerProfitabilityData = null;
        private const string ALL = "All";
        private const string PROPERTY_REQUIRED_ERROR = "Select at least one Property.";
        private const string INVALID_EMPTY_CUSTOM_DATE_ERROR = "Custom Date is not in correct format. It should be in dd-mm-yyyy format.";
        private const string ENDDATE_BEFORE_STARTDATE_ERROR = "Custom End date should be greater than Custom Start Date.";
        private const string INVALID_BUCKET_CONFIGURED = "Few Profitability-configured buckets have been disabled and not available for Profitability calculation.";
        #endregion

        #region constructor
        public ProfitabilityViewModel()
        {
            _userDataSource = new ObservableCollection<CheckedListVM>();
            Properties = new ObservableCollection<CheckedListVM>();
            _manager = new ATI.Loyalty.Lite.Client.Manager.ClientManager();
            List<PropertyInfo> lstProperties = _manager.GetProperties(null, true);
            if (lstProperties != null && lstProperties.Any())
            {
                Properties.Add(new CheckedListVM(ALL, 0) { IsChecked = true });
                foreach (var property in lstProperties)
                {
                    Properties.Add(new CheckedListVM(property.PropertyName, property.PropertyId) { IsChecked = true });
                }
            }
            _userDataSource = Properties;
            Properties.ToList().ForEach(x => x.CheckBoxChecked += CheckBoxChecked);
            TimeFrame = _manager.GetProfitabilityTimeFrames();
            SelectedTimeFrame = TimeFrame.FirstOrDefault(x => x.Key.Equals((int)ProfitabilityDateFilter.LTD));
            this.CutomDateInputVisibility = Visibility.Collapsed;
            this.BindDataGrid();
        }
        #endregion

        #region Private Methods
        private bool ValidateClose(object param)
        {
            return true;
        }
        private void ExecuteGet(object param)
        {
            this.BindDataGrid();
        }
        private bool ValidateGet(object param)
        {
            return this.ValidateInputs();
        }
        private void ExecuteClose(object param)
        {
            try
            {
                UIHelper.RemoveComponent(App.InnerGrid);
            }
            catch (Exception ex)
            {

                _manager.LogInformation(LogLevel.ERROR, System.Reflection.MethodBase.GetCurrentMethod().Name + ex.ToString());
            }
        }
        private void CheckBoxChecked(object sender, EventArgs args)
        {
            var updatedProperty = sender as CheckedListVM;
            this.SelectDependentProperties(updatedProperty);
            this.RaisePropertyChanged("UserText");
        }

        private void SelectDependentProperties(CheckedListVM updatedProperty)
        {
            if (updatedProperty.ItemName.Equals(ALL) && updatedProperty.PropertyId.Equals(0))
            {
                var actualProperties = Properties.Except(new ObservableCollection<CheckedListVM>() { updatedProperty });
                if (updatedProperty.IsChecked && !actualProperties.All(x => x.IsChecked))
                {
                    actualProperties.ToList().ForEach(x => x.IsChecked = true);
                }

                if (!updatedProperty.IsChecked && actualProperties.All(x => x.IsChecked))
                {
                    actualProperties.ToList().ForEach(x => x.IsChecked = false);
                }
            }
            else
            {
                var allItem = Properties.FirstOrDefault(x => x.ItemName.Equals(ALL) && x.PropertyId.Equals(0));
                ObservableCollection<CheckedListVM> tempAll = new ObservableCollection<CheckedListVM>() { allItem };
                if (updatedProperty.IsChecked && Properties.Except(tempAll).All(y => y.IsChecked))
                {
                    allItem.IsChecked = true;
                }
                else if (!updatedProperty.IsChecked && allItem.IsChecked)
                {
                    allItem.IsChecked = false;
                }
            }
        }

        private void BindDataGrid()
        {
            DateTime startDateTime, endDateTime;
            CheckedListVM allPropertyItem = Properties.FirstOrDefault(x => x.ItemName.Equals(ALL) && x.PropertyId.Equals(0));
            StringBuilder propbuilder = new StringBuilder();
            foreach (var x in Properties.Except(new ObservableCollection<CheckedListVM>() { allPropertyItem }))
            {
                if (x.IsChecked)
                {
                    propbuilder.Append(x.PropertyId);
                    propbuilder.Append(",");
                }
            }

            if (propbuilder.Length > 0)
            {
                propbuilder.Remove(propbuilder.Length - 1, 1);
            }

            _manager.ResolveDateRangeFromProfitabilityTimeFrame(SelectedTimeFrame.Key, StartDateTime.GetValueOrDefault().ToString(GlobalConstants.dd_MM_yyyy_DateFormat), EndDateTime.GetValueOrDefault().ToString(GlobalConstants.dd_MM_yyyy_DateFormat), out startDateTime, out endDateTime);
            _playerProfitabilityData = _manager.GetPlayerProfitabilityData(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), propbuilder.ToString(), ClientManager.PropertyID, startDateTime, endDateTime, 30, this.IsLinkedPlayerDetail);
            

            RevenueList = new ObservableCollection<ExpenseRevenue>(_playerProfitabilityData.Revenues);
            ExpenseList = new ObservableCollection<ExpenseRevenue>(_playerProfitabilityData.Expenses);
            Revenue = _playerProfitabilityData.TruncatedTotalRevenue;
            Expense = _playerProfitabilityData.TruncatedTotalExpense;
            Profitability = _playerProfitabilityData.TruncatedProfitability;
            RevenueToolTip = _playerProfitabilityData.TotalRevenue;
            ExpenseToolTip = _playerProfitabilityData.TotalExpense;
            ProfitabilityToolTip = _playerProfitabilityData.Profitability;
            TripDetailText = $"{(_playerProfitabilityData.TripsCount > 0 ? _playerProfitabilityData.TripsCount.ToString() : "No")} Trip(s)";
        }
        #endregion

        #region Public Methods
        public Dictionary<int, string> TimeFrame
        {
            get
            {
                return _timeFrame;
            }
            set
            {
                this.SetProperty<Dictionary<int, string>>(ref _timeFrame, value);
            }
        }

        public string TripDetailText
        {
            get
            {
                return _tripDetailText;
            }
            set
            {
                this.SetProperty<string>(ref _tripDetailText, value);
            }
        }

        public DateTime? StartDateTime
        {
            get
            {
                return _startDateTime;
            }
            set
            {
                this.SetProperty<DateTime?>(ref _startDateTime, value);
            }
        }

        public DateTime? EndDateTime
        {
            get
            {
                return _endDateTime;
            }
            set
            {
                this.SetProperty<DateTime?>(ref _endDateTime, value);
            }
        }

        public bool IsLinkedPlayerDetail
        {
            get
            {
                return _isLinkedPlayerDetail;
            }
            set
            {
                this.SetProperty<bool>(ref _isLinkedPlayerDetail, value);
            }
        }

        public KeyValuePair<int, string> SelectedTimeFrame
        {
            get
            {
                return this._selectedTimeFrame;
            }
            set
            {
                this.SetProperty<KeyValuePair<int, string>>(ref _selectedTimeFrame, value);
                ProfitabilityDateFilter resolvedFilter;
                if (Enum.TryParse<ProfitabilityDateFilter>(_selectedTimeFrame.Key.ToString(), out resolvedFilter) && resolvedFilter.Equals(ProfitabilityDateFilter.Custom))
                {
                    CutomDateInputVisibility = Visibility.Visible;
                    this.MaxDate = DateTime.Now.Date;
                    this.StartDateTime = DateTime.Now.Date;
                    this.EndDateTime = DateTime.Now.Date;
                }
                else
                {
                    CutomDateInputVisibility = Visibility.Collapsed;
                }

                GetCommand.OnCanExecuteChanged();
            }
        }

        public bool IsDropDownOpen
        {
            get
            {
                return _isDropDownOpen;
            }
            set
            {
                this.SetProperty<bool>(ref _isDropDownOpen, value);
                if (!value)
                {
                    this.RaisePropertyChanged("UserText");
                }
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
        public ObservableCollection<CheckedListVM> Properties
        {
            get { return _properties; }
            set
            {
                this.SetProperty<ObservableCollection<CheckedListVM>>(ref _properties, value);
                this.RaisePropertyChanged("UserText");
            }
        }
        public RelayCommand GetCommand
        {
            get
            {
                if (_getCommand == null)
                {
                    _getCommand = new RelayCommand(ExecuteGet, ValidateGet);
                }
                return _getCommand;
            }
            set
            {
                if (_getCommand == value)
                {
                    return;
                }
                _getCommand = value;
            }
        }

        public string Revenue
        {
            get
            {
                return _revenue;
            }
            set
            {
                this.SetProperty<string>(ref _revenue, value);
            }
        }
        public string Expense
        {
            get
            {
                return _expense;
            }
            set
            {
                this.SetProperty<string>(ref _expense, value);
            }
        }

        public string RevenueToolTip
        {
            get
            {
                return _revenueToolTip;
            }
            set
            {
                this.SetProperty<string>(ref _revenueToolTip, value);
            }
        }
        public string ExpenseToolTip
        {
            get
            {
                return _expenseToolTip;
            }
            set
            {
                this.SetProperty<string>(ref _expenseToolTip, value);
            }
        }


        public Visibility CutomDateInputVisibility
        {
            get
            {
                return this._cutomDateInputVisibility;
            }
            set
            {
                this.SetProperty<Visibility>(ref _cutomDateInputVisibility, value);
            }
        }

        public string Profitability
        {
            get
            {
                return _profitability;
            }
            set
            {
                this.SetProperty<string>(ref _profitability, value);
            }
        }

        public string ProfitabilityToolTip
        {
            get
            {
                return _profitabilityToolTip;
            }
            set
            {
                this.SetProperty<string>(ref _profitabilityToolTip, value);
            }
        }

        public ObservableCollection<ExpenseRevenue> ExpenseList
        {
            get
            {
                return _expenseList;
            }
            set
            {
                this.SetProperty<ObservableCollection<ExpenseRevenue>>(ref _expenseList, value);
            }
        }
        public ObservableCollection<ExpenseRevenue> RevenueList
        {
            get
            {
                return _revenueList;
            }
            set
            {
                this.SetProperty<ObservableCollection<ExpenseRevenue>>(ref _revenueList, value);
            }
        }

        public string UserText
        {
            get
            {
                if (_userDataSource != null && _userDataSource.Any())
                {
                    if (_userDataSource.All(u => !u.IsChecked))
                        return "<None Selected>";

                    if (_userDataSource.All(u => u.IsChecked))
                        return $"<All Selected ({_userDataSource.Count - 1})>";
                    int count = _userDataSource.Where(u => u.IsChecked).Count();
                    if (count > 1)
                        return "<Multiple>";

                    if (count == 1)
                        return _userDataSource.SingleOrDefault(u => u.IsChecked).ItemName;
                }

                return "<None Selected>";
            }
            set
            {
                _isDropDownOpen = true;
                this.RaisePropertyChanged("IsDropDownOpen");
                Properties = new ObservableCollection<CheckedListVM>(_userDataSource.Where(u => u.ItemName.StartsWith(value.Trim())).ToList() as List<CheckedListVM>);
                this.RaisePropertyChanged("UserText");
            }
        }

        public DateTime MaxDate
        {
            get
            {
                return _maxDate;
            }
            set
            {
                this.SetProperty<DateTime>(ref _maxDate, value);
            }
        }

        public string ErrorMessage
        {
            get
            {
                return _errorMessage;
            }
            set
            {
                this.SetProperty<string>(ref _errorMessage, value);
            }
        }


        private bool ValidateInputs()
        {
            this.ErrorMessage = string.Empty;
            bool ignoreError = false;
            ProfitabilityDateFilter resolvedFilter;
            if (this.Properties.All(x => !x.IsChecked))
            {
                this.ErrorMessage = PROPERTY_REQUIRED_ERROR;
            }
            else if (Enum.TryParse<ProfitabilityDateFilter>(_selectedTimeFrame.Key.ToString(), out resolvedFilter) && resolvedFilter.Equals(ProfitabilityDateFilter.Custom))
            {
                if (!this.StartDateTime.HasValue || !this.EndDateTime.HasValue)
                {
                    this.ErrorMessage = INVALID_EMPTY_CUSTOM_DATE_ERROR;
                }
                else if (this.StartDateTime > this.EndDateTime)
                {
                    this.ErrorMessage = ENDDATE_BEFORE_STARTDATE_ERROR;
                }
            }
            else if (_playerProfitabilityData!= null && _playerProfitabilityData.HasWrongBucketView)
            {
                this.ErrorMessage = INVALID_BUCKET_CONFIGURED;
                ignoreError = true;
            }

            return string.IsNullOrEmpty(this.ErrorMessage) || ignoreError;
        }

        #endregion
    }
}
