using System;
using System.Data;
using ATI.Loyalty.Common.Bus;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.BulkUpdateUtility.API_Helper;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Interfaces;

namespace ATI.Loyalty.BulkUpdateUtility.ATILoyaltyProcessor
{
    public class NCOAATILoyaltyProcessor : BaseATILoyaltyProcessor
    {
        protected override bool UpdateRecord(long recordId)
        {
            DataSet ds = BulkUpdateDAL.ProcessMassAddressUpdate(recordId, App.ADGroups, this.RunID);
            UC_ST_Transaction transactionObject = new UC_ST_Transaction();
            if(ds != null && ds.Tables.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if(ds.Tables.Count == 2)
                    {
                        //If two tables then sending message for comment as well as Mass Update
                        transactionObject.TransactionID = IdGenerator.Next();
                        transactionObject.MessageID = Convert.ToInt64(ds.Tables[1].Rows[i]["MessageID"]);
                        transactionObject.TransactionXML = ds.Tables[1].Rows[i]["TransactionXML"].ToString();
                        transactionObject.PropertyID = Convert.ToInt64(ds.Tables[1].Rows[i]["PropertyID"]);
                        transactionObject.TransactionDateTime = Convert.ToDateTime(ds.Tables[1].Rows[i]["TransactionDateTime"]);
                        transactionObject.GameDateTime = Convert.ToDateTime(ds.Tables[1].Rows[i]["GameDateTime"]);
                        transactionObject.MessageVersion = ds.Tables[1].Rows[i]["MessageVersion"].ToString();
                        transactionObject.TransactionType = ds.Tables[1].Rows[i]["TransactionType"].ToString();
                        transactionObject.CreatedDate = Convert.ToDateTime(ds.Tables[1].Rows[i]["CreatedDate"]);
                        transactionObject.CreatedBy = ds.Tables[1].Rows[i]["CreatedBy"].ToString();
                        transactionObject.UniversalPlayerID = ds.Tables[1].Rows[i]["UniversalPlayerID"].ToString();
                        transactionObject.PropertyCode = ds.Tables[1].Rows[i]["PropertyCode"].ToString();
                        transactionObject.PlayerID = Convert.ToInt64(ds.Tables[1].Rows[i]["PlayerID"]);
                        if (!string.IsNullOrEmpty(transactionObject.TransactionXML))
                        {
                            ApiHelper objApiHelper = new ApiHelper(App.UserIdForApi);
                            objApiHelper.PostMassUpdateMessageMessage(transactionObject, BusConstant.RoutingKey.PatronLogix, transactionObject.TransactionType);
                        }
                    }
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
                    if (!string.IsNullOrEmpty(transactionObject.TransactionXML))
                    {
                        ApiHelper objApiHelper = new ApiHelper(App.UserIdForApi);
                        objApiHelper.PostMassUpdateMessageMessage(transactionObject, BusConstant.RoutingKey.PatronLogix, transactionObject.TransactionType);
                    }

                }
            }         
                 
            return true;
        }

        protected override bool PollProgress(out ProgressEventArgs progress)
        {
            progress = new ProgressEventArgs();
            int openCount, processedCount, errorCount, totalCount, skipped, errorInProperty, transmitted, validated;

            bool result = BulkUpdateDAL.GetPlayerAddressBatchProgress(RunID, out openCount, out processedCount, out errorCount, out totalCount, out skipped, out  errorInProperty, out  transmitted, out  validated);

            if (result)
            {
                progress.OpenCount = openCount;
                progress.ProcessedCount = processedCount;
                progress.ErrorCount = errorCount;
                progress.TotalCount = totalCount;
                progress.SkippedCount = skipped;
                progress.ErrorInPropertyCount = errorInProperty;
                progress.TransmittedCount = transmitted;
                progress.ValidatedCount = validated;
            }

            return result;
        }
    }
}
