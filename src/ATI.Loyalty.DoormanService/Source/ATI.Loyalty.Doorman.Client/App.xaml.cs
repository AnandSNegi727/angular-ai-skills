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
        /// <summary>
        /// The doorman
        /// </summary>
        private const string DOORMAN = "Doorman";
        /// <summary>
        /// The successfull
        /// </summary>
        private const string SUCCESSFULL = "Successful";
        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public static string UserName { get; set; }
        /// <summary>
        /// Gets or sets the ip address.
        /// </summary>
        /// <value>
        /// The ip address.
        /// </value>
        public static string IpAddress { get; set; }
        /// <summary>
        /// Gets or sets the user default property identifier.
        /// </summary>
        /// <value>
        /// The user default property identifier.
        /// </value>
        public static long UserDefaultPropertyID { get; set; }

        public static string CorpProp { get; set; }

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
        /// <summary>
        /// Handles the Exit event of the Application control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExitEventArgs"/> instance containing the event data.</param>
        private void Application_Exit(object sender, ExitEventArgs e)
        {
            if (!string.IsNullOrEmpty(App.UserName))
            {
                DoormanConfiguration config = DoormanConfiguration.Instance();
                config.LogUserLogin(App.UserName, DOORMAN, SUCCESSFULL, App.UserDefaultPropertyID, App.IpAddress, true);
                App.UserName = null;
            }
        }
    }
}
