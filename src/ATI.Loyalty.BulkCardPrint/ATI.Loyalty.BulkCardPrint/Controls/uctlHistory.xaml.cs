using System;
using System.Windows;
using System.Windows.Controls;
using BulkCardPrintCardPrint.Common;
using BulkCardPrintCardPrint.DAL;
using BulkCardPrintCardPrint.Entities;
using Infragistics.Controls.Grids;
using System.Collections.ObjectModel;
using System.Collections.Generic;

namespace BulkCardPrintCardPrint.Controls
{
    /// <summary>
    /// Interaction logic for uctlHistory.xaml
    /// </summary>
    public partial class uctlHistory : UserControl
    {
        public uctlHistory()
        {
            InitializeComponent();
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }
            else
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            List<CardBatchRun> lstCardBatch = new List<CardBatchRun>();
            SearchBatch SearchBatch = new SearchBatch();
            lstCardBatch = new List<CardBatchRun>(CardBatchDAL.ListCardBatchesForRun(SearchBatch));
            HistoryxamGrid.ItemsSource = lstCardBatch;
        }

        private void SearchButton_OnClick(object sender, RoutedEventArgs e)
        {
            ControlRedirect.Redirect(this, Constants.UcHistorySearch);
        }        

        private void Viewbutton_OnClick(object sender, RoutedEventArgs e)
        {
            var cardBatchRun = (CardBatchRun)this.HistoryxamGrid.ActiveItem;
            if (cardBatchRun != null)
            { 
            App.CardBatchRunId = cardBatchRun.CardBatchRunId;
            if (App.CardBatchRunId > 0)
                ControlRedirect.Redirect(this, Constants.UcHistoryDetailView);
            }
        }
    }
}
