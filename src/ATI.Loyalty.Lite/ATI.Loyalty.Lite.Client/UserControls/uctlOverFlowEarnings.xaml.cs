using System;
using System.Collections;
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
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity;
namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlOverFlowEarnings.xaml
    /// </summary>
    public partial class uctlOverFlowEarnings : UserControl
    {
        bool _canViewEarningDetail = false;
        bool _canViewGameParPercentage = false;
        bool _canViewCalcTheoPct = false;

        string SC_GAMEPARPERCENTAGE = "SC_GAMEPARPERCENTAGE";
        string SC_CALCTHEOPCT = "SC_CALCTHEOPCT";
        string SC_VIEWEARNINGDETAIL = "SC_VIEWEARNINGDETAIL";
        

        public uctlOverFlowEarnings()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(uctlOverFlowEarnings_Loaded);
        }

        void uctlOverFlowEarnings_Loaded(object sender, RoutedEventArgs e)
        {
            if(ClientManager.showAdjustmentDetailsOnly)
            {
                ShowDetail(0, null);
            }
            else
            {
                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWEARNINGDETAIL);
                if (function != null)
                {
                    _canViewEarningDetail = true;
                }

                ADGroupFunctions functionGameParPercentage = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_GAMEPARPERCENTAGE);
                _canViewGameParPercentage = functionGameParPercentage != null;

                ADGroupFunctions functionCalcTheoPctp = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_CALCTHEOPCT);
                _canViewCalcTheoPct = functionCalcTheoPctp != null;

                ShowDetail(ClientManager.oveflowEarningStatus.RatingID,ClientManager.oveflowEarningStatus.TransactionType.ToUpper() == "EARNING" ? ClientManager.oveflowEarningStatus.TransactionInitiator : ClientManager.oveflowEarningStatus.TransactionType);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.showAdjustmentDetailsOnly = false;
                this.Visibility = System.Windows.Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRatingDetail CloseButton_Click -->" + ex.Message);
            }

        }

        public void ShowDetail(long ratingId, string transInitiator)
        {
            try
            {
                var clientmanger = new ClientManager();
                LstRatingDetail.ItemsSource = null;
                #region
                if (ClientManager.oveflowEarningStatus != null)
                {
                    RatingxamGrid.ItemsSource = new List<Ati.Buckets.Models.BO.Earnings.PlayerEarningTransactions>() { ClientManager.oveflowEarningStatus };
                    RatingxamGrid.Visibility = Visibility.Visible;
                    ratingDetailGrid.Visibility = Visibility.Visible;
                    lblMessage.Visibility = Visibility.Collapsed;
                    string colName = "Type";

                    if (transInitiator != null)
                    {
                        if (transInitiator.ToUpper() == "TABLES" || transInitiator.ToUpper() == "MAN.TABLE" || transInitiator.ToUpper() == "TABLE-EDITED" || transInitiator.ToUpper() == "BINGO" || transInitiator.ToUpper() == "KENO" || transInitiator.ToUpper() == "RACE" || transInitiator.ToUpper() == "POKER")
                        {                            
                            LstRatingDetail.ItemsSource = TransformRatingDetail(clientmanger.GetEarningTableRatingsById(ratingId))?.Where(x => !x.ColName.Equals(colName, StringComparison.InvariantCultureIgnoreCase)).ToList();
                            txtComments.Text = _canViewEarningDetail ? ClientManager.oveflowEarningStatus.RuleName : string.Empty;
                        }
                        else if (transInitiator.ToUpper() == "SLOTS" || transInitiator.ToUpper() == "MAN.SLOT" || transInitiator.ToUpper() == "SLOT-EDITED")
                        {
                            LstRatingDetail.ItemsSource = TransformRatingDetail(clientmanger.GetEarningSlotRatingById(ratingId), transInitiator);
                            txtComments.Text = _canViewEarningDetail ? ClientManager.oveflowEarningStatus.RuleName : string.Empty;
                        }
                        else if (transInitiator.ToUpper() == "RETAIL")
                        {
                            var data = clientmanger.GetEarningRetailRatingById(ratingId);
                            LstRatingDetail.ItemsSource = TransformRatingDetail(data);
                            if (data != null & data.Count > 0) txtComments.Text = data[0].Comments.Replace("&#xA;", "\n").Replace("\r", " ");
                        }
                        else if (transInitiator.ToUpper() == "HOTEL")
                        {
                            var data = clientmanger.GetEarningHotelRatingById(ratingId);
                            LstRatingDetail.ItemsSource = TransformRatingDetail(data);
                            txtComments.Text = _canViewEarningDetail ? ClientManager.oveflowEarningStatus.RuleName : string.Empty;
                        }
                        else if (transInitiator.ToUpper() == "PARIMUTUAL")
                        {
                            var data = clientmanger.GetEarningParimutuelRatingById(ratingId);
                            LstRatingDetail.ItemsSource = TransformRatingDetail(data);
                            txtComments.Text = _canViewEarningDetail ? ClientManager.oveflowEarningStatus.RuleName : string.Empty;
                        }
                        else if(transInitiator.ToUpper() == "OTHER")
                        {
                            var data = clientmanger.GetEarningOtherRatingById(ratingId);
                            LstRatingDetail.ItemsSource = TransformRatingDetail(data);
                            txtComments.Text = _canViewEarningDetail ? ClientManager.oveflowEarningStatus.RuleName : string.Empty;
                        }
                        else
                        {
                            LstRatingDetail.ItemsSource = null;
                            ratingDetailGrid.Visibility = Visibility.Collapsed;
                            lblMessage.Visibility = Visibility.Collapsed;
                        }
                    }
                    else
                    {
                        LstRatingDetail.ItemsSource = null;
                        ratingDetailGrid.Visibility = Visibility.Collapsed;
                        lblMessage.Visibility = Visibility.Collapsed;
                    }
                }
                else
                {
                    lblMessage.Content = "No Record Found";
                    LstRatingDetail.ItemsSource = null;
                    RatingxamGrid.Visibility = Visibility.Collapsed;
                    ratingDetailGrid.Visibility = Visibility.Collapsed;
                    lblMessage.Visibility = Visibility.Visible;
                }

                #endregion
                ClientManager.logEvent(LogLevel.INFO, "uctlRatingDetail.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRatingDetail UserControl_Loaded -->" + ex.Message);
            }
        }

        private List<XRatingDetailTransform> TransformRatingDetail(Object itemSource, string transInitiatorType = null)
        {
            var objlist = new List<XRatingDetailTransform>();
            var enumerable = (IEnumerable)itemSource;

            string slotSubGameThemeIdcolName = "SlotSubGameThemeID";
            string mgMDColumnName = "MGMDEnabled";

            foreach (var dsTemplateData in enumerable)
            {
                string mGMDEnabled = string.Empty;
                var properties = dsTemplateData.GetType().GetProperties();
                if (properties.Any(x => x.Name.Equals(mgMDColumnName, StringComparison.InvariantCultureIgnoreCase)))
                {
                    mGMDEnabled = properties.FirstOrDefault(x => x.Name.Equals(mgMDColumnName, StringComparison.InvariantCultureIgnoreCase)).GetValue(dsTemplateData, null).ToString();
                }

                foreach (var col in properties)
                {
                    var value = Convert.ToString(col.GetValue(dsTemplateData, null));
                    if (col.Name.Equals(slotSubGameThemeIdcolName, StringComparison.InvariantCultureIgnoreCase)
                        && (mGMDEnabled.Equals("Y", StringComparison.InvariantCultureIgnoreCase) || String.IsNullOrEmpty(value)))
                    {
                        continue;
                    }
                    if (transInitiatorType != null
                        && transInitiatorType.Equals("Slots", StringComparison.InvariantCultureIgnoreCase)
                        && col.Name.Equals("Type", StringComparison.InvariantCultureIgnoreCase))
                    {
                        continue;
                    }

                    objlist.Add(new XRatingDetailTransform { ColName = col.Name, ColValue = value });
                }
            }

            ModifyRatingDataUsingGroupPermissions(objlist);

            return objlist;
        }

        private void ModifyRatingDataUsingGroupPermissions(List<XRatingDetailTransform> objlist)
        {
            string gameParPercentage = "GameParPercentage";
            string calcTheoPct = "CalcTheoPct";
            string fixedValue = "0.00";          

            foreach (var rating in objlist)
            {
                if ((!_canViewGameParPercentage && !string.IsNullOrWhiteSpace(rating.ColName) && rating.ColName.Equals(gameParPercentage, StringComparison.InvariantCultureIgnoreCase)) || (!_canViewCalcTheoPct && !string.IsNullOrWhiteSpace(rating.ColName) && rating.ColName.Equals(calcTheoPct, StringComparison.InvariantCultureIgnoreCase)))
                {
                    rating.ColValue = fixedValue;
                }
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlRatingDetail.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRatingDetail UserControl_Unloaded -->" + ex.Message);
            }

        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Collapsed;
        }
    }
}
