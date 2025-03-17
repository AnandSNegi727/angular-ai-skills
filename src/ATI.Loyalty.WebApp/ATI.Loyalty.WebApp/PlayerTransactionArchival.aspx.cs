using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.DBO;
using ATI.Loyalty.WebApp.Entity;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;


namespace ATI.Loyalty.WebApp
{
    public partial class PlayerTransactionArchival : BasePage
    {
        SessionInfo _objSessionInfo;
        GroupPermissionInfo _objGroupPermission = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            lblUpdateMessage.Text = string.Empty;

            if (this.ValidatePageOnInitialization("TRANSACTIONARCHIVECONFIGURATION", "Player Transaction Archival", ref _objSessionInfo, ref _objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    PopulateData();
                }
            }
        }

        private void PopulateData()
        {
            string loyaltyDBConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            var systemSettingDal = new SystemSettingsDal(loyaltyDBConnectionString);
            var archivalSetting = systemSettingDal.GetSystemSettings("TransactionArchivingRule");
            var validationJson = archivalSetting?.ValidationJson;
            TransactionArchivalValidationJson archivalSettingJson = JsonConvert.DeserializeObject<TransactionArchivalValidationJson>(validationJson);

            txtTransactionExceeding.Text = archivalSettingJson.InactivityPeriod.ToString();
            ddlTimeUnits.SelectedIndex = string.Equals(archivalSettingJson.TimePeriodName, "Month", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
            txtStarttime.Text = archivalSettingJson.ExcludedStartTime;
            txtEndtime.Text = archivalSettingJson.ExcludedEndTime;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lblUpdateMessage.Text = string.Empty;

            PopulateData();
        }

        protected  void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                lblUpdateMessage.Text = string.Empty;
                lblUpdateMessage.ForeColor = System.Drawing.Color.Red;

                if (txtTransactionExceeding.Text.IsNullOrEmpty() || Convert.ToInt16(txtTransactionExceeding.Text) == 0)
                {
                    lblUpdateMessage.Text = "Archiving transaction exceeding should be greater than 0";

                }
                else if (txtStarttime.Text.IsNullOrEmpty())
                {
                    lblUpdateMessage.Text = "Please provide a valid Excluded start time";


                }
                else if (txtEndtime.Text.IsNullOrEmpty())
                {
                    lblUpdateMessage.Text = "Please provide a valid Excluded end time";
                }

                else if (txtStarttime.Text != txtEndtime.Text)
                {
                    int userId = Convert.ToInt32(Session["LoginUserId"]);

                    string loyaltyDBConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                    var systemSettingDal = new SystemSettingsDal(loyaltyDBConnectionString, true);
                    var archivalSetting = systemSettingDal.GetSystemSettings("TransactionArchivingRule");

                    var validationJson = archivalSetting?.ValidationJson;
                    TransactionArchivalValidationJson archivalSettingJson = JsonConvert.DeserializeObject<TransactionArchivalValidationJson>(validationJson);

                    DateTime currentDate = DateTime.Now;
                    int numberOfDays = 0;
                    int selectedTime = Convert.ToInt32(txtTransactionExceeding.Text);

                    // Calculate the number of days between the two dates
                    if (ddlTimeUnits.SelectedIndex == 0)
                    {
                        DateTime prevDate = currentDate.AddMonths(0 - selectedTime);
                        numberOfDays = (currentDate - prevDate).Days;
                    }
                    else if (ddlTimeUnits.SelectedIndex == 1)
                    {
                        DateTime prevDate = currentDate.AddYears(0 - selectedTime);
                        numberOfDays = (currentDate - prevDate).Days;
                    }

                    archivalSettingJson.TransactionalArchivalDays = numberOfDays;
                    archivalSettingJson.InactivityPeriod = Convert.ToInt16(txtTransactionExceeding.Text);
                    archivalSettingJson.TimePeriodName = ddlTimeUnits.SelectedIndex == 0 ? "Month" : "Year";
                    archivalSettingJson.ExcludedStartTime = Convert.ToDateTime(txtStarttime.Text).TimeOfDay.ToString();
                    archivalSettingJson.ExcludedEndTime = Convert.ToDateTime(txtEndtime.Text).TimeOfDay.ToString();


                    archivalSetting.ValidationJson = JsonConvert.SerializeObject(archivalSettingJson);

                    IList<SystemSettings> settings = new List<SystemSettings>() { archivalSetting };

                    SystemSettingRepository repo = new SystemSettingRepository(ContainerUnity.Resolve<IRepositoryHelper>());
                    Task.Run(() => repo.UpdateSettingsValueAsync(settings, "updated TransactionArchivingRule.", userId)).GetAwaiter().GetResult();


                    var systemsetting = new SystemSettingsDal(loyaltyDBConnectionString, true); // calling it invalidate the cache after update 

                    if (systemsetting == null)
                    {
                        throw new ArgumentException($"{nameof(systemsetting)} is corrupted");
                    }

                    lblUpdateMessage.Text = "Player transaction archival configuration saved successfully";
                    lblUpdateMessage.ForeColor = System.Drawing.Color.Green;
                }
                else

                {
                    lblUpdateMessage.Text = "Excluded Start and End time can not be same";

                }
            }
            catch (Exception ex)
            {
                lblUpdateMessage.Text = "Error, please see logs for more details";

                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

    }
}