using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.BUSINESS;
using System.Text;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerInfoSync_Popup : System.Web.UI.Page
    {
        #region MemberDeclaration
        DataSet dsAddress = new DataSet();
        DataSet dsProperty = new DataSet();
        DataSet dsSysnc = new DataSet();

        string str_UniversalPlayerID = string.Empty;                
        string playerInfo = string.Empty;
        string playerInfoLoad = string.Empty;
        PlayerManager objPlayerManager = new PlayerManager();
        long playerID = 0;
        //int flagPop = 0;

        #endregion

        #region Events

        protected void Page_Load(object sender, EventArgs e)
        {

            Session["PlayerDashBoard"] = 1;
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");
            if (Request.QueryString["Child"] != null)
            {
                if (Request.QueryString["PlayerId"] != null)
                {
                    playerID = Convert.ToInt64(Request.QueryString["PlayerId"]);
                    Session["PlayerId"] = playerID;
                }

                str_UniversalPlayerID = Request.QueryString["Child"];
                //Session["str_UniversalPlayerID"] = str_UniversalPlayerID.ToString();
                
                BtnSync.Visible = false;
                imgStopSync.Visible = false;
                if (!IsPostBack)
                {
                    ViewState["PasswordValidity1"] = 0;
                    try
                    {    
                        GetPlayedProperty(playerID);
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("Page_Load", "DashBoardPlayerInfo", ex.Message);
                    }
                }
                // Get Permission
                string _GroupList = string.Empty;
                if (Session["ADGroupList"] != null)
                {
                    _GroupList = Convert.ToString(Session["ADGroupList"]);
                }
                GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
                objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
            }
        }
        /// <summary>
        /// Add Property
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = ListPropertyPlayed.Items.Count - 1; i >= 0; i--)
                {
                    if (ListPropertyPlayed.Items[i].Selected)
                    {
                        ListSelectedProperty.Items.Add(ListPropertyPlayed.Items[i]);
                        ListPropertyPlayed.Items.Remove(ListPropertyPlayed.Items[i]);
                    }
                }
                ListSelectedProperty.ClearSelection();
                ListPropertyPlayed.ClearSelection();
                if (ListSelectedProperty.Items.Count > 0)
                {
                    foreach (ListItem item in ListSelectedProperty.Items)
                    {
                        item.Selected = true;
                    }
                    BtnSync.Visible = true;
                }
                else
                {
                    BtnSync.Visible = false;
                }


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnAdd_Click", "DashBoardPlayerInfo", ex.Message);
            }

        }
        /// <summary>
        /// Remove Property
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Btnremove_Click(object sender, EventArgs e)
        {
            try
            {

                for (int i = ListSelectedProperty.Items.Count - 1; i >= 0; i--)
                {
                    if (ListSelectedProperty.Items[i].Selected)
                    {
                        ListPropertyPlayed.Items.Add(ListSelectedProperty.Items[i]);
                        ListSelectedProperty.Items.Remove(ListSelectedProperty.Items[i]);
                    }
                }
                if (ListSelectedProperty.Items.Count > 0)
                {
                    BtnSync.Visible = true;
                }
                else
                {
                    BtnSync.Visible = false;
                }

                ListSelectedProperty.ClearSelection();
                ListPropertyPlayed.ClearSelection();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Btnremove_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        /// <summary>
        /// Sync Player Information
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void BtnSync_Click(object sender, EventArgs e)
        {
            //string propertyList = string.Empty;

            //try
            //{
            //    if (ListSelectedProperty.Items.Count > 0)
            //    {
            //        foreach (ListItem li in ListSelectedProperty.Items)
            //        {
            //            propertyList += li.Value + ",";

            //        }
            //        if (propertyList.Length > 1)
            //        {
            //            propertyList = propertyList.Substring(0, propertyList.Length - 1);
            //        }
            //        objPlayerManager.SyncPlayer(Convert.ToInt32(Session["PlayerId"]), propertyList);
            //    }

            //}
            //catch (Exception ex)
            //{
            //    ErrorLoggerDAL.ErrorLog("BtnSync_Click", "DashBoardPlayerInfo", ex.Message);
            //}
            try
            {
                EnableDisable(false);
                imgStopSync.Visible = true;
                //hdnSync.Value = "0";
                Session["hdnSync"] = "0";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "doTimerSync();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnSync_Click", "DashBoardPlayerInfo", ex.Message);
            }


        }


        protected void imgStopSync_Click(object sender, EventArgs e)
        {
            //hdnSync.Value = "1";
            Session["hdnSync"] = "1";

            try
            {
                if (ListSelectedProperty.Items.Count > 0)
                {
                    BtnSync.Visible = true;
                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "dvProgressHide();", true);
                EnableDisable(true);
                ListSelectedProperty.Items.Clear();
                GetPlayedProperty(Convert.ToInt32(Session["PlayerId"]));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("imgStopSync_Click", "DashBoardPlayerInfo", ex.Message);
            }
            finally
            {
                ListSelectedProperty.Items.Clear();
                GetPlayedProperty(Convert.ToInt32(Session["PlayerId"]));
            }
        }
        protected void hdnLnkSync_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["hdnSync"]) == "0")
            {
                SyncProperty();
                // ListPropertyPlayed.ClearSelection();
            }
        }

        #endregion

        #region privateFunctions

        /// <summary>
        /// Get Played Property details
        /// </summary>
        /// <param name="str_UniversalPlayerID"></param>
        private void GetPlayedProperty(long PlayerID)
        {
            //PropertyManager  objPropertyManager=new PropertyManager ();
            dsSysnc.Clear();
            try
            {
                ///Get the properties accossiated with  AD Group where the login user belongs
                ///

                StringBuilder SbPropertyIdList = (StringBuilder)Session["LoginProperties"];
                //dsSysnc = objPlayerManager.GetSyncPropertyByPropertyIdList(SbPropertyIdList.ToString());
                dsSysnc = objPlayerManager.GetSyncPropertyPlayed(PlayerID);
                if (dsSysnc != null)
                {
                    if (dsSysnc.Tables.Count > 0)
                    {
                        if (dsSysnc.Tables[0].Rows.Count > 0)
                        {
                            ListPropertyPlayed.DataSource = dsSysnc;
                            ListPropertyPlayed.DataTextField = "PropertyDesc";
                            ListPropertyPlayed.DataValueField = "PropertyID";
                            ListPropertyPlayed.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayedProperty", "DashBoardPlayerInfo", ex.Message);
            }
        }

        private void SyncProperty()
        {
            string propertyList = string.Empty;
            DataSet syncSuccess = null;

            try
            {
                if (ListSelectedProperty.Items.Count > 0)
                {
                    foreach (ListItem li in ListSelectedProperty.Items)
                    {
                        propertyList += li.Value + ",";

                    }
                    if (propertyList.Length > 1)
                    {
                        propertyList = propertyList.Substring(0, propertyList.Length - 1);
                    }
                    long loginUserId;
                    var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                    long.TryParse(loginId, out loginUserId);
                    syncSuccess = objPlayerManager.SyncPlayer(Convert.ToString(Session["str_UniversalPlayerID"]), propertyList, loginUserId);

                    ListSelectedProperty.Items.Clear();
                    GetPlayedProperty(Convert.ToInt32(Session["PlayerId"]));
                    lblStatus.Text = syncSuccess != null ? "Processed Successfully" : "This process did not complete successfully, Please contact IT.";
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SyncProperty", "DashBoardPlayerInfo", ex.Message);
            }
            finally
            {
                Session["hdnSync"] = null;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "DisplayStatus();", true);
            }
        }


        /// <summary>
        /// Enable or disable button
        /// </summary>
        /// <param name="activate"></param>
        private void EnableDisable(bool activate)
        {           
            if (imgStopSync.Visible == true)
            {
                imgStopSync.Visible = false;
            }
        }

        #endregion

        protected void btnStatusOk_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "Cancel();", true);
        }

    }
}
