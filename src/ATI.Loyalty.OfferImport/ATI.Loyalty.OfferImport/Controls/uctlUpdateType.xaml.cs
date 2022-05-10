using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using System;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.OfferImport.Logging;
using ATI.Loyalty.OfferImport.Resources;
using System.IO;
using System.Net;
using System.Reflection;
using ATI.Loyalty.OfferImport.Enum;

namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for UctlUpdateType.xaml - Step 2
    /// </summary>
    public partial class UctlUpdateType : UserControl
    {
        public UctlUpdateType()
        {
            InitializeComponent();
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var element = (UctlHome)BulkUploadUtlity.GetDescendantFromName(Application.Current.MainWindow, "HomeControl");
                element.ToggleBulkInfromationVisibility(false, false);
                BulkUploadUtlity.Redirect(element, Constants.UcHome);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ButtonBack_Click", "ATI.Loyalty.OfferImport.UctlUpdateType", ex.Message);
            }
        }

        private void ButtonNext_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Convert.ToInt64(((UpdateType)ComboBoxUpdateType.SelectedItem).Id) == 0)
                {
                    BulkUploadUtlity.ShowMessage(Resource.SelectUpdateType);
                    ComboBoxUpdateType.Focus();
                    return;
                }
                var element = (UctlHome)BulkUploadUtlity.GetDescendantFromName(Application.Current.MainWindow, "HomeControl");
                if (Convert.ToInt64(((UpdateType)ComboBoxUpdateType.SelectedItem).Id) > 0)
                {
                    element.ToggleBulkInfromationVisibility(true, false);
                    BulkUploadUtlity.Redirect(this, Constants.UcFileUpload);
                }
                LoggingManager.WriteInfo(String.Format("Step 2: Update type : {0} selected.", ((UpdateType)ComboBoxUpdateType.SelectedItem).Name));
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ButtonNext_Click", "ATI.Loyalty.OfferImport.UctlUpdateType", ex.Message);
            }
        }

        public void BindDropDown()
        {
            try
            {
                var lst = BulkUpdateDal.GetUpdateTypes();
                lst.Insert(0, new UpdateType { Name = Resource.SelectOne });
                if (lst.Count > 0)
                {
                    ComboBoxUpdateType.ItemsSource = lst;
                    ComboBoxUpdateType.DisplayMemberPath = "Name";
                    ComboBoxUpdateType.SelectedValuePath = "ID";
                    ComboBoxUpdateType.SelectedIndex = 0;
                }
                if (App.UpdateTypeId > 0)
                {
                    //TODO: Reassign the update type back
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("BindDropDown", "ATI.Loyalty.OfferImport.uctlUpdateType", ex.Message);
            }
        }

        private void ComboBoxUpdateType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (Convert.ToInt64(((UpdateType)ComboBoxUpdateType.SelectedItem).Id) > 0)
                {
                    App.UpdateType = (((UpdateType)ComboBoxUpdateType.SelectedItem).Name);
                    App.UpdateTypeId = (((UpdateType)ComboBoxUpdateType.SelectedItem).Id);
                    DownloadSample.Visibility = Visibility.Visible;
                }
                else
                {
                    App.UpdateType = string.Empty;
                    App.UpdateTypeId = 0;
                    DownloadSample.Visibility = Visibility.Hidden;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ComboBoxUpdateType_SelectionChanged", "ATI.Loyalty.OfferImport.UctlUpdateType", ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BindDropDown();
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UserControl_Loaded", "ATI.Loyalty.OfferImport.UctlUpdateType", ex.Message);
            }
        }

        private void DownloadSample_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fileName = string.Empty;
                long updateTypeId = ((UpdateType)ComboBoxUpdateType.SelectedItem).Id; 

                switch (updateTypeId)
                {
                    case (long)UpdateTypes.OfferUpload:
                        fileName = Constants.OfferUploadFile;
                        break;
                    case (long)UpdateTypes.PlayerUpload:
                        fileName = Constants.PlayerUploadFile;
                        break;
                    default:
                        fileName = Constants.OfferUploadFile;
                        break;
                }

                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.FileName = fileName;
                dlg.DefaultExt = Constants.XLSXEXTENSION;
                dlg.Filter = "XLSX Files (.xlsx)|*.xlsx";

                Nullable<bool> result = dlg.ShowDialog();
                if (result.Value)
                {
                    dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    string remoteFilename = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "/" + Constants.SampleFileName + "/" + fileName + Constants.XLSXEXTENSION;

                    if (File.Exists(remoteFilename))
                    {
                        using (WebClient client = new WebClient())
                        {
                            client.DownloadFile(remoteFilename, dlg.FileName);
                        }
                    }
                    else
                    {
                        ErrorLoggerDal.ErrorLog("DownloadSample_Click", "ATI.Loyalty.OfferImport.UctlUpdateType", Resource.FILENOTAVAILABLEFORDOWNLOAD);                                                
                    }
                }
            }
            catch(Exception ex)
            {
                ErrorLoggerDal.ErrorLog("DownloadSample_Click", "ATI.Loyalty.OfferImport.UctlUpdateType", ex.ToString());
            }
        }
    }
}
