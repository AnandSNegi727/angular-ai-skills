using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.BUSINESS;
using System.Text;
using System.Threading;
using BUSINESS.SyncPlayer;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;
using System.Globalization;
using Ati.Buckets.Models.TVParameters;
using System.Web.UI;
using System.Web;

namespace ATI.Loyalty.WebApp
{
    public partial class DeliveryPlayerEnrollment_Popup : BasePage
    {
        #region MemberDeclaration
        DataSet dsAddress = new DataSet();
        DataSet dsProperty = new DataSet();
        DataSet dsSysnc = new DataSet();

        string str_UniversalPlayerID = string.Empty;

        int str_AddressID = 0;
        string playerInfo = string.Empty;
        string playerInfoLoad = string.Empty;
        PlayerManager objPlayerManager = new PlayerManager();
        long playerID = 0;
        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo = null;

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("PUSHPLAYERENROLLMT", "PUSH ENROLLMENT TO PROPERTY", ref objSessionInfo, ref objGroupPermission, CommonPopup))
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
                    PlayerManager objPlayer = new PlayerManager();
                    str_UniversalPlayerID = Request.QueryString["Child"];
                    //Session["str_UniversalPlayerID"] = str_UniversalPlayerID.ToString();
                    if (!IsPostBack)
                    {
                        ViewState["PasswordValidity1"] = 0;
                        try
                        {
                            GetPropertType(playerID);
                            PlayerManager objPlayerManager = new PlayerManager();
                            List<PlayerDetailsInfo> lstPlayerDetailsInfo = new List<PlayerDetailsInfo>();
                            lstPlayerDetailsInfo = objPlayerManager.GetPlayerDeatils(str_UniversalPlayerID, Convert.ToInt32(str_AddressID));
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog("Page_Load", "DeliveryPlayerEnrollment", ex.Message);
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
        }


        /// <summary>
        /// Enroll Property
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void BtnEnroll_Click(object sender, EventArgs e)
        {
            try
            {
                Session["hdnEnroll"] = "0";
                hdnEnroll.Value = "0";
                BtnEnroll.Enabled = false;
                divDeliveryErollment.Visible = false;
                if (Session["hdnEnroll"].ToString() == "0")
                {
                    Enroll();
                    BtnEnroll.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnEnroll_Click", "DeliveryPlayerEnrollment", ex.Message);
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        /// <summary>
        /// Get Property List
        /// </summary>
        private void GetPropertType(long playerID)
        {
            PropertyManager objPropertyManager = new PropertyManager();
            try
            {
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                StringBuilder SbPropertyList = (StringBuilder)Session["LoginProperties"];
                dsProperty = objPropertyManager.GetNonPropPlayProperty(playerID, SbPropertyList.ToString(), objSessionInfo.GlobalPrivilege);
                if (dsProperty != null && dsProperty.Tables.Count > 0 && dsProperty.Tables[0].Rows.Count > 0)
                {
                    ddlProperty.DataSource = dsProperty;
                    ddlProperty.DataTextField = "PropertyDesc";
                    ddlProperty.DataValueField = "PropertyID";
                    ddlProperty.DataBind();
                }
                else
                {
                    ddlProperty.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertType", "DeliveryPlayerEnrollment", ex.Message);
            }

        }

        private void SortDDL(ref DropDownList objDDL)
        {
            ArrayList textList = new ArrayList();
            ArrayList valueList = new ArrayList();


            foreach (ListItem li in objDDL.Items)
            {
                textList.Add(li.Text);
            }

            textList.Sort();


            foreach (object item in textList)
            {
                string value = objDDL.Items.FindByText(item.ToString()).Value;
                valueList.Add(value);
            }
            objDDL.Items.Clear();

            for (int i = 0; i < textList.Count; i++)
            {
                ListItem objItem = new ListItem(textList[i].ToString(), valueList[i].ToString());
                objDDL.Items.Add(objItem);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="playerID"></param>
        /// <param name="universalPlayerID"></param>
        /// <param name="propertyId"></param>
        private void SyncPlayerAfterUpdate(long playerID, string universalPlayerID, List<int> propertyIds)
        {
            try
            {
                long loginUserId;
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                long.TryParse(loginId, out loginUserId);
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                propertyIds.ForEach(propertyId =>
                {
                    new Thread(() =>
                    {
                        try
                        {
                        //Sending 0 propertyID so that it can send the request to own CMS as well
                        SyncPlayerData syncPlayer = new SyncPlayerData(playerID, universalPlayerID, "", objSessionInfo.LoginName, propertyId, true, true, true, true, false, true, true);
                            syncPlayer.EnrollForeignPlayer(propertyId,loginUserId);
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog("SyncPlayer", "UpdateContactInformation_PopUP", ex.Message);
                        }
                    }).Start();
                });
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ForceUpdate", "EnrollNewPlayer", ex.Message);
            }
        }
        /// <summary>
        /// Enroll
        /// </summary>
        private void Enroll()
        {
            long playerID = 0;
            playerID = Convert.ToInt64(Session["PlayerId"]);
            string univID = string.Empty;
            univID = Convert.ToString(Session["str_UniversalPlayerID"]);

            var propertyIdCount = ddlProperty.Items.Cast<ListItem>().Where(item => item.Selected).Count();
            List<int> propertyIds = new List<int>();
            List<string> propertyIdsName = new List<string>();
            if (propertyIdCount > 0)
            {
                foreach (ListItem item in ddlProperty.Items)
                {
                    if (item.Selected && int.TryParse(item.Value, out int id))
                    {
                        propertyIds.Add(id);
                        propertyIdsName.Add(item.Text);
                    }
                }
            }

            try
            {
                
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);

                SyncPlayerAfterUpdate(playerID, univID, propertyIds);
                
                //Add User and Player Transaction Log Here              
                AddUserPlayerTransactionLog(string.Join(",", propertyIdsName));

                lblStatus.Text = "Processed Successfully.";
                dvConfirmOk.Visible = true;
                GetPropertType(playerID);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PushPlayer", "Success();", true);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Enroll", "DeliveryPlayerEnrollment", ex.Message);
            }
            finally
            {
                Session["hdnEnroll"] = null;
                ddlProperty.SelectedIndex = 0;
            }

        }

        private void AddUserPlayerTransactionLog(string propertyIds)
        {
            DeliveryPlayerEnrollmentManager deliveryPlayerEnrollmentManager = new DeliveryPlayerEnrollmentManager();

            var  objSessionInfo = (SessionInfo)Session["UserSessionData"];
            var userTransactionLogDetail = new List<UserTransactionLogDetail>()
                {
                    new UserTransactionLogDetail()
                    {
                        FieldName = "Push Player",
                        From = string.Empty,
                        PlayerId = Convert.ToInt64(Session["PlayerId"]),
                        To =$"Property Id(s): {propertyIds}"
                    }
            };

            int weekNo = GetWeekNo();
            long userTransactionTypeLogId = deliveryPlayerEnrollmentManager.GetUserTransactionLogTypeId("Push Player Enrollment- Update");
            deliveryPlayerEnrollmentManager.AddUserPlayerTransactionLog(userTransactionTypeLogId, Convert.ToInt64(Session["DefaultProp"]), weekNo, userTransactionLogDetail, objSessionInfo.LoginName);
        }

        private int GetWeekNo()
        {
            CultureInfo cul = CultureInfo.CurrentCulture;

            return cul.Calendar.GetWeekOfYear(
                DateTime.Now,
                CalendarWeekRule.FirstDay,
                DayOfWeek.Monday);
        }
    }
}
