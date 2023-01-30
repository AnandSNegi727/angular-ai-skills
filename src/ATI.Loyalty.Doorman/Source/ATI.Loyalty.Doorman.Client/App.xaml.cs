using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows;
using ATI.Loyalty.Doorman.Client.Model;

namespace ATI.Loyalty.Doorman.Client
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static bool IsConnectionStringFetched { get; set; }
        public static bool IsClientSecretDecrypted { get; set; }
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            string colorTheme = DoormanConfiguration.ColorTheme;
            if (string.IsNullOrEmpty(colorTheme))
            {
                colorTheme = "#001F5F";
            }
            ResourceDictionary resources = this.Resources;
            try
            {
                resources["BackGroundColor"] = (System.Windows.Media.Brush)(new System.Windows.Media.BrushConverter().ConvertFrom(colorTheme));
            }
            catch
            {
                colorTheme = "#001F5F";
                resources["BackGroundColor"] = (System.Windows.Media.Brush)(new System.Windows.Media.BrushConverter().ConvertFrom(colorTheme));
            }
        }
    }
}
