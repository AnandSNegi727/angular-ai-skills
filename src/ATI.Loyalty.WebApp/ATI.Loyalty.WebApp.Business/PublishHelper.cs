using Ati.Buckets.Models.BO.Point;
using Ati.Buckets.Models.Messages;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.Transaction;
using ATI.Loyalty.Common.Bus;
using System;
using System.Configuration;
using System.Data;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.Common.Data.BackendAPIHelper;
using System.Collections.Generic;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.Common.Business.System.Configuration;

namespace BUSINESS
{
    public class PublishHelper
    {
        private const string PlayerInfo = "PlayerInfo";
        public void PublishMessage(DataSet ds, long? sessionUserId)
        {
            UC_ST_Transaction transactionObject = new UC_ST_Transaction();
            var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            RestApiHelper restApiAccessLayer = null;
            if (ds.Tables[0].Rows.Count > 0)
            {
                restApiAccessLayer = new RestApiHelper(connectionString, LoggingManagerSerilog.Log, sessionUserId ?? 0);
            }
            else
            {
                return;
            }

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {                
                transactionObject.TransactionID = IdGenerator.Next();
                transactionObject.MessageID = Convert.ToInt64(ds.Tables[0].Rows[i]["MessageID"]);
                transactionObject.TransactionXML = ds.Tables[0].Rows[i]["TransactionXML"].ToString();
                transactionObject.PropertyID = Convert.ToInt64(ds.Tables[0].Rows[i]["PropertyID"]);
                transactionObject.TransactionDateTime = Convert.ToDateTime(ds.Tables[0].Rows[i]["TransactionDateTime"]);
                transactionObject.GameDateTime = Convert.ToDateTime(ds.Tables[0].Rows[i]["GameDateTime"]);
                transactionObject.MessageVersion = ds.Tables[0].Rows[i]["MessageVersion"].ToString();
                transactionObject.TransactionType = ds.Tables[0].Rows[i]["TransactionType"].ToString();
                transactionObject.CreatedDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["CreatedDate"]);
                transactionObject.CreatedBy = ds.Tables[0].Rows[i]["CreatedBy"].ToString();
                transactionObject.UniversalPlayerID = ds.Tables[0].Rows[i]["UniversalPlayerID"].ToString();
                transactionObject.PropertyCode = ds.Tables[0].Rows[i]["PropertyCode"].ToString();
                transactionObject.PlayerID = Convert.ToInt64(ds.Tables[0].Rows[i]["PlayerID"]);

                restApiAccessLayer.PostPublisherMessage(transactionObject, BusConstant.RoutingKey.PatronLogix, transactionObject.TransactionType);
            }            
            
        }

        /// <summary>
        /// Publis Transaction data for Patron logix
        /// </summary>
        /// <param name="ds"></param>
        /// <param name="sessionUserId"></param>
        public void FLX_PublishMessage(DataSet ds, long? sessionUserId, string reprocessed = "")
        {
            UC_ST_Transaction transactionObject = new UC_ST_Transaction();
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                transactionObject = new UC_ST_Transaction();
                transactionObject.TransactionID = IdGenerator.Next();
                transactionObject.MessageID = Convert.ToInt64(ds.Tables[0].Rows[i]["MessageID"]);
                transactionObject.TransactionXML = ds.Tables[0].Rows[i]["TransactionXML"].ToString();
                transactionObject.PropertyID = Convert.ToInt64(ds.Tables[0].Rows[i]["PropertyID"]);
                transactionObject.TransactionDateTime = Convert.ToDateTime(ds.Tables[0].Rows[i]["TransactionDateTime"]);
                transactionObject.GameDateTime = Convert.ToDateTime(ds.Tables[0].Rows[i]["GameDateTime"]);
                transactionObject.MessageVersion = ds.Tables[0].Rows[i]["MessageVersion"].ToString();
                transactionObject.TransactionType = ds.Tables[0].Rows[i]["TransactionType"].ToString() + reprocessed;
                transactionObject.CreatedDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["CreatedDate"]);
                transactionObject.CreatedBy = ds.Tables[0].Rows[i]["CreatedBy"].ToString();
                transactionObject.UniversalPlayerID = ds.Tables[0].Rows[i]["UniversalPlayerID"].ToString();
                transactionObject.PropertyCode = ds.Tables[0].Rows[i]["PropertyCode"].ToString();
                transactionObject.PlayerID = Convert.ToInt64(ds.Tables[0].Rows[i]["PlayerID"]);

                var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                RestApiHelper restApiAccessLayer = new RestApiHelper(connectionString,LoggingManagerSerilog.Log, sessionUserId ?? 0);
                restApiAccessLayer.PostPublisherMessage(transactionObject, BusConstant.RoutingKey.RewardService, transactionObject.TransactionType);
            }

        }

        public (long, bool) PublishMessageForRedeemption(PointInfo redeemRequestMessage, long? sessionUserId, out string message)
        {
            var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            RestApiHelper restApiAccessLayer = new RestApiHelper(connectionString,LoggingManagerSerilog.Log, sessionUserId ?? 0);
            return restApiAccessLayer.PostPublisherMessage(redeemRequestMessage, BusConstant.RoutingKey.TransactionAdjustments, MessageType.RedeemPoints, out message);
        }

        public void PublishMessageToOutbound(DataSet ds,string universalPlayerId, long? sessionUserId)
        {
            List<string> cacheKeys = new List<string>();
            var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            RestApiHelper restApiAccessLayer = new RestApiHelper(connectionString,LoggingManagerSerilog.Log, sessionUserId ?? 0);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string routingKey = BusConstant.RoutingKey.OutboundMessage;
                UC_ST_OutboundTransaction transactionObject = new UC_ST_OutboundTransaction();
                transactionObject.MessageID = Convert.ToInt64(ds.Tables[0].Rows[i]["MessageID"]);
                transactionObject.PropertyID = Convert.ToInt64(ds.Tables[0].Rows[i]["PropertyID"]);
                transactionObject.PlayerID = Convert.ToInt64(ds.Tables[0].Rows[i]["PlayerID"]);
                transactionObject.PlayerMod = Convert.ToInt32(ds.Tables[0].Rows[i]["PlayerMod"]);
                transactionObject.OutboundQueue = ds.Tables[0].Rows[i]["OutboundQueue"].ToString();
                transactionObject.OutboundTransactionTypeID = Convert.ToInt64(ds.Tables[0].Rows[i]["OutboundTransactionTypeID"]);
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["TransactionDateTime"])))
                {
                    transactionObject.TransactionDateTime = Convert.ToDateTime(ds.Tables[0].Rows[i]["TransactionDateTime"]);
                }
                transactionObject.TransactionXML = ds.Tables[0].Rows[i]["TransactionXML"].ToString();
                transactionObject.TransactionXML = transactionObject.TransactionXML.Replace("{OUTBOUNDTRANSACTIONID}", IdGenerator.Next().ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["CreatedDate"])))
                {
                    transactionObject.CreatedDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["CreatedDate"]);
                }
                transactionObject.CreatedBy = ds.Tables[0].Rows[i]["CreatedBy"].ToString();
                if(!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["UpdatedDate"])))
                {
                    transactionObject.UpdatedDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["UpdatedDate"]);
                }
                if((transactionObject.OutboundTransactionTypeID == TransactionType.PlayerUpdate.ToInteger() || transactionObject.OutboundTransactionTypeID == TransactionType.ForceUpdate.ToInteger()) && !string.IsNullOrEmpty(universalPlayerId))
                { 
                    cacheKeys.Add(universalPlayerId.Trim() + "-"+ ATI.Loyalty.Models.Constants.CacheKey.PlayerInfo);
                    try
                    {
                        restApiAccessLayer.InvalidateCache(cacheKeys, PlayerInfo);
                    }
                    catch(Exception ex)
                    {
                        LoggingManager.WriteError(ex.ToString());
                    }

                    //Modify TransactionXML
                    string masterPropertyCode = string.Empty;
                    ConfigurationBLL configBll = new ConfigurationBLL();
                    List<UC_X_ConfigPropDetail> propertyConfig = configBll.GetPropertyConfigByCode("ATIMULTIPROPERTY", transactionObject.PropertyID);
                    if(propertyConfig != null && propertyConfig.Count > 0)
                    {
                        if(!string.IsNullOrEmpty(propertyConfig[0].ConfigValue2))
                        {
                            var propertyDetails = configBll.GetPropertyByPropID(Convert.ToInt64(propertyConfig[0].ConfigValue2));
                            if(propertyDetails != null)
                            {
                                masterPropertyCode = propertyDetails.CorpProp;
                                //Changing the outbound header propertyId to master Property Id
                                transactionObject.TransactionXML = transactionObject.TransactionXML.Replace("<propertyID>"+transactionObject.PropertyID+"</propertyID>", "<propertyID>" + propertyDetails.PropertyID + "</propertyID>");
                                transactionObject.PropertyID = propertyDetails.PropertyID;
                            }
                        }
                    }

                    string[] transactionXML = transactionObject.TransactionXML.Split('|');
                    if(transactionXML.Length == 2)
                    {
                        ATI.Loyalty.Common.Shared.Helpers.TransactionXMLTransform transactionXMLTransform = new ATI.Loyalty.Common.Shared.Helpers.TransactionXMLTransform();
                        transactionObject.TransactionXML = transactionXML[0] + "|" + transactionXMLTransform.GetTransformedTransactionXML(transactionXML[1], masterPropertyCode);

                    }
                }

                transactionObject.UpdatedBy = ds.Tables[0].Rows[i]["UpdatedBy"].ToString();
                transactionObject.PropertyMod = Convert.ToInt32(ds.Tables[0].Rows[i]["PropertyMod"]);
                routingKey= routingKey + ".property" + transactionObject.PropertyID.ToString();
                restApiAccessLayer.PostPublisherMessage(transactionObject,routingKey , ((TransactionType)transactionObject.OutboundTransactionTypeID).ToTransactionString());
            }
        }

    }
}
