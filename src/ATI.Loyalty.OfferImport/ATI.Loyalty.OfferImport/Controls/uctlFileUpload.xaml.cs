using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using System.Data;
using System;
using ATI.Loyalty.OfferImport.Logging;
using ATI.Loyalty.OfferImport.Resources;

namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for UcFileUpload.xaml - Step 4
    /// </summary>
    public partial class UcFileUpload : UserControl
    {
        public UcFileUpload()
        {
            InitializeComponent();
        }

        private void BrowseCSVButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var openFileDialog = new Microsoft.Win32.OpenFileDialog
                {
                    Title = Resource.OpenBulkUpdateCSVFile,
                    Filter = Resource.XLSFiles
                };

                var result = openFileDialog.ShowDialog();

                if (result.HasValue && result.Value == true)
                {
                    CSVFileTextBox.Text = openFileDialog.FileName;
                    App.ExcelFileName = openFileDialog.SafeFileName;
                }
                App.ExcelFilePath = CSVFileTextBox.Text;
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("BrowseCSVButton_Click", "ATI.Loyalty.OfferImport.UcFileUpload", ex.Message);
            }
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var element = (UctlHome)BulkUploadUtlity.GetDescendantFromName(Application.Current.MainWindow, "HomeControl");
                element.ToggleBulkInfromationVisibility(false, false);
                BulkUploadUtlity.Redirect(this, Constants.UcUpdateType);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ButtonBack_Click", "ATI.Loyalty.OfferImport.UcFileUpload", ex.Message);
            }
        }

        private void ButtonNext_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CSVFileTextBox.Text == "")
                {
                    BulkUploadUtlity.ShowMessage(Constants.SelectFile);
                    BrowseCSVButton.Focus();
                    return;
                }
                var oldBulkUpdateList = BulkUpdateDal.GetPreviousBulkUpdates();
                if (oldBulkUpdateList.Exists(x => x.FileName.ToUpper() == App.ExcelFileName.ToUpper()))
                {
                    BulkUploadUtlity.ShowMessage(string.Format(Constants.SelectAnotherFile, App.ExcelFilePath));
                    BrowseCSVButton.Focus();
                    return;
                }
                App.ExcelFilePath = CSVFileTextBox.Text;
                try
                {
                    App.SheetDataSet = null;
                    DataSet excelData = BulkUploadUtlity.ExcelAsDataSet(App.ExcelFilePath);
                    App.SheetDataSet = excelData;
                }
                catch (System.IO.IOException)
                {
                    BulkUploadUtlity.ShowMessage(Constants.AccessDenied);
                    return;
                }
                catch (Exception ex)
                {
                    ErrorLoggerDal.ErrorLog("ExcelAsDataSet", "ATI.Loyalty.OfferImport.BulkUploadUtlity", ex.Message);
                    return;
                }
                var element = (UctlHome)BulkUploadUtlity.GetDescendantFromName(Application.Current.MainWindow, "HomeControl");
                element.ToggleBulkInfromationVisibility(true, true);
                BulkUploadUtlity.Redirect(this, Constants.UclVerify);
                LoggingManager.WriteInfo("Step 3: Bulk update file uploaded.");
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ButtonNext_Click", "ATI.Loyalty.OfferImport.UcFileUpload", ex.Message);
            }
        }
    }
}
