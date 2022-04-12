using System;
using System.Configuration;
using System.Threading;
using System.Windows;
using BalanceLookupWidget.Logging;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using ATI.Loyalty.Common.Shared.Utilities;

namespace BalanceLookupWidget
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        static IConfigurationBLL _configurationBll = new ConfigurationBLL();
        private static Mutex _mutex = null;

        public static string DecryptedPassword
        {
            get
            {
                string authorzationcode = ConfigurationManager.AppSettings["AuthorizationKey"].ToString();
                var keyConfig = _configurationBll.LoadCachedConfigurationByName(ConfigSectionNames.PIN_ENCRYPTION_KEY);
                if (keyConfig != null && !string.IsNullOrWhiteSpace(keyConfig.ConfigValue1) && !string.IsNullOrWhiteSpace(authorzationcode))
                {
                    authorzationcode = EncryptionUtil.Decrypt(authorzationcode, keyConfig.ConfigValue1);
                }
                else
                {
                    string errorText = $"Oasis Loyalty Integration Gateway authentication failed - Incorrect decryption key in ConfigCode = \"{ConfigSectionNames.PIN_ENCRYPTION_KEY}\" or incorrect encrypted authorization code";
                    LoggingManager.LogEvent(LogLevel.Error, errorText);
                    throw new Exception(errorText);
                }
                return authorzationcode;
            }
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            bool created = false;
            _mutex = new Mutex(true, "BalanceLookupWidget-HA", out created);
            if (!created)
            {
                MessageBox.Show("Another instance is already running.");
                Application.Current.Shutdown();
            }
        }

        void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            LoggingManager.LogEvent(LogLevel.Error, ex);
        }

        //private void App_OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        //{
        //    e.Handled = true;
        //    LoggingManager.LogEvent(LogLevel.Error, e.Exception);
        //}

    }
}
