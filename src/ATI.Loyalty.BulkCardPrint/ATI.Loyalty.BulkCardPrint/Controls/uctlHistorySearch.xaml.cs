using System;
using System.Windows;
using System.Windows.Controls;
using BulkCardPrintCardPrint.Common;
using BulkCardPrintCardPrint.DAL;
using BulkCardPrintCardPrint.Entities;
using Infragistics.Controls.Grids;
using System.Collections.Generic;

namespace BulkCardPrintCardPrint.Controls
{
    /// <summary>
    /// Interaction logic for uctlHistorySearch.xaml
    /// </summary>
    public partial class uctlHistorySearch : UserControl
    {
        public uctlHistorySearch()
        {
            InitializeComponent();
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }
            else
            {
                var searchBatch = new SearchBatch();
                cbxProperty.ItemsSource = App.PropertyList;
                cbxProperty.SelectedValuePath = "PropertyId";
                cbxProperty.DisplayMemberPath = "PropertyCode";
                BindSearchResult(searchBatch);
            }
        }

        private void BindSearchResult(SearchBatch SearchBatch)
        {
            var lstCardBatch = new List<CardBatchRun>(CardBatchDAL.ListCardBatchesForRun(SearchBatch));
            HistoryxamGrid.ItemsSource = lstCardBatch;
        }

        private void Closebutton_OnClick(object sender, RoutedEventArgs e)
        {
            ControlRedirect.Redirect(this, Constants.UcHistory);
        }

        private void HistoryxamGrid_OnCellClicked(object sender, CellClickedEventArgs e)
        {
            try
            {
                var xamDataGrid = (XamGrid)sender;
                App.CardBatchRunId = ((CardBatchRun)xamDataGrid.ActiveItem).CardBatchRunId;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("HistoryxamGrid_OnCellClicked", "uctlHistorySearch", ex.Message);
            }
        }

        private void Viewbutton_OnClick(object sender, RoutedEventArgs e)
        {
            if (App.CardBatchRunId > 0)
                ControlRedirect.Redirect(this, Constants.UcHistoryDetailView);
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var searchBatch = new SearchBatch()
            {
                BatchId = txtBatchIdB.Text,
                BatchName = TxtBatchName.Text,
                PropertyId = Convert.ToInt64(cbxProperty.SelectedValue),
                DateFrom = string.IsNullOrEmpty(TxtDateFrom.Text) ? (DateTime?)null : Convert.ToDateTime(TxtDateFrom.Text),
                DateTo = string.IsNullOrEmpty(TxtDateTo.Text) ? (DateTime?)null : Convert.ToDateTime(TxtDateTo.Text),
                IssuedBy = TxtIssuedBy.Text
            };
            BindSearchResult(searchBatch);
        }

        private void ClearButton_OnClick(object sender, RoutedEventArgs e)
        {
            txtBatchIdB.Text = string.Empty;
            TxtDateFrom.Text = string.Empty;
            TxtDateTo.Text = string.Empty;
            TxtBatchName.Text = string.Empty;
            TxtIssuedBy.Text = string.Empty;

            cbxProperty.SelectedIndex = -1;
            HistoryxamGrid.ItemsSource = null;            
        }
    }
}
