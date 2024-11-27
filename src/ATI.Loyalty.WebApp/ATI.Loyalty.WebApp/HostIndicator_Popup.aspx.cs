using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business.CacheHelper;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp
{
    public partial class HostIndicator_Popup : BasePage
    {
        

        readonly HostDetailDAL _dal = new HostDetailDAL();
        readonly HostPlayerDetailDAL _hostPlayerDetailDal = new HostPlayerDetailDAL();
        readonly string hostButtonSelectedClass = "hostButtonSelected";
        readonly string hostButtonNotSelectedClass = "hostButtonNotSelected";
        GroupPermissionInfo _objGroupPermission;
        IExclusionManager _exclusionManager;
        private long PlayerId
        {
            get { return (ViewState["PlayerId"] != null) ? Convert.ToInt64(ViewState["PlayerId"]) : 0; }
            set { ViewState["PlayerId"] = value; }
        }
        private long PropertyId
        {
            get { return (ViewState["PropertyId"] != null) ? Convert.ToInt64(ViewState["PropertyId"]) : 0; }
            set { ViewState["PropertyId"] = value; }
        }
        private DataSet AllPropertiesDS
        {
            get { return (ViewState["AllPropertiesDS"] != null) ? (DataSet) ViewState["AllPropertiesDS"] : new DataSet(); }
            set { ViewState["AllPropertiesDS"] = value; }
        }
        private DataSet FilteredPropertiesDS
        {
            get { return (ViewState["FilteredPropertiesDS"] != null) ? (DataSet)ViewState["FilteredPropertiesDS"] : new DataSet(); }
            set { ViewState["FilteredPropertiesDS"] = value; }
        }
        private DataSet AllHostWithLocationConcatDS
        {
            get { return (ViewState["AllHostWithLocationConcatDS"] != null) ? (DataSet)ViewState["AllHostWithLocationConcatDS"] : new DataSet(); }
            set { ViewState["AllHostWithLocationConcatDS"] = value; }
        }
        private string UserId
        {
            get { return (ViewState["UserId"] != null) ? Convert.ToString(ViewState["UserId"]) : ""; }
            set { ViewState["UserId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (!IsPostBack)
            {
                if (Session["UserSessionData"] != null)
                {
                    UserId = ((SessionInfo)Session["UserSessionData"]).LoginName;
                }

                if (Request.QueryString["PlayerID"] != null)
                {
                    PlayerId = Convert.ToInt64(Request.QueryString["PlayerID"]);
                    BindHostsByPlayerId(PlayerId, true);
                    pnlHostDetails.Visible = false;
                }
            }
        }

        protected void lnkBtnHostName_OnCommand(object sender, CommandEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
            {
                BindHostDetail(Convert.ToInt64(e.CommandArgument));
            }
        }

        private static object GetSafeValue(DataRow dr, string fieldName)
        {
            try
            {
                var value = dr.Field<object>(fieldName);
                return value;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSafeValue", "HostIndicator_Popup", ex.ToString());
            }
            return string.Empty;
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            pnlHostDetails.Visible = false;
            pnlHosts.Visible = true;
        }        

        protected void lnkBtnPlayerHosts_Click(object sender, EventArgs e)
        {
            BindPropertyHosts();
        }

        protected void lnkBtnPlayerHostsAll_Click(object sender, EventArgs e)
        {
            BindAllHosts();
        }

        protected void btnResetPrimaryHost_Click(object sender, EventArgs e)
        {
            BindAllHosts();
        }

        protected void btnSavePrimaryHost_Click(object sender, EventArgs e)
        {
            PlayerRestriction primaryHostRestricted = new PlayerRestriction();
            PlayerRestriction hostRestricted = new PlayerRestriction();
            string message = string.Empty;

            if (Session["DefaultProp"] != null)
            {
                PropertyId = Convert.ToInt64(Session["DefaultProp"]);
                _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
                primaryHostRestricted = _exclusionManager.GetPlayerRestriction(PropertyId, PlayerId, Restrictions.AssignPrimaryHost, DateTime.Now, _objGroupPermission.DAPOVERRIDE);
                hostRestricted = _exclusionManager.GetPlayerRestriction(PropertyId, PlayerId, Restrictions.AssignHost, DateTime.Now, _objGroupPermission.DAPOVERRIDE);
            }

            bool isDap = primaryHostRestricted.IsRestricted || hostRestricted.IsRestricted;
            if(primaryHostRestricted.IsRestricted && primaryHostRestricted.ExclusionPlan != null)
            {
                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, primaryHostRestricted.ExclusionPlan.ExclusionPlanName);
            }
            else if (hostRestricted.IsRestricted && hostRestricted.ExclusionPlan != null)
            {
                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, hostRestricted.ExclusionPlan.ExclusionPlanName);
            }
            else
            {
                message = GlobalConstants.FUNCTIONNOTALLOWED;
            }
            message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);

            bool isDeceased = SessonValueAsBool(GlobalConstants.DECEASED);
            bool isMerge = SessonValueAsBool(GlobalConstants.MERGEPLAYER);

            if (isDap || isDeceased || isMerge)
            {
                BindAllHosts();
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalConstants.PRIMARYHOSTASSIGNMENT, method, true);
            }
            else
            {
                long saved = 1;
                var dtPrimaryHosts = new DataTable();
                dtPrimaryHosts.Columns.Add("HostTypeId", typeof(long));
                dtPrimaryHosts.Columns.Add("HostId", typeof(long));
                string selectedHosts = hdnHostIds.Value;
                if (selectedHosts.Length > 0)
                {
                    selectedHosts = selectedHosts.Remove(selectedHosts.Length - 1);
                    string[] strArrayofHosts = selectedHosts.Split('~');
                    if (strArrayofHosts.Length > 0)
                    {
                        foreach (string str in strArrayofHosts)
                        {
                            string[] strHosts = str.Split(',');
                            if (strHosts.Length > 0)
                            {
                                dtPrimaryHosts.Rows.Add(strHosts[0], strHosts[1]);
                            }
                        }
                    }
                }
                if (dtPrimaryHosts.Rows.Count > 0)
                {

                    long? sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
                    saved = _hostPlayerDetailDal.PlayerHostDetail_Primary_Update(PlayerId, UserId, sourcePropertyID, dtPrimaryHosts);
                }
                if (saved > 0)
                {
                    BindHostsByPlayerId(PlayerId, false);
                    lblSaveMessage.Text = GlobalConstants.SuccessMessage;
                    lblSaveMessage.ForeColor = Color.Green;
                    InvalidateCache();
                }
                else
                {
                    lblSaveMessage.Text = GlobalConstants.PrimaryHostFailureMessage;
                    lblSaveMessage.ForeColor = Color.Red;
                }
            }
        }
        
        private void BindHostsByPlayerId(long playerId, bool IsPageLoad)
        {
            DataSet ds = _dal.GetHostsByPlayerId(playerId);
            DataSet newDS = ds;

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                AllPropertiesDS = ds;

                if (Session["DefaultProp"] != null)
                {
                    try
                    {
                        PropertyId = Convert.ToInt64(Session["DefaultProp"]);
                    }
                    catch { }
                    var strExpr = "PropertyID = " + PropertyId;
                    var dv = ds.Tables[0].DefaultView;
                    dv.RowFilter = strExpr;
                    newDS = new DataSet();
                    var newDT = dv.ToTable();
                    newDS.Tables.Add(newDT);
                    FilteredPropertiesDS = newDS;

                    if (newDS.Tables[0].Rows.Count > 0 && IsPageLoad)
                    {
                        BindPropertyHosts();
                    }
                    else
                    {
                        UpdateDataSetGroupByLocation();
                        newDS = AllHostWithLocationConcatDS;
                        BindAllHosts();
                    }
                }
                BindPrimaryHostGrid();
            }
            else
            {
                lblNotFound.Visible = true;
            }
        }

        /// <summary>
        /// Binds the host detail.
        /// </summary>
        /// <param name="hostId">The host identifier.</param>
        private void BindHostDetail(long hostId)
        {
            try
            {
                var host = _hostPlayerDetailDal.GetHostDetail(hostId);
                if (host != null && host.Tables.Count > 0 && host.Tables[0].Rows.Count > 0)
                {
                    var dr = host.Tables[0].Rows[0];
                    txtFName.Text = Convert.ToString(GetSafeValue(dr, "FirstName"));
                    txtLName.Text = Convert.ToString(GetSafeValue(dr, "LastName"));
                    txtMName.Text = Convert.ToString(GetSafeValue(dr, "MiddleName"));
                    txtDescription.Text = Convert.ToString(GetSafeValue(dr, "Description"));
                    txtEmailAddress.Text = Convert.ToString(GetSafeValue(dr, "Email"));
                    txtMobile.Text = Convert.ToString(GetSafeValue(dr, "MobileTelephone"));
                    txtExt.Text = Convert.ToString(GetSafeValue(dr, "OfficeTelephoneExtension"));
                    txtTelephone.Text = Convert.ToString(GetSafeValue(dr, "OfficeTelephone"));
                    txtHostType.Text = Convert.ToString(GetSafeValue(dr, "HostType"));
                    txtURL.Text = Convert.ToString(GetSafeValue(dr, "URL"));
                    var btImage = (byte[])GetSafeValue(dr, "Photo");

                    if (btImage != null)
                    {
                        string base64String = string.Format("data:image/jpeg;base64,{0}", Convert.ToBase64String(btImage));
                        imgHost.Attributes.Add("src", base64String);
                    }
                    else
                    {
                        imgHost.Attributes.Add("src", "Images/Hosts/demo-img.jpg");
                    }
                    pnlHostDetails.Visible = true;
                    pnlHosts.Visible = false;
                    divPrimaryHostAction.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindHostDetail", "HostIndicator_Popup", ex.Message);
            }
        }
        private void UpdateDataSetGroupByLocation()
        {
            var ds = new DataSet();
            DataTable dt = AllPropertiesDS.Tables[0];
            dt = dt.AsEnumerable()
                    .GroupBy(x => new
                    {
                        ID = x.Field<long>("ID"),
                        PlayerID = x.Field<long>("PlayerID"),
                        FirstName = x.Field<string>("FirstName"),
                        HostType = x.Field<string>("HostType"),
                        HostTypeID = x.Field<long>("HostTypeID"),
                        IsPrimary = x.Field<bool>("IsPrimary"),
                    })
                    .Select(x =>
                    {
                        var row = dt.NewRow();
                        row["ID"] = x.Key.ID;
                        row["PlayerID"] = x.Key.PlayerID;
                        row["FirstName"] = x.Key.FirstName;
                        row["HostType"] = x.Key.HostType;
                        row["HostTypeID"] = x.Key.HostTypeID;
                        row["IsPrimary"] = x.Key.IsPrimary;
                        row["Location"] = string.Join(", ", x.Select(z => z.Field<string>("Location")));
                        return row;
                    }).CopyToDataTable();

            ds.Tables.Add(dt);
            AllHostWithLocationConcatDS = ds;
        }
        private void BindPrimaryHostGrid()
        {
            if (AllHostWithLocationConcatDS.Tables.Count == 0)
                UpdateDataSetGroupByLocation();

            DataView dvPrimary = new DataView(AllHostWithLocationConcatDS.Tables[0]);
            dvPrimary.RowFilter = "IsPrimary = 1";

            if (dvPrimary.Count > 0)
            {
                divPrimaryHost.Visible = true;
                grdPrimaryHosts.DataSource = dvPrimary;
                grdPrimaryHosts.DataBind();
            }
            else
            {
                divPrimaryHost.Visible = false;
            }
        }
        private void BindPropertyHosts()
        {
            lnkBtnPlayerHosts.CssClass = hostButtonSelectedClass;
            lnkBtnPlayerHostsAll.CssClass = hostButtonNotSelectedClass;

            if (FilteredPropertiesDS.Tables.Count > 0 && FilteredPropertiesDS.Tables[0].Rows.Count > 0)
            {
                grdHosts.DataSource = FilteredPropertiesDS.Tables[0];
                lblNotFound.Visible = false;
            }
            else
            {
                grdHosts.DataSource = null;
                lblNotFound.Visible = true;
            }

            grdHosts.DataBind();
            grdHosts.Columns[3].Visible = false;
            divPrimaryHostAction.Visible = false;
            lblSaveMessage.Text = "";
        }
        private void BindAllHosts()
        {
            lnkBtnPlayerHosts.CssClass = hostButtonNotSelectedClass;
            lnkBtnPlayerHostsAll.CssClass = hostButtonSelectedClass;

            if (AllHostWithLocationConcatDS.Tables.Count > 0 && AllHostWithLocationConcatDS.Tables[0].Rows.Count > 0)
            {
                grdHosts.DataSource = AllHostWithLocationConcatDS.Tables[0];
                lblNotFound.Visible = false;
            }
            else
            {
                grdHosts.DataSource = null;
                lblNotFound.Visible = true;
            }

            grdHosts.DataBind();
            grdHosts.Columns[3].Visible = true;
            divPrimaryHostAction.Visible = true;
            lblSaveMessage.Text = "";

            if (!_objGroupPermission.ASSIGNPRIMARYHOST)
            {
                btnSavePrimaryHost.Enabled = false;
                btnResetPrimaryHost.Enabled = false;
                foreach (GridViewRow row in grdHosts.Rows)
                {
                    var rbtnPrimary = ((RadioButton)row.FindControl("rbtnPrimary"));
                    if (rbtnPrimary != null)
                    {
                        rbtnPrimary.Enabled = false;
                    }
                }
            }

        }

        private bool SessonValueAsBool(string sessionValue)
        {
            return string.IsNullOrEmpty(Convert.ToString(Session[sessionValue])) ? false : (bool)Session[sessionValue];
        }

        private void InvalidateCache()
        {
            //Invalidating Cache
            List<string> cacheKey = new List<string>
                                    {
                                        Session["str_UniversalPlayerId"] != null ? Session["str_UniversalPlayerId"].ToString().Trim() :"" + "-" + ATI.Loyalty.Models.Constants.CacheKey.PlayerInfo
                                    };
            try
            {
                CachingHelper.InvalidatePlayerInfoCache(cacheKey);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog($"Invalidating cache - SyncPlayer for key {string.Join(",", cacheKey)}", GetType().Name, ex.Message);
            }
        }
    }
}