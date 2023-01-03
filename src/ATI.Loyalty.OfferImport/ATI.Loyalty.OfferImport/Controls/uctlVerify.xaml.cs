using System.Data;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using System.Windows;
using System.Windows.Controls;
using System;
using ATI.Loyalty.OfferImport.Logging;
using ATI.Loyalty.OfferImport.Resources;

namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for UcVerify.xaml - Step 4
    /// </summary>
    public partial class UcVerify : UserControl
    {
        public UcVerify()
        {
            InitializeComponent();
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var element = (UctlHome)BulkUploadUtlity.GetDescendantFromName(App.Current.MainWindow, "HomeControl");
                element.ToggleBulkInfromationVisibility(true, false);
                BulkUploadUtlity.Redirect(this, Constants.UcFileUpload);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ButtonBack_Click", "ATI.Loyalty.OfferImport.UcVerify", ex.Message);
            }
        }

        private void ButtonBeginUpload_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.BatchStartDate = System.DateTime.Now.Date.ToString("M/d/yyyy");

                App.UploadErrorList.Clear();
                if (App.IsNewUpload == false && App.RunId == 0)
                {
                    BulkUploadUtlity.ShowMessage(Resource.SelectBatchId);
                    var element = (UctlHome)BulkUploadUtlity.GetDescendantFromName(App.Current.MainWindow, "HomeControl");
                    element.CboBatchId.Focus();
                    return;
                }
                if (PasswordTextBox.Password == string.Empty)
                {
                    BulkUploadUtlity.ShowMessage(Resource.PasswordRequired);
                    return;
                }
                string groupList;
                var loginSuccess = AuthenticationDAL.AuthorizeUser(App.CurrentUserId, PasswordTextBox.Password, App.CurrentDomain, out groupList);
                if (loginSuccess && App.IsNewUpload)
                    BulkUploadUtlity.Redirect(this, Constants.UcRecordUpload);
                else if (loginSuccess && !App.IsNewUpload)
                    BulkUploadUtlity.Redirect(this, Constants.UcUpdatePlayerData);
                else
                    BulkUploadUtlity.ShowMessage(Constants.InvalidPassword);
                LoggingManager.WriteInfo("Step 4: Password Verified.");

            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ButtonBeginUpload_Click", "ATI.Loyalty.OfferImport.UcVerify", ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (App.IsNewUpload == false && App.RunId == 0)
                {
                    ButtonBack.Visibility = System.Windows.Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UserControl_Loaded", "ATI.Loyalty.OfferImport.UcVerify", ex.Message);
            }
        }
    }
}
