using System;
using System.Windows.Input;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using Prism.Commands;
using Prism.Mvvm;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    /// <summary>
    /// PointTransactionDetailVM
    /// </summary>
    /// <seealso cref="Prism.Mvvm.BindableBase" />
    public class PointTransactionDetailVM : BindableBase
    {
        #region Private Variables
        private bool _viewVisible;
        private PointTransactionDetail _transactionDetailData;
        private DelegateCommand _unloadViewCommand;
        private DelegateCommand _closeViewCommand;
        private IPointTransactionDetailView myView;
        private Action<LogLevel, string, string, string, int> _logAction;

        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="PointTransactionDetailVM"/> class.
        /// </summary>
        /// <param name="view">The view.</param>
        /// <param name="unloadCommand">The unload command.</param>
        /// <param name="closeViewCommand">The close view command.</param>
        /// <param name="logAction">The log action.</param>
        public PointTransactionDetailVM(IPointTransactionDetailView view, ICommand unloadCommand, ICommand closeViewCommand, Action<LogLevel, string, string, string, int> logAction)
        {
            this.UnloadViewCommand = unloadCommand as DelegateCommand ?? new DelegateCommand(this.ActOnUnloadView);
            this.CloseViewCommand = closeViewCommand as DelegateCommand ?? new DelegateCommand(this.ActOnCloseView);
            this.MyView = view;
            this.MyView.DataContext = this;
            _logAction = logAction;
        }

        /// <summary>
        /// Acts the on close view.
        /// </summary>
        private void ActOnCloseView()
        {
            this.ViewVisible = false;
        }

        /// <summary>
        /// Acts the on unload view.
        /// </summary>
        private void ActOnUnloadView()
        {
            try
            {
                TraceInfo traceInfo = LoggingManager.GetTraceInfo(0);
                _logAction(LogLevel.INFO, "uctlPointTransactionDetail.xaml unloaded.", traceInfo.MethodInfo.Name, traceInfo.FileFullName, traceInfo.FileLineNumber);
            }
            catch (Exception ex)
            {
                TraceInfo traceInfo = LoggingManager.GetTraceInfo(0);
                _logAction(LogLevel.ERROR, $"Error in  uctlPointTransactionDetail UserControl_Unloaded --> \n{ex.ToString()}", traceInfo.MethodInfo.Name, traceInfo.FileFullName, traceInfo.FileLineNumber);
            }
        }


        #region Public Properties
        /// <summary>
        /// Gets the close view command.
        /// </summary>
        /// <value>
        /// The close view command.
        /// </value>
        public DelegateCommand CloseViewCommand
        {
            get { return this._closeViewCommand; }
            private set { this.SetProperty<DelegateCommand>(ref this._closeViewCommand, value); }
        }

        /// <summary>
        /// Gets the unload view command.
        /// </summary>
        /// <value>
        /// The unload view command.
        /// </value>
        public DelegateCommand UnloadViewCommand
        {
            get { return this._unloadViewCommand; }
            private set { this.SetProperty<DelegateCommand>(ref this._unloadViewCommand, value); }
        }

        /// <summary>
        /// Gets or sets the transaction detail data.
        /// </summary>
        /// <value>
        /// The transaction detail data.
        /// </value>
        public PointTransactionDetail TransactionDetailData
        {
            get { return this._transactionDetailData; }
            set { this.SetProperty<PointTransactionDetail>(ref this._transactionDetailData, value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether [view visible].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [view visible]; otherwise, <c>false</c>.
        /// </value>
        public bool ViewVisible
        {
            get { return this._viewVisible; }
            set { this.SetProperty<bool>(ref this._viewVisible, value); }
        }

        /// <summary>
        /// Gets my view.
        /// </summary>
        /// <value>
        /// My view.
        /// </value>
        public IPointTransactionDetailView MyView
        {
            get { return this.myView; }
            private set { this.SetProperty<IPointTransactionDetailView>(ref this.myView, value); }
        }
        #endregion

    }
}
