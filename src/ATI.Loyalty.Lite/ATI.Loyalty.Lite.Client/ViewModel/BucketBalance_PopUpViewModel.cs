using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Dcomp;
using Ati.Buckets.Models.BO.Transactions;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Data.BucketsApiHelper.Interfaces;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.UserControls;
using ATI.Loyalty.Lite.Client.Utilities;
using Infragistics.Controls.Grids;
using Prism.Commands;
using Prism.Mvvm;
namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public enum BalanceViewType : short
    {
        Bucket = 1,
        Property = 2
    }
    public class BucketBalance_PopUpViewModel : BindableBase
    {
        #region Private Fields
        IClientManager _clientManager = null;
        List<PopupProperty> _properties;
        List<BucketViewInfo> _validBucketViews;
        List<BucketViewInfo> _dCompBucketViews;
        List<BucketBalanceInfo> _allBucketBalanceInfos;
        List<DcompBalance> _dCompBalanceByBucket;
        List<DcompBalance> _dCompBalanceByProperty;
        List<BucketViewPropertyBucketBalance> otherBalanceByProperty;
        ObservableCollection<NameId> _propertiesOrBuckets;
        ObservableCollection<PopupBucketViewBalance> _balanceByBucket;
        object _balanceByProperty;
        NameId _selectedFilterId;
        BalanceViewType _currentViewType;
        string _filterText;
        string _propertyOrBucketText;
        string _propertyOrBucketIdentifier;
        bool _groupByBucketSelected = true;
        DelegateCommand _closeCommand;
        DelegateCommand<CellClickedEventArgs> _balanceByBucketCellSelectedCommand;
        DelegateCommand _filterPropertiesOrBucketsCommand;
        IBucketsBalancesDetailView _bucketsBalancesDetailView;
        internal event Action<Dictionary<string, string>> AfterLoadingBalanceByProperty; 
        #endregion

        #region Public Properties

        #region Data Property

        private IBucketBalanceHelper BucketBalanceHelperInstance
        {
            get
            {
                return BucketBalanceHelper.Instance();
            }
        }

        public List<BucketInfo> BucketInfos
        {
            get
            {
                return ClientManager.BucketInfoCollection;
            }
        }

        public List<DcompBalance> DCompBalanceByBucket
        {
            get
            {
                return this._dCompBalanceByBucket ?? new List<DcompBalance>();
            }
            set
            {
                this._dCompBalanceByBucket = value;
            }
        }
        public List<DcompBalance> DcompBalanceByProperty
        {
            get
            {
                return this._dCompBalanceByProperty ?? new List<DcompBalance>();
            }
            set
            {
                this._dCompBalanceByProperty = value;
            }
        }
        public List<BucketViewPropertyBucketBalance> OtherBalanceByProperty
        {
            get
            {
                return this.otherBalanceByProperty ?? new List<BucketViewPropertyBucketBalance>();
            }
            set
            {
                this.otherBalanceByProperty = value;
            }
        }
        public List<BucketBalanceInfo> AllBucketBalanceInfos
        {
            get
            {
                if (_allBucketBalanceInfos.IsNullOrEmpty())
                {
                    _allBucketBalanceInfos = _clientManager.GetAllBucketBalanceInfo(ClientManager.AccountDetails.PlayerId, true).ToList<BucketBalanceInfo>();
                }
                return _allBucketBalanceInfos;
            }
        }
        public List<BucketViewInfo> ValidBucketViews
        {
            get
            {
                if (_validBucketViews.IsNullOrEmpty())
                {
                    _validBucketViews = this.GetValidBucketViews(ClientManager.AllBucketViews, this.BucketInfos, _clientManager.GetPropertyDateTime(ClientManager.PropertyID));
                }
                return _validBucketViews;
            }
        }

        public List<BucketViewInfo> DiscretionaryCompBucketViews
        {
            get
            {
                if (_dCompBucketViews.IsNullOrEmpty())
                {
                    _dCompBucketViews = this.GetValidDCompBucketViews(ClientManager.AllBucketViews, this.BucketInfos, _clientManager.GetPropertyDateTime(ClientManager.PropertyID));
                }

                return _dCompBucketViews;
            }
        }

        private List<PopupProperty> Properties
        {
            get
            {
                if (_properties.IsNullOrEmpty())
                {
                    _properties = _clientManager.GetBucketBalancePopupProperties();
                }
                return _properties;
            }
        }

        public List<Currencies> Currencies
        {
            get
            {
                return ClientManager.CurrencyCollection;
            }
        }

        #endregion


        #region UI Property

        public bool GroupByBucketSelected
        {
            get { return this._groupByBucketSelected; }
            set
            {
                this.SetProperty<bool>(ref this._groupByBucketSelected, value);
                this.OnGroupByBucketSelectionChange();
            }
        }

        public ObservableCollection<PopupBucketViewBalance> BalanceByBucket
        {
            get { return _balanceByBucket; }
            private set { this.SetProperty<ObservableCollection<PopupBucketViewBalance>>(ref _balanceByBucket, value); }
        }

        public object BalanceByProperty
        {
            get { return _balanceByProperty; }
            set { this.SetProperty<object>(ref _balanceByProperty, value); }
        }

        public BalanceViewType CurrentViewType
        {
            get { return _currentViewType; }
            set
            {
                this.SetProperty<BalanceViewType>(ref _currentViewType, value);
                this.ReactOnCurrentViewTypeChange();
                this.RaisePropertyChanged(nameof(this.IsBalanceByBucketActive));
                this.RaisePropertyChanged(nameof(this.IsBalanceByPropertyActive));
            }
        }

        public NameId SelectedFilterId
        {
            get { return _selectedFilterId; }
            set
            {
                this.SetProperty<NameId>(ref _selectedFilterId, value);
                this.OnFilterApplication();
            }
        }

        public string FilterText
        {
            get { return _filterText; }
            set { this.SetProperty<string>(ref _filterText, value); }
        }

        public IBucketsBalancesDetailView DetailedView
        {
            get { return _bucketsBalancesDetailView; }
            set { this.SetProperty<IBucketsBalancesDetailView>(ref _bucketsBalancesDetailView, value); }
        }
        
        public string PropertyOrBucketText
        {
            get { return _propertyOrBucketText; }
            set
            {
                this.SetProperty<string>(ref _propertyOrBucketText, value);
                this.OnPropertyOrBucketSearch();
            }
        }

        public string PropertyOrBucketIdentifier
        {
            get { return _propertyOrBucketIdentifier; }
            set
            {
                this.SetProperty<string>(ref _propertyOrBucketIdentifier, value);
            }
        }

        public ObservableCollection<NameId> PropertiesOrBuckets
        {
            get { return _propertiesOrBuckets; }
            private set { this.SetProperty<ObservableCollection<NameId>>(ref _propertiesOrBuckets, value); }
        }

        public DelegateCommand CloseCommand
        {
            get { return _closeCommand; }
            private set { _closeCommand = value; }
        }
        public DelegateCommand<CellClickedEventArgs> BalanceByBucketCellSelectedCommand
        {
            get { return _balanceByBucketCellSelectedCommand; }
            private set { _balanceByBucketCellSelectedCommand = value; }
        }

        public DelegateCommand FilterPropertiesOrBucketsCommand
        {
            get { return _filterPropertiesOrBucketsCommand; }
            private set { _filterPropertiesOrBucketsCommand = value; }
        }

        public bool IsBalanceByBucketActive
        {
            get
            {
                return CurrentViewType.Equals(BalanceViewType.Bucket);
            }
        }

        public bool IsBalanceByPropertyActive
        {
            get
            {
                return CurrentViewType.Equals(BalanceViewType.Property);
            }
        }

        #endregion

        #endregion

        #region Constructor
        public BucketBalance_PopUpViewModel()
        {
            this._clientManager = new ClientManager();
            this.PropertiesOrBuckets = new ObservableCollection<NameId>();
            this.BalanceByBucket = new ObservableCollection<PopupBucketViewBalance>();
            this.BalanceByProperty = null;
            this.CloseCommand = new DelegateCommand(this.OnClosePopup);
            this.BalanceByBucketCellSelectedCommand = new DelegateCommand<CellClickedEventArgs>(this.OnBalanceByBucketCellSelection, this.CanBalanceByBucketCellBeSelected);
            this.FilterPropertiesOrBucketsCommand = new DelegateCommand(this.OnSearch);
            this.GroupByBucketSelected = true;
        }
        #endregion

        #region Event Handlers or Property Changes Event handlers

        private bool CanBalanceByBucketCellBeSelected(CellClickedEventArgs arg)
        {
            // when it is first coulmn only.
            var rowData = arg.Cell.Row.Data as PopupBucketViewBalance;
            if (rowData != null && arg.Cell.Column.HeaderText.Equals("Bucket"))
            {
                return this.BalanceByBucket.Any(x => x.Id.Equals(rowData.Id) && x.DetailViewEnabled);
            }

            return false;
        }
        private void OnBalanceByBucketCellSelection(CellClickedEventArgs arg)
        {
            var rowData = arg.Cell.Row.Data as PopupBucketViewBalance;
            if (rowData != null)
            {
                var balances = this.GetBucketBalanceByBucket((this.SelectedFilterId?.Id).GetValueOrDefault(), this.FilterText, rowData.Id, true);
                BucketsBalancesDetailViewModel detailViewModel = new BucketsBalancesDetailViewModel(new uctlBucketsBalancesDetailView(), null, balances) 
                {
                    ViewVisible = true,
                    BucketViewName = rowData.TruncatedName
                };

                this.DetailedView = detailViewModel.MyView;
            }
        }
        private void OnGroupByBucketSelectionChange()
        {
            this.CurrentViewType = this.GroupByBucketSelected ? BalanceViewType.Bucket : BalanceViewType.Property;
        }
        private void OnSearch()
        {
            this.OnFilterApplication();
        }
        private void OnClosePopup()
        {
            try
            {
                UIHelper.RemoveComponent(App.InnerGrid);
            }
            catch (Exception ex)
            {

                this._clientManager.LogInformation(LogLevel.ERROR, System.Reflection.MethodBase.GetCurrentMethod().Name + ex.ToString());
            }
        }
        private void OnPropertyOrBucketSearch()
        {
            bool emptySearchText = string.IsNullOrEmpty(this.PropertyOrBucketText);
            this.PropertiesOrBuckets.Clear();
            switch (this.CurrentViewType)
            {
                case BalanceViewType.Bucket:
                    {
                        if (emptySearchText)
                        {
                            this.PropertiesOrBuckets.Add(new NameId() { Id = 0, Name = "--Select a Property--" });
                        }

                        foreach (var p in this.Properties.Where(x => emptySearchText || x.PropertyName.ContainsCaseCompared(this.PropertyOrBucketText)))
                        {
                            this.PropertiesOrBuckets.Add(
                            new NameId()
                            {
                                Id = p.PropertyId,
                                Name = p.PropertyName
                            });
                        }
                    }
                    break;
                case BalanceViewType.Property:
                    {
                        foreach (var bv in this.ValidBucketViews.Where(x => emptySearchText || x.DisplayName.ContainsCaseCompared(this.PropertyOrBucketText)))
                        {
                            this.PropertiesOrBuckets.Add(
                            new NameId()
                            {
                                Id = bv.Id,
                                Name = bv.DisplayName
                            });
                        }
                    }
                    break;
            }
        }
        private void OnFilterApplication()
        {
            switch (this.CurrentViewType)
            {
                case BalanceViewType.Bucket:
                    {
                        this.FillBalancesByBucket((this.SelectedFilterId?.Id).GetValueOrDefault(), this.FilterText);
                    }
                    break;
                case BalanceViewType.Property:
                    {
                        this.GetBucketBalanceByProperty(ClientManager.AccountDetails.PlayerId, (int)(this.SelectedFilterId?.Id).GetValueOrDefault(), this.FilterText, ClientManager.PropertyID);
                    }
                    break;
                default:
                    break;
            }
        }
        private void ReactOnCurrentViewTypeChange()
        {
            switch (this.CurrentViewType)
            {
                case BalanceViewType.Bucket:
                    {
                        this.OnGroupByBucket();
                    }
                    break;
                case BalanceViewType.Property:
                    {
                        this.OnGroupByProperty();
                    }
                    break;
                default:
                    break;
            }
        }
        private void OnGroupByProperty()
        {
            this.PropertyOrBucketIdentifier = "Bucket";
            this.PropertyOrBucketText = string.Empty;
            this.FilterText = string.Empty;
            this.SelectedFilterId = this.PropertiesOrBuckets?.FirstOrDefault();
        }
        private void OnGroupByBucket()
        {
            this.PropertyOrBucketIdentifier = "Property";
            this.PropertyOrBucketText = string.Empty;
            this.FilterText = string.Empty;
            this.SelectedFilterId = this.PropertiesOrBuckets?.FirstOrDefault();
        }

        #endregion

        #region Private Helper Methods
        private void GetBucketBalanceByProperty(long playerId, int bucketViewId, string filterText, long propertyId)
        {
            this.BalanceByProperty = null;
            List<BucketViewPropertyBucketBalance> propertyBucketViewBalance = this.OtherBalanceByProperty;
            List<DcompBalance> dCompBalanceByProperty = this.DcompBalanceByProperty;
            var balancesByProperties = BucketBalanceHelperInstance.GetBucketBalancesByProperties(
                playerId,
                bucketViewId,
                filterText,
                propertyId,
                this.BucketInfos,
                this.Properties,
                this.ValidBucketViews,
                this.Currencies,
                _clientManager.GetAllBucketViewBalanceByProperty,
                _clientManager.GetDcompBalances,
                ref propertyBucketViewBalance,
                ref dCompBalanceByProperty,
                out bool areValidProperties);

            this.OtherBalanceByProperty = propertyBucketViewBalance;
            this.DcompBalanceByProperty = dCompBalanceByProperty;
            this.BalanceByProperty = PopupPropertyBucketViewBalance.CreateRuntimeCollection(balancesByProperties, PopupPropertyBucketViewBalance.CreateRunTimeType(balancesByProperties.FirstOrDefault(), out Dictionary<string, string> propertyAndHeaderMappings), propertyAndHeaderMappings);
            if (this.BalanceByProperty != null && AfterLoadingBalanceByProperty != null)
            {
                this.AfterLoadingBalanceByProperty(propertyAndHeaderMappings);
            }
        }
        private List<PopupBucketViewBalance> GetBucketBalanceByBucket(long propertyId, string filterText, int bucketViewId = 0, bool isIndividualBucketBalance = false)
        {
            List<DcompBalance> dCompBalanceByBucket = this.DCompBalanceByBucket;
            List<BucketViewPropertyBucketBalance> propertyBucketViewBalance = this.OtherBalanceByProperty;
            var bucketBalanceInfo = BucketBalanceHelperInstance.GetBucketBalancesByBucketsWithUpdatedFlags(
                bucketViewId, 
                propertyId, 
                isIndividualBucketBalance, 
                filterText, 
                ClientManager.PropertyID, 
                ClientManager.AccountDetails.PlayerId, 
                this.ValidBucketViews, 
                this.BucketInfos, 
                this.Currencies, 
                this.AllBucketBalanceInfos, 
                this.DiscretionaryCompBucketViews, 
                ref propertyBucketViewBalance, 
                _clientManager.GetDcompBalances, 
                ref dCompBalanceByBucket, 
                _clientManager.GetAllBucketViewBalanceByProperty);
            this.OtherBalanceByProperty = propertyBucketViewBalance;
            this.DCompBalanceByBucket = dCompBalanceByBucket;
            return bucketBalanceInfo;
        }
        private void FillBalancesByBucket(long propertyId, string filterText, int bucketViewId = 0, bool isIndividualBucketBalance = false)
        {
            this.BalanceByBucket = new ObservableCollection<PopupBucketViewBalance>();
            this.BalanceByBucket.AddRange(this.GetBucketBalanceByBucket(propertyId, filterText, bucketViewId, isIndividualBucketBalance));
        }

        /// <summary>
        /// GetValidBucketViews
        /// </summary>
        /// <param name="extendedBucketViewList"></param>
        /// <param name="allbuckets"></param>
        /// <param name="propertyDateTime"></param>
        /// <returns></returns>
        public List<BucketViewInfo> GetValidBucketViews(List<BucketViewInfo> extendedBucketViewList, List<BucketInfo> allbuckets, DateTime propertyDateTime)
        {
            extendedBucketViewList = extendedBucketViewList.Where(b => b.IsActive && (!b.PrimaryBucketViewId.HasValue || b.PrimaryBucketViewId == 0)).ToList();
            ValidateBucketViewRequest request = new ValidateBucketViewRequest()
            {
                BucketViewsToValidate = extendedBucketViewList,
                Buckets = allbuckets,
                BucketViewAdGroups = null,
                BucketStatuses = new[] { BucketStatus.NotStarted, BucketStatus.Active },
                CurrentPropertyDateTime = propertyDateTime,
                ExcludeDComp = false,
                ExcludeFreePlayBuckets = false,
                ExcludePromo = false,
                ExcludeTierPoint = false
            };

            var response = BucketViewsHelper.Instance().ValidateBucketViews(request);
            extendedBucketViewList = response.ValidBucketViews;
            return extendedBucketViewList;
        }


        /// <summary>
        /// GetValidDCompBucketViews
        /// </summary>
        /// <param name="extendedBucketViewList"></param>
        /// <param name="allbuckets"></param>
        /// <param name="propertyDateTime"></param>
        /// <returns></returns>
        public List<BucketViewInfo> GetValidDCompBucketViews(List<BucketViewInfo> extendedBucketViewList, List<BucketInfo> allbuckets, DateTime propertyDateTime)
        {
            var list = new List<BucketViewInfo>();
            List<BucketInfo> dCompbuckets = allbuckets.FindAll(x => x.IsPointInTime);
            List<BucketViewInfo> bucketViews = this.GetValidBucketViews(extendedBucketViewList, allbuckets, propertyDateTime);
            bucketViews.ForEach(item =>
            {
                if (dCompbuckets.Exists(x => x.BucketViewInfos?.Any(y => y.BucketViewId.Equals(item.Id)) == true) && item.IsDefaultBucketView)
                {
                    list.Add(item);
                }
            });

            return list.OrderBy(x => x.DisplayName).ToList();
        }

        #endregion
    }
}
