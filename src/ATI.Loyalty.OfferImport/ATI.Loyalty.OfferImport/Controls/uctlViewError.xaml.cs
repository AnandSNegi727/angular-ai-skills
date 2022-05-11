using System.Threading;
using ATI.Loyalty.OfferImport.DAL;
using System.Windows.Controls;
using System.Windows;
using ATI.Loyalty.OfferImport.Common;
using System;
using ATI.Loyalty.OfferImport.Logging;
using System.Collections.Generic;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.OfferImport.Resources;

namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for uctlViewError.xaml
    /// </summary>
    public partial class uctlViewError : UserControl
    {
        List<Entities.Errors> listErrors = new List<Entities.Errors>();
        public uctlViewError()
        {
            try
            {
                InitializeComponent();
                lblHearderStep1.Content = Resource.ViewErrors + App.UpdateType;
                BindErrors();
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("uctlViewError", "ATI.Loyalty.OfferImport.uctlViewError", ex.Message);
            }
        }

        public void BindErrors()
        {
            try
            {
                var listErrors = BulkUpdateDal.GetAllErrors(App.RunId);
                App.TotalCount = App.ProcessedCount = listErrors.Count;
                lvUsers.ItemsSource = listErrors;
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("BindErrors", "ATI.Loyalty.OfferImport.uctlViewError", ex.Message);
            }
        }

        private void ButtonRetry_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = BulkUpdateDal.ReprocessUploadByRunID(App.RunId);
                
                if (result)
                {
                    new Thread(() =>
                    {
                        LoggingManager.WriteInfo("Retry all process data.");
                        App.IsNewUpload = false;
                        BulkUpdateDal.ProcessAll(App.RunId);

                        listErrors = BulkUpdateDal.GetAllErrors(App.RunId);
                        App.TotalCount = App.ProcessedCount = listErrors.Count;                       
                        if (listErrors.Count == 0)
                            Dispatcher.Invoke(new Action(() => BulkUploadUtlity.Redirect(this, Constants.UcBulkUploadFinished)), null);

                        Dispatcher.Invoke(new Action(() =>
                        {
                            lvUsers.ItemsSource = listErrors;
                        }), null);                                        
                    }).Start();
                                
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ButtonRetry_Click", "ATI.Loyalty.OfferImport.uctlViewError", ex.Message);
            }
        }

        private void ButtonStartOver_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.LstError.Clear();
                App.RunId = 0;
                App.TotalCount = 0;
                App.UpdateTypeId = 0;
                App.ProcessedCount = 0;
                App.ProcessedSheetCount = 0;
                App.UpdateType = "";
                App.ExcelFilePath = "";
                App.ExcelFileName = "";
                App.BatchId = "";
                App.MResetEvent = new ManualResetEvent(false);
                App.IsNewUpload = false;
                App.IsUploadCancel = false;
                var element = (UctlHome)BulkUploadUtlity.GetDescendantFromName(App.Current.MainWindow, "HomeControl");
                element.Reset();
                BulkUploadUtlity.Redirect(element, Constants.UcHome);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ButtonStartOver_Click", "ATI.Loyalty.OfferImport.uctlViewError", ex.Message);
            }
        }

        private void ButtonContinue_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BulkUploadUtlity.Redirect(this, Constants.UcBulkUploadFinished);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ButtonContinue_Click", "ATI.Loyalty.OfferImport.uctlViewError", ex.Message);
            }
        }
    }
}
