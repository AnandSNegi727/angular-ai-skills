using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using System.Drawing;
using System.Text;



namespace ATI.Loyalty.WebApp
{
    public partial class MergeInquiry : System.Web.UI.Page
    {
        #region Variable Declarations
        private DataSet dsVictimsInquiry = new DataSet();
        private DataSet dsSurvivorsInquiry = new DataSet();
        long VictimPlayerID = 0;
        long SurvivorPlayerID = 0;
        string _propertyids = string.Empty;
        MergeAccountInquiryManager objinquirymanager = new MergeAccountInquiryManager();
        ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;
        private DateTime _MergeRequeststarttime;
        GroupPermissionInfo objGroupPermission;
        private DataSet _dsStatus = new DataSet();
        private static DateTime MergeTimeout = DateTime.Now;
        private static DateTime MergeStartTime = DateTime.Now;
        bool UniversalMergeOnly = StaticGlobalInfo.objConfigInfo.UniversalMergeOnly; 
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            

            try
            {

                if (Session["VictimPlayerID"] != null)
                    VictimPlayerID = Convert.ToInt64(Session["VictimPlayerID"].ToString());
                if (Session["SurvivorPlayerID"] != null)
                    SurvivorPlayerID = Convert.ToInt64(Session["SurvivorPlayerID"].ToString());

                if (!IsPostBack)
                {
                    ConfigInfo ObjConfigInfo = ConfigDetailsDAL.Get("MERGESCREENTIMER");
                    if (ObjConfigInfo.MERGESCREENEXPIRETIME > 0)
                    {
                        MergeTimeout = DateTime.Now;
                        MergeTimeout = MergeTimeout.AddSeconds(ObjConfigInfo.MERGESCREENEXPIRETIME);
                        image1.Visible = true;
                        image2.Visible = true;
                    }

                    ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();

                    ConfigInfo objConfigInfo = (ConfigInfo)Session["CofigInfo"];
                    hidnAppTimeOutPeriod.Value = objConfigInfo.AppTimeOut.ToString();

                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }
                    bool ret = setPermissions();
                    if ((Session["VictimPlayerID"] != null) && (Session["SurvivorPlayerID"] != null))
                    {
                        BindMergeInquiryLoaddata();
                        BindMergePropertyBadge();
                        BindPropertiesToMerge();
                        if (!UniversalMergeOnly)
                        {
                            InsertinquiryMergeAction();
                        }

                        //get the universal variable mergeinquiryduration in minutes
                        hdnduration.Value = objConfigInfo.MERGEINQUIRYDURATION.ToString();
                        hdnInquiryStarttime.Value = DateTime.Now.ToString();
                        MergeStartTime = DateTime.Now;

                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "MergeInquiry", ex.Message);
            }
        }
        private void BindMergeInquiryLoaddata()
        {
            if (Session["SurvivorPlayerID"] != null && Session["VictimPlayerID"] != null)
            {
                //bind the ids of both survivor and victim
                //lblMergeSurvivorID.Text = Session["SurvivorPlayerID"].ToString();
                //LblMergeVictimID.Text = Session["VictimPlayerID"].ToString();
                lblMergeSurvivorID.Text = Convert.ToString(Session["SurvivorUniversalPlayerID"]);
                LblMergeVictimID.Text = Convert.ToString(Session["VictimUniversalPlayerID"]);
                string StrFname = "", Mname = "", Lname = "";
                try
                {
                    if (Session["VictimDetails"] != null && Session["SurvivorDetails"] != null)
                    {
                        //bind the merge victim name
                        dsVictimsInquiry = (DataSet)Session["VictimDetails"];
                        if (dsVictimsInquiry.Tables.Count > 0 && dsVictimsInquiry.Tables[0].Rows.Count>0)
                        {
                            if (dsVictimsInquiry.Tables[0].Rows[0]["FirstName"] != DBNull.Value)
                                StrFname = dsVictimsInquiry.Tables[0].Rows[0]["FirstName"].ToString().Trim();
                            if (dsVictimsInquiry.Tables[0].Rows[0]["MiddleName"] != DBNull.Value)
                                Mname = dsVictimsInquiry.Tables[0].Rows[0]["MiddleName"].ToString().Trim();
                            if (dsVictimsInquiry.Tables[0].Rows[0]["LastName"] != DBNull.Value)
                                Lname = dsVictimsInquiry.Tables[0].Rows[0]["LastName"].ToString().Trim();

                            string _victimname = StrFname.Trim() + "  " + Mname.Trim() + "  " + Lname.Trim();

                            lblMergeVictimName.Text = _victimname;
                        }
                        //bind the merge survivor name
                        dsSurvivorsInquiry = (DataSet)Session["SurvivorDetails"];
                        if (dsSurvivorsInquiry.Tables.Count > 0 && dsSurvivorsInquiry.Tables[0].Rows.Count > 0)
                        {
                            StrFname = ""; Mname = ""; Lname = "";
                            if (dsSurvivorsInquiry.Tables[0].Rows[0]["FirstName"] != DBNull.Value)
                                StrFname = dsSurvivorsInquiry.Tables[0].Rows[0]["FirstName"].ToString().Trim();
                            if (dsSurvivorsInquiry.Tables[0].Rows[0]["MiddleName"] != DBNull.Value)
                                Mname = dsSurvivorsInquiry.Tables[0].Rows[0]["MiddleName"].ToString().Trim();
                            if (dsSurvivorsInquiry.Tables[0].Rows[0]["LastName"] != DBNull.Value)
                                Lname = dsSurvivorsInquiry.Tables[0].Rows[0]["LastName"].ToString().Trim();

                            string _Survivorname = StrFname.Trim() + "  " + Mname.Trim() + "  " + Lname.Trim();
                            LblMergeSurvivorName.Text = _Survivorname;
                        }
                    }
                }
                catch (Exception)
                {
                    
                }
            }
        }

        private void BindMergePropertyBadge()
        {
            tdMergeInquirybadge.BgColor = "#009900";
            lblMergeInquirybadgeStatus.Text = "Processing <br/> Merge Inquiry";
            imgbtnStop.Visible = true;

            //setvisibility();

        }
        private void MergeError(string ErrorMessage)//Coded By Sreejith
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "MergeError", "PumaMessageMergeinquiry('" + ErrorMessage + "','Merge Error');", true);
            IncompleteMerge();
        }
        private void IncompleteMerge()
        {
            tdMergeInquirybadge.BgColor = "Yellow";
            lblMergeInquirybadgeStatus.Text = "Resolve Issues <br/> to Merge ";
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (objGroupPermission.MERGEINQUIRY)
            {
                BtnTestAgain.Visible = true;
            }

            imgbtnStop.Visible = false;
            BtnRetry.Visible = false;


        }
        private void ReadytoMerge()
        {
            tdMergeInquirybadge.BgColor = "White";
            lblMergeInquirybadgeStatus.Text = "";
            chkInquiryOK.Visible = true;
            BtnTestAgain.Visible = false;
            imgbtnStop.Visible = false;
            BtnRetry.Visible = false;
            image1.Visible = true;
            image2.Visible = true;
        }


        #region BindProperties
        private void BindPropertiesToMerge()
        {
            MergeAccountManager objMergeAccountManager = new MergeAccountManager();
            try
            {
                DataSet dsProperties = objMergeAccountManager.GetPropertiesToMerge(VictimPlayerID, SurvivorPlayerID);

                DataView dvAdjust = new DataView(dsProperties.Tables[0]);
                dvAdjust.Sort = "PropertyID";

                GVInquiryProperty.DataSource = dvAdjust;
                GVInquiryProperty.DataBind();
            }
            catch (Exception)
            {
                
            }
        }
        #endregion

        #region INSERT INQUIRY MERGE ACTION
       
        private void InsertinquiryMergeAction()
        {
            string _propertyids = string.Empty;
            MergeAccountManager objMergeAccountManager = new MergeAccountManager();
            DataSet dsProperties = objMergeAccountManager.GetPropertiesToMerge(VictimPlayerID, SurvivorPlayerID);

            //get the MeregeEnquirySessionId and insert inquiry records in MergeActionTable

            if (Session["MergeEnquirySessionID"] != null)
            {
                long _EnquirySesionID = Convert.ToInt64(Session["MergeEnquirySessionID"].ToString());

                for (int i = 0; i < dsProperties.Tables[0].Rows.Count; i++)
                {
                    long _propertyID = Convert.ToInt64(dsProperties.Tables[0].Rows[i]["PropertyID"].ToString());
                    _propertyids = _propertyids + dsProperties.Tables[0].Rows[i]["PropertyID"].ToString() + ",";

                    objinquirymanager.InsertMergeInquiryAction(_EnquirySesionID, _propertyID, 'I', 'O', VictimPlayerID, 'O', SurvivorPlayerID, 'O');

                }

            }

        }
 #endregion
        #region CHK INQUIRY OK
        
        protected void chkInquiryOK_CheckedChanged(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (objGroupPermission.MERGEACTION)
            {
                BtnMerge.Visible = true;
            }
        }

#endregion
        protected void imgbtnStop_Click(object sender, EventArgs e)
        {
            try
            {
                imgbtnStop.Visible = false;
                UpdateTimer.Enabled = false;
                
                BtnRetry.Visible = true;
                //stop showing images to make feel that timer stopped

                image1.Visible = false;
                image2.Visible = false;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisableTimer", "DisableTimer();", true);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("imgbtnStop_Click", "MergeInquiry", ex.Message);
            }
        }


        //method to be exceuted every 5 sec-timer event

        public void MergeInquiryPropertyStatuscheck()
        {
            bool StopTimer = false;
            MergeAccountManager objMergeAccountManager = new MergeAccountManager();
            DataSet dsProperties = objMergeAccountManager.GetPropertiesToMerge(VictimPlayerID, SurvivorPlayerID);

            //get the MeregeEnquirySessionId and insert inquiry records in MergeActionTable

            if (Session["MergeEnquirySessionID"] != null)
            {

                if (!UniversalMergeOnly)
                {

                    long _EnquirySesionIDcheck = Convert.ToInt64(Session["MergeEnquirySessionID"].ToString());
                    for (int i = 0; i < dsProperties.Tables[0].Rows.Count; i++)
                    {
                        _propertyids = _propertyids + dsProperties.Tables[0].Rows[i]["PropertyID"].ToString() + ",";
                    }

                    _dsStatus = objinquirymanager.GetInquiryStatus(_propertyids, _EnquirySesionIDcheck, "I");

                    if (_dsStatus.Tables.Count > 0)
                    {
                        if (_dsStatus.Tables[0].Rows.Count > 0)
                        {
                            //bind the grids(victim and survivor)
                            BindallComments(_dsStatus);



                            //bind the last MergeInquiry Success datetime in the label
                            lbllastmergeinquirydate.Text = String.Format("{0:MM/dd/yyyy}", _dsStatus.Tables[0].Rows[0]["LastUpdatedDateTime"].ToString());
                            //if (Convert.ToString(_dsStatus.Tables[0].Rows[0]["Status"]) != "P")
                            //{
                            //Select records with status 'P' ( Completed )
                            DataTable _dt = new DataTable();
                            _dt = _dsStatus.Tables[0];
                            DataRow[] _drStatus = _dt.Select("Status = 'E'");

                            DataRow[] _drOriginStatus = _dt.Select("Status = 'O'");
                            if (_drOriginStatus.Length == 0)
                            {
                                //  var query = from p in _dt.AsEnumerable() where (p.Field<char>("Status") == 'P')select p;//||(p.Field<char>("Status") == 'E'))
                                if (_dt.Select("Status <> 'P'").Count() == 0)
                                {
                                    ReadytoMerge();
                                    UpdateTimer.Enabled = false;
                                    StopTimer = true;
                                    image1.Visible = false;
                                    image2.Visible = false;
                                }
                                //commented on 26-03-2013
                                else if (_drStatus.Length > 0)//incomplete merge
                                {
                                    string _StatusError = string.Empty;
                                    _StatusError = Convert.ToString(_drStatus[0]["LongStatus"]);
                                    MergeError(_StatusError);
                                    UpdateTimer.Enabled = false;
                                    StopTimer = true;
                                    image1.Visible = false;
                                    image2.Visible = false;
                                }
                            }
                            //else if (Convert.ToString(_dsStatus.Tables[0].Rows[0]["Status"]) == "E")
                            //{
                            //    string _StatusError = string.Empty;
                            //    _StatusError = Convert.ToString(_dsStatus.Tables[0].Rows[0]["LongStatus"]);
                            //    MergeError(_StatusError);
                            //    UpdateTimer.Enabled = false;
                            //    StopTimer = true;
                            //    image1.Visible = false;
                            //    image2.Visible = false;
                            //}
                            //else if (_dt.Select("Status <> 'P'").Count() > 0)//incomplete merge
                            //{
                            //    IncompleteMerge();
                            //    UpdateTimer.Enabled = true;
                            //}
                            //}
                            //else
                            //{
                            //        ReadytoMerge();
                            //        UpdateTimer.Enabled = false;
                            //        StopTimer = true;
                            //}
                        }

                    }///////////
                }
                else
                {
                    ReadytoMerge();
                    UpdateTimer.Enabled = false;
                    StopTimer = true;
                    image1.Visible = false;
                    image2.Visible = false;
                    

                    GVSurvivorInquiry.Visible = true;
                    GVVictimInquiry.Visible = true;

                    DataSet dsVInquiry = new DataSet();
                    DataTable dtVInquiry = new DataTable();
                    DataColumn dcVictim = new DataColumn("VictimReasonComment", typeof(string));
                    dtVInquiry.Columns.Add(dcVictim);
                    DataRow drVInquiry = dtVInquiry.NewRow();
                    drVInquiry["VictimReasonComment"] = "Property Merge Disabled. Universal Merge Only.";
                    dtVInquiry.Rows.Add(drVInquiry);
                    dsVInquiry.Tables.Add(dtVInquiry);

                    GVVictimInquiry.DataSource = dsVInquiry;
                    GVVictimInquiry.DataBind();

                    DataSet dsSInquiry = new DataSet();
                    DataTable dtSInquiry = new DataTable();
                    DataColumn dcSVictim = new DataColumn("SurvivorReasonComment", typeof(string));
                    dtSInquiry.Columns.Add(dcSVictim);
                    DataRow drSInquiry = dtSInquiry.NewRow();
                    drSInquiry["SurvivorReasonComment"] = "Property Merge Disabled. Universal Merge Only.";
                    dtSInquiry.Rows.Add(drSInquiry);
                    dsSInquiry.Tables.Add(dtSInquiry);

                    GVSurvivorInquiry.DataSource = dsSInquiry;
                    GVSurvivorInquiry.DataBind();

                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisableTimer", "DisableTimer();", true);

                }
            }
            if (!StopTimer)//timer start again
            {
                UpdateTimer.Enabled = true;
            }

        }

        private void BindallComments(DataSet _dsData)
        {
            //remove timer images and show grid
            //image1.Visible = false;
            //image2.Visible = false;
            
            GVSurvivorInquiry.Visible = true;
            GVVictimInquiry.Visible = true;

            DataView dvAdjust = new DataView(_dsData.Tables[0]);
            dvAdjust.Sort = "PropertyID";

            GVVictimInquiry.DataSource = dvAdjust;
            GVVictimInquiry.DataBind();

            GVSurvivorInquiry.DataSource = dvAdjust;
            GVSurvivorInquiry.DataBind();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisableTimer", "DisableTimer();", true);

        }
        protected void BtnMerge_Click(object sender, EventArgs e)
        {
            bool _mergelimitsuccess = CheckInquiryduration();
            if (_mergelimitsuccess == true)
            {
                hdnMergeStatus.Value = "true";

                Session["MergeOK"] = true;//ready to merge
                ScriptManager.RegisterStartupScript(this, typeof(string), "PageTransfer", "Next();", true);
            }
        }
        private bool CheckInquiryduration()
        {
            bool enquiryflag = false;
            DateTime _mergeinquirytime = DateTime.Now;
            try
            {
                _MergeRequeststarttime = MergeStartTime;
                TimeSpan _diff = _mergeinquirytime - _MergeRequeststarttime;

                if (_diff.Minutes > Convert.ToInt16(hdnduration.Value.ToString()))
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckInquiryduration", "PumaMessageMergeinquiry('The Merge Inquiry Duration has exceeded the allowed Duration limit','Merge Inquiry Time Duration Validation');", true);
                    enquiryflag =  false;
                }
                else
                    enquiryflag =  true;
            }
            catch(Exception)
            {

            }
            return enquiryflag;
        }

        protected void BtnRetry_Click(object sender, EventArgs e)
        {
            InsertinquiryMergeAction();//start the inquiry process again
            setvisibility();

            UpdateTimer.Enabled = true;
            tdMergeInquirybadge.BgColor = "#009900";
            lblMergeInquirybadgeStatus.Text = "Processing <br/> Merge Inquiry";
            //imgbtnStop.Visible = true;
            //BtnRetry.Visible = false;
            //MergeTimeout = DateTime.Now;
        }

        private void setvisibility()
        {
            
            ConfigInfo ObjConfigInfo = ConfigDetailsDAL.Get("MERGESCREENTIMER");
                    if (ObjConfigInfo.MERGESCREENEXPIRETIME > 0)
                    {
                        image1.Visible = true;
                        image2.Visible = true;
                        MergeTimeout = DateTime.Now;
                        MergeTimeout = MergeTimeout.AddSeconds(ObjConfigInfo.MERGESCREENEXPIRETIME);
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "MergeError", "doTimer('" + Convert.ToString(ObjConfigInfo.MERGESCREENEXPIRETIME) + "');", true);
                    }

            GVSurvivorInquiry.Visible = false;
            GVVictimInquiry.Visible = false;
         
        }

        protected void btnMergeInquiryCancel_Click(object sender, EventArgs e)
        {
          
            UpdateTimer.Enabled = false;
            ScriptManager.RegisterStartupScript(this, typeof(string), "PageTransfer", "Cancel();", true);

        }

        //protected void lnkcancelTabt_Click(object sender, EventArgs e)
        //{
        //    if (Session["VictimPlayerID"] != null && Session["SurvivorPlayerID"] != null)
        //    {

        //        if (webTabMergeAccounts.SelectedIndex == 1)
        //        {
        //            webTabMergeAccounts.SelectedIndex = 0;
        //            transferPage(webTabMergeAccounts.SelectedIndex);
        //        }
        //    }
        //    else
        //        Response.Redirect("Home.aspx", true);

        //    ToggleTabImages();
        //}

        protected void UpdateTimer_Tick(object sender, EventArgs e)
        {
            //if (hdnMergeTimeOut.Value != "")
            //{
            //    //MergeTimeout = DateTime.Now;
            //    MergeTimeout = MergeTimeout.AddSeconds(Convert.ToDouble(hdnMergeTimeOut.Value));
            //    hdnMergeTimeOut.Value = "";
            //}
            if (MergeTimeout < DateTime.Now)
            {
                imgbtnStop.Visible = false;
                //UpdateTimer.Enabled = false;

                BtnRetry.Visible = true;
                image1.Visible = false;
                image2.Visible = false;
            }
            MergeInquiryPropertyStatuscheck();
        }

        protected void BtnTestAgain_Click(object sender, EventArgs e)
        {
            UpdateTimer.Enabled = true;//starting method execution again

            tdMergeInquirybadge.BgColor = "#009900";
            lblMergeInquirybadgeStatus.Text = "Processing <br/> Merge Inquiry";

            setvisibility();

            BtnTestAgain.Visible = false;
            imgbtnStop.Visible = true;
            BtnRetry.Visible = false;
        }

        #region SETPERMISSION

        private bool setPermissions()
        {
            if (!objGroupPermission.MERGEINQUIRY)
            {
                BtnTestAgain.Visible = false;
            }
            if (!objGroupPermission.MERGEACTION)
            {
                BtnMerge.Visible = false;
            }
            return objGroupPermission.MERGEINQUIRY;

        }

        #endregion
    }
}
