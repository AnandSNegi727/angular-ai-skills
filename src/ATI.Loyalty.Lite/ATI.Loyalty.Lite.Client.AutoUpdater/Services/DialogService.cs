using ATI.Loyalty.Lite.Client.AutoUpdater.ViewModels;
using ATI.Loyalty.Lite.Client.AutoUpdater.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Client.AutoUpdater.Services
{
    public class DialogService
    {
        #region Private Methods
        private ErrorWindow _window = null; 
        #endregion

        #region Public Methods
        /// <summary>
        /// Closes the dialog.
        /// </summary>
        public void CloseDialog()
        {
            if (_window != null)
            {
                _window.Close();
            }
        }

        /// <summary>
        /// Opens the dialog.
        /// </summary>
        /// <param name="args">The arguments.</param>
        public void OpenDialog(DialogArgs args)
        {
            ErrorWindowViewModel viewModel = new ErrorWindowViewModel(args.NewVersion, args.OldVersion, args.ErrorText) { Service = this };
            _window = new ErrorWindow() { DataContext = viewModel };
            _window.ShowDialog();
        } 
        #endregion
    }
}
