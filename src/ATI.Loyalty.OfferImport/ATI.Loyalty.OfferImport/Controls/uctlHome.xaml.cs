using System.Threading;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.OfferImport.Logging;
using ATI.Loyalty.OfferImport.Resources;

namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for uctlHome.xaml - Step 1
    /// </summary>
    public partial class UctlHome : UserControl
    {
        public UctlHome()
        {
            try
            {
                InitializeComponent();
                App.IsNewUpload = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UctlHome", "ATI.Loyalty.OfferImport.UctlHome", ex.Message);
            }
        }

        private void ButtonNext_Click(object sender, RoutedEventArgs e)
        {
            LoggingManager.WriteInfo("*********** Start **************");
            try
            {
                StcNext.Visibility = StkHeader.Visibility = StkBulkInformation.Visibility = Visibility.Collapsed;
                GrControlCantiner.Visibility = Visibility.Visible;
                StkBulkUpdateTypeSelection.IsHitTestVisible = false;

                LblUploadSourceValue.Visibility = Visibility.Visible;
                LblUploadSource.Content = Resource.UploadSource;
                RdNewBulk.Visibility = Visibility.Collapsed;
                RdPreBulk.Visibility = Visibility.Collapsed;
                
                if (RdNewBulk.IsChecked == true)
                {
                    LblUploadSourceValue.Content = Resource.NewUpload;
                    LoggingManager.WriteInfo("Step 1: Start New Upload.");
                }
                else
                {
                    LblUploadSourceValue.Content = Resource.PreviousUpload;
                    LoggingManager.WriteInfo("Step 1: Start Previous Upload.");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ButtonNext_Click", "ATI.Loyalty.OfferImport.UctlHome", ex.Message);
            }
        }

        private void rdNewBulk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                GrControlCantiner.Children.Clear();
                var usrCntrl = (UserControl)Application.LoadComponent(new Uri(Constants.UcUpdateType, UriKind.RelativeOrAbsolute));
                GrControlCantiner.Children.Add(usrCntrl);
                GrControlCantiner.Visibility = Visibility.Collapsed;
                RdPreBulk.IsChecked = false;
                RdNewBulk.IsChecked = true;
                LblUpdate.Visibility = CboBatchId.Visibility = StkBulkInformation.Visibility = Visibility.Collapsed;
                BatchIdTextBox.Visibility = StcNext.Visibility = Visibility.Visible;             
                App.IsNewUpload = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("rdNewBulk_Click", "ATI.Loyalty.OfferImport.UctlHome", ex.Message);
            }
        }

        private void rdPreBulk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                GrControlCantiner.Children.Clear();
                var usrCntrl = (UserControl)Application.LoadComponent(new Uri(Constants.UclVerify, UriKind.RelativeOrAbsolute));
                GrControlCantiner.Children.Add(usrCntrl);
                RdNewBulk.IsChecked = false;
                RdPreBulk.IsChecked = true;
                LblUpdate.Visibility = CboBatchId.Visibility = StkBulkInformation.Visibility = Visibility.Visible;
                BatchIdTextBox.Visibility = StcNext.Visibility = Visibility.Collapsed;
                GrControlCantiner.Visibility = Visibility.Visible;
                LblUpdateType.Content = LblFilePath.Text = string.Empty;
                BindDropDown();
                App.IsNewUpload = false;
                App.RunId = 0;
                App.UpdateTypeId = 0;
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("rdPreBulk_Click", "ATI.Loyalty.OfferImport.UctlHome", ex.Message);
            }
        }

        public void BindDropDown()
        {
            try
            {
                List<OnboardingRun> lst = BulkUpdateDal.GetPreviousBulkUpdates();
                lst.Insert(0, new OnboardingRun { StrRunId = Resource.SelectOne, RunId = 0 });
                if (lst.Count > 0)
                {
                    CboBatchId.ItemsSource = lst;
                    CboBatchId.DisplayMemberPath = "StrRunId";
                    CboBatchId.SelectedValuePath = "RunId";
                    CboBatchId.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("BindDropDown", "ATI.Loyalty.OfferImport.UctlHome", ex.Message);
            }
        }

        private void CboBatchId_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var result = (OnboardingRun)CboBatchId.SelectedItem;
                if (result != null && Convert.ToInt64(result.RunId) > 0)
                {
                    LblUpdateType.Content = App.UpdateType = result.UpdateType == 1 ? Resource.OfferUpload : Resource.PlayerUpload;
                    LblFilePath.Text = result.FileName;
                    App.RunId = result.RunId;
                    App.UpdateTypeId = result.UpdateType;
                }
                else
                {
                    App.RunId = 0;
                    App.UpdateTypeId = 0;
                    LblUpdateType.Content = string.Empty;
                    LblFilePath.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("CboBatchId_OnSelectionChanged", "ATI.Loyalty.OfferImport.UctlHome", ex.Message);
            }
        }

        public void ToggleBulkInfromationVisibility(bool showUpdateType, bool showFileName)
        {
            try
            {
                StkBulkInformation.Visibility = Visibility.Collapsed;
                if (showUpdateType || showFileName)
                {
                    StkBulkInformation.Visibility = Visibility.Visible;
                    LblUpdate.Visibility = LblUpdateType.Visibility = showUpdateType ? Visibility.Visible : Visibility.Collapsed;
                    LblFile.Visibility = LblFilePath.Visibility = showFileName ? Visibility.Visible : Visibility.Collapsed;
                    LblUpdateType.Content = App.UpdateType;
                    LblFilePath.Text = App.ExcelFilePath;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ToggleBulkInfromationVisibility", "ATI.Loyalty.OfferImport.UctlHome", ex.Message);
            }
        }

        public void UpdateRunId(bool showRunId = false)
        {
            try
            {
                BatchIdTextBox.Content = showRunId ? Convert.ToString(App.RunId) : "--";
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UpdateRunId", "ATI.Loyalty.OfferImport.UctlHome", ex.Message);
            }
        }

        public void Reset()
        {
            try
            {
                BatchIdTextBox.Content = "--";
                LblUpdateType.Content = string.Empty;
                LblFilePath.Text = string.Empty;
                StcNext.Visibility = StkBulkUpdateTypeSelection.Visibility = StkHeader.Visibility = StkBulkInformation.Visibility = Visibility.Visible;
                StkBulkUpdateTypeSelection.IsHitTestVisible = true;
                App.RunId = 0;
                rdNewBulk_Click(null, null);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Reset", "ATI.Loyalty.OfferImport.UctlHome", ex.Message);
            }
        }

        public void CollapseParent()
        {
            try
            {
                StcNext.Visibility = StkBulkUpdateTypeSelection.Visibility = StkHeader.Visibility = StkBulkInformation.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("CollapseParent", "ATI.Loyalty.OfferImport.UctlHome", ex.Message);
            }
        }
    }
}
