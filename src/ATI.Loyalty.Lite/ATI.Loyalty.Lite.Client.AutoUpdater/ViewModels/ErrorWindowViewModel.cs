using ATI.Loyalty.Lite.Client.AutoUpdater.BaseClasses;
using ATI.Loyalty.Lite.Client.AutoUpdater.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Client.AutoUpdater.ViewModels
{
    public class ErrorWindowViewModel : ViewModelBase
    {
        #region Private Variables
        private string _newVersion = null;
        private string _oldVersion = null;
        private string _errorMessage = null;
        private RelayCommand _closeCommand = null;
        #endregion

        #region Properties
        /// <summary>
        /// Gets or sets the new version.
        /// </summary>
        /// <value>
        /// The new version.
        /// </value>
        public string NewVersion
        {
            get { return _newVersion; }
            set
            {
                _newVersion = value;
                OnPropertyChanged("NewVersion");
            }
        }

        /// <summary>
        /// Gets or sets the old version.
        /// </summary>
        /// <value>
        /// The old version.
        /// </value>
        public string OldVersion
        {
            get { return _oldVersion; }
            set
            {
                _oldVersion = value;
                OnPropertyChanged("OldVersion");
            }
        }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>
        /// The error message.
        /// </value>
        public string ErrorText
        {
            get { return _errorMessage; }
            set
            {
                _errorMessage = value;
                OnPropertyChanged("ErrorText");
            }
        }

        /// <summary>
        /// Gets or sets the service.
        /// </summary>
        /// <value>
        /// The service.
        /// </value>
        public DialogService Service { get; set; }
        #endregion

        #region Commands
        /// <summary>
        /// Gets the close command.
        /// </summary>
        /// <value>
        /// The close command.
        /// </value>
        public RelayCommand CloseCommand
        {
            get
            {
                if (_closeCommand == null)
                {
                    _closeCommand = new RelayCommand(CloseCommandHandler);
                }
                return _closeCommand;
            }
        }
        #endregion

        #region CommandHandlers
        /// <summary>
        /// Closes the command handler.
        /// </summary>
        private void CloseCommandHandler()
        {
            Service.CloseDialog();
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorWindowViewModel"/> class.
        /// </summary>
        /// <param name="newVersion">The new version.</param>
        /// <param name="oldVersion">The old version.</param>
        /// <param name="errorMessage">The error message.</param>
        public ErrorWindowViewModel(string newVersion, string oldVersion, string errorMessage)
        {
            NewVersion = newVersion;
            OldVersion = oldVersion;
            ErrorText = errorMessage;
            CloseCommand.IsEnabled = true;
        }
        #endregion
    }
}
