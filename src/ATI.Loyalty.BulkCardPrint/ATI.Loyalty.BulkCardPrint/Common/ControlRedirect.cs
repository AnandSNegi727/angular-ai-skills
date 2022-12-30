using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using BulkCardPrintCardPrint.DAL;
using System.Windows.Input;
using BulkCardPrintCardPrint.Controls;

namespace BulkCardPrintCardPrint.Common
{
    public class ControlRedirect
    {
        public static void Redirect(DependencyObject dependencyObject, string xamlElement)
        {
            try
            {
                DependencyObject parentGrid = LogicalTreeHelper.GetParent(dependencyObject);
                if (parentGrid is Grid)
                {
                    Grid grdParent = (Grid)parentGrid;

                    System.Diagnostics.Debug.WriteLine("Grid : " + grdParent.Name);

                    if (grdParent.Children != null)
                    {
                        for (int i = (grdParent.Children.Count - 1); i >= 0; i--)
                        {
                            grdParent.Children.RemoveAt(i);
                        }
                    }
                    grdParent.Children.Clear();
                    UserControl usrCntrl = (UserControl)System.Windows.Application.LoadComponent(new System.Uri(xamlElement, System.UriKind.RelativeOrAbsolute));
                    grdParent.Children.Add(usrCntrl);
                    dependencyObject = null;
                }              
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Redirect(DependencyObject,String)", "BulkCardPrintCardPrint.MergeUtlity", ex.Message);
            }
        }

        public static void Redirect(Grid contentGrid, string xamlElement)
        {
            try
            {
                if (contentGrid != null)
                {
                    if (contentGrid.Children != null)
                    {
                        for (int i = (contentGrid.Children.Count - 1); i >= 0; i--)
                        {
                            contentGrid.Children.RemoveAt(i);
                        }
                    }
                    contentGrid.Children.Clear();
                    UserControl usrCntrl = (UserControl)System.Windows.Application.LoadComponent(new System.Uri(xamlElement, System.UriKind.RelativeOrAbsolute));
                    contentGrid.Children.Add(usrCntrl);
                }                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Redirect(String)", "BulkCardPrintCardPrint.MergeUtlity", ex.Message);
            }
        }

        public static void ShowMessage(string Message)
        {
            try
            {
                Window parentWindow = Application.Current.MainWindow;
                Grid contentGrid = parentWindow.FindName("GrdContentPanel") as Grid;
                if (contentGrid != null)
                {
                    uctlMessageBox usrCntrl = (uctlMessageBox)System.Windows.Application.LoadComponent(new System.Uri("Controls/uctlMessageBox.xaml", System.UriKind.RelativeOrAbsolute));
                    usrCntrl.Name = "MsgBoxCtrl";
                    usrCntrl.txtMessage.Text = Message;
                    contentGrid.Children.Add(usrCntrl);
                }
                var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.Name == "HistorySidebarWindow");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Redirect(String)", "BulkCardPrintCardPrint.MergeUtlity", ex.Message);
            }
        }

        public static void HideMessageBox()
        {
            try
            {
                Window parentWindow = Application.Current.MainWindow;
                Grid contentGrid = parentWindow.FindName("GrdContentPanel") as Grid;
                if (contentGrid != null)
                {
                    for (int i = 0; i < contentGrid.Children.Count; i++)
                    {
                        FrameworkElement item = contentGrid.Children[i] as FrameworkElement;
                        if (item.Name == "MsgBoxCtrl")
                        {
                            contentGrid.Children.Remove(item);
                            break;
                        }
                    }
                }
                var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.Name == "HistorySidebarWindow");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Redirect(String)", "BulkCardPrintCardPrint.MergeUtlity", ex.Message);
            }
        }


        public class OverrideMergeCursor : IDisposable
        {

            public OverrideMergeCursor(Cursor changeToCursor)
            {
                Mouse.OverrideCursor = changeToCursor;
            }

            #region IDisposable Members
            public void Dispose()
            {
                Mouse.OverrideCursor = null;
            }
            #endregion
        }
    }
}
