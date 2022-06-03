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
    public partial class GroupTieAdjustReview : System.Web.UI.Page
    {
        GroupTierAdjusReviewManager objTierReviewManager = new GroupTierAdjusReviewManager();
        string strSessionId = string.Empty;

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                strSessionId = GetSessionData();
                //long.TryParse(strSessionId,out SessionId);

                GetTierAdjustments(strSessionId);
                BindTierAdjustments();
                imgBlack.ImageUrl = "~/images/icon-eye.png";
                imgValid.ImageUrl = "~/images/icon-eye.png";
                imgTotalRecords.ImageUrl = "~/images/icon-eye.png";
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
            try
            {
                btnNext.Visible = true;
                imgStop.Visible = false;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "imgbtnStop_Click", "DisableTimer();", true);
                lstReview.DataSource = "";
                lstReview.DataBind();
                lstReview.Visible = false;
                hdnSave.Value = "1";
                EnableDisable(true);
                if (hdnIdentity.Value == "1")
                {
                    hdnIdentity.Value = "0";
                    imgTotalRecords.ImageUrl = "~/images/icon-eye.png";

                }
                else if (hdnIdentity.Value == "2")
                {
                    hdnIdentity.Value = "0";
                    imgValid.ImageUrl = "~/images/icon-eye.png";
                }
                else if (hdnIdentity.Value == "3")
                {
                    hdnIdentity.Value = "0";
                    imgBlack.ImageUrl = "~/images/icon-eye.png";
                }
            }
            catch (Exception ex)
            {

                ErrorLoggerDAL.ErrorLog("imgStop_Click", "GroupTieAdjustReview", ex.Message);
            }

        }
        protected void hdnLnk_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnSave.Value == "0" && hdnIdentity.Value == "1")
                {
                    BindAll();

                }
                else if (hdnSave.Value == "0" && hdnIdentity.Value == "2")
                {
                    BindValidTierAdj();
                }
                else if (hdnSave.Value == "0" && hdnIdentity.Value == "3")
                {
                    BindInValidTierAdj();
                }
                btnNext.Visible = true;
                imgStop.Visible = false;
                EnableDisable(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("hdnLnk_Click", "GroupTieAdjustReview", ex.Message);

            }
        }
        protected void imgTotalRecords_Click(object sender, EventArgs e)
        {
            try
            {
                if (imgTotalRecords.ImageUrl == "~/images/icon-eye.png")
                    imgTotalRecords.ImageUrl = "~/images/icon-eye-red.png";
                else
                    imgTotalRecords.ImageUrl = "~/images/icon-eye-red.png";
                imgValid.ImageUrl = "~/images/icon-eye.png";
                imgBlack.ImageUrl = "~/images/icon-eye.png";
                lstReview.DataSource = "";
                lstReview.DataBind();
                hdnSave.Value = "0";
                hdnIdentity.Value = "1";
                lstReview.Visible = true;
                btnNext.Visible = false;
                imgStop.Visible = true;
                EnableDisable(false);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "imgTotalRecords_Click", "doTimer();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("imgTotalRecords_Click", "GroupTieAdjustReview", ex.Message);
            }


        }
        protected void imgValid_Click(object sender, EventArgs e)
        {
            try
            {
                if (imgValid.ImageUrl == "~/images/icon-eye.png")
                    imgValid.ImageUrl = "~/images/icon-eye-red.png";
                else
                    imgValid.ImageUrl = "~/images/icon-eye-red.png";
                imgBlack.ImageUrl = "~/images/icon-eye.png";
                imgTotalRecords.ImageUrl = "~/images/icon-eye.png";
                lstReview.DataSource = "";
                lstReview.DataBind();
                hdnSave.Value = "0";
                hdnIdentity.Value = "2";
                lstReview.Visible = true;
                btnNext.Visible = false;
                imgStop.Visible = true;
                EnableDisable(false);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "imgValid_Click", "doTimer();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("imgValid_Click", "GroupTieAdjustReview", ex.Message);
            }
        }

        protected void imgBlack_Click(object sender, EventArgs e)
        {
            try
            {
                if (imgBlack.ImageUrl == "~/images/icon-eye.png")
                    imgBlack.ImageUrl = "~/images/icon-eye-red.png";
                else
                    imgBlack.ImageUrl = "~/images/icon-eye-red.png";
                imgValid.ImageUrl = "~/images/icon-eye.png";
                imgTotalRecords.ImageUrl = "~/images/icon-eye.png";
                lstReview.DataSource = "";
                lstReview.DataBind();
                hdnSave.Value = "0";
                hdnIdentity.Value = "3";
                lstReview.Visible = true;
                btnNext.Visible = false;
                imgStop.Visible = true;
                EnableDisable(false);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "imgBlack_Click", "doTimer();", true);
            }
            catch (Exception ex)
            {
                 ErrorLoggerDAL.ErrorLog("imgBlack_Click", "GroupTieAdjustReview", ex.Message);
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
                            txtTotalRecords.Text = dsTierAdj.Tables[0].Rows.Count.ToString();

                            DataView dvValidTierAdj = dsTierAdj.Tables[0].DefaultView;
                            dvValidTierAdj.RowFilter = "TierAdjFlag=True";
                            if (dvValidTierAdj != null)
                            {
                                txtValidAdjustments.Text = dvValidTierAdj.Count.ToString();
                            }

                            DataView dvInValidTierAdj = dsTierAdjCopy.Tables[0].DefaultView;
                            dvInValidTierAdj.RowFilter = "TierAdjFlag=False";
                            if (dvInValidTierAdj != null)
                            {
                                txtInvalidAdjustments.Text = dvInValidTierAdj.Count.ToString();
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTierAdjustments()", "GroupTieAdjustReview", ex.Message);
            }

        }

        private void BindAll()
        {
            try
            {
                string strPlayeid, strLockUntilDate = string.Empty;
                DataSet dsTierAdjCopy = new DataSet();
                if (ViewState["dsTierAdj"] != null)
                {
                    DataSet dsTierAdj = (DataSet)ViewState["dsTierAdj"];
                    if (dsTierAdj != null)
                    {
                        if (dsTierAdj.Tables[0].Rows.Count > 0)
                        {
                            if (!dsTierAdj.Tables[0].Columns.Contains("ValidAdjAll"))
                            {
                                DataColumn dcolnew = new DataColumn("ValidAdjAll", typeof(string));
                                dsTierAdj.Tables[0].Columns.Add(dcolnew);

                                foreach (DataRow dr in dsTierAdj.Tables[0].Rows)
                                {
                                    strPlayeid = dr["PlayerID"].ToString();
                                    //strTierId = dr["TierID"].ToString();
                                    strLockUntilDate = dr["Comments"].ToString();
                                    dr["ValidAdjAll"] = strPlayeid + ", " + strLockUntilDate;
                                }
                            }
                            lstReview.DataSource = dsTierAdj;
                            lstReview.DataValueField = "TierId";
                            lstReview.DataTextField = "ValidAdjAll";
                            lstReview.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAll()", "GroupTieAdjustReview", ex.Message);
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
                ErrorLoggerDAL.ErrorLog("BindValidTierAdj()", "GroupTieAdjustReview", ex.Message);
            }


        }

        private void BindInValidTierAdj()
        {
            string strPlayeid, strLockUntilDate = string.Empty;
            try
            {
                if (ViewState["dsTierAdj"] != null)
                {
                    DataSet dsTierAdj = (DataSet)ViewState["dsTierAdj"];
                    if (dsTierAdj != null)
                    {
                        if (dsTierAdj.Tables[0].Rows.Count > 0)
                        {
                            DataView dvTierAdj = dsTierAdj.Tables[0].DefaultView;
                            dvTierAdj.RowFilter = "TierAdjFlag=False";
                            if (dvTierAdj != null)
                            {
                                if (dvTierAdj.Count > 0)
                                {
                                    if (!dvTierAdj.Table.Columns.Contains("InValidAdj"))
                                    {
                                        DataColumn dcolnew = new DataColumn("InValidAdj", typeof(string));
                                        dvTierAdj.Table.Columns.Add(dcolnew);
                                        // for (int i = 0; i < dvTierAdj.Table.Rows.Count; i++)
                                        foreach (DataRowView dr in dvTierAdj)
                                        {

                                            strPlayeid = dr["PlayerID"].ToString();
                                            //strTierId = dr["TierID"].ToString();
                                            strLockUntilDate = dr["Comments"].ToString();
                                            dr["InValidAdj"] = strPlayeid + ", " + strLockUntilDate;
                                        }
                                    }
                                    //dvTierAdj.Table.Rows.Add(dr);
                                    lstReview.DataSource = dvTierAdj;
                                    lstReview.DataValueField = "TierId";
                                    lstReview.DataTextField = "InValidAdj";
                                    lstReview.DataBind();
                                }
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindInValidTierAdj()", "GroupTieAdjustReview", ex.Message);
            }


        }

        private void EnableDisable(bool bValue)
        {
            try
            {
                btnCancel.Enabled = bValue;
                imgBlack.Enabled = bValue;
                imgTotalRecords.Enabled = bValue;
                imgValid.Enabled = bValue;
            }
            catch (Exception ex)
            {

                ErrorLoggerDAL.ErrorLog("EnableDisable()", "GroupTieAdjustReview", ex.Message);
            }
        }
        #endregion

    }
}
