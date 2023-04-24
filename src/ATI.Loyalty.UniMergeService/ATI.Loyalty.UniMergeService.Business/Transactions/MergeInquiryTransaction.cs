using ATI.Loyalty.Common.Prometheus;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Windows.Media.Imaging;

namespace OasisLoyalty.UniMergeService.Business.Transactions
{
    /// <summary>
    /// Merge Inquiry Transaction Class
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.ITransaction" />
    public class MergeInquiryTransaction : ITransaction
    {
        #region Private constants 
        private const string MERGE_INQUIRY_NOT_VALID = "Merge Enquiry Transaction Detail is not valid.";
        private const string ADD_FOREIGN_ENROLLMENT = "A";
        private const string EDIT_FOREIGN_ENROLLMENT = "E";
        private const string ADD_PROPERTY_MERGE = "M";
        private const string PENDING = "Pending";
        private const string UNIVERSAL_MERGE = "U";
        private const string PROPERTY_ID = "PropertyId";
        private const string PROPERTY_NAME = "PropertyName";
        private const string LAST_PLAYED_DATE = "LastPlayedDate";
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
        public MergeInquiryTransaction(MergeTransactionDetail data)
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
            ConfigInfo _configInfo = _uniMergeServiceDAL.Get(string.Empty);
            List<PropertyInfo> lstPropInfo = new List<PropertyInfo>();
            if (_data != null && _data.MergeEnquirySessionId != 0)
            {
                try
                {
                    //collect incoming Counter
                    if (PrometheusStats.Instance.Incoming != null)
                        PrometheusStats.Instance.Incoming.Labels(labelValues: new[] { _data.Action }).Inc();

                    long mergeActionId = _data.MergeActionId;
                    lstPropInfo = _uniMergeServiceDAL.GetPropertyListForForeignEnrollment(_data.MergeEnquirySessionId);
                    _data.MergeActionId = 0;
                    _data.Status = PENDING;
                    if (lstPropInfo.Any())
                    {

                        foreach (PropertyInfo prop in lstPropInfo)
                        {
                            try
                            {
                                //Adding entry for add enrollment
                                _data.Action = ADD_FOREIGN_ENROLLMENT;
                                _uniMergeServiceDAL.InsertUpdateMergeAction(_data, prop.PropertyId);

                            }
                            catch (Exception ex)
                            {
                                _logger.Error(ex.ToString());
                                success = false;
                            }
                        }
                    }
                    else if (!_configInfo.UniversalMergeOnly)
                    {
                        _data.Action = ADD_PROPERTY_MERGE;
                        List<PropertyInfo> lstPropertyMerge = new List<PropertyInfo>();
                        DataSet playerProperties = _uniMergeServiceDAL.GetPropertyToMerge(_data.VictimPlayerId, _data.SurvivorPlayerId);
                        if (playerProperties != null && playerProperties.Tables.Count > 0)
                        {
                            foreach (DataRow row in playerProperties.Tables[0].Rows)
                            {
                                PropertyInfo propInfo = new PropertyInfo();
                                propInfo.PropertyId = Convert.ToInt64(row[PROPERTY_ID]);
                                propInfo.PropertyName = Convert.ToString(row[PROPERTY_NAME]);
                                propInfo.LastPlayedDate = row[LAST_PLAYED_DATE] != DBNull.Value ? Convert.ToDateTime(row[LAST_PLAYED_DATE]) : DateTime.MinValue;
                                propInfo.PropertyStatus = string.Format("last played {0}", String.Format("{0:M/d/yy}", propInfo.LastPlayedDate));

                                lstPropertyMerge.Add(propInfo);
                            }
                        }

                        lstPropertyMerge = lstPropertyMerge.GroupBy(x => x.PropertyId).Select(grp => grp.First()).ToList();

                        if (lstPropertyMerge.Any())
                        {
                            foreach (PropertyInfo prop in lstPropertyMerge)
                            {
                                _uniMergeServiceDAL.InsertUpdateMergeAction(_data, prop.PropertyId);
                            }
                        }
                        else
                        {
                            _data.Action = UNIVERSAL_MERGE;
                            _uniMergeServiceDAL.InsertUpdateMergeAction(_data, _uniMergeServiceDAL.GetUniversalPropertyId());
                        }
                    }
                    else
                    {
                        _data.Action = UNIVERSAL_MERGE;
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
