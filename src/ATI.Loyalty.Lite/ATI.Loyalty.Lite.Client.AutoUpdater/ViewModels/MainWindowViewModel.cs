using ATI.Loyalty.Lite.Client.AutoUpdater.BaseClasses;
using ATI.Loyalty.Lite.Client.AutoUpdater.Properties;
using ATI.Loyalty.Lite.Client.AutoUpdater.Services;
using ATI.Loyalty.Lite.Client.AutoUpdater.ATILoyaltyLiteService;
using ATI.Loyalty.Lite.Client.AutoUpdater.ZipHelper;
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Client.AutoUpdater.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        #region Private Constants
        private const string SideCar_Exe_Path = @"..\..\Client\ATI.Loyalty.Lite.Client.exe";
        private const string Workstation_Id = "WorkStationId";
        private const string Current_Version = "CurrentVersion";
        private const string Product_Version = "ProductVersion";
        #endregion

        #region Private Variables
        private string _progressText = string.Empty;
        private long _maxProgress = 0;
        private long _currentProgress = 0;
        private bool _isProgressBarIndeterminate = true;
        private GetCurrentVersionResponse _remoteVersionDetails = null;
        private ATILoyaltyLiteServiceClient _client = null;
        private string _parentFolderPath = null;
        private string _backupFilePath = null;
        private string _downloadFilePath = null;
        private string _clientFolderPath = null;
        private string _oldConfigPath = null; 
        private string _newConfigPath = null; 
        private CancellationToken _token;
        private CancellationTokenSource _tokenSource;
        #endregion

        #region Command Variables
        private RelayCommand _cancelCommand = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class.
        /// </summary>
        public MainWindowViewModel()
        {
            _client = new ATILoyaltyLiteServiceClient();

            CancelCommand.IsEnabled = true;
            _tokenSource = new CancellationTokenSource();
            _token = _tokenSource.Token;
            Task task = new Task(() =>
                {
                    StartClientUpdate();
                }, _token);

            task.ContinueWith(t =>
            {
                if (t.Exception != null)
                {
                    DialogService service = new DialogService();
                    service.OpenDialog(new DialogArgs()
                    {
                        ErrorText = t.Exception.InnerException == null ? t.Exception.Message : t.Exception.InnerException.Message,
                        OldVersion = ConfigurationManager.AppSettings[Current_Version],
                        NewVersion = _remoteVersionDetails == null ? string.Empty : _remoteVersionDetails.SideCarClientVersion
                    });

                    RemoveFiles();
                    StartSideCarClient();
                }
            }, TaskScheduler.FromCurrentSynchronizationContext());

            task.Start();
        }
        #endregion

        #region Properties
        /// <summary>
        /// Gets the current folder path.
        /// </summary>
        /// <value>
        /// The current folder path.
        /// </value>
        public string ParentFolderPath
        {
            get
            {
                if (_parentFolderPath == null)
                {
                    _parentFolderPath = Directory.GetParent(Assembly.GetExecutingAssembly().Location).Parent.FullName;
                }

                return _parentFolderPath;
            }
        }

        /// <summary>
        /// Gets the client folder path.
        /// </summary>
        /// <value>
        /// The client folder path.
        /// </value>
        public string ClientFolderPath
        {
            get
            {
                if (_clientFolderPath == null)
                {
                    _clientFolderPath = Path.Combine(ParentFolderPath, ConfigurationManager.AppSettings["ClientFolderName"]);
                }

                return _clientFolderPath;
            }
        }

        /// <summary>
        /// Gets the old config path.
        /// </summary>
        /// <value>
        /// The old config path.
        /// </value>
        public string OldConfigPath
        {
            get
            {
                if (_oldConfigPath == null)
                {
                    _oldConfigPath = Path.Combine(ClientFolderPath, ConfigurationManager.AppSettings["ClientConfigName"]);
                }

                return _oldConfigPath;
            }
        }

        /// <summary>
        /// Gets the new config path.
        /// </summary>
        /// <value>
        /// The new config path.
        /// </value>
        public string NewConfigPath
        {
            get
            {
                if (_newConfigPath == null)
                {
                    _newConfigPath = Path.Combine(ClientFolderPath, ConfigurationManager.AppSettings["ClientConfigFolderName"], ConfigurationManager.AppSettings["ClientConfigName"]);
                }

                return _newConfigPath;
            }
        }

        /// <summary>
        /// Gets the back up file path.
        /// </summary>
        /// <value>
        /// The back up file path.
        /// </value>
        public string BackUpFilePath
        {
            get
            {
                if (_backupFilePath == null)
                {
                    _backupFilePath = Path.Combine(ParentFolderPath, ConfigurationManager.AppSettings["BackUpFileName"]);
                }

                return _backupFilePath;
            }
        }

        /// <summary>
        /// Gets the download file path.
        /// </summary>
        /// <value>
        /// The download file path.
        /// </value>
        public string DownloadFilePath
        {
            get
            {
                if (_downloadFilePath == null)
                {
                    _downloadFilePath = Path.Combine(ParentFolderPath, ConfigurationManager.AppSettings["DownloadFileName"]);
                }

                return _downloadFilePath;
            }
        }

        /// <summary>
        /// Gets or sets the progress text.
        /// </summary>
        /// <value>
        /// The progress text.
        /// </value>
        public string ProgressText
        {
            get { return _progressText; }
            set
            {
                _progressText = value;
                OnPropertyChanged("ProgressText");
            }
        }

        /// <summary>
        /// Gets or sets the maximum progress.
        /// </summary>
        /// <value>
        /// The maximum progress.
        /// </value>
        public long MaxProgress
        {
            get { return _maxProgress; }
            set
            {
                _maxProgress = value;
                OnPropertyChanged("MaxProgress");
            }
        }

        /// <summary>
        /// Gets or sets the current progress.
        /// </summary>
        /// <value>
        /// The current progress.
        /// </value>
        public long CurrentProgress
        {
            get { return _currentProgress; }
            set
            {
                _currentProgress = value;
                OnPropertyChanged("CurrentProgress");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is progress bar indeterminate.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is progress bar indeterminate; otherwise, <c>false</c>.
        /// </value>
        public bool IsProgressBarIndeterminate
        {
            get { return _isProgressBarIndeterminate; }
            set
            {
                _isProgressBarIndeterminate = value;
                OnPropertyChanged("IsProgressBarIndeterminate");
            }
        }
        #endregion

        #region Commands
        public RelayCommand CancelCommand
        {
            get
            {
                if (_cancelCommand == null)
                {
                    _cancelCommand = new RelayCommand(CancelCommandHandler);
                }

                return _cancelCommand;
            }
        }
        #endregion

        #region Command Handlers
        /// <summary>
        /// Cancels the command handler.
        /// </summary>
        private void CancelCommandHandler()
        {
            _tokenSource.Cancel();

            //Wait a little for the processes to be completed.
            Thread.Sleep(3000);

            RemoveFiles();
            StartSideCarClient();
        }
        #endregion

        #region Private Methods

        /// <summary>
        /// Starts the client update.
        /// </summary>
        private void StartClientUpdate()
        {
            ProgressText = "Connecting Loyalty Lite Service to get the latest version details.";

            _remoteVersionDetails = _client.GetCurrentVersion();

            if (_remoteVersionDetails != null &&
                _remoteVersionDetails.IsAutoUpdateEnabled &&
                !_remoteVersionDetails.SideCarClientVersion.Equals(ConfigurationManager.AppSettings[Current_Version], StringComparison.InvariantCultureIgnoreCase) &&
                !String.IsNullOrWhiteSpace(_remoteVersionDetails.UpdateDownloadURL))
            {
                UpdateSideCarClient();
            }
            else
            {
                StartSideCarClient();
            }
        }

        /// <summary>
        /// Updates the side car client.
        /// </summary>
        private void UpdateSideCarClient()
        {
            ProgressText = "Updating Loyalty Lite Client from Server.";

            KillClientApp();

            CreateBackUp();

            DownloadUpdateFromServer();

            UnzipDownloadedContents();

            SetClientVersion();

            UpdateConfigFile();

            RemoveFiles();

            IsProgressBarIndeterminate = false;
            MaxProgress = 0;
            ProgressText = "Update Completed. Starting Loyalty Lite Client.";

            StartSideCarClient();
        }

        /// <summary>
        /// Sets the client version.
        /// </summary>
        /// <exception cref="System.Exception">SideCar Client Information Audit cannot be saved.</exception>
        private void SetClientVersion()
        {
            if (_token.IsCancellationRequested) return;

            string ipAddress = GetLocalIPAddress();

            SetClientVersionRequest request = new SetClientVersionRequest()
                                                {
                                                    ClientIPAddress = ipAddress,
                                                    ClientVersion = _remoteVersionDetails.SideCarClientVersion,
                                                    ClientWorkstationId = ConfigurationManager.AppSettings[Workstation_Id]
                                                };

            var response = _client.SetClientVersion(request);

            if (response != null && String.IsNullOrWhiteSpace(response.ErrorText))
            {
                var config = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
                config.AppSettings.Settings[Current_Version].Value = _remoteVersionDetails.SideCarClientVersion;
                config.Save();

                Configuration configSideCarApp = ConfigurationManager.OpenExeConfiguration(Path.Combine(Assembly.GetExecutingAssembly().Location, SideCar_Exe_Path));

                configSideCarApp.AppSettings.Settings[Product_Version].Value = _remoteVersionDetails.SideCarClientVersion;
                configSideCarApp.Save(ConfigurationSaveMode.Modified);
            }
            else
            {
                throw new Exception(Resources.Client_Information_Audit_Error_Message);
            }
        }

        /// <summary>
        /// Gets the local ip address.
        /// </summary>
        /// <returns></returns>
        private string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Kills the client application.
        /// </summary>
        /// <exception cref="System.NotImplementedException"></exception>
        private void KillClientApp()
        {
            if (_token.IsCancellationRequested) return;

            bool processKilled = false;
            var processes = Process.GetProcessesByName("ATI.Loyalty.Lite.Client");

            foreach (var process in processes)
            {
                process.Kill();
                processKilled = true;
            }

            if (processKilled)
            {
                //Wait for some time for the resources to be free.
                Thread.Sleep(5000);
            }
        }

        /// <summary>
        /// Removes the files.
        /// </summary>
        private void RemoveFiles()
        {
            if (File.Exists(BackUpFilePath))
            {
                File.Delete(BackUpFilePath);
            }

            if (File.Exists(DownloadFilePath))
            {
                File.Delete(DownloadFilePath);
            }
        }

        /// <summary>
        /// Update Config File.
        /// </summary>
        private void UpdateConfigFile()
        {
            if (File.Exists(NewConfigPath) && File.Exists(OldConfigPath))
            {
                ConfigFileManager config = new ConfigFileManager(NewConfigPath, OldConfigPath);
                config.Save();
            }

            if (File.Exists(NewConfigPath))
            {
                File.Delete(NewConfigPath);
            }
        }

        /// <summary>
        /// Unzips the downloaded contents.
        /// </summary>
        private void UnzipDownloadedContents()
        {
            if (_token.IsCancellationRequested) return;

            ZipFile.UnzipFolder(DownloadFilePath, ClientFolderPath);
        }

        /// <summary>
        /// Downloads the update from server.
        /// </summary>
        private void DownloadUpdateFromServer()
        {
            if (_token.IsCancellationRequested) return;

            Stream stream = null;

            //This controls how many bytes to read at a time
            int bytesToRead = 100;

            // Buffer to read bytes in chunk size specified above
            byte[] buffer = new Byte[bytesToRead];

            // The number of bytes read
            try
            {
                bool isDownloadSizeProvided = false;
                long downloadSize = 0;

                //Try to get the download Size.
                try
                {
                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(_remoteVersionDetails.UpdateDownloadURL);
                    req.Method = "HEAD";
                    HttpWebResponse resp = (HttpWebResponse)(req.GetResponse());
                    downloadSize = resp.ContentLength;
                    isDownloadSizeProvided = true;
                }
                catch
                {
                    isDownloadSizeProvided = false;
                }

                //Create a WebRequest to get the file
                HttpWebRequest fileReq = (HttpWebRequest)HttpWebRequest.Create(_remoteVersionDetails.UpdateDownloadURL);

                //Create a response for this request
                HttpWebResponse fileResp = (HttpWebResponse)fileReq.GetResponse();

                if (fileReq.ContentLength > 0)
                    fileResp.ContentLength = fileReq.ContentLength;

                //Get the Stream returned from the response
                stream = fileResp.GetResponseStream();

                if (isDownloadSizeProvided)
                {
                    MaxProgress = downloadSize;
                    IsProgressBarIndeterminate = false;
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    int read;
                    while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        if (_token.IsCancellationRequested) return;

                        ms.Write(buffer, 0, read);

                        if (isDownloadSizeProvided)
                        {
                            CurrentProgress += buffer.Length;
                        }
                    }

                    File.WriteAllBytes(DownloadFilePath, ms.ToArray());
                }
            }
            finally
            {
                if (stream != null)
                {
                    //Close the input stream
                    stream.Close();
                }
            }
        }

        /// <summary>
        /// Creates the back up.
        /// </summary>
        private void CreateBackUp()
        {
            if (_token.IsCancellationRequested) return;

            if (File.Exists(BackUpFilePath))
            {
                File.Delete(BackUpFilePath);
            }

            ZipFile.ZipFolder(ClientFolderPath, BackUpFilePath);
        }

        /// <summary>
        /// Starts the side car client.
        /// </summary>
        private void StartSideCarClient()
        {
            //Start the Side Car Client.
            Process.Start(Path.Combine(ClientFolderPath, ConfigurationManager.AppSettings["ClientAppExeName"]));

            //Close App Updater.
            Environment.Exit(0);
        }
        #endregion
    }
}
