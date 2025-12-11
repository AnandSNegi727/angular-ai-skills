using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.Messages.Request.Transactions;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Authentication.Business;
using ATI.Loyalty.Common.Authentication.Factory;
using ATI.Loyalty.Common.Data2.BucketsApiHelper;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Doorman.Common.Constants;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Enums;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data;
using ILogger = Serilog.ILogger;
using UC_X_Property = ATI.Loyalty.Doorman.Common.Entity.UC_X_Property;

namespace ATI.Loyalty.Doorman.Business.RedemptionManager
{
    public class LoyaltyCoreRedemptionManager : RedemptionManager, IRedemptionManager
    {
        public LoyaltyCoreRedemptionManager(ILogger logger) : base(logger)
        {

        }
        private static IRepositoryHelper _helper
        {
            get
            {
                return ATI.Loyalty.Common.Container.Unity.Resolve<IRepositoryHelper>();
            }
        }
        public RedeemResponse RedeemDoormanEntry(RedeemRequest redeemRequest, AdjustmentRequests adjustmentRequest, string corpProp, List<ActiveDirectoryGroupInfo> groups)
        {
            var response = new RedeemResponse { Success = true };

            long responseCode = Redeem(redeemRequest, adjustmentRequest, corpProp, groups);

            if (responseCode == DoormanConstants.SingleTransactionLimitReached)
            {
                response.Success = false;
                response.ErrorDescription = db.GetSoftMessage(DoormanMessageType.SingleTransactionLimitReached);
            }
            else if (responseCode == DoormanConstants.DailyRedemptionLimitReached)
            {
                response.Success = false;
                response.ErrorDescription = db.GetSoftMessage(DoormanMessageType.DailyLimitReached);
            }
            else if (responseCode == DoormanConstants.BuckectTrnsId)
            {
                response.Success = false;
                response.ErrorDescription = DoormanConstants.BuckectTrnsFailed;
            }
            else if (responseCode < 0)
            {
                response.Success = false;
                response.ErrorDescription = db.GetSoftMessage(DoormanMessageType.FailedToRedeem);
            }

            _logger.Information(String.Format("Redemption result: {0} / [{1}]", response.Success, response.ErrorDescription));
            response.redemptionId = responseCode;
            return response;
        }

        public override long Redeem(RedeemRequest redeemRequest, AdjustmentRequests adjustmentRequest, string corpProp, List<ActiveDirectoryGroupInfo> groups)
        {
            _logger.Information("Redeem Doorman Entry Called", redeemRequest.PlayerId, redeemRequest.DoormanId);

            long returnCode = 0;
            long? TransactionId = null;
            try
            {
                if (!redeemRequest.IsFreeEntry && adjustmentRequest.BucketId > 0)
                {
                  var response = ReedemBucketEntry(redeemRequest, adjustmentRequest, corpProp, groups);
                    
                    if (response == null) { return returnCode = -16; } else { TransactionId = response; }
                }
                long? refID = 0;
                if (redeemRequest.ChargedGuest > 0)
                {
                    _logger.Information("Charged Guest - Doorman Redemption Called", redeemRequest.PlayerId, redeemRequest.DoormanId);
                    refID = db.usp_UC_PL_DoormanRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.DoormanId, (int)RedemptionType.Charged, redeemRequest.EntryAmount, redeemRequest.ChargedGuest, null, null, null, redeemRequest.ClientHostName, redeemRequest.IsOverride, TransactionId);
                    if (refID > 0)
                    {
                        db.usp_UC_PL_DoormanRedemptionGuest_Insert(refID, redeemRequest.GuestUniversalPlayerIdCSV);
                        _logger.Information("Charged Guest - Doorman Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.DoormanId);
                        returnCode = refID.Value;
                    }
                    else
                        returnCode = refID.Value;
                }

                if (returnCode == 0 && redeemRequest.CompedGuest > 0)
                {
                    if (redeemRequest.IsFreeEntry)
                    {
                        _logger.Information("Comped Guest, Free Entry -Doorman Redemption Called", redeemRequest.PlayerId, redeemRequest.DoormanId);
                        refID = db.usp_UC_PL_DoormanRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.DoormanId, (int)RedemptionType.FreeEntry, redeemRequest.EntryAmount, 1, null, null, refID, redeemRequest.ClientHostName, redeemRequest.IsOverride, TransactionId);
                        if (refID > 0)
                            _logger.Information("Comped Guest, Free Entry -Doorman Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.DoormanId);
                    }

                    if (redeemRequest.GamingComped > 0)
                    {
                        _logger.Information("Comped Guest, Gaming Comped - Doorman Redemption Called", redeemRequest.PlayerId, redeemRequest.DoormanId);
                        refID = db.usp_UC_PL_DoormanRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.DoormanId, (int)RedemptionType.GamingComp, redeemRequest.EntryAmount, redeemRequest.GamingComped, null, null, refID, redeemRequest.ClientHostName, redeemRequest.IsOverride, TransactionId);
                        if (refID > 0)
                            _logger.Information("Comped Guest, Gaming Comped - Doorman Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.DoormanId);
                    }

                    if (redeemRequest.NonGamingComped > 0)
                    {
                        _logger.Information("Comped Guest, Non Gaming Comped - Doorman Redemption Called", redeemRequest.PlayerId, redeemRequest.DoormanId);
                        refID = db.usp_UC_PL_DoormanRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.DoormanId, (int)RedemptionType.NonGamingComp, redeemRequest.EntryAmount, redeemRequest.NonGamingComped, redeemRequest.ReasonCodeId, redeemRequest.CompororId, refID, redeemRequest.ClientHostName, redeemRequest.IsOverride, TransactionId);
                        if (refID > 0)
                            _logger.Information("Comped Guest, Non Gaming Comped - Doorman Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.DoormanId);
                    }
                }

                _logger.Information("Redeeem Doorman Entry Completed Successfully", redeemRequest.PlayerId, redeemRequest.DoormanId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, redeemRequest.PlayerId, redeemRequest.DoormanId);
                returnCode = -1;
            }

            return returnCode;
        }

        private Int64? ReedemBucketEntry(RedeemRequest redeemRequest, AdjustmentRequests adjustmentRequest, string corpProp, List<ActiveDirectoryGroupInfo> groups)        
        {
            var user = db.GetLoginDetails(adjustmentRequest.Domain, adjustmentRequest.UserId);
            var userId = Convert.ToInt64(user.Tables[0].Rows[0]["UserId"]);

            Config objConfig = new Config();
            UC_X_Property objProperty = objConfig.GetPropertyByCorpProp(corpProp);

            //ADSHelperFactory factory = new ADSHelperFactory(_helper.DbConnectionString);
            //var helper = factory.Create(adjustmentRequest.Domain);

            //UserLoginDataStore userLoginDataStore = new UserLoginDataStore();
            //userLoginDataStore.UserName = adjustmentRequest.UserId;
            //ActiveDirectoryHelper aDHelper = new ActiveDirectoryHelper(_logger);
            //aDHelper.ProcessDirectorySearch(userLoginDataStore, helper, adjustmentRequest.Password, adjustmentRequest.Domain);

            //List<ActiveDirectoryGroupInfo> groups = new List<ActiveDirectoryGroupInfo>();            
            //foreach (var usergroup in userLoginDataStore.UserGroups)
            //{
            //    ActiveDirectoryGroupInfo activeDirectoryGroupInfo = new ActiveDirectoryGroupInfo() { GroupName = usergroup };
            //    groups.Add(activeDirectoryGroupInfo);
            //}

            string grpname = groups.FirstOrDefault().GroupName;
            long adGroupID = 0;
            var dataset = db.getActiveDirectoryGroups();

            foreach (DataRow row in dataset.Tables[0].Rows)
            {
                if (row["ADGroupName"].ToString().Trim() == grpname.Trim())
                {
                    adGroupID = Convert.ToInt64(row["ADGroupID"]);
                }
            }

            var totalGuests = redeemRequest.ChargedGuest + (redeemRequest.CompedGuest);
            decimal amount = (redeemRequest.EntryAmount) * totalGuests;
            
            AdjustmentRequestMessage requestMessage = new AdjustmentRequestMessage()
            {
                PlayerId = adjustmentRequest.PlayerId,
                BucketId = adjustmentRequest.BucketId,
                BucketViewId = adjustmentRequest.BucketViewId,
                Amount = amount*(-1),
                UserId = userId,
                TransactionTypeId = Ati.Buckets.Models.Enums.TransactionTypesEnum.Redeem,
                TransactionInitiatorId = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.Doorman,
                TransactionInitiatorStatusId = Ati.Buckets.Models.Enums.TransactionInitiatorStatusEnum.Redeem,
                PropertyId = objProperty.PropertyID,               
                InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.Doorman,               
                IsVoid = false,
                Comments = null as string,
                PasswordUsed = null,
                ReasonID = null,
                AdGroupId = adGroupID,
                DefaultPropertyId = objProperty.PropertyID,
                PropertyGroupList = objProperty.PropertyID.ToString(),
                GroupMasterID = adjustmentRequest.GroupMasterID
            };

            BucketApiAccessLayer bucketApiAccessLayer = new BucketApiAccessLayer(_helper.DbConnectionString, userId, null);
            var response = bucketApiAccessLayer.PostAdjustment(requestMessage.PlayerId, requestMessage);
            Int64? transactionId = response.Item2;
            return transactionId;
        }

        public Int64? VoidDoormanEntry(AdjustmentRequests adjustmentRequest, string corpProp)
        {
            var user = db.GetLoginDetails(adjustmentRequest.Domain, adjustmentRequest.UserId);
            var userId = Convert.ToInt64(user.Tables[0].Rows[0]["UserId"]);

            Config objConfig = new Config();
            UC_X_Property objProperty = objConfig.GetPropertyByCorpProp(corpProp);

            var voidcomp = new CompIssueReversal()
            {
                Amount = null,
                BucketViewId = adjustmentRequest.BucketViewId,
                DefaultPropertyId = objProperty.PropertyID,
                InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.Doorman,               
                ParentTransactionId = adjustmentRequest.TransactionId,
                PlayerId = adjustmentRequest.PlayerId,
                UserId = userId,
                TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.Doorman,
            };           

            BucketApiAccessLayer bucketApiAccessLayer = new BucketApiAccessLayer(connectionString: _helper.DbConnectionString, sessionUserId: userId, menuId: null);
            var transactionMessage = bucketApiAccessLayer.VoidComp(voidcomp);

            Int64? transactionId = null;
            if (transactionMessage.Item3 > 0)
                transactionId = Convert.ToInt64(transactionMessage.Item3);

            return transactionId;
        }
    }
}
