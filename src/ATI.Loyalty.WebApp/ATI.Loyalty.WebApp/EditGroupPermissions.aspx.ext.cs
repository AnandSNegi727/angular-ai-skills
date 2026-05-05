using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web.UI.WebControls;
using BUSINESS.ExtendedBucketModels;
using BUSINESS.Utitlity;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using System.Web;

namespace ATI.Loyalty.WebApp
{
    public partial class EditGroupPermissions : BasePage
    {
        #region " Variable, Properties and View State "


        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

        private List<BucketViewDefaultInfo> _bucketViewCollection
        {
            get
            {
                return (ViewState["MaintainListOfBucketsView"] != null) ? (List<BucketViewDefaultInfo>)ViewState["MaintainListOfBucketsView"] : null;
            }
            set
            {
                ViewState["MaintainListOfBucketsView"] = value;
            }
        }

        private List<BucketViewAdGroup> bucketViewDefaults
        {
            get
            {
                return (ViewState["MaintainBucketView"] != null) ? (List<BucketViewAdGroup>)ViewState["MaintainBucketView"] : null;
            }
            set
            {
                ViewState["MaintainBucketView"] = value;
            }
        }

        private readonly BucketPermissionDal _bucketViewPermission = new BucketPermissionDal(LoggingManagerSerilog.Log, GlobalConstants.PennDB);

        #endregion

        #region " Page Level Button Events "

        private void RemoveActiveCssOnTabs()
        {
            Btneditfns.RemoveCssClass("active");
            Btneditsites.RemoveCssClass("active");
            Btneditlocation.RemoveCssClass("active");
            btnCopyPermissions.RemoveCssClass("active");
            btnBucketAssociation.RemoveCssClass("active");
        }
        protected void btnBucketAssociation_Click(object sender, EventArgs e)
        {
            try
            {
                RemoveActiveCssOnTabs();
                btnBucketAssociation.AddCssClass(" active");
                tdfns.Visible = false;
                pnltdfns.Visible = false;
                tdsites.Visible = false;
                pnltdsites.Visible = false;
                tdloc.Visible = false;
                pnltdloc.Visible = false;
                tdCopyPermissions.Visible = false;
                pnltdCopyPermissions.Visible = false;
                tdBucketAssociation.Visible = true;
                pnltdBucketAssociation.Visible = true;
                txtBcktPrmsnFltr.Text = string.Empty;
                lblMessage.Text = string.Empty;

                long? AdGroupValue = Convert.ToInt64(ddlUsergrp.SelectedValue);
                AdGroupValue = AdGroupValue == 0 ? (long?)null : AdGroupValue;
                GetBucketViewPermissionFromDB(AdGroupValue);
                BindParentBucketViewGrid();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnPrmsnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                long? menuIdValue = null;
                if(long.TryParse(querystringMenuId, out long parsedMenuIdValue))
                {
                    menuIdValue = parsedMenuIdValue;
                }
                long? AdGroupValue = Convert.ToInt64(ddlUsergrp.SelectedValue);
                AdGroupValue = AdGroupValue == 0 ? (long?)null : AdGroupValue;
                string exceptionResult = string.Empty;
                List<BucketViewAdGroup> bucketViewAdGroups = GetAllCheckedBucketViewValue(AdGroupValue);
                DataTable dataTable = ConversionHelper.ToDataTable(bucketViewAdGroups);
                DataColumnCollection columnCollection = dataTable.Columns;
                if (columnCollection.Contains("ADGroupID"))
                {
                    columnCollection.Remove("ADGroupID");
                }
                long result = _bucketViewPermission.ADGroupBucketViewPermission_InsAndUpdate(AdGroupValue.ToString(), dataTable, out exceptionResult,
                    SessionUserId, menuIdValue);
                if (result.Equals(-1))
                {

                    lblMessage.Text = (string)GetLocalResourceObject("Save_Message");
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    txtBcktPrmsnFltr.Text = string.Empty;
                    _bucketViewCollection = null;
                    bucketViewDefaults = null;
                    GetBucketViewPermissionFromDB(AdGroupValue);
                    BindParentBucketViewGrid();
                }
                else
                {
                    txtBcktPrmsnFltr.Text = string.Empty;
                    lblMessage.Text = exceptionResult;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = (string)GetLocalResourceObject("Save_Error");
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnBcktCancel_Click(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            txtBcktPrmsnFltr.Text = string.Empty;
            long? AdGroupValue = Convert.ToInt64(ddlUsergrp.SelectedValue);
            AdGroupValue = AdGroupValue == 0 ? (long?)null : AdGroupValue;
            GetBucketViewPermissionFromDB(AdGroupValue);
            BindParentBucketViewGrid();
        }

        protected void btnPrmsnSrch_Click(object sender, EventArgs e)
        {
            try
            {
                BucketViewDefaultBucketView viewDefaultBucketView = new BucketViewDefaultBucketView(SessionUserId);
                _bucketViewCollection = viewDefaultBucketView.GetBucketViewDefaultInfos();
                List<BucketViewDefaultInfo> bucketViewList = _bucketViewCollection;

                _bucketViewCollection = new List<BucketViewDefaultInfo>();
                _bucketViewCollection = bucketViewList.Where(x => x.DisplayName.ToUpper().Contains(txtBcktPrmsnFltr.Text.Trim().ToUpper())).ToList();

                lblMessage.Text = string.Empty;
                long? AdGroupValue = Convert.ToInt64(ddlUsergrp.SelectedValue);
                AdGroupValue = AdGroupValue == 0 ? (long?)null : AdGroupValue;
                GetBucketViewPermissionFromDB(AdGroupValue);
                BindParentBucketViewGrid();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion

        #region " Hierarchichal Grid View Event "

        public string MyNewRow(object bucketId, object bucketViewType)
        {
            string formatedString = string.Empty;
            if (bucketViewType.ToString().Equals((string)GetLocalResourceObject("BucketType1"), StringComparison.InvariantCultureIgnoreCase))
            {
                formatedString = String.Format(@"</td></tr><tr id ='tr{0}' class='collapsed-row'><td></td><td colspan='100' style='padding:0px; margin:0px;'>", bucketId);
            }
            if (bucketViewType.ToString().Equals((string)GetLocalResourceObject("BucketType2"), StringComparison.InvariantCultureIgnoreCase))
            {
                formatedString = String.Format(@"</td></tr>", bucketId);
            }
            return formatedString;
        }

        protected void grdBcktAssociation_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int bucketViewId = Convert.ToInt32(grdPrntBckt.DataKeys[e.Row.RowIndex].Value);
                var chldGrdBckts = (GridView)e.Row.FindControl("chldGrdBckts");

                List<BucketInfoPermission> bucketInfos = BindChildBucketViewGrid(bucketViewId);
                chldGrdBckts.DataSource = bucketInfos;
                chldGrdBckts.DataBind();

                foreach (GridViewRow chldRw in chldGrdBckts.Rows)
                {
                    int childbucketVwID = Convert.ToInt32(chldGrdBckts.DataKeys[chldRw.RowIndex].Values[0]);
                    var result = bucketInfos.Single(xc => xc.BucketInfoId == childbucketVwID);
                    (chldRw.FindControl("chkChld") as CheckBox).Checked = result.IsActive;
                }
            }
        }
        #endregion

        #region " Bind/Get Page Data  "

        private void BindParentBucketViewGrid()
        {
            try
            {

                if (_bucketViewCollection == null || string.IsNullOrEmpty(txtBcktPrmsnFltr.Text.Trim()))
                {
                    BucketViewDefaultBucketView viewDefaultBucketView = new BucketViewDefaultBucketView(SessionUserId);
                    _bucketViewCollection = viewDefaultBucketView.GetBucketViewDefaultInfos();
                }
                List<BucketViewDefaultInfo> bucketViewList = _bucketViewCollection;

                var bucketViews = new List<BucketViewPermission>();
                if (bucketViewList != null && bucketViewList.Count > 0)
                {
                    bucketViewList.ForEach(b =>
                    {
                        bucketViews.Add(new BucketViewPermission()
                        {
                            BucketViewId = b.Id,
                            BucketViewName = b.DisplayName,
                            BucketViewType = (b.IsDefault) ? (string)GetLocalResourceObject("BucketType2") : (string)GetLocalResourceObject("BucketType1")
                        });
                    });
                }

                grdPrntBckt.DataSource = bucketViews;
                grdPrntBckt.DataBind();
                CheckBox ChkBoxHeader = (CheckBox)grdPrntBckt.HeaderRow.FindControl("chkPrntchkdAll");
                if (bucketViewDefaults != null)
                {
                    ChkBoxHeader.Checked = (bucketViewDefaults.All(x => x.IsActive)) ? true : false;
                }
                foreach (GridViewRow row in grdPrntBckt.Rows)
                {
                    int bucketViewId = Convert.ToInt32(grdPrntBckt.DataKeys[row.RowIndex].Values[0]);
                    string BucketViewType = (row.FindControl("hdnBcktVwTpe") as HiddenField).Value;

                    if (BucketViewType.Equals((string)GetLocalResourceObject("BucketType2"), StringComparison.InvariantCultureIgnoreCase))
                    {
                        (row.FindControl("chkPrntRow") as CheckBox).Checked = GetBucketViewIsActiveFromDB(bucketViewId);
                    }
                    if (BucketViewType.Equals((string)GetLocalResourceObject("BucketType1"), StringComparison.InvariantCultureIgnoreCase))
                    {
                        List<BucketInfoPermission> lstbckt = BindChildBucketViewGrid(bucketViewId);

                        if (lstbckt.Any(x => x.IsActive == false))
                        {
                            (row.FindControl("chkPrntRow") as CheckBox).Checked = false;
                        }
                        else
                        {
                            (row.FindControl("chkPrntRow") as CheckBox).Checked = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private List<BucketInfoPermission> BindChildBucketViewGrid(int bucketViewID)
        {
            if(bucketViewID == 319)
            {

            }
            var bucketViewsInfo = new List<BucketInfoPermission>();
            try
            {
                var bucketViewInfo = _bucketViewCollection.Where(xc => xc.Id == bucketViewID && xc.DefaultBucketView != null && xc.DefaultBucketView.Count() > 0);
                if (bucketViewInfo != null)
                {
                    bucketViewInfo.ToList().ForEach(b =>
                    {
                        if (!b.IsDefault && b.DefaultBucketView.Count > 0)
                        {
                            b.DefaultBucketView.ToList().ForEach(buc =>
                            {
                                bucketViewsInfo.Add(new BucketInfoPermission()
                                {
                                    BucketViewId = b.Id,
                                    BucketInfoId = buc.Id,
                                    BucketName = buc.Name,
                                    IsActive = GetBucketViewIsActiveFromDB(buc.Id),
                                    IsConsolidated = b.IsDefault
                                });
                            });
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return bucketViewsInfo;
        }

        private List<BucketViewAdGroup> GetAllCheckedBucketViewValue(long? AdGroupId)
        {
            List<BucketViewAdGroup> bucketViewAds = new List<BucketViewAdGroup>();
            List<BucketViewAdGroup> noDuplicatebucketViewAds = new List<BucketViewAdGroup>();
            if (grdPrntBckt.Rows.Count > 0)
            {
                foreach (GridViewRow prntRw in grdPrntBckt.Rows)
                {
                    BucketViewAdGroup viewAdGroup = new BucketViewAdGroup();
                    int bucketViewId = Convert.ToInt32(grdPrntBckt.DataKeys[prntRw.RowIndex].Values[0]);
                    string BucketViewType = (prntRw.FindControl("hdnBcktVwTpe") as HiddenField).Value;
                    bool IsChecked = (prntRw.FindControl("chkPrntRow") as CheckBox).Checked;
                    var chldGrdView = (GridView)prntRw.FindControl("chldGrdBckts");

                    if (BucketViewType.Equals((string)GetLocalResourceObject("BucketType1"), StringComparison.InvariantCultureIgnoreCase))
                    {
                        foreach (GridViewRow chldRw in chldGrdView.Rows)
                        {
                            BucketViewAdGroup viewChldGroup = new BucketViewAdGroup();
                            int bucketViewChildId = Convert.ToInt32(chldGrdView.DataKeys[chldRw.RowIndex].Values[0]);
                            bool IsChldChecked = (chldRw.FindControl("chkChld") as CheckBox).Checked;
                            viewChldGroup.BucketViewId = bucketViewChildId;
                            viewChldGroup.IsActive = IsChldChecked;
                            bucketViewAds.Add(viewChldGroup);
                        }
                    }
                    if (BucketViewType.Equals((string)GetLocalResourceObject("BucketType2"), StringComparison.InvariantCultureIgnoreCase))
                    {
                        //viewAdGroup.ADGroupID = AdGroupId;
                        viewAdGroup.BucketViewId = bucketViewId;
                        viewAdGroup.IsActive = IsChecked;
                        bucketViewAds.Add(viewAdGroup);
                    }
                }
                //Remove duplicate items from list
                noDuplicatebucketViewAds = bucketViewAds.GroupBy(i => i.BucketViewId).Select(g => g.First()).ToList();
            }

            return noDuplicatebucketViewAds;
        }

        private bool GetBucketViewIsActiveFromDB(int bucketViewId)
        {
            bool IsActive = false;
            if (bucketViewDefaults == null)
            {
                long? AdGroupValue = Convert.ToInt64(ddlUsergrp.SelectedValue);
                AdGroupValue = AdGroupValue == 0 ? (long?)null : AdGroupValue;
                GetBucketViewPermissionFromDB(AdGroupValue);
            }
            IsActive = bucketViewDefaults.Where(xc => xc.BucketViewId == bucketViewId).Select(x => x.IsActive).FirstOrDefault();
            return IsActive;
        }

        private List<BucketViewAdGroup> GetBucketViewPermissionFromDB(long? AdGroupValue)
        {
            List<BucketViewAdGroup> bucketViewAdGroups = new List<BucketViewAdGroup>();
            bucketViewAdGroups = bucketViewDefaults = _bucketViewPermission.GetAllBucketViewAdGroup(new List<long> { AdGroupValue.Value });
            return bucketViewAdGroups;
        }

        #endregion

    }
}