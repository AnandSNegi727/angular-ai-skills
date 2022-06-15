using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Interfaces;
using Prism.Commands;
using Prism.Mvvm;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public class BucketsBalancesDetailViewModel : BindableBase
    {
        #region Private Variables
        private bool _viewVisible;
        private ObservableCollection<PopupBucketViewBalance> _balancesByBucket;
        private DelegateCommand _closeViewCommand;
        private IBucketsBalancesDetailView myView;
        private string _bucketViewName;
        
        #endregion

        /// <summary>
        /// BucketsBalancesDetailViewModel
        /// </summary>
        /// <param name="view"></param>
        /// <param name="closeViewCommand"></param>
        public BucketsBalancesDetailViewModel(IBucketsBalancesDetailView view, ICommand closeViewCommand, List<PopupBucketViewBalance> balanceByBuckets)
        {
            this.CloseViewCommand = closeViewCommand as DelegateCommand ?? new DelegateCommand(this.ActOnCloseView);
            this.BalancesDetailByBucket = new ObservableCollection<PopupBucketViewBalance>();
            if (!balanceByBuckets.IsNullOrEmpty())
            {
                this.BalancesDetailByBucket.AddRange(balanceByBuckets);
            }

            this.MyView = view;
            this.MyView.DataContext = this;
        }

        /// <summary>
        /// Acts the on close view.
        /// </summary>
        private void ActOnCloseView()
        {
            this.ViewVisible = false;
        }

        #region Public Properties
        /// <summary>
        /// Gets the close view command.
        /// </summary>
        /// <value>
        /// The close view command.
        /// </value>
        public DelegateCommand CloseViewCommand
        {
            get { return this._closeViewCommand; }
            private set { this.SetProperty<DelegateCommand>(ref this._closeViewCommand, value); }
        }

        /// <summary>
        /// Gets or sets the BalancesDetailByBucket.
        /// </summary>
        /// <value>
        /// The transaction detail data.
        /// </value>
        public ObservableCollection<PopupBucketViewBalance> BalancesDetailByBucket
        {
            get { return this._balancesByBucket; }
            set { this.SetProperty<ObservableCollection<PopupBucketViewBalance>>(ref this._balancesByBucket, value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether [view visible].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [view visible]; otherwise, <c>false</c>.
        /// </value>
        public bool ViewVisible
        {
            get { return this._viewVisible; }
            set { this.SetProperty<bool>(ref this._viewVisible, value); }
        }

        public string BucketViewName
        {
            get { return this._bucketViewName; }
            set 
            { 
                this.SetProperty<string>(ref this._bucketViewName, $"({value??string.Empty}) - Buckets Detail");
            }
        }

        /// <summary>
        /// Gets my view.
        /// </summary>
        /// <value>
        /// My view.
        /// </value>
        public IBucketsBalancesDetailView MyView
        {
            get { return this.myView; }
            private set { this.SetProperty<IBucketsBalancesDetailView>(ref this.myView, value); }
        }
        #endregion
    }
}
