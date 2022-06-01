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


namespace ATI.Loyalty.WebApp
{
    public partial class MergeAccountsIDVerification : System.Web.UI.Page
    {

        #region Variable Declarations
        long VictimPlayerID = 0;
        long SurvivorPlayerID = 0;
        private DataSet dsVictims = new DataSet();
        private DataSet dsSurvivors = new DataSet();
        GroupPermissionInfo objGroupPermission; 
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }

                if (Session["VictimPlayerID"] != null)
                    VictimPlayerID = Convert.ToInt64(Session["VictimPlayerID"].ToString());
                if (Session["SurvivorPlayerID"] != null)
                    SurvivorPlayerID = Convert.ToInt64(Session["SurvivorPlayerID"].ToString());
                // DataSet dsVictims = MergeAccountVerificationDAL.GetPlayerDetailsToMerge(VictimPlayerID);
                //DataSet dsSurvivors = MergeAccountVerificationDAL.GetPlayerDetailsToMerge(SurvivorPlayerID);

                if (!IsPostBack)
                {
                    BindMergeVictims();
                    BindMergeSurvivors();
                    lblSurvivorId.Text = Convert.ToString(Session["SurvivorUniversalPlayerID"]); ;
                    lblVictimId.Text = Convert.ToString(Session["VictimUniversalPlayerID"]); ;
                }
                //if (dsVictims.Tables[0].Rows.Count > 0)
                //{
                //    string VictimName = dsVictims.Tables[0].Rows[0]["FirstName"].ToString() + " , " + dsVictims.Tables[0].Rows[0]["LastName"].ToString() + " , " + dsVictims.Tables[0].Rows[0]["MiddleName"].ToString();
                //    lblVictimName.Text = VictimName;
                //}
                //if (dsSurvivors.Tables[0].Rows.Count > 0)
                //{
                //    string SurvivorName = dsSurvivors.Tables[0].Rows[0]["FirstName"].ToString() + " , " + dsSurvivors.Tables[0].Rows[0]["LastName"].ToString() + " , " + dsSurvivors.Tables[0].Rows[0]["MiddleName"].ToString();
                //    lblSurvivorName.Text = SurvivorName;
                //}
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "MergeAccountsIDVerification", ex.Message);
            }

        }

        #region BindMergeVictims
        private void BindMergeVictims()
        {

            dsVictims.Clear();
            MergeAccountVerifcationManager objMergeAccountVerifcationManager = new MergeAccountVerifcationManager();
            dsVictims = objMergeAccountVerifcationManager.GetPlayerDetailsToMerge(VictimPlayerID);
            if (dsVictims.Tables[0].Rows.Count > 0)
            {
                lstMergeVictim.DataSource = dsVictims;
                lstMergeVictim.DataBind();
                string StrFname = "", Mname = "", Lname = "";
                if (dsVictims.Tables[0].Rows[0]["FirstName"] != DBNull.Value)
                    StrFname = dsVictims.Tables[0].Rows[0]["FirstName"].ToString().Trim();
                if (dsVictims.Tables[0].Rows[0]["MiddleName"] != DBNull.Value)
                    Mname = dsVictims.Tables[0].Rows[0]["MiddleName"].ToString().Trim();
                if (dsVictims.Tables[0].Rows[0]["LastName"] != DBNull.Value)
                    Lname = dsVictims.Tables[0].Rows[0]["LastName"].ToString().Trim();

                string VictimName = StrFname.Trim() + "  " + Mname.Trim() + "  " + Lname.Trim();
                lblVictimName.Text = VictimName;
            }
        }
        #endregion

        #region BindMergeSurvivors
        private void BindMergeSurvivors()
        {
            MergeAccountVerifcationManager _mergeAccountVerificationMgr = new MergeAccountVerifcationManager();
            dsSurvivors.Clear();
            dsSurvivors = _mergeAccountVerificationMgr.GetPlayerDetailsToMerge(SurvivorPlayerID);
            if (dsSurvivors.Tables[0].Rows.Count > 0)
            {
                lstMergeSurvivor.DataSource = dsSurvivors;
                lstMergeSurvivor.DataBind();
                string StrFname = "", Mname = "", Lname = "";
                if (dsSurvivors.Tables[0].Rows[0]["FirstName"] != DBNull.Value)
                    StrFname = dsSurvivors.Tables[0].Rows[0]["FirstName"].ToString().Trim();
                if (dsSurvivors.Tables[0].Rows[0]["MiddleName"] != DBNull.Value)
                    Mname = dsSurvivors.Tables[0].Rows[0]["MiddleName"].ToString().Trim();
                if (dsSurvivors.Tables[0].Rows[0]["LastName"] != DBNull.Value)
                    Lname = dsSurvivors.Tables[0].Rows[0]["LastName"].ToString().Trim();
                string SurvivorName = dsSurvivors.Tables[0].Rows[0]["FirstName"].ToString().Trim() + "  " + dsSurvivors.Tables[0].Rows[0]["MiddleName"].ToString().Trim() + "  " + dsSurvivors.Tables[0].Rows[0]["LastName"].ToString().Trim();
                lblSurvivorName.Text = SurvivorName;
            }
        }
        #endregion

        #region NextButtonClick
        protected void btnNext_Click(object sender, EventArgs e)
        {
            long MergeEnquirySessionID = 0;
            long l_SurvivorId = 0;
            MergeAccountVerifcationManager objMergeManager = new MergeAccountVerifcationManager();

            l_SurvivorId = objMergeManager.CheckMergeStatus(VictimPlayerID, SurvivorPlayerID);
            if (l_SurvivorId == 0)
                {
                    SessionInfo objSessionInfo = new SessionInfo();
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    string strUserName = Convert.ToString(objSessionInfo.LoginName);
                    long propertyId = Convert.ToInt64(Session["DefaultProp"]??0);
                    MergeEnquirySessionID = objMergeManager.InsertMergeSessionValues(VictimPlayerID, SurvivorPlayerID, strUserName,propertyId);

                    Session["VictimDetails"] = dsVictims;
                    Session["SurvivorDetails"] = dsSurvivors;
                    Session["MergeEnquirySessionID"] = MergeEnquirySessionID;

                ScriptManager.RegisterStartupScript(this, typeof(string), "PageTransfer", "Next();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "btnNext_Click", "PumaMessage('Patron Has Pending Merge With Another Patron-" + l_SurvivorId + "','Check Pending Merge');", true);
                return;
            }


        }
        #endregion

        #region CheckboxClick

        protected void chkPlayerIdVerified_CheckedChanged1(object sender, EventArgs e)
        {
            if (chkPlayerIdVerified.Checked && objGroupPermission.MERGEINQUIRY)
                BtnNext.Visible = true;
            else
                BtnNext.Visible = false;

        }
        #endregion



    }
}
