using System;
using System.Collections.ObjectModel;
using BatchEnrollCardPrint.DAL;
using BatchEnrollCardPrint.Utility;
using BatchEnrollCardPrint.Entities;

namespace BatchEnrollCardPrint.ViewModel
{
    public class HistoryViewModel : BindableBase
    {
        public HistoryViewModel()
        {
            SearchBatch = new SearchBatch();
            BatchHistory = new ObservableCollection<CardBatchRun>();
            BatchHistoryDetailView = new ObservableCollection<CardPrint>();
            CardBatchRun = new CardBatchRun();
            CardPrint = new CardPrint();

            //Command Binding
            StartSearch = new RelayCommand(cmd => this._StartSearch(), cmd => true);
            ClearSearch = new RelayCommand(cmd => this._ClearSearch(), cmd => true);
            CloseSearch = new RelayCommand(cmd => this._CloseSearch(), cmd => true);
            ViewDetail = new RelayCommand(cmd => this._ViewDetail(),cmd=>true);
            OpenSearch = new RelayCommand(cmd => this._OpenSearch(), cmd => true);
            SelectAllChkCommand = new RelayCommand(ChkCommandAction);
        }

        #region History Related Model and Bindings
        //Entity Change Notifier
        private CardBatchRun _cardBatchRun;
        public CardBatchRun CardBatchRun
        {
            get { return this._cardBatchRun; }
            set { SetProperty(ref this._cardBatchRun, value); }
        }

        private CardPrint _cardPrint;
        public CardPrint CardPrint
        {
            get { return this._cardPrint; }
            set { SetProperty(ref this._cardPrint, value); }
        }

        private SearchBatch _searchBatch;
        public SearchBatch SearchBatch
        {
            get { return this._searchBatch; }
            set { SetProperty(ref this._searchBatch, value); }
        }

        private ObservableCollection<CardBatchRun> _batchHistory;
        public ObservableCollection<CardBatchRun> BatchHistory
        {
            get { return this._batchHistory; }
            private set { SetProperty(ref this._batchHistory, value); }
        }

        private ObservableCollection<CardPrint> _batchHistoryDetailView;
        public ObservableCollection<CardPrint> BatchHistoryDetailView
        {
            get { return this._batchHistoryDetailView; }
            private set { SetProperty(ref this._batchHistoryDetailView, value); }
        }

        public ObservableCollection<Property> PropertyList
        {
            get
            {
                var _out = new ObservableCollection<Property>(App.PropertyList);                                
                return _out;
            }
        }

        //Actions
        private void _OpenSearch()
        {
            SearchBatch = new SearchBatch();
            BatchHistory = new ObservableCollection<CardBatchRun>(CardBatchDAL.ListCardBatchesForRun(SearchBatch));
        }
        private void _StartSearch()
        {
            BatchHistory = new ObservableCollection<CardBatchRun>(CardBatchDAL.ListCardBatchesForRun(SearchBatch));
        }

        private void _ClearSearch()
        {
            SearchBatch = new SearchBatch();
            BatchHistory = new ObservableCollection<CardBatchRun>();
        }

        private void _CloseSearch()
        {
            SearchBatch = new SearchBatch
            {
                DateFrom = DateTime.Now.Date,
                DateTo = DateTime.Now.Date,
            };
            App.HistoryViewModel.CardBatchRun.CardBatchRunId = 0;
            BatchHistory = new ObservableCollection<CardBatchRun>(CardBatchDAL.ListCardBatchesForRun(SearchBatch));
        }

        private void _ViewDetail()
        {            
            BatchHistoryDetailView = new ObservableCollection<CardPrint>(CardBatchDAL.ListCardsPrintedForBatch(CardBatchRun.CardBatchRunId));
        }

        //Command
        public RelayCommand StartSearch { get; set; }
        public RelayCommand ClearSearch { get; set; }
        public RelayCommand CloseSearch { get; set; }
        public RelayCommand ViewDetail { get; set; }
        public RelayCommand OpenSearch { get; set; }
        #endregion

        public RelayCommand SelectAllChkCommand { get; set; }
        private void ChkCommandAction(object obj)
        {
            foreach (var item in BatchHistoryDetailView)
            {
                item.IsSelected = (bool)obj;
            }
        }             
    }
}
