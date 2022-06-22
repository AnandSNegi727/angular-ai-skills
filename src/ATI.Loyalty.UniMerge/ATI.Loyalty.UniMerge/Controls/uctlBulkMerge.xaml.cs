using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using QuickMerge.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.ServiceModel;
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
using Path = System.IO.Path;

namespace QuickMerge.Controls
{
    /// <summary>
    /// Interaction logic for uctlBulkMerge.xaml
    /// </summary>
    public partial class uctlBulkMerge : UserControl
    {
        #region Private Variables
        private IUniMergeWebService _serviceClient = null;
        #endregion

        public uctlBulkMerge()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
        }

        public void WillShow()
        {

        }

        public void WillHide()
        {

        }

        private void DownloadSample_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fileName = Constants.DownloadBulkMergeSampleFile;
                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.FileName = fileName;
                dlg.DefaultExt = ".csv";
                dlg.Filter = $"CSV Files (.csv)|*.{dlg.DefaultExt}";

                Nullable<bool> result = dlg.ShowDialog();
                if (result.Value)
                {
                    dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    string remoteFilename = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "/" + Constants.SampleFileName + "/" + fileName + $".{dlg.DefaultExt}";

                    if (File.Exists(remoteFilename))
                    {
                        using (WebClient client = new WebClient())
                        {
                            client.DownloadFile(remoteFilename, dlg.FileName);
                        }
                    }
                    else
                    {
                        _serviceClient.ErrorLog("DownloadSample_Click", "ATI.Loyalty.UniMerge.BulkMerge", ATI.Loyalty.UniMerge.Resources.Resources.FILENOTAVAILABLEFORDOWNLOAD);
                    }
                }
            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("DownloadSample_Click", "ATI.Loyalty.UniMerge.BulkMerge", ex.ToString());
            }
        }
    }
}
