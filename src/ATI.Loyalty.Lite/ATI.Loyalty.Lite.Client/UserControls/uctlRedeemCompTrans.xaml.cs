using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System.ComponentModel;
using ATI.Loyalty.Lite.Printing;
using System.Data;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlRedeemCompTrans.xaml
    /// </summary>
    public partial class uctlRedeemCompTrans : UserControl
    {
        ClientManager clientManager = new ClientManager();
        private decimal compValue;
        string compItem;
        string compStatus;
        public uctlRedeemCompTrans()
        {
            InitializeComponent();
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemCompTrans CloseButton_Click -->" + ex.Message);
            }
        }

        private void lbRedeemOffer_MouseLeftButtonUp(object sender, RoutedEventArgs e)
        {
            try
            {
                ChoiceCompTransactions comp = ClientManager.Comps;
                string amtToRedeem = RedeemValueTextBox.Text;
                amtToRedeem = amtToRedeem.Replace("$", "");
                if (!ClientManager.IsTextNumeric(amtToRedeem) && compValue < Convert.ToDecimal(amtToRedeem))
                {
                    RedeemValueTextBox.Background = Brushes.Blue;
                    RedeemValueTextBox.Foreground = Brushes.White;
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabelforHeader.Text = string.Format("Amount to Redeem needs to meet the following criteria:");
                    OverrideConfirmTextLabel.Text = string.Format("1. Must be a value between 0 and {0} {1}", compValue, "\n2. May use no more than two digits after the decimal point,e.g.$0.00");
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                    return;
                }

                if (!ClientManager.IsTextNumeric(amtToRedeem) && compValue > 0)
                {
                    RedeemValueTextBox.Background = Brushes.Blue;
                    RedeemValueTextBox.Foreground = Brushes.White;
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabelforHeader.Text = string.Format("Amount to Redeem needs to meet the following criteria:");
                    OverrideConfirmTextLabel.Text = string.Format("May use no more than two digits after the decimal point,e.g.$0.00");
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                    return;
                }

                if (compValue < Convert.ToDecimal(amtToRedeem))
                {
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabelforHeader.Text = string.Format("Amount to Redeem needs to meet the following criteria:");
                    OverrideConfirmTextLabel.Text = string.Format("Must be a value between 0 and {0}", compValue);
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                    return;
                }

                if (compValue == 0 && Convert.ToDecimal(amtToRedeem) > 0)
                {
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabelforHeader.Text = string.Format("Amount to Redeem needs to meet the following criteria:");
                    OverrideConfirmTextLabel.Text = string.Format("Must be a value between 0 and {0}", compValue);
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                    return;
                }

                if (Convert.ToDecimal(amtToRedeem) < 0)
                {
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabelforHeader.Text = string.Format("Amount to Redeem needs to meet the following criteria:");
                    OverrideConfirmTextLabel.Text = string.Format("Must be a value between 0 and {0}", compValue);
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                    return;
                }

                if (comp.CompStatus == "ISSUE")
                    compStatus = "REDEEM";

                bool result = clientManager.RedeemComp(Convert.ToInt64(comp.CompDetailId), Convert.ToDecimal(amtToRedeem), Convert.ToDecimal(amtToRedeem),
                      ClientManager.LogedInUser, compStatus, ClientManager.PropertyID);

                if (result)
                {
                    RedeemPanel.Visibility = Visibility.Hidden;
                    OverrideConfirmTextLabel.Text = string.Format("Comp {0} has been redeemed for ${1} for account {2}", compItem, amtToRedeem, ClientManager.objPlayerSearch.UniversalPlayerId);
                    OverrideConfirmPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    MessageBox.Show("Something went wrong when redeeming comp.");
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemCompTrans lbRedeemOffer_MouseLeftButtonUp -->" + ex.Message);
            }
        }


        private void lbCancel_MouseLeftButtonUp(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemCompTrans CloseButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlRedeemCompTrans.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemCompTrans UserControl_Unloaded -->" + ex.Message);
            }
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }

            if (this.Visibility != Visibility.Visible)
                return;
            RedeemPanel.Visibility = Visibility.Visible;
            ChoiceCompTransactions Comp = ClientManager.Comps;
            DataSet dsCompIssueDetails = GetCompDetails(Comp.CompDetailId);
            if (dsCompIssueDetails.Tables.Count > 0 && dsCompIssueDetails.Tables[0].Rows.Count > 0)
            {
                compItem = string.IsNullOrEmpty(dsCompIssueDetails.Tables[0].Rows[0]["CompItem"].ToString()) ? string.Empty : dsCompIssueDetails.Tables[0].Rows[0]["CompItem"].ToString();
            }
            compValue = Decimal.Round(Comp.CompAmount, 2);
            RedeemTextLabel.Text = string.Format("Click Redeem to redeem {0} for {1} or Cancel to return to the previous screen.", compItem, ClientManager.objPlayerSearch.UniversalPlayerId);
            OfferValueTextBox.Text = "$" + Decimal.Round(compValue, 2).ToString();
            RedeemValueTextBox.Text = "$" + Decimal.Round(compValue, 2).ToString();
            RedeemValueTextBox.IsEnabled = compValue == 0 ? false : true; 
            ClientManager.logEvent(LogLevel.INFO, "uctlRedeemCompTrans.xaml loaded.");
        }

        private DataSet GetCompDetails(long compDetailId)
        {
            DataSet ds = new DataSet();

            ds = clientManager.GetCompDetailsById(compDetailId);

            return ds;
        }

        private void DecimalOnly(System.Object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = IsTextDecimal(e.Text, sender);
        }

        private static bool IsTextDecimal(string decInput, Object e)
        {
            bool firstmatch;
            decimal decValue;
            bool result = false;
            firstmatch = decimal.TryParse(decInput, out decValue);
            if (firstmatch)
            {
                result = false;
            }
            else
            {
                if (decInput.EndsWith("."))
                {
                    if (((System.Windows.Controls.TextBox)(e)).Text.Contains("."))
                        result = true;
                    else
                        result = false;
                }
                else
                {
                    result = true;
                }
            }
            return result;
        }
    }
}
