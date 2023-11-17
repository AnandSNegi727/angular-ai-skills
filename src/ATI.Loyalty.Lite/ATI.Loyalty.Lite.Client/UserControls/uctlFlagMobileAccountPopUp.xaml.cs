using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlDeceasedPlayerPopUp.xaml
    /// </summary>
    public partial class uctlFlagMobileAccountPopUp : UserControl
    {
        private ClientManager clientManager = new ClientManager();
        private const string MobileAccountFlag = "MobileAccount";

        public uctlFlagMobileAccountPopUp()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

            try
            {
                long PlayerID = ClientManager.AccountDetails.PlayerId;
                int flagTypeId = 0;

                //DB Call to fetch the Mobile Activation date                
                var flagTypesList = clientManager.GetPlayerStatusFlagsList(PlayerID);
                if (flagTypesList != null && flagTypesList.Count > 0)
                {
                    foreach (var flagType in flagTypesList)
                    {
                        string flagName = flagType.FlagTypeName;
                        if (flagName == MobileAccountFlag)
                        {
                            flagTypeId = Convert.ToInt32(flagType.FlagTypeID);
                            break;
                        }
                    }
                }                
                var data = clientManager.GetPlayerFlagsDetail(PlayerID, flagTypeId, false);
                if (data != null && data.Any() && data.FirstOrDefault().FlagDetail != null && data.FirstOrDefault().FlagDetail.Any() && data.FirstOrDefault().FlagDetail.FirstOrDefault().FlagDetail != null)
                {
                    DateTimeOffset flagDto = data.FirstOrDefault().FlagDetail[0].FlagDetail.AccountDTO;
                    TimeZoneInfo localZone = null;
                    DateTime clientDateTime = DateTime.Now;
                    if (!string.IsNullOrEmpty(TimeZone.CurrentTimeZone.StandardName))
                    {
                        localZone = TimeZoneInfo.FindSystemTimeZoneById(TimeZone.CurrentTimeZone.StandardName);
                    }
                    if (localZone != null)
                    {
                        clientDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(flagDto.UtcDateTime), localZone);
                    }
                    else
                    {
                        clientDateTime = flagDto.UtcDateTime.ToLocalTime();
                    }
                    txtActivationDate.Text = clientDateTime.ToString();
                }                
            }            
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in UserControl_Loaded -->" + ex.Message);
            }
        }
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlagMobileAccountPopUp btnCancel_Click -->" + ex.Message);
            }
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlagMobileAccountPopUp CloseButton_Click -->" + ex.Message);
            }
        }
    }
}
