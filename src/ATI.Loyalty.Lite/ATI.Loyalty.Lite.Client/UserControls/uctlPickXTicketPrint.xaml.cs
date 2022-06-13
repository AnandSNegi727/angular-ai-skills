using System;
using System.Collections.Generic;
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
using System.ComponentModel;
using ATI.Loyalty.Lite.Entity;
using System.Threading;
using System.Windows.Threading;
using System.Reflection;
using ATI.Loyalty.Lite.Printing;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPickXTicketPrint.xaml
    /// </summary>
    public partial class uctlPickXTicketPrint : UserControl
    {
        DispatcherTimer activityThrobberTimer = null;

        ClientManager clientManager = null;

        public uctlPickXTicketPrint()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!DesignerProperties.GetIsInDesignMode(this))
                {
                    clientManager = new ClientManager();

                    ClientManager.logEvent(LogLevel.INFO, "uctlPickXTicketPrint.xaml loaded.");
                }
            }
            catch (Exception ex)
            {
                if (!DesignerProperties.GetIsInDesignMode(this))
                {
                    ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPickXTicketPrint UserControl_Loaded -->" + ex.Message);
                }
            }

        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPickXTicketPrint CloseButton_Click -->" + ex.Message);
            }
        }

        public void Reset()
        {
            PrintTextBlock.Text = "";
            MessageTextBlock.Text = "";
            CancelButton.Visibility = Visibility.Hidden;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Reset();
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPickXTicketPrint CancelButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (this.Visibility == Visibility.Visible)
                {
                    Reset();
                }
                else
                {
                    StopActivityThrobber();
                }
                
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPickXTicketPrint UserControl_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!DesignerProperties.GetIsInDesignMode(this))
                {
                    ClientManager.logEvent(LogLevel.INFO, "uctlPickXTicketPrint.xaml unloaded.");
                }
            }
            catch (Exception ex)
            {
                if (!DesignerProperties.GetIsInDesignMode(this))
                {
                    ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPickXTicketPrint UserControl_Unloaded -->" + ex.Message);
                }
            }
        }

        public void StartPrint(long startIndex, long endIndex, bool adjustment = false)
        {
            long entryCount = endIndex - startIndex + 1;
            PrintTextBlock.Text = String.Format("Printing 1 of {0} Entries", entryCount);
            StartActivityThrobber();

            //Get User
            string cookie =
                        Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                        string[] split = cookie.Split(new Char[] { ';' });

            Thread thread = new Thread(() =>
            {
                //TODO: Loop through printing the tickets.
                // - If an error occurs show an error message and reveal the cancel button.                
                // - Actually print

                
                //CORALARY - Adjust Awarded needs to print
                //         - Reprint progression
                try
                {
                    //Retrive Print Template
                    string templateXml = clientManager.GetPickXEntryPrintTemplate(ClientManager.CurrentSelectedPromotionId);
                    if (String.IsNullOrWhiteSpace(templateXml))
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            StopActivityThrobber();
                            CancelButton.Visibility = Visibility.Visible;
                            MessageTextBlock.Text = "Print Template Missing";
                        }));

                        return;
                    }

                    //Retrieve Printer
                    string printerName = clientManager.GetOfferPrinterName();
                    if (String.IsNullOrWhiteSpace(printerName))
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            StopActivityThrobber();
                            CancelButton.Visibility = Visibility.Visible;
                            MessageTextBlock.Text = "Could Not Retrieve Printer Name";
                        }));

                        return;
                    }

                    //Do an Initial Parse of Print Template to validate
                    PrintTemplate printTemplate = ParsePrintTemplate(templateXml, 0, false);
                    if (printTemplate == null)
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            StopActivityThrobber();
                            CancelButton.Visibility = Visibility.Visible;
                            MessageTextBlock.Text = "Invalid Print Template";
                        }));

                        return;
                    }

                    //Record Print
                    clientManager.RecordPrintedPickXEntries(ClientManager.AccountDetails.PlayerId, ClientManager.CurrentSelectedPromotionId, (int)entryCount, adjustment ? "A" : "O", split[0].ToString());

                    for (long i = 0; i < entryCount; i++)
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                            {
                                string statusText = String.Format("Printing {0} of {1} Entries", i + 1, entryCount);
                                PrintTextBlock.Text = statusText;
                            }));

                        printTemplate = ParsePrintTemplate(templateXml, startIndex + i, adjustment);
                        using (KITXPrinter prn = new KITXPrinter(printerName))
                        {
                            prn.Template = printTemplate;
                            prn.Print();
                        }
                    }

                    this.Dispatcher.Invoke(new Action(() =>
                        {
                            this.Visibility = Visibility.Hidden;
                        }));
                }
                catch (Exception)
                {
                    ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPickXTicketPrint Print");
                    this.Dispatcher.Invoke(new Action(() =>
                        {
                            StopActivityThrobber();
                            CancelButton.Visibility = Visibility.Visible;
                            MessageTextBlock.Text = "Error Encountered While Printing";
                        }));
                }
                finally
                {
                    this.Dispatcher.Invoke(new Action(() =>
                        {
                            StopActivityThrobber();
                        }));
                }
            });

            thread.Start();
                
        }

        PrintTemplate ParsePrintTemplate(string templateXml, long ticketNo, bool adjustment)
        {
            PrintTemplate prnTemplete = null;

            try
            {
                prnTemplete = TemplateParser.Parse(templateXml);

                string name = ClientManager.objPlayerSearch.FirstName + " " + (string.IsNullOrEmpty(ClientManager.objPlayerSearch.MiddleName) ? "" : ClientManager.objPlayerSearch.MiddleName + " ") + ClientManager.objPlayerSearch.LastName;
                string firstName = ClientManager.objPlayerSearch.FirstName;
                string lastName = ClientManager.objPlayerSearch.LastName;
                string promoName = ClientManager.CurrentSelectedPromotionName;
                string account = ClientManager.objPlayerSearch.UniversalPlayerId;
                string ticketIndex = ticketNo.ToString();
                string date = DateTime.Now.ToString();
                string printType = adjustment ? "Adjustment": "Original";

                foreach (PrintData pd in prnTemplete.PrintData)
                {
                    if (pd.ContentType == ContentType.Database)
                    {
                        if (string.Compare("Name", pd.DataItem, true) == 0)
                        {
                            pd.Text = "Name: " + name.ToUpper();
                        }
                        if (string.Compare("FirstName", pd.DataItem, true) == 0)
                        {
                            pd.Text = "First Name: " + firstName.ToUpper();
                        }
                        if (string.Compare("LastName", pd.DataItem, true) == 0)
                        {
                            pd.Text = "Last Name: " + lastName.ToUpper();
                        }
                        if (string.Compare("PromotionName", pd.DataItem, true) == 0)
                        {
                            pd.Text = "Promotion: " + promoName;
                        }
                        if (string.Compare("Account", pd.DataItem, true) == 0)
                        {
                            pd.Text = "Account: " + account;
                        }
                        if (string.Compare("TicketNumber", pd.DataItem, true) == 0)
                        {
                            pd.Text = "Ticket #: " + ticketIndex;
                        }
                        if (string.Compare("Date", pd.DataItem, true) == 0)
                        {
                            pd.Text = "Date: " + date;
                        }
                        if (string.Compare("PrintType", pd.DataItem, true) == 0)
                        {
                            pd.Text = "(" + printType + ")";
                        }
                    }
                }
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRedeemOffer ParsePrintTemplate");
            }

            return prnTemplete;
        }

        int activityThrobberStep = 0;
        private void StartActivityThrobber()
        {
            if (activityThrobberTimer == null)
            {
                activityThrobberStep = 0;
                activityThrobberTimer = new DispatcherTimer();
                activityThrobberTimer.Tick += new EventHandler(activityThrobberTimer_Tick);
                activityThrobberTimer.Interval = new TimeSpan(0, 0, 1); //1 Second
                activityThrobberTimer.Start();
            }
        }

        private void StopActivityThrobber()
        {
            if (activityThrobberTimer != null)
            {
                activityThrobberTimer.Stop();
                activityThrobberTimer.IsEnabled = false;
                activityThrobberTimer.Tick -= new EventHandler(activityThrobberTimer_Tick);
                activityThrobberTimer = null;
            }
        }

        void activityThrobberTimer_Tick(object sender, EventArgs e)
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                activityThrobberStep += 1;
                if (activityThrobberStep == 7)
                {
                    activityThrobberStep = 1;
                }

                string throbberStr = ".";
                for (int i = 0; i < activityThrobberStep; i++)
                {
                    throbberStr += " .";
                }

                MessageTextBlock.Text = throbberStr;
            }));
        }
    }
}
