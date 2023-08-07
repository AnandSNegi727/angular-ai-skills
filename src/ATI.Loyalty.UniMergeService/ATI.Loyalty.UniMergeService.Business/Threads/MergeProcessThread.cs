using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Entities;
using ATI.Loyalty.Shared.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.Business.Threads
{
    /// <summary>
    /// Process Thread Class.
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.IProcessThread" />
    public class MergeProcessThread : IProcessThread
    {
        #region Private Members
        private bool _active = false;
        private Task _task = null;
        private int _playerMod = 0;
        private ServiceConfig _config = null;
        private CancellationToken _token;
        private ILogger _logger = null;
        private CancellationTokenSource _tokenSource;
        private ITransactionSource _transactionSource = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeProcessThread"/> class.
        /// </summary>
        /// <param name="playerMod">The player mod.</param>
        /// <param name="config">The configuration.</param>
        public MergeProcessThread(int playerMod, ServiceConfig config)
        {
            _config = config;
            _playerMod = playerMod;
            _logger = UnityContainer.Unity.Resolve<ILogger>();
            _transactionSource = UnityContainer.Unity.Resolve<ITransactionSource>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MergeProcessThread"/> class.
        /// </summary>
        /// <param name="playerMod">The player mod.</param>
        /// <param name="config">The configuration.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="trnSource">The TRN source.</param>
        public MergeProcessThread(int playerMod, ServiceConfig config, ILogger logger, ITransactionSource trnSource)
        {
            _config = config;
            _playerMod = playerMod;
            _logger = logger;
            _transactionSource = trnSource;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Gets a value indicating whether this instance is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is active; otherwise, <c>false</c>.
        /// </value>
        public bool IsActive
        {
            get
            {
                return _active;
            }
        }

        /// <summary>
        /// Pauses this instance.
        /// </summary>
        public void Pause()
        {
            _active = false;
        }

        /// <summary>
        /// Starts this instance.
        /// </summary>
        public void Start()
        {
            if (!_active)
            {
                _tokenSource = new CancellationTokenSource();
                _token = _tokenSource.Token;

                _task = new Task(() => ProcessTransactions(), _token);
                _task.Start();

                _active = true;
            }
        }

        /// <summary>
        /// Stops this instance.
        /// </summary>
        public void Stop()
        {
            _logger.Info("Service Stop Command Received.");

            _active = false;
            _tokenSource.Cancel();
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Processes the transactions.
        /// </summary>
        private void ProcessTransactions()
        {
            if (_config.ItemCount == 0)
            {
                _logger.Error("Incorrect Config, ItemCount is Zero. Exiting the Thread.");
                return;
            }

            do
            {
                try
                {
                    var list = _transactionSource.GetActiveTransactions(_playerMod, _config.ItemCount);

                    foreach (var item in list)
                    {
                        if (_token.IsCancellationRequested)
                        {
                            _logger.Info("Cancellation Token Received.");
                            return;
                        }

                        try
                        {
                            item.SetInProcess();

                            if (item.Process())
                            {
                                item.SetCompleted();
                            }
                            else
                            {
                                item.SetError();
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.Error($"Transaction Id : {item.Id}.Failed to process transaction: {ex.ToString()}");
                            item.SetError();
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error("Failed to retrieve transactions: " + ex.ToString());
                }

                System.Threading.Thread.Sleep(_config.Delay);
            } while (_active);
        }
        #endregion
    }
}
