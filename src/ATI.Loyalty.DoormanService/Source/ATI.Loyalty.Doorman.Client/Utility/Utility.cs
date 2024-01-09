using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;

namespace ATI.Loyalty.Doorman.Client.Utility
{
    internal class Utility
    {
        public static void NavigateTo(ContentControl control)
        {
            var mainWindow = App.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.vbContent.Child = control;
            }
        }
    }
}
