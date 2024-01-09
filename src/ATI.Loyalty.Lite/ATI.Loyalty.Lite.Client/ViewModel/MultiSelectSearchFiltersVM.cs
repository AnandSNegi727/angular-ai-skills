using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Ati.Buckets.Models.BO.Outlet;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Shared.WPFCommonSupport.ViewModels;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity.Enums;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public class MultiSelectSearchFiltersVM : ViewModelBase
    {
        private MultiSelectComboBoxViewModel dCompBucketViewModel;
        private MultiSelectComboBoxViewModel statusViewModel;
        private MultiSelectComboBoxViewModel transactionStatusViewModel;
        private MultiSelectComboBoxViewModel propertyViewModel;
        private MultiSelectComboBoxViewModel groupTypeViewModel;
        private ObservableCollection<Outlet> _outlet = new ObservableCollection<Outlet>();
        private List<long> _selectedPropertyId = new List<long>();       

        private readonly ClientManager _manager = new ClientManager();
        private Outlet _selectedOutlet;
        public Outlet SelectedOutlet
        {
            get { return _selectedOutlet; }
            set
            {
                _selectedOutlet = value;
                this.NotifyPropertyChanged("SelectedOutlet");
            }
        }

        #region Properties
        public MultiSelectComboBoxViewModel DCompBucketsViewModel
        {
            get { return this.dCompBucketViewModel; }
            set
            {
                this.dCompBucketViewModel = value;
                NotifyPropertyChanged("DCompBucketsViewModel");
            }
        }

        public MultiSelectComboBoxViewModel StatusViewModel
        {
            get { return this.statusViewModel; }
            set
            {
                this.statusViewModel = value;
                NotifyPropertyChanged("StatusViewModel");
            }
        }
        
        public MultiSelectComboBoxViewModel TransactionStatusViewModel
        {
            get { return this.transactionStatusViewModel; }
            set
            {
                this.transactionStatusViewModel = value;
                NotifyPropertyChanged("TransactionStatusViewModel");
            }
        }

        public MultiSelectComboBoxViewModel PropertyViewModel
        {
            get { return this.propertyViewModel; }
            set
            {
                this.propertyViewModel = value;
                NotifyPropertyChanged("PropertyViewModel");
            }
        }  

        public MultiSelectComboBoxViewModel GroupTypeViewModel
        {
            get { return this.groupTypeViewModel; }
            set
            {
                this.groupTypeViewModel = value;
                NotifyPropertyChanged("GroupTypeViewModel");
            }
        }

        public ObservableCollection<Outlet> OutletVM
        {
            get { return this._outlet; }
            set
            {
                this._outlet = value;
                NotifyPropertyChanged("OutletVM");
            }
        }
        
        #endregion

        #region Constructor 

        public MultiSelectSearchFiltersVM()
        {
            this.PopulateDCompBuckets();
            this.PopulateProperty();
            this.PopulateStatus();
            this.BindOutlet();
            this.PopulateTransactionStatus();
            this.PopulateGroupType();
            foreach (var item in this.PropertyViewModel.DropDownItems)
            {
                item.PropertyChanged += Item_PropertyChanged;
            }            
        }


        private void Item_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Equals("IsSelected"))
            {
                BindOutlet();
            }           
        }

        private void BindOutlet()
        {
            Outlet dummyOutlet = new Outlet { ID = 0, Name = "Select Outlet" };
            OutletVM.Clear();
            List<Outlet> lstOutlet = new List<Outlet>();
            List<Outlet> OutletList = new List<Outlet>();
            var obvList = new ObservableCollection<Outlet>();
            lstOutlet = _manager.GetEBOutlets(ClientManager.LoggedInUserId);
            var vm = PropertyViewModel;
            var selectedProperty = vm.DropDownItems.Where(x => x.IsSelected).Select(y => y.ItemId).ToList();
            OutletVM.Add(dummyOutlet);

            foreach (long id in selectedProperty)
            {
                if (id > 0 && lstOutlet != null && lstOutlet.Any())
                {
                    var outlets = lstOutlet.Where(x => x.PropertyID == Convert.ToInt32(id)).OrderBy(x => x.Name).ToList();
                    foreach (Outlet outlet in outlets)
                    {
                        OutletList.Add(outlet);
                    }
                }
            }
            OutletVM.AddRange(OutletList.OrderBy(o => o.Name).ToList());
            this.SelectedOutlet = dummyOutlet;
        }

        #endregion

        #region Populate Drop Down

        public void PopulateDCompBuckets()
        {
            var bucketName = ClientManager.DCompBucketViews;
            ObservableCollection<MultiSelectComboBoxItemViewModel> items = new ObservableCollection<MultiSelectComboBoxItemViewModel>();
            bucketName.ForEach(x =>
            items.Add(
                new MultiSelectComboBoxItemViewModel()
                {
                    ItemDisplay = x.Name,
                    ItemId = x.Id,
                    IsSelected = true
                }));

            this.DCompBucketsViewModel = new MultiSelectComboBoxViewModel(items);
        }

        public void PopulateStatus()
        {
            long count = 0;
            ObservableCollection<MultiSelectComboBoxItemViewModel> items = new ObservableCollection<MultiSelectComboBoxItemViewModel>();
            List<string> lstStatus = new List<string>();
            lstStatus.Add(TransactionType.Issue.ToString());
            lstStatus.Add(TransactionType.Redeem.ToString());
            lstStatus.Add(TransactionType.Void.ToString());
            lstStatus.Add(TransactionType.Expired.ToString());
            lstStatus.Add(TransactionInitiatorStatusEnum.Purge.ToString());
            lstStatus.Add(TransactionInitiatorStatusEnum.Recovered.GetDescription().ToString());

            lstStatus.ForEach(x =>
                items.Add(
                    new MultiSelectComboBoxItemViewModel()
                    {
                        ItemId = count + 1,
                        ItemDisplay = x.ToString(),
                        IsSelected = true
                    }));

            this.StatusViewModel = new MultiSelectComboBoxViewModel(items);
        }

        public void PopulateTransactionStatus()
        {
            long count = 0;
            ObservableCollection<MultiSelectComboBoxItemViewModel> items = new ObservableCollection<MultiSelectComboBoxItemViewModel>();
            List<string> lstStatus = new List<string>();
            lstStatus.Add(TransactionType.Adjustment.ToString());
            lstStatus.Add(TransactionType.Redeem.ToString());
            lstStatus.Add(TransactionType.Reward.ToString());
            lstStatus.Add(TransactionType.Issue.ToString());
            lstStatus.Add(TransactionType.Void.ToString());
            lstStatus.Add(TransactionType.Expired.ToString());
            lstStatus.Add(TransactionType.CEPIn.GetDisplayName());
            lstStatus.Add(TransactionType.Deposit.ToString());
            lstStatus.Add(TransactionInitiatorStatusEnum.Purge.ToString());
            lstStatus.Add(TransactionInitiatorStatusEnum.Return.ToString());
            lstStatus.Add(TransactionInitiatorStatusEnum.Available.ToString());
            lstStatus.Add(TransactionInitiatorStatusEnum.Rollover.ToString());
            lstStatus.Add(TransactionInitiatorStatusEnum.Recovered.ToString());

            lstStatus.ForEach(x =>
                items.Add(
                    new MultiSelectComboBoxItemViewModel()
                    {
                        ItemId = count + 1,
                        ItemDisplay = x.ToString(),
                        IsSelected = true
                    }));

            this.TransactionStatusViewModel = new MultiSelectComboBoxViewModel(items);
        }

        public void PopulateGroupType()
        {
            var groupTypes = ClientManager.groupTypes;
            ObservableCollection<MultiSelectComboBoxItemViewModel> items = new ObservableCollection<MultiSelectComboBoxItemViewModel>();
            groupTypes.ForEach(x =>
            items.Add(
                new MultiSelectComboBoxItemViewModel()
                {
                    ItemDisplay = x.GroupTypeName,
                    ItemId = x.GroupTypeId,
                    IsSelected = true
                }));

            this.GroupTypeViewModel = new MultiSelectComboBoxViewModel(items);
        }

        public void PopulateProperty()
        {
            if (App.PropertyInfoList != null)
            {
                List<PropertyInfo> objProperty = new List<PropertyInfo>();
                objProperty = App.PropertyInfoList;               

                ObservableCollection<MultiSelectComboBoxItemViewModel> items = new ObservableCollection<MultiSelectComboBoxItemViewModel>();
                objProperty.ForEach(x =>
                items.Add(
                    new MultiSelectComboBoxItemViewModel()
                    {
                        ItemDisplay = x.PropertyName,
                        ItemId = x.PropertyId,
                        IsSelected = true
                    }));

                this.PropertyViewModel = new MultiSelectComboBoxViewModel(items);
            }
        }

        #endregion      
    }
}
