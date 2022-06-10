using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.WPFCommonSupport.ViewModels;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public class BucketAwardViewModel : ViewModelBase
    {
        #region Private Variables

        private MultiSelectComboBoxViewModel propertyName;

        private MultiSelectComboBoxViewModel bucketViewName;

        ClientManager clientmanager = new ClientManager();
        #endregion

        #region Constructor        
        public BucketAwardViewModel()
        {
            BindMasterData();
        }

        #endregion

        #region Properties       

        public MultiSelectComboBoxViewModel PropertyName
        {
            get { return this.propertyName; }
            set
            {
                this.propertyName = value;
                NotifyPropertyChanged("PropertyName");
            }
        }
        public MultiSelectComboBoxViewModel BucketViewName
        {
            get { return this.bucketViewName; }
            set
            {
                this.bucketViewName = value;
                NotifyPropertyChanged("BucketViewName");
            }
        }

        #endregion

        #region Private Methods        
        private void BindMasterData()
        {
            #region Binding Property           
            var properties = clientmanager.getPropertyList();
            ObservableCollection<MultiSelectComboBoxItemViewModel> items = new ObservableCollection<MultiSelectComboBoxItemViewModel>();
            properties.ForEach(x =>
            items.Add(
                new MultiSelectComboBoxItemViewModel()
                {
                    ItemDisplay = x.PropertyName,
                    ItemId = x.PropertyId,
                    IsSelected = true
                }));

            this.propertyName = new MultiSelectComboBoxViewModel(items);
            #endregion

            #region Binding Buckets
            var list = this.GetValidBucketViews();
            ObservableCollection<MultiSelectComboBoxItemViewModel> bucketItems = new ObservableCollection<MultiSelectComboBoxItemViewModel>();
            list.ForEach(x =>
            bucketItems.Add(
                new MultiSelectComboBoxItemViewModel()
                {
                    ItemDisplay = x.DisplayName,
                    ItemId = x.Id,
                    IsSelected = true
                }));

            this.bucketViewName = new MultiSelectComboBoxViewModel(bucketItems);
            #endregion
        }

        private List<BucketViewInfo> GetValidBucketViews()
        {
            List<BucketViewInfo> extendedBucketViewList = ClientManager.AllBucketViews?.Where(x => x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0))?.ToList();
            ValidateBucketViewRequest request = new ValidateBucketViewRequest()
            {
                BucketViewsToValidate = extendedBucketViewList,
                Buckets = ClientManager.BucketInfoCollection,
                BucketViewAdGroups = clientmanager.GetAllBucketViewAdGroups(),
                BucketStatuses = new[] { BucketStatus.Active },
                CurrentPropertyDateTime = clientmanager.GetPropertyDateTime(ClientManager.PropertyID),
                ExcludeDComp = true,
                ExcludeFreePlayBuckets = false,
                ExcludePromo = false,
                ExcludeTierPoint = true
            };

            var response = BucketViewsHelper.Instance().ValidateBucketViews(request);
            extendedBucketViewList = response.ValidBucketViews;
            return extendedBucketViewList?.OrderBy(x => x.DisplayName).ToList();
        }

        #endregion
    }
}
