using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using QuickMerge.DAL;
using System.Windows.Input;
using QuickMerge.Controls;
using OasisLoyalty.UniMergeService.Shared.Interfaces;
using System.ServiceModel;

namespace QuickMerge.Common
{
    /// <summary>
    /// 
    /// </summary>
    public class MergeUtlity
    {
        /// <summary>
        /// Redirects the specified dependency object.
        /// </summary>
        /// <param name="dependencyObject">The dependency object.</param>
        /// <param name="xamlElement">The xaml element.</param>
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

                var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.Name == "HistorySidebarWindow");
                if (window != null) window.Height = (Constants.UcHome == xamlElement ? 397 : 632);
            }
            catch (Exception ex)
            {
                GetClientReference().ErrorLog("Redirect(DependencyObject,String)", "QuickMerge.MergeUtlity", ex.ToString());
            }
        }

        /// <summary>
        /// Redirects the specified xaml element.
        /// </summary>
        /// <param name="xamlElement">The xaml element.</param>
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
                    contentGrid.Children.Clear();
                    UserControl usrCntrl = (UserControl)System.Windows.Application.LoadComponent(new System.Uri(xamlElement, System.UriKind.RelativeOrAbsolute));
                    contentGrid.Children.Add(usrCntrl);
                }
                var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.Name == "HistorySidebarWindow");
                if (window != null) window.Height = (Constants.UcHome == xamlElement ? 397 : 632);
            }
            catch (Exception ex)
            {
                GetClientReference().ErrorLog("Redirect(String)", "QuickMerge.MergeUtlity", ex.ToString());
            }
        }

        /// <summary>
        /// Shows the pop up control.
        /// </summary>
        /// <param name="xamlElement">The xaml element.</param>
        public static void ShowPopUpControl(string xamlElement)
        {
            try
            {
                Window parentWindow = Application.Current.MainWindow;
                Grid contentGrid = parentWindow.FindName("GrdContentPanel") as Grid;
                if (contentGrid != null)
                {
                    UserControl usrCntrl = (UserControl)System.Windows.Application.LoadComponent(new System.Uri(xamlElement, System.UriKind.RelativeOrAbsolute));
                    usrCntrl.Name = "PopUpControl";
                    contentGrid.Children.Add(usrCntrl);
                }
            }
            catch (Exception ex)
            {
                GetClientReference().ErrorLog("Redirect(String)", "QuickMerge.MergeUtlity", ex.ToString());
            }
        }

        /// <summary>
        /// Hides the pop up control.
        /// </summary>
        public static void HidePopUpControl()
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
                        if (item.Name.Equals("PopUpControl"))
                        {
                            contentGrid.Children.Remove(item);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                GetClientReference().ErrorLog("Redirect(String)", "QuickMerge.MergeUtlity", ex.ToString());
            }
        }

        /// <summary>
        /// Shows the message.
        /// </summary>
        /// <param name="Message">The message.</param>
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
                GetClientReference().ErrorLog("Redirect(String)", "QuickMerge.MergeUtlity", ex.ToString());
            }
        }

        /// <summary>
        /// Hides the message box.
        /// </summary>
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
                GetClientReference().ErrorLog("Redirect(String)", "QuickMerge.MergeUtlity", ex.ToString());
            }
        }

        /// <summary>
        /// Hides the popup.
        /// </summary>
        /// <param name="ControlName">Name of the control.</param>
        public static void HidePopup(string ControlName)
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
                        if (item.Name == ControlName)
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
                GetClientReference().ErrorLog("HidePopup", "QuickMerge.MergeUtlity", ex.ToString());
            }
        }

        /// <summary>
        /// Gets the client reference.
        /// </summary>
        /// <returns></returns>
        private static IUniMergeWebService GetClientReference()
        {
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            IUniMergeWebService serviceClient = factory.CreateChannel();
            return serviceClient;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <seealso cref="System.IDisposable" />
        public class OverrideMergeCursor : IDisposable
        {
            #region Constructor
            /// <summary>
            /// Initializes a new instance of the <see cref="OverrideMergeCursor" /> class.
            /// </summary>
            /// <param name="changeToCursor">The change to cursor.</param>
            public OverrideMergeCursor(Cursor changeToCursor)
            {
                Mouse.OverrideCursor = changeToCursor;
            }
            #endregion

            #region IDisposable Members
            /// <summary>
            /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
            /// </summary>
            public void Dispose()
            {
                Mouse.OverrideCursor = null;
            }
            #endregion
        }
    }
}
