using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.BUSINESS;

namespace ATI.Loyalty.WebApp
{
    public partial class GroupTierAdjustConfirm : System.Web.UI.Page
    {
        GroupPermissionInfo objGroupPermission;
        GroupTierAdjusReviewManager objTierReviewManager = new GroupTierAdjusReviewManager();
        string strSessionId = string.Empty;

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }
                    bool ret = setPermissions();
                    strSessionId = GetSessionData();

                    GetTierAdjustments(strSessionId);
                    BindTierAdjustments();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "GroupTierAdjustConfirm", ex.Message);
            }

        }
        protected void btnNext_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, typeof(string), "btnNext_Click", "_onunload();", true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }

        protected void imgStop_Click(object sender, EventArgs e)
        {
            imgStop.Visible = false;
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (objGroupPermission.TIERPOINTADJUST)
            {
                btnNext.Visible = true;
            }
            btnCancel.Enabled = true;
            hdnSave.Value = "1";
            imgBlack.ImageUrl = "~/images/icon-eye.png";
            imgBlack.Enabled = true;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "imgbtnStop_Click", "DisableTimer();", true);
            lstReview.DataSource = "";
            lstReview.DataBind();
            lstReview.Visible = false;
        }

        protected void imgBlack_Click(object sender, EventArgs e)
        {

            imgBlack.ImageUrl = "~/images/icon-eye-red.png";
            hdnSave.Value = "0";
            lstReview.DataSource = "";
            lstReview.DataBind();
            lstReview.Visible = true;
            btnNext.Visible = false;
            imgStop.Visible = true;
            btnCancel.Enabled = false;
            imgBlack.Enabled = false;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "doTimer();", true);


        }
        protected void hdnLnk_Click(object sender, EventArgs e)
        {
            if (hdnSave.Value == "0")
            {
                BindValidTierAdj();
                imgBlack.Enabled = true;
                btnCancel.Enabled = true;

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (objGroupPermission.TIERPOINTADJUST)
                {
                    btnNext.Visible = true;
                }
                imgStop.Visible = false;

                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Save", "_onunload();", true);
            }
        }
        #endregion

        #region UserDefinedFunctions

        private string GetSessionData()
        {

            SessionInfo objgetSessionInfo = new SessionInfo();
            objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
            strSessionId = objgetSessionInfo.LoginName;
            return strSessionId;
        }


        private void GetTierAdjustments(string loginName)
        {
            DataSet dsTierAdj = objTierReviewManager.GetGroupTierValidate(loginName);
            ViewState["dsTierAdj"] = dsTierAdj;
            //return dsTierAdj;
        }
        private void BindTierAdjustments()
        {
            try
            {
                DataSet dsTierAdjCopy = new DataSet();
                if (ViewState["dsTierAdj"] != null)
                {
                    DataSet dsTierAdj = (DataSet)ViewState["dsTierAdj"];
                    if (dsTierAdj != null)
                    {
                        if (dsTierAdj.Tables[0].Rows.Count > 0)
                        {
                            dsTierAdjCopy = dsTierAdj.Copy();

                            DataView dvValidTierAdj = dsTierAdj.Tables[0].DefaultView;
                            dvValidTierAdj.RowFilter = "TierAdjFlag=True";
                            if (dvValidTierAdj != null)
                            {
                                txtValidAdjustments.Text = dvValidTierAdj.Count.ToString();
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTierAdjustments()", "GroupTierAdjustConfirm", ex.Message);
            }

        }

        private void BindValidTierAdj()
        {
            string strPlayeid, strLockUntilDate = string.Empty;

            try
            {
                if (ViewState["dsTierAdj"] != null)
                {
                    DataSet dsTierAdj = (DataSet)ViewState["dsTierAdj"];

                    //DataSet dsTierAdj = objTierReviewManager.GetGroupTierValidate();
                    if (dsTierAdj != null)
                    {
                        if (dsTierAdj.Tables[0].Rows.Count > 0)
                        {
                            DataView dvTierAdj = dsTierAdj.Tables[0].DefaultView;
                            dvTierAdj.RowFilter = "TierAdjFlag=True";
                            if (dvTierAdj != null)
                            {
                                if (dvTierAdj.Count > 0)
                                {
                                    if (!dvTierAdj.Table.Columns.Contains("ValidAdj"))
                                    {
                                        DataColumn dcolnew = new DataColumn("ValidAdj", typeof(string));
                                        dvTierAdj.Table.Columns.Add(dcolnew);

                                        foreach (DataRowView dr in dvTierAdj)
                                        {
                                            strPlayeid = dr["PlayerID"].ToString();
                                            //strTierId = dr["TierID"].ToString();
                                            strLockUntilDate = dr["Comments"].ToString();
                                            dr["ValidAdj"] = strPlayeid + ",from" + strLockUntilDate;
                                        }
                                    }

                                    lstReview.DataSource = dvTierAdj;
                                    lstReview.DataValueField = "TierId";
                                    lstReview.DataTextField = "ValidAdj";
                                    lstReview.DataBind();
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindValidTierAdj()", "GroupTierAdjustConfirm", ex.Message);
            }

        }
        #endregion

        #region SETPERMISSION

        private bool setPermissions()
        {
            if (!objGroupPermission.TIERPOINTADJUST)
            {
                btnNext.Visible = false;
            }
            return objGroupPermission.TIERPOINTADJUST;

        }

        #endregion
    }
}
