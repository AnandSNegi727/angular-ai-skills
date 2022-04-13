using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GiftPointsRedemptionClient.DAL;

namespace GiftPointsRedemptionClient.Common
{
    /// <summary>
    /// Usercontrol Redirection Helper
    /// </summary>
    public class ControlUtility
    {
       /// <summary>
       /// Usercontrol redirect on base of physical path string
       /// </summary>
       /// <param name="xamlElement"></param>
        public static void Redirect(string xamlElement)
        {
            try
            {
                Window parentWindow = Application.Current.MainWindow;
                Grid contentGrid = parentWindow.FindName("GrdContentPanel") as Grid;
                if (contentGrid != null)
                {
                    if (contentGrid.Children != null)
                    {
                        for (int i = (contentGrid.Children.Count - 1); i >= 0; i--)
                        {
                            contentGrid.Children.RemoveAt(i);
                        }
                    }
                    if (contentGrid.Children != null)
                    {
                        contentGrid.Children.Clear();
                        var usrCntrl = (UserControl)Application.LoadComponent(new Uri(xamlElement, UriKind.RelativeOrAbsolute));
                        contentGrid.Children.Add(usrCntrl);
                    }
                }
                var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.Name == "HistorySidebarWindow");
                if (window != null) window.Height = (ControlConstants.UcHome == xamlElement ? 397 : 632);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Redirect(String)", "GiftPointsRedemptionClient.ControlUtility", ex.Message);
            }
        }
    }
}
