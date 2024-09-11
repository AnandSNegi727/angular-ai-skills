using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    /// Interaction logic for uctlTransationArchivingPopup.xaml
    /// </summary>
    public partial class uctlTransationArchivingPopup : UserControl
    {
        public uctlTransationArchivingPopup()
        {
            InitializeComponent();
        }
        private ClientManager clientManager = new ClientManager();
        private const string flag = "Transaction Archiving";


        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

            try
            {
                long playerID = ClientManager.AccountDetails.PlayerId;

                var playerFlags = clientManager.GetPlayerFlags(playerID);

                var transactionArchivingFlag = playerFlags.FirstOrDefault(x => x.FlagTypeName.Equals(flag, StringComparison.OrdinalIgnoreCase));

                if (transactionArchivingFlag!=null)
                {
                    DateTimeOffset flagDto = transactionArchivingFlag.UpdatedDate;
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
                    txtArchivingDate.Text = clientDateTime.ToString();
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in UserControl_Loaded -->" + ex.ToString());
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlTransationArchivingPopup CloseButton_Click -->" + ex.ToString());
            }
        }
    }
}
