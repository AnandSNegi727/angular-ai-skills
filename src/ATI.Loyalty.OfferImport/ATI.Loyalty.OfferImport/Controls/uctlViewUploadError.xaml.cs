using System.IO;
using System.Threading;
using Microsoft.Win32;
using ATI.Loyalty.OfferImport.DAL;
using System.Windows.Controls;
using System.Windows;
using ATI.Loyalty.OfferImport.Common;
using System;
using ATI.Loyalty.OfferImport.Entities;
using ATI.Loyalty.OfferImport.Logging;
using System.Collections.Generic;
using ATI.Loyalty.OfferImport.Resources;

namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for uctlViewError.xaml
    /// </summary>
    public partial class uctlViewUploadError : UserControl
    {
        List<Entities.Errors> listErrors = new List<Entities.Errors>();
        public uctlViewUploadError()
        {
            try
            {
                InitializeComponent();
                lblHearderStep1.Content = Resource.PreUploadErrors ;
                BindErrors();
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("uctlViewError", "ATI.Loyalty.OfferImport.uctlViewUploadError", ex.Message);
            }
        }

        public void BindErrors()
        {
            try
            {
                List<UploadError> listErrors = App.UploadErrorList;
                App.TotalCount = listErrors.Count;
                lvUploadError.ItemsSource = listErrors;
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("BindErrors", "ATI.Loyalty.OfferImport.uctlViewUploadError", ex.Message);
            }
        }

        private void ButtonStartOver_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.LstError.Clear();
                App.UploadErrorList.Clear();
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
                ErrorLoggerDal.ErrorLog("ButtonStartOver_Click", "ATI.Loyalty.OfferImport.uctlViewUploadError", ex.Message);
            }
        }

        private void ButtonDownload_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.FileName = "PreUploadError";
            saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            saveFileDialog.AddExtension = true;
            TextWriter writeFile = null;
            if (saveFileDialog.ShowDialog() == true)
                writeFile = new StreamWriter(saveFileDialog.FileName );

            if (writeFile != null)
            {
                foreach (var s in App.UploadErrorList)
                {
                    writeFile.WriteLine(s.ErrorMessage);
                }

                writeFile.Flush();
                writeFile.Close();
            }
        }


    }
}
