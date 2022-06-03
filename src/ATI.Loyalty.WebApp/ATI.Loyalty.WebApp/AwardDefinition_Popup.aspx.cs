using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Utility;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;

namespace ATI.Loyalty.WebApp
{
    public partial class AwardDefinition_Popup : BasePage
    {
        #region Variables, Properties & Objects
        readonly AwardsEventDAL _awardsEventDal = new AwardsEventDAL();
        readonly AwardsPrizeDetailDAL _awardsPrizeDal = new AwardsPrizeDetailDAL();
        readonly AwardPrizeReturnDAL _dal = new AwardPrizeReturnDAL();

        private List<EbBucketViewInfo> _bucketViewCollection
        {
            get
            {
                return (ViewState["BucketsViews"] != null)
                    ? (List<EbBucketViewInfo>)ViewState["BucketsViews"]
                    : null;
            }
            set
            {
                ViewState["BucketsViews"] = value;
            }
        }
        private long prizeRedemptionId = 0;
        private long prizeId = 0;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                tbPrizeDefinition.Visible = false;
                tbEventDefinition.Visible = false;
                tbShippingAddress.Visible = false;
                if (Request.QueryString["eventID"] != null && Convert.ToInt64(Request.QueryString["eventID"]) > 0
                   && Request.QueryString["eventPrizeDetailId"] != null && Convert.ToInt64(Request.QueryString["eventPrizeDetailId"]) > 0)
                {
                    DisplayEventPrizeDetail(Convert.ToInt64(Request.QueryString["eventID"]), Convert.ToInt64(Request.QueryString["eventPrizeDetailId"]));
                    tbEventDefinition.Visible = true;
                }

                if (Request.QueryString["PrizeRedemptionID"] != null && Request.QueryString["prizeID"] != null)
                {
                    prizeRedemptionId = Convert.ToInt64(Request.QueryString["PrizeRedemptionID"]);
                    prizeId = Convert.ToInt64(Request.QueryString["prizeID"]);
                    var prizeRedemptionDetail = _dal.GetPrizeRedemptionDetailByPrizeRedeemID(prizeRedemptionId, prizeId).FirstOrDefault();

                    if (prizeRedemptionDetail != null)
                    {
                        DisplayShippingAddress(prizeRedemptionDetail.ID);
                        tbShippingAddress.Visible = true;
                    }
                }

                if (Request.QueryString["prizeID"] != null && Convert.ToInt64(Request.QueryString["prizeID"]) > 0)
                {
                    DisplayPrizeDetail(Convert.ToInt64(Request.QueryString["prizeID"]));
                    tbPrizeDefinition.Visible = true;
                }
            }
        }

        private void DisplayEventPrizeDetail(long eventId, long eventPrizeDetailId)
        {
            try
            {
                EventPrizeEntity entity = _awardsEventDal.GetEventPrizesWithCriteria(eventId, eventPrizeDetailId, true)[0];
                txtCriteriaEventName.Text = Convert.ToString(entity.EventName);
                txtCriteriaPrizeName.Text = Convert.ToString(entity.PrizeName);
                txtCriteriaPrizeDesc.Text = Convert.ToString(entity.PrizeDescription);
                txtCriteriaPrintTemplate.Text = entity.PrintTemplateName;
                chkCriteriaPrintTemplate.Checked = entity.AllowPrint;
                BindCriteriaGrid(entity.EventPrizeCriterias);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }
        }

        private void BindCriteriaGrid(IEnumerable<EventPrizeCriteriaEntity> eventPrizeCriteriaEntities)
        {
            var lstCriteriaTypes = _awardsEventDal.GetEventPrizeCriteriaType();
            var dt = new DataTable();
            dt.Columns.Add("CategoryType", typeof(string));
            dt.Columns.Add("From", typeof(string));
            dt.Columns.Add("To", typeof(string));

            foreach (var eventPrizeCriteriaEntity in eventPrizeCriteriaEntities)
            {
                var dr = dt.NewRow();
                if (lstCriteriaTypes.Any(x => x.ID == eventPrizeCriteriaEntity.EventCriteriaTypeID))
                {
                    dr[0] = lstCriteriaTypes.First(x => x.ID == eventPrizeCriteriaEntity.EventCriteriaTypeID).Name;
                }
                else
                {
                    dr[0] = string.Empty;
                }
                if (lstCriteriaTypes.Any(x => x.ID == eventPrizeCriteriaEntity.EventCriteriaTypeID))
                {
                    if (lstCriteriaTypes.First(x => x.ID == eventPrizeCriteriaEntity.EventCriteriaTypeID).Name.Equals("Tier"))
                    {
                        dr[1] =
                            GetTierText(
                                lstCriteriaTypes.First(x => x.ID == eventPrizeCriteriaEntity.EventCriteriaTypeID)
                                    .ListQuery, Convert.ToInt64(eventPrizeCriteriaEntity.FromAmount));
                    }
                    else
                    {
                        dr[1] = eventPrizeCriteriaEntity.FromAmount;
                    }
                }
                else
                {
                    dr[1] = string.Empty;
                }
                if (lstCriteriaTypes.Any(x => x.ID == eventPrizeCriteriaEntity.EventCriteriaTypeID))
                {
                    if (lstCriteriaTypes.First(x => x.ID == eventPrizeCriteriaEntity.EventCriteriaTypeID).Name.Equals("Tier"))
                    {
                        dr[2] =
                            GetTierText(
                                lstCriteriaTypes.First(x => x.ID == eventPrizeCriteriaEntity.EventCriteriaTypeID)
                                    .ListQuery, Convert.ToInt64(eventPrizeCriteriaEntity.ToAmount));
                    }
                    else
                    {
                        dr[2] = eventPrizeCriteriaEntity.ToAmount;
                    }
                }
                else
                {
                    dr[2] = string.Empty;
                }
                dt.Rows.Add(dr);
            }
            grdCriteriaDefinition.DataSource = dt;
            grdCriteriaDefinition.DataBind();
        }

        private string GetTierText(string spName, long selectedValue)
        {
            var ds = _awardsEventDal.CallProc(spName);
            if (ds != null && ds.Tables.Count > 0)
            {
                DataRow row = ds.Tables[0].Select("TierID = " + selectedValue).FirstOrDefault();
                return (row != null) ? row.Field<string>("TierName") : string.Empty;
            }
            return string.Empty;
        }

        private void DisplayPrizeDetail(long prizeDetailId)
        {
            List<PrizeDetailEntity> prizeDetailList = _awardsPrizeDal.GetPrizeDetailList(prizeDetailId, pullforView: true);
            if (prizeDetailList.Count > 0)
            {
                PrizeDetailEntity prizeDetail = prizeDetailList[0];
                txtActualCost.Text = prizeDetail.ActualCost.ToString("F2");
                txtDropShipInventory.Text = (prizeDetail.DropShipNoLimit)
                    ? string.Empty
                    : prizeDetail.DropShipCount.ToString();
                txtExternalItemId.Text = prizeDetail.ExternalItemID;
                txtInventory.Text = (prizeDetail.OnHandNoLimit) ? string.Empty : prizeDetail.OnHandCount.ToString();
                txtMaxRedeemPerEvent.Text = prizeDetail.MaxRedeemPerEvent.ToString();
                txtMaxSplit.Text = (prizeDetail.CanSplit) ? prizeDetail.SplitCount.ToString() : string.Empty;
                txtPrizeDesc.Text = prizeDetail.Description;
                txtPrizeName.Text = prizeDetail.Name;
                txtPrizeValue.Text = prizeDetail.Value.ToString("F2");
                txtRequiredCost.Text = prizeDetail.RequiredCost.ToString("F2");
                if(prizeDetail.RequiredBucketViewId>0)
                {
                    txtFromBucket.Text = GetBucketViewName(prizeDetail.RequiredBucketViewId);
                }
                if (prizeDetail.ActualBucketViewId > 0)
                {
                    txtToBucket.Text = GetBucketViewName(prizeDetail.ActualBucketViewId);
                }
                txtFulfillmentType.Text = prizeDetail.FulfillmentTypeName;
                txtPrizeType.Text = prizeDetail.PrizeTypeName;
                chkNoLimit.Checked = prizeDetail.OnHandNoLimit;
                chkDropShipNoLimit.Checked = prizeDetail.DropShipNoLimit;
                chkMaySplit.Checked = prizeDetail.CanSplit;
                chkMayReturn.Checked = prizeDetail.CanReturn;
                chkPinValidate.Checked = prizeDetail.PinValidate;

                if (prizeDetail.FulfillmentType == 2)
                {
                    tbShippingAddress.Visible = false;
                }
            }
        }

        private void DisplayShippingAddress(long PrizeRedemptionDetailID)
        {
            DataSet dsShippingAddress = _awardsPrizeDal.GetShippingAddress(PrizeRedemptionDetailID);
            if (dsShippingAddress != null && dsShippingAddress.Tables.Count > 0)
            {
                if (dsShippingAddress.Tables[0].Rows[0]["City"].ToString().Trim() != string.Empty ||
                    dsShippingAddress.Tables[0].Rows[0]["Country"].ToString().Trim() != string.Empty ||
                    dsShippingAddress.Tables[0].Rows[0]["Address1"].ToString().Trim() != string.Empty ||
                    dsShippingAddress.Tables[0].Rows[0]["Email"].ToString().Trim() != string.Empty ||
                    dsShippingAddress.Tables[0].Rows[0]["PhoneNumber"].ToString().Trim() != string.Empty ||
                    dsShippingAddress.Tables[0].Rows[0]["State"].ToString().Trim() != string.Empty ||
                    dsShippingAddress.Tables[0].Rows[0]["PostalCode"].ToString().Trim() != string.Empty)
                {
                    chkDropShipThisPrize.Checked = true;
                    txtCity.Text = dsShippingAddress.Tables[0].Rows[0]["City"].ToString();
                    txtCountry.Text = dsShippingAddress.Tables[0].Rows[0]["Country"].ToString();
                    txtDropShipAddress.Text = dsShippingAddress.Tables[0].Rows[0]["Address1"].ToString();
                    txtEmail.Text = dsShippingAddress.Tables[0].Rows[0]["Email"].ToString();
                    txtPhoneNumber.Text = dsShippingAddress.Tables[0].Rows[0]["PhoneNumber"].ToString();
                    txtState.Text = dsShippingAddress.Tables[0].Rows[0]["State"].ToString();
                    txtZipCode.Text = dsShippingAddress.Tables[0].Rows[0]["PostalCode"].ToString();
                }
                else
                    chkDropShipThisPrize.Checked = false;
            }
            else
                chkDropShipThisPrize.Checked = false;
        }

        protected void btnShippingAddress_Click(object sender, EventArgs e)
        {
            if (txtDropShipAddress.Text.Trim() != string.Empty && txtCity.Text.Trim() != string.Empty && txtState.Text.Trim() != string.Empty && txtZipCode.Text.Trim() != string.Empty)
            {
                var prizeRedemptionDetail = _dal.GetPrizeRedemptionDetailByPrizeRedeemID(prizeRedemptionId, prizeId).SingleOrDefault();
                if(prizeRedemptionDetail != null)
                {
                    long prizeRedemptionDetailId = prizeRedemptionDetail.ID;
                    if (prizeRedemptionDetailId < 1)
                    {
                        hdnShipping.Value = "error";
                        lblAddShippingMessage.Text = Localize("PRIZE_REDEEM_FIRST");
                        return;
                    }

                    hdnShipping.Value = "1";
                    PrizeRedemptionDetail objPrizeRedemptionDetail = new PrizeRedemptionDetail();
                    objPrizeRedemptionDetail.ID = prizeRedemptionDetailId;
                    objPrizeRedemptionDetail.Address1 = txtDropShipAddress.Text;
                    objPrizeRedemptionDetail.City = txtCity.Text;
                    objPrizeRedemptionDetail.State = txtState.Text;
                    objPrizeRedemptionDetail.PostalCode = txtZipCode.Text;
                    objPrizeRedemptionDetail.Country = txtCountry.Text;
                    objPrizeRedemptionDetail.PhoneNumber = txtPhoneNumber.Text;
                    objPrizeRedemptionDetail.Email = txtEmail.Text;
                    _awardsPrizeDal.UpdateShippingAddress(objPrizeRedemptionDetail);
                    lblAddShippingMessage.Text = Localize("SHIPPING_ADDRESS_ADDED");
                    lblAddShippingMessage.CssClass = "sucess";
                }                
            }
            else
            {
                hdnShipping.Value = "error";
                lblAddShippingMessage.Text = "Please enter required fields";

            }
            custom_tabs_DropShipping.Visible = true;
        }

        protected void btnShippingAddressCancel_Click(object sender, EventArgs e)
        {
            hdnShipping.Value = "1";
        }

        #region Bind Bucket Views
        private string GetBucketViewName(int bucketid)
        {
            string bucketViewName = string.Empty;
            if (_bucketViewCollection == null)
            {
                List<EbBucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                                       !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                                       )?.ToList();
                _bucketViewCollection = extendedBucketViewList;
            }


            if (_bucketViewCollection != null && _bucketViewCollection.Any())
            {
                List<EbBucketViewInfo> lstValidBucketViews = ValidateBucketViews(_bucketViewCollection);
                bucketViewName = lstValidBucketViews.Where(x => x.Id.Equals(bucketid)).Select(x => x.Name).FirstOrDefault();
            }
            return bucketViewName;
        }

        private List<EbBucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<EbBucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<EbBucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });

            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithValidBuckets.Where(x => x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            //exclude Freeplay bucket
            List<int> FreePlaybucketViewList = new List<int>();
            defaultbucketviews.ForEach(x =>
            {
                if (x.BucketInfo != null)
                {
                    int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                    var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                    if (info != null && info.IsFreeplay)
                    {
                        FreePlaybucketViewList.Add(x.Id);
                    }
                }
            });

            foreach (int ID in FreePlaybucketViewList)
            {
                defaultbucketviews = defaultbucketviews.Where(x => x.Id != ID).ToList();
            }
            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            Session["DefaultBucketView"] = defaultbucketviews;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            if (adGroupList != null && adGroupList.Any())
            {
                List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
                if (lstADGroups != null && lstADGroups.Any())
                {
                    foreach (var groupName in lstADGroups)
                    {
                        var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
                        if (adGroup != null)
                        {
                            groupList.Add(adGroup.GroupId);
                        }
                    }
                }
            }
            return groupList;
        }

        #endregion
    }
}