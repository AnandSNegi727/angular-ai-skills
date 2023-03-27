using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using BUSINESS.Manager;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Common;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using System.Diagnostics;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageGroups : BasePage
    {
        #region Variables, Properties & Objects
        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;
        IExclusionManager _exclusionManager;
        long _propertyId;
        private readonly GroupManager _objManager = new GroupManager();
        private readonly PropertyManager _objPropertyManager = new PropertyManager();
        private readonly PlayerManager _objPlayerManager = new PlayerManager();
        private readonly MergeAccountInquiryManager _objMergeAccountInquiryManager = new MergeAccountInquiryManager();
        private const string PlayerGroups = "-PlayerGroups";
        private const string PlayerInfo = "PlayerInfo";

        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }

        private GroupMultiplier _groupMultiplier
        {
            get { return (GroupMultiplier)ViewState["GroupMultiplier"]; }
            set { ViewState["GroupMultiplier"] = value; }
        }
        private long _groupId
        {
            get { return (long)ViewState["groupId"]; }
            set { ViewState["groupId"] = value; }
        }
        private const string DEFAULT_PROP = "DefaultProp";
        #endregion Variables, Properties & Objects

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            ContentPlaceHolder myPlaceHolder = (ContentPlaceHolder)Master.FindControl("ContentPlaceHolder1");

            #region Permissions
            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (Session["UserSessionData"] != null)
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];

            if (!_objGroupPermission.GROUPSVIEW)
            {
                const string msg = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Offer Disclaimers", "PumaMessage('" + msg + "', 'Manae Groups');", true);
                return;
            }
            #endregion

            if (!IsPostBack)
            {
                lblErrorMessage.Text = "";
                EnableDisableControls(false);
                ClearControls();
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                ApplyListBoxFilter();
                _groupMultiplier = new GroupMultiplier();
            }
        }
        #endregion

        #region Custom Methods
        private void ClearControls()
        {
            dvGroupId.Visible = false;
            hidID.Value = "0";
            lblGroupErrorMsg.Text = string.Empty;
            lstGroups.SelectedIndex = -1;
            txtGroupName.Text = string.Empty;
            chkGroupActive.Checked = false;
            txtGroupDiscription.Text = string.Empty;
            txtGroupFromDate.Text = string.Empty;
            txtGroupToDate.Text = string.Empty;
            ddlProperty.SelectedIndex = -1;
            hdnSelectedBucket.Value = string.Empty;
            lblPointMultiplier.Text = "None";
            lblPlayerCount.Text = "0";
            int count = ddlProperty.Items.Count;
            for (int i = 0; i < count; i++)
            {
                if (ddlProperty.Items[i].Selected == true)
                {
                    ddlProperty.Items[i].Selected = false;
                }
            }
            InvitedPlayers = new Dictionary<string, PlayerGroupUpload>();
            btnPlayerList.Enabled = false;
            _groupMultiplier = null;
            txtPlayerId.Text = string.Empty;
            txtFindPlayerId.Text = string.Empty;
        }

        private void EnableDisableControls(bool isControlEnabled)
        {
            pnlControl.Enabled = isControlEnabled;
            btnSave.Enabled = isControlEnabled;
            btnCancel.Enabled = isControlEnabled;
            btnPointMultiplier.Enabled = isControlEnabled;
        }

        /// <summary>
        /// Validate data before save.
        /// </summary>
        /// <returns></returns>
        private string ValidateBeforeSave()
        {
            var sb = new StringBuilder();
            try
            {
                var ds = _objManager.IsGroupAlreadyExists(txtGroupName.Text, Convert.ToInt64(hidID.Value));
                if (string.IsNullOrEmpty(txtGroupName.Text))
                    sb.AppendLine(Localize("ValidGroupNameError"));
                else if (ds.Tables[0].Rows.Count > 0 && Convert.ToInt64(ds.Tables[0].Rows[0][0]) == 1)
                    sb.AppendLine(Localize("DuplicateGroupNameError"));
                if (string.IsNullOrEmpty(txtGroupFromDate.Text))
                    sb.AppendLine(Localize("InvalidFromDateError"));
                if (string.IsNullOrEmpty(txtGroupToDate.Text))
                    sb.AppendLine(Localize("InvalidToDateError"));
                if (!string.IsNullOrEmpty(txtGroupFromDate.Text) && !string.IsNullOrEmpty(txtGroupToDate.Text) && Convert.ToDateTime(txtGroupToDate.Text) < Convert.ToDateTime(txtGroupFromDate.Text))
                    sb.AppendLine(Localize("InvalidDateError"));
                bool isPropertySelected = false;
                int count = ddlProperty.Items.Count;
                for (int i = 0; i < count; i++)
                {
                    if (ddlProperty.Items[i].Selected == true)
                    {
                        isPropertySelected = true;
                        break;
                    }
                }
                if(!isPropertySelected)
                sb.AppendLine(Localize("InvalidPropertyError"));
                return sb.ToString().Replace(Environment.NewLine, "<br />");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return string.Empty;
            }
        }
        #endregion

        #region Get / Display
        private void BindProperties()
        {
            try
            {
                ddlProperty.DataSource = _objPropertyManager.GetAllProperty(0);
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDropDown", "ManageGroups", ex.Message);
            }
        }

        private void BindSideList(GroupDetail objEntity)
        {
            lstGroups.DataSource = _objManager.GetGroups(objEntity).OrderBy(x => x.Name);
            lstGroups.DataTextField = "Name";
            lstGroups.DataValueField = "Id";
            lstGroups.DataBind();
        }

        private void BindData(long id)
        {
            try
            {                
                ClearMultiplierControls();
                hidID.Value = Convert.ToString(id);
                var result = _objManager.GetGroups(new GroupDetail { Id = id }).SingleOrDefault();
                BindProperties();
                if (result != null)
                {
                    dvGroupId.Visible = true;
                    _groupId = result.Id;
                    txtGroupId.Text = Convert.ToString(_groupId);
                    txtGroupName.Text = result.Name;
                    txtGroupDiscription.Text = result.GroupDescription;
                    txtGroupFromDate.Text = result.FromDate.ToShortDateString();
                    txtGroupToDate.Text = result.ToDate.ToShortDateString();
                    chkGroupActive.Checked = result.Active ?? false;
                    lblPointMultiplier.Text = "None";
                    _groupMultiplier = _objManager.GetGroupMultiplierDetail(_groupId);
                    if (_groupMultiplier != null)
                    {
                        lblPointMultiplier.Text = _groupMultiplier.Name;
                    }

                    lblPlayerCount.Text = Convert.ToString(_objManager.GetPlayerCount(new GroupDetail { Id = Convert.ToInt64(hidID.Value) }));
                    var properties = _objPropertyManager.GetAllProperty(0);
                    hdnSelectedBucket.Value = result.PropertyIds;

                    //Commented by ks bcz of mew multiselect drop down 

                    //var selectedPropertyIds = result.PropertyIds.Split(',');
                    //if (selectedPropertyIds.Length > 0)
                    //{
                    //    for (int m = 0; m <= selectedPropertyIds.Length - 1; m++)
                    //    {
                    //        for (int i = 0; i <= ddlProperty.Items.Count - 1; i++)
                    //        {
                    //            if (ddlProperty.Items[i].Value == selectedPropertyIds[m].TrimStart())
                    //            {
                    //                ddlProperty.Items[i].Selected = true;
                    //            }
                    //        }
                    //    }
                    //}

                    if (_objManager.GetPlayerListByGroup(_groupId).Tables[0].Rows.Count > 0)
                    {
                        btnPlayerList.Enabled = true;
                    }
                    else
                    {
                        btnPlayerList.Enabled = false;
                    }
                }
				else
				{
                    dvGroupId.Visible = false;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "ManageGroups", ex.Message);
            }
        }
        #endregion

        #region Save / Updated
        protected void btnAddGroupType_Click(object sender, EventArgs e)
        {
            _groupId = 0;
            lblGroupErrorMsg.Text = string.Empty;
            ClearControls();
            EnableDisableControls(_objGroupPermission.GROUPSEDIT);
            chkGroupActive.Checked = true;
            BindProperties();
            if (_objManager.GetPlayerListByGroup(_groupId).Tables[0].Rows.Count > 0)
            {
                btnPlayerList.Enabled = true;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string error = ValidateBeforeSave();
                if (!string.IsNullOrEmpty(error))
                {
                    ShowMessage(false, error);                    
                }
                else
                {
                    lblGroupErrorMsg.Text = string.Empty;
                    var objEntity = new GroupDetail
                    {
                        Id = Convert.ToInt64(hidID.Value),
                        Name = txtGroupName.Text,
                        GroupDescription = txtGroupDiscription.Text,
                        FromDate = Convert.ToDateTime(txtGroupFromDate.Text),
                        ToDate = Convert.ToDateTime(txtGroupToDate.Text),
                        Active = chkGroupActive.Checked,
                        UpdatedBy = _objSessionInfo.LoginName,
                        UpdatedDate = DateTime.Now,
                        CreatedBy = _objSessionInfo.LoginName,
                        CreatedDate = DateTime.Now,
                        GroupMultiplier = _groupMultiplier

                    };

                    string properties = string.Empty;

                    if (ddlProperty.Items.Count > 0)
                    {
                        var propertList = hdnSelectedBucket.Value.Split(',').ToList();
                        properties = string.Join(",", propertList);
                        objEntity.PropertyIds = properties;
                    }



                    //TODO
 
                    var _out = hidID.Value == "0"
                        ? _objManager.InsertGroup(objEntity)
                        : _objManager.UpdateGroup(objEntity);

                    if (_out > 0)
                    {
                        if (InvitedPlayers != null && InvitedPlayers.Count > 0)
                        {
                            InvitedPlayers = InvitedPlayers.Select(x => { x.Value.GroupID = _out; return x; }).ToDictionary(x => x.Key, v => v.Value);
                            _objManager.InsertGroupPlayer(InvitedPlayers, _objSessionInfo.LoginName);
                        }
                        string message = string.Format("Record {0} successfully", (hidID.Value == "0" ? "inserted" : "updated"));
                        #region Invalidate Cache for Player Groups
                        DataSet ds = _objManager.GetPlayerListByGroup(Convert.ToInt64(hidID.Value));
                        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                InvitedPlayers.Add(dr["UniversalPlayerID"].ToString(), new PlayerGroupUpload());
                            }
                        }

                        InvalidateCache(InvitedPlayers);
                        #endregion
                        ClearControls();
                        EnableDisableControls(false);
                        ApplyListBoxFilter();
                        ShowMessage(true, message);                        
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divPointMultiplierPopup');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageGroups", ex.Message);
            }
        }


        protected void btnPointSave_Click(object sender, EventArgs e)
        {
            try
            {
                _groupMultiplier = new GroupMultiplier
                {
                    Name = txtPointName.Text.Trim(),
                    Description = txtPointDescription.Text.Trim(),
                    Basis = txtBasis.Text.Trim() != "" ? Convert.ToDecimal(txtBasis.Text.Trim()) : 0,
                    Factor = txtFactor.Text.Trim() != "" ? Convert.ToDecimal(txtFactor.Text.Trim()) : 0,
                    Active = Convert.ToBoolean(chkPointName.Checked)
                };
                lblPointMultiplier.Text = txtPointName.Text.Trim();
                UpdatePanel1.Update();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divPointMultiplierPopup');", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPointSave_Click", "ManageGroups", ex.Message);
            }


        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstGroups.SelectedIndex = -1;
            ClearControls();
            EnableDisableControls(false);
        }

        protected void btnPointCancel_Click(object sender, EventArgs e)
        {
            ClearMultiplierControls();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divPointMultiplierPopup');", true);
        }
        #endregion

        #region Filter Criteria

        protected void lstGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblGroupErrorMsg.Text = string.Empty;
                BindData(Convert.ToInt64(lstGroups.SelectedValue));
                btnSave.Enabled = _objGroupPermission.GROUPSEDIT;
                EnableDisableControls(_objGroupPermission.GROUPSEDIT);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstGroups_SelectedIndexChanged", "ManageGroups", ex.Message);
            }
        }

        protected void btnActive_Click(object sender, EventArgs e)
        {
            try
            {
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                ApplyListBoxFilter();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnActive_Click", "ManageGroups", ex.Message);
            }
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            try
            {
                hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
                ApplyListBoxFilter();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnInactive_Click", "ManageGroups", ex.Message);
            }
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            try
            {
                hidActiveFilter.Value = ActiveFilter.All.ToString();
                ApplyListBoxFilter();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAll_Click", "ManageGroups", ex.Message);
            }
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ApplyListBoxFilter();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "ManageGroups", ex.Message);
            }
        }

        private void ApplyListBoxFilter()
        {
            try
            {
                ClearControls();
                EnableDisableControls(false);
                var objEntity = new GroupDetail();
                if (ddlStatus.SelectedItem.Text == ActiveFilter.Active.ToString())
                {
                    objEntity.Active = true;
                }
                else if (ddlStatus.SelectedItem.Text == ActiveFilter.Inactive.ToString())
                {
                    objEntity.Active = false;
                }
                else if (ddlStatus.SelectedItem.Text == ActiveFilter.All.ToString())
                {
                    objEntity.Active = null;
                }

                objEntity.Name = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null;
                BindSideList(objEntity);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ApplyListBoxFilter", "ManageGroups", ex.Message);
            }
        }
        #endregion

        #region Multiplier

        private void ClearMultiplierControls()
        {
            txtPointName.Text = txtGroupName.Text;
            txtPointDescription.Text = txtGroupDiscription.Text;
            txtPlayerId.Text = string.Empty;
            txtFindPlayerId.Text = string.Empty;
            if (_groupMultiplier == null)
            {
                txtBasis.Text = string.Empty;
                txtFactor.Text = string.Empty;
                chkPointName.Checked = true;
            }
            else
            {
                txtBasis.Text = String.Format("{0:0.00}", _groupMultiplier.Basis);
                txtFactor.Text = String.Format("{0:0.00}", _groupMultiplier.Factor);
                chkPointName.Checked = _groupMultiplier.Active;
            }

        }

        protected void btnPointMultiplier_Click(object sender, EventArgs e)
        {
            string error = ValidateBeforeSave();
            if (!string.IsNullOrEmpty(error))
            {
                ShowMessage(false, error);              
            }
            else
            {
                lblGroupErrorMsg.Text = string.Empty;
                if (_groupId != 0 && _groupMultiplier != null)
                {
                    txtPointName.Text = txtGroupName.Text;
                    txtPointDescription.Text = txtGroupDiscription.Text;
                    txtBasis.Text = String.Format("{0:0.00}", _groupMultiplier.Basis);
                    txtFactor.Text = String.Format("{0:0.00}", _groupMultiplier.Factor);
                    chkPointName.Checked = _groupMultiplier.Active;
                }
                else
                    ClearMultiplierControls();

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchPointMultiplierPopUp", "LaunchPointMultiplierPopUp();", true);
                pnlPointMultiplier.Update();
            }
        }

        #endregion

        #region All About Popups & Event Lists
        private Dictionary<string, PlayerGroupUpload> InvitedPlayers
        {
            get
            {
                return (ViewState["InvitedPlayers"] != null)
                    ? (Dictionary<string, PlayerGroupUpload>)ViewState["InvitedPlayers"]
                    : null;
            }
            set { ViewState["InvitedPlayers"] = value; }
        }

        protected void imgBtnAccessListSave_OnClick(object sender, EventArgs e)
        {
            try
            {
                Session["UploadFailedUniversalIds"] = "";
                Session["PlayerExistsUniversalIds"] = "";
                ConcurrentDictionary<string, PlayerGroupUpload> objDictionary = new ConcurrentDictionary<string, PlayerGroupUpload>(InvitedPlayers);
                ConcurrentBag<string> failedUniversalIds = new ConcurrentBag<string>();
                ConcurrentBag<string> duplicateUniversalIds = new ConcurrentBag<string>();

                if (!fuAddAccessList.HasFile)
                {
                    ShowMessage(false, "Please Select A CSV File");                    
                    ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogAddAccesspage');", true);
                    return;
                }
                LoggingManager.WriteInfo("Upload Player Started");
                if (fuAddAccessList.HasFile && fuAddAccessList.FileName.EndsWith("csv"))
                {
                    string filePath = "~/Uploads/" + fuAddAccessList.FileName;
                    string path = Server.MapPath(filePath);
                    fuAddAccessList.SaveAs(path);
                    string[] FileLines = File.ReadAllLines(path);
                    
                    if (objDictionary == null)
                    {
                        objDictionary = new ConcurrentDictionary<string, PlayerGroupUpload>();
                    }
                    else
                    {
                        Parallel.ForEach(FileLines, line =>
                        {
                            bool _Dap = false;
                            var columns = line.Split(',');
                            string universalId = Convert.ToString(columns[0].Trim());
                            long PlayerID = _objManager.GetPlayerId(universalId.Trim());
                            if (PlayerID != 0)
                            {
                                bool playerExists = _objManager.IsPlayerExists(new PlayerGroup { PlayerId = PlayerID, GroupId = Convert.ToInt64(hidID.Value) });
                                if (!playerExists)
                                {

                                    var validResult = _objManager.IsPlayerValid(PlayerID, universalId.Trim());

                                    PlayerRestriction manageGroupRestricted = new PlayerRestriction();
                                    if (Session[DEFAULT_PROP] != null)
                                    {
                                        _propertyId = Convert.ToInt64(base.Session[DEFAULT_PROP]);
                                        _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
                                        manageGroupRestricted = _exclusionManager.GetPlayerRestriction(_propertyId, PlayerID, Restrictions.EnrollInGroup, DateTime.Now, _objGroupPermission.DAPOVERRIDE);
                                    }
                                    _Dap = manageGroupRestricted.IsRestricted;

                                    if (!_Dap && !validResult.Deceased && !validResult.Merged && !validResult.Archived)
                                    {
                                        if (!objDictionary.ContainsKey(universalId.Trim()))
                                        {
                                            objDictionary.TryAdd(universalId.Trim(), new PlayerGroupUpload
                                            {
                                                PlayerID = PlayerID,
                                                GroupID = Convert.ToInt64(hidID.Value),
                                                AddedDate = DateTime.Now,
                                                Active = true,
                                                CreatedBy = _objSessionInfo.LoginName,
                                                CreatedDate = DateTime.Now
                                            });
                                        }
                                    }
                                    else
                                    {
                                        failedUniversalIds.Add(universalId);
                                    }
                                }
                                else
                                {
                                    duplicateUniversalIds.Add(universalId);
                                }
                            }
                        });
                    }
                    LoggingManager.WriteInfo("Upload Player Validation Ended");
                    Session["UploadFailedUniversalIds"] = string.Join(",", failedUniversalIds);
                    Session["PlayerExistsUniversalIds"] = string.Join(",", duplicateUniversalIds);

                    LoggingManager.WriteInfo($"Total Invalid playerIds: {failedUniversalIds?.Count} Duplicate PlayerIds: {duplicateUniversalIds?.Count}");

                    Dictionary<string, PlayerGroupUpload> universalIdPlayerGrup = new Dictionary<string, PlayerGroupUpload>();
                    universalIdPlayerGrup = objDictionary.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                    if (objDictionary.Any())
                    {
                        long id = 1;
                        if (Convert.ToInt64(hidID.Value) > 0)
                        {
                            id = _objManager.InsertGroupPlayer(universalIdPlayerGrup, _objSessionInfo.LoginName);
                        }
                        else
                        {
                            InvitedPlayers = universalIdPlayerGrup;
                        }
                        if (id == 0)
                        {
                            ShowMessage(false, "Not Saved");                            
                            ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1",
                                "PopDialog('#dialogAddAccesspage');", true);
                        }
                        else
                        {
                            #region Ivalidate Cache
                            InvalidateCache(universalIdPlayerGrup);
                            #endregion
                            if (Convert.ToString(Session["UploadFailedUniversalIds"]) != "" || Convert.ToString(Session["PlayerExistsUniversalIds"]) != "")
                            {
                                string UploadFailedUniversalIds = string.Empty;
                                string PlayerExistsUniversalIds = string.Empty;
                                lblGroupErrorMsg.Text = string.Empty;
                                if (Convert.ToString(Session["UploadFailedUniversalIds"]) != "")
                                {
                                    UploadFailedUniversalIds = Convert.ToString(Session["UploadFailedUniversalIds"]);
                                    ShowMessage(false, GlobalConstants.FUNCTIONNOTALLOWED + "<br />" + UploadFailedUniversalIds);                                    
                                }
                                if (Convert.ToString(Session["PlayerExistsUniversalIds"]) != "")
                                {
                                    PlayerExistsUniversalIds = Convert.ToString(Session["PlayerExistsUniversalIds"]);
                                    ShowMessage(false, "These players are already in the list" + "<br />" + PlayerExistsUniversalIds);                                    
                                }
                                ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogErrorProcessPlayer');", true);
                            }
                            else
                            {
                                ShowMessage(true, "Player Uploaded Successfully");                                
                                ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "dismissPop();", true);
                            }
                            if (Convert.ToInt64(hidID.Value) > 0)
                                lblPlayerCount.Text = Convert.ToString(_objManager.GetPlayerCount(new GroupDetail { Id = Convert.ToInt64(hidID.Value) }));
                            else
                                lblPlayerCount.Text = InvitedPlayers.Count.ToString();
                            updplListCount.Update();
                        }
                    }
                    else
                    {
                        ShowMessage(false, "No Valid Data Present In List");                        
                        ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1",
                                   "PopDialog('#dialogAddAccesspage');", true);
                    }
                }
                else
                {
                    ShowMessage(false, "Unsupported File Type");                   
                }
                LoggingManager.WriteInfo("Upload Player Finished");
            }
            catch (Exception ex)
            {
                ShowMessage(false, "Something went wrong. Please try again later");                
                ErrorLoggerDAL.ErrorLog("imgBtnAccessListSave_OnClick", "ManageGroups", ex.Message);
            }
        }

        private void InvalidateCache(Dictionary<string, PlayerGroupUpload> objDictionary)
        {
            List<string> cacheKeys = new List<string>();
            foreach(var key in objDictionary.Keys)
            {
                cacheKeys.Add(key.Trim() + PlayerGroups);
            }

            if(cacheKeys != null && cacheKeys.Count > 0)
            {
                try
                {
                    ApiHelper.RestApiAccess.InvalidateCache(cacheKeys, PlayerInfo);
                }
                catch(Exception ex)
                {
                    LoggingManager.WriteError(ex);
                }
               
            }         
        }

        /// <summary>
        /// Add Single Player to Invitation List
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void imgBtnAddPlayerSave_OnClick(object sender, EventArgs e)
        {
            try
            {                             
                bool dap = false;
                long playerId = 0;
                if (string.IsNullOrEmpty(txtPlayerId.Text))
                {
                    ShowMessage(false, "Player ID is Required");                    
                    ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogAddPlayer');", true);
                    return;
                }

                playerId = _objManager.GetPlayerId(txtPlayerId.Text.Trim());
                if (playerId != 0)
                {
                    bool playerExists = _objManager.IsPlayerExists(new PlayerGroup { PlayerId = playerId, GroupId = Convert.ToInt64(hidID.Value) });
                    if (!playerExists)
                    {
                        PlayerRestriction manageGroupRestricted = new PlayerRestriction();
                        if (Session[DEFAULT_PROP] != null)
                        {
                            _propertyId = Convert.ToInt64(base.Session[DEFAULT_PROP]);
                            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
                            manageGroupRestricted = _exclusionManager.GetPlayerRestriction(_propertyId, playerId, Restrictions.EnrollInGroup, DateTime.Now, _objGroupPermission.DAPOVERRIDE);
                        }
                        dap = manageGroupRestricted.IsRestricted;

                        var validResult = _objManager.IsPlayerValid(playerId, txtPlayerId.Text.Trim());

                        if (!dap && !validResult.Deceased && !validResult.Merged && !validResult.Archived)
                        {
                            var objDictionary = new Dictionary<string, PlayerGroupUpload>();
                            if (Convert.ToInt64(hidID.Value) <= 0 && !InvitedPlayers.ContainsKey(txtPlayerId.Text.Trim()))
                            {
                                objDictionary = new Dictionary<string, PlayerGroupUpload>
                            {
                                {
                                    txtPlayerId.Text.Trim(), new PlayerGroupUpload
                                    {
                                        PlayerID = playerId,
                                        GroupID = Convert.ToInt64(hidID.Value),
                                        AddedDate = DateTime.Now,
                                        Active = true,
                                        CreatedBy = _objSessionInfo.LoginName,
                                        CreatedDate = DateTime.Now
                                    }
                                }
                            };
                            }
                            else if (Convert.ToInt64(hidID.Value) > 0)
                            {
                                objDictionary = new Dictionary<string, PlayerGroupUpload>
                            {
                                {
                                    txtPlayerId.Text.Trim(), new PlayerGroupUpload
                                    {
                                        PlayerID = playerId,
                                        GroupID = Convert.ToInt64(hidID.Value),
                                        AddedDate = DateTime.Now,
                                        Active = true,
                                        CreatedBy = _objSessionInfo.LoginName,
                                        CreatedDate = DateTime.Now
                                    }
                                }
                            };
                            }
                            long id = 1;
                            if (Convert.ToInt64(hidID.Value) > 0)
                            {
                                id = _objManager.InsertGroupPlayer(playerId, Convert.ToInt64(hidID.Value), _objSessionInfo.LoginName);
                            }
                            else
                            {
                                objDictionary = objDictionary.Concat(InvitedPlayers).ToDictionary(x => x.Key, v => v.Value);
                                InvitedPlayers = objDictionary;
                            }
                            if (id == 0)
                            {
                                ShowMessage(false, "Player Added Failed");                               
                                ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogAddPlayer');", true);
                            }
                            else
                            {
                                txtPlayerId.Text = string.Empty;
                                ShowMessage(true, "Player Uploaded Successfully");
                                if(Convert.ToInt64(hidID.Value) > 0)
                                {
                                    InvalidateCache(objDictionary);
                                }                           
                                ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1",
                                    "dismissPop();", true);
                                if (Convert.ToInt64(hidID.Value) > 0)
                                    lblPlayerCount.Text = Convert.ToString(_objManager.GetPlayerCount(new GroupDetail { Id = Convert.ToInt64(hidID.Value) }));
                                else
                                    lblPlayerCount.Text = InvitedPlayers.Count.ToString();
                                updplListCount.Update();
                            }
                        }
                        else
                        {
                            string message = string.Empty;
                            if (manageGroupRestricted.IsRestricted && manageGroupRestricted.ExclusionPlan != null)
                            {
                                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, manageGroupRestricted.ExclusionPlan.ExclusionPlanName);
                            }
                            else
                            {
                                message = GlobalConstants.FUNCTIONNOTALLOWED;
                            }
                            ShowMessage(false, message);                            
                            ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogAddPlayer');", true);
                        }
                    }
                    else
                    {
                        ShowMessage(false, "Player is already in the list");                        
                        ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogAddPlayer');", true);
                    }
                }
                else
                {
                    ShowMessage(false, "Player does not exist");                    
                    ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogAddPlayer');", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(false, "Something went wrong. Please try again later");                
                ErrorLoggerDAL.ErrorLog("imgBtnAddPlayerSave_OnClick", "ManageGroups", ex.Message);
            }
        }

        /// <summary>
        /// Delete All Associated Players with selected Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void imgBtnClearInvitationList_OnClick(object sender, EventArgs e)
        {
            try
            {
               
                if (Convert.ToInt64(hidID.Value) > 0)
                {
                    Dictionary<string, PlayerGroupUpload> keys = new Dictionary<string, PlayerGroupUpload>();
                    DataSet ds = _objManager.GetPlayerListByGroup(Convert.ToInt64(hidID.Value));
                    if(ds != null && ds.Tables[0].Rows.Count > 0)
                    {                     
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            keys.Add(dr["UniversalPlayerID"].ToString(), new PlayerGroupUpload());
                        }                       
                    }
                    if(keys.Count > 0)
                    {
                        InvalidateCache(keys);
                    }
                    _objManager.ClearList(new GroupDetail { Id = Convert.ToInt64(hidID.Value) });
                }                   
                else
                    InvitedPlayers = new Dictionary<string, PlayerGroupUpload>();
                ShowMessage(true, "List Cleared");                
                ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1",
                                   "dismissPop();", true);
                if (Convert.ToInt64(hidID.Value) > 0)
                    lblPlayerCount.Text = Convert.ToString(_objManager.GetPlayerCount(new GroupDetail { Id = Convert.ToInt64(hidID.Value) }));
                else
                    lblPlayerCount.Text = InvitedPlayers.Count.ToString();
                updplListCount.Update();
            }
            catch (Exception ex)
            {
                ShowMessage(false, "Something went wrong. Please try again later");                
                ErrorLoggerDAL.ErrorLog("imgBtnClearInvitationList_OnClick", "ManageGroups", ex.Message);
            }
        }

        /// <summary>
        /// Search X-Player associated with this Event, by Universal PlayerID
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void imgBtnFindPlayers_OnClick(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt64(hidID.Value) > 0)
                {
                    if (string.IsNullOrEmpty(txtFindPlayerId.Text))
                    {
                        ShowMessage(false, "Player ID is Required");                        
                        return;
                    }
                    var playerId = _objManager.GetPlayerId(txtFindPlayerId.Text.Trim());
                    PlayerGroup playerGroup = _objManager.GetPlayerListStatus(new PlayerGroup { Active = true, UniversalPlayerId = txtFindPlayerId.Text.Trim(), PlayerId = playerId, GroupId = Convert.ToInt64(hidID.Value) });
                    string error = playerGroup.UniversalPlayerId != null ? string.Format("Player {0} - {1} exists", playerGroup.UniversalPlayerId, playerGroup.PlayerName) : "Player not in a list";
                    ShowMessage(true, error);
                }
                else
                    ShowMessage(false, "Please save group details first to find player in invited list.");
                
            }
            catch (Exception ex)
            {
                ShowMessage(false, "Something went wrong. Please try again later");                
                ErrorLoggerDAL.ErrorLog("imgBtnFindPlayers_OnClick", "ManageGroups", ex.Message);
            }
        }
        #endregion
        protected void btnPlayerList_Click(object sender, EventArgs e)
        {
            wdgPlayerList.DataSource = _objManager.GetPlayerListByGroup(_groupId);
            wdgPlayerList.DataBind();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchPlayerListPopUp", "LaunchPlayerListPopUp('Player List');", true);
            pnlPlyerListPopup.Update();
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divPlayerListPopup');", true);
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }

        private void ShowMessage(bool isSuccess, string msg)
		{
            lblGroupErrorMsg.Text = string.Empty;
            lblGroupErrorMsg.Text = msg;
            lblGroupErrorMsg.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }
    }
}