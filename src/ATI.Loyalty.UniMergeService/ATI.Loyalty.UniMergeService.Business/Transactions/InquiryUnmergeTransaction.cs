using ATI.Loyalty.Common.Prometheus;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.Business.Transactions
{
    public class InquiryUnmergeTransaction : ITransaction
    {
        #region Private constants 
        private const string MERGE_INQUIRY_NOT_VALID = "Merge Enquiry Transaction Detail is not valid.";
        private const string PROPERTY_ID = "PropertyId";
        private const string PROPERTY_NAME = "PropertyName";
        private const string ISNONCASINO = "IsNonCasino";
        #endregion

        #region Private Variables
        private MergeTransactionDetail _data;
        private ITransactionStatusUpdater _transactionUpdater;
        private IUniMergeServiceDAL _uniMergeServiceDAL = null;
        private ILogger _logger = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeInquiryTransaction"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public InquiryUnmergeTransaction(MergeTransactionDetail data)
        {
            _data = data;
            _transactionUpdater = UnityContainer.Unity.Resolve<ITransactionStatusUpdater>();
            _uniMergeServiceDAL = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
            _logger = UnityContainer.Unity.Resolve<ILogger>();
        }
        #endregion

        #region Properties
        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id
        {
            get
            {
                if (_data != null)
                {
                    return _data.MergeActionId;
                }

                return 0;
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Processes this instance.
        /// </summary>
        /// <returns></returns>
        public bool Process()
        {
            //start timer here to get execution time. 
            Stopwatch timer = new Stopwatch();
            timer.Start();

            bool success = true;
            List<long> lstPropInfo = new List<long>();

            DataSet ds = _uniMergeServiceDAL.GetAllActiveProperties();
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                long propertyID = Convert.ToInt64(row[PROPERTY_ID]);
                long sysSupportedID = Convert.ToInt64(row["SysSupportedID"]);
                bool isNonCasino = row[ISNONCASINO] == DBNull.Value ? false : Convert.ToBoolean(row[ISNONCASINO]);

                if (propertyID != 0 && sysSupportedID == 1 && !isNonCasino)
                {
                    lstPropInfo.Add(propertyID);
                }
            }

            if (_data != null && _data.MergeEnquirySessionId != 0)
            {
                try
                {
                    //collect incoming Counter
                    if (PrometheusStats.Instance.Incoming != null)
                        PrometheusStats.Instance.Incoming.Labels(labelValues: new[] { _data.Action }).Inc();

                    long mergeActionId = _data.MergeActionId;
                    _data.MergeActionId = 0;
                    _data.Status = "Pending";
                    if (lstPropInfo.Any())
                    {

                        foreach (long prop in lstPropInfo)
                        {
                            try
                            {
                                //Adding entry for property unmerge
                                _data.Action = "P";
                                _uniMergeServiceDAL.InsertUpdateMergeAction(_data, prop);
                            }
                            catch (Exception ex)
                            {
                                _logger.Error(ex.ToString());
                                success = false;
                            }
                        }
                    }
                    else
                    {
                        _data.Action = "!";
                        _uniMergeServiceDAL.InsertUpdateMergeAction(_data, _uniMergeServiceDAL.GetUniversalPropertyId());
                    }

                    _data.MergeActionId = mergeActionId;

                    //stop timer
                    timer.Stop();

                    //collect Histogram
                    if (PrometheusStats.Instance.Hist != null)
                        PrometheusStats.Instance.Hist.Labels(labelValues: new[] { _data.Action }).Observe(timer.Elapsed.Milliseconds);
                }
                catch (Exception ex)
                {
                    //log faliure...
                    if (PrometheusStats.Instance.Failures != null)
                        PrometheusStats.Instance.Failures.Labels(labelValues: new[] { _data.Action }).Inc();

                    _logger.Error(ex.ToString());
                    success = false;
                }
                finally
                {
                    //stop timer if running 
                    if (timer.IsRunning)
                        timer.Stop();
                }
            }
            else
            {
                _logger.Error(MERGE_INQUIRY_NOT_VALID);
                success = false;
            }

            //merge acton pending with foreign enroll
            return success;
        }

        /// <summary>
        /// Sets the completed.
        /// </summary>
        public void SetCompleted()
        {
            _transactionUpdater.SetCompleted(_data.MergeActionId);
        }

        /// <summary>
        /// Sets the error.
        /// </summary>
        public void SetError()
        {
            _transactionUpdater.SetError(_data.MergeActionId);
        }

        /// <summary>
        /// Sets the in process.
        /// </summary>
        public void SetInProcess()
        {
            _transactionUpdater.SetInProcess(_data.MergeActionId);
        }
        #endregion
    }
}
