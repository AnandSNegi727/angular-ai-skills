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
using System.Drawing;


namespace ATI.Loyalty.WebApp
{
    enum UniversalMergeStatus
    {
        Ready,
        Error,
        Success
    }

    public partial class MergeAccounts : System.Web.UI.Page
    {
        #region Variable Declarations
        private DataSet dsVictimsInquiry = new DataSet();
        private DataSet dsSurvivorsInquiry = new DataSet();
        long VictimPlayerID = 0;
        long SurvivorPlayerID = 0;
        string _propertyids = string.Empty;
        MergeAccountInquiryManager objinquirymanager = new MergeAccountInquiryManager();
        private DataSet _dsStatus = new DataSet();
        private static DateTime MergeTimeout = DateTime.Now;
        bool UniversalMergeOnly = StaticGlobalInfo.objConfigInfo.UniversalMergeOnly; 
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["VictimPlayerID"] != null)
                VictimPlayerID = Convert.ToInt64(Session["VictimPlayerID"].ToString());
            if (Session["SurvivorPlayerID"] != null)
                SurvivorPlayerID = Convert.ToInt64(Session["SurvivorPlayerID"].ToString());
            if (!IsPostBack)
            {
                try
                {
                    ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                    ConfigInfo ObjConfigInfo = ConfigDetailsDAL.Get("MERGESCREENTIMER");
                    if (ObjConfigInfo.MERGESCREENEXPIRETIME > 0)
                    {
                        MergeTimeout = DateTime.Now;
                        MergeTimeout = MergeTimeout.AddSeconds(ObjConfigInfo.MERGESCREENEXPIRETIME);
                        Imgajaxtimer1.Visible = true;
                        Imgajaxtimer2.Visible = true;
                    }
                    ConfigInfo objConfigInfo = (ConfigInfo)Session["CofigInfo"];
                    hidnAppTimeOutPeriod.Value = objConfigInfo.AppTimeOut.ToString();

                    if ((Session["VictimPlayerID"] != null) && (Session["SurvivorPlayerID"] != null) && ((bool)Session["MergeOK"] == true))
                    {
                        Session["UniversalMergeProgress"] = null;
                        BindMergeInquiryLoaddata();
                        BindMergePropertyBadge();
                        BindPropertiesToMerge();
                        InsertinquiryMergeAction();
                    }
                }
                catch (Exception)
                {

                }


            }
        }

        private void IncompleteMerge()
        {
            tdAccountbadge.BgColor = "Yellow";
            lblMergeAccountbadgeStatus.Text = "Merge Incomplete ";

            Imgajaxtimer1.Visible = false;
            Imgajaxtimer2.Visible = false;
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisableTimer", "DisableTimer();", true);
            GVSurvivor.Visible = true;
            GVVictim.Visible = true;

            imgbtnStop.Visible = false;
            BtnRetry.Visible = true;
            btnMergeAccountClose.Visible = false;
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
                        if (dsVictimsInquiry.Tables.Count > 0 && dsVictimsInquiry.Tables[0].Rows.Count > 0)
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
                {}
            }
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

        #region Bind Comments
        private void BindComments(DataSet dsStatus)
        {

            //remove timer images and show grid
            //Imgajaxtimer1.Visible = false;
            //Imgajaxtimer2.Visible = false;
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisableTimer", "DisableTimer();", true);

            GVSurvivor.Visible = true;
            GVVictim.Visible = true;

            DataView dvAdjust = new DataView(dsStatus.Tables[0]);
            dvAdjust.Sort = "PropertyID";

            GVSurvivor.DataSource = dvAdjust;
            GVSurvivor.DataBind();

            GVVictim.DataSource = dvAdjust;
            GVVictim.DataBind();


        }
        #endregion

        private void setvisibility()
        {

            ConfigInfo ObjConfigInfo = ConfigDetailsDAL.Get("MERGESCREENTIMER");
            if (ObjConfigInfo.MERGESCREENEXPIRETIME > 0)
            {
                Imgajaxtimer1.Visible = true;
                Imgajaxtimer2.Visible = true;
                MergeTimeout = DateTime.Now;
                MergeTimeout = MergeTimeout.AddSeconds(ObjConfigInfo.MERGESCREENEXPIRETIME);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "MergeError", "doTimer('" + Convert.ToString(ObjConfigInfo.MERGESCREENEXPIRETIME) + "');", true);
            }

            GVSurvivor.Visible = false;
            GVVictim.Visible = false;

        }
        private void BindMergePropertyBadge()
        {
            tdAccountbadge.BgColor = "#009900";
            lblMergeAccountbadgeStatus.Text = "Processing <br/> Merge Inquiry";

            //setvisibility();
        }

        private void MergeComplete()
        {
            tdAccountbadge.BgColor = "#009900";
            lblMergeAccountbadgeStatus.Text = "Merge Complete";

            BtnRetry.Visible = false;
            imgbtnStop.Visible = false;
            imgMergeinUniverse.Visible = true;
            Imgajaxtimer1.Visible = false;//remove timer images show only grid bind
            Imgajaxtimer2.Visible = false;
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisableTimer", "DisableTimer();", true);
            btnMergeAccountCancel.Visible = true;//onlycancel button should be visible when full success merge
            btnMergeAccountClose.Visible = false;
        }
        private void UniversalMergeComplete()
        {
            tdAccountbadge.BgColor = "#009900";
            lblMergeAccountbadgeStatus.Text = "Merge Complete";

            BtnRetry.Visible = false;
            imgbtnStop.Visible = false;
            imgMergeinUniverse.Visible = false;
            Imgajaxtimer1.Visible = false;//remove timer images show only grid bind
            Imgajaxtimer2.Visible = false;
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisableTimer", "DisableTimer();", true);
            btnMergeAccountCancel.Visible = false;
            btnMergeAccountClose.Visible = true;
        }
        private void MergeError(string ErrorMessage)//Coded By Sreejith
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "MergeError", "PumaMessageMergeError('" + ErrorMessage + "','Merge Error');", true);
            IncompleteMerge();
        }
        private void UniversalMergeError(string ErrorMessage)//Coded By Sreejith
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "MergeError", "PumaMessageMergeError('" + ErrorMessage + "','Merge Error');", true);
            tdAccountbadge.BgColor = "Yellow";
            lblMergeAccountbadgeStatus.Text = "Merge Incomplete ";

            Imgajaxtimer1.Visible = false;
            Imgajaxtimer2.Visible = false;
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisableTimer", "DisableTimer();", true);
            GVSurvivor.Visible = true;
            GVVictim.Visible = true;

            imgbtnStop.Visible = false;
            btnMergeAccountClose.Visible = false;
        }

        public void MergeInquiryPropertyStatuscheck()
        {
            bool StopTimer = false;
            MergeAccountManager objMergeAccountManager = new MergeAccountManager();
            DataSet dsProperties = objMergeAccountManager.GetPropertiesToMerge(VictimPlayerID, SurvivorPlayerID);
            //get the Inquiry MergeAction values     


            if (Session["MergeEnquirySessionID"] != null)
            {
                long _EnquirySesionIDcheck = Convert.ToInt64(Session["MergeEnquirySessionID"].ToString());
                for (int i = 0; i < dsProperties.Tables[0].Rows.Count; i++)
                {
                    _propertyids = _propertyids + dsProperties.Tables[0].Rows[i]["PropertyID"].ToString() + ",";
                }

                if (Session["UniversalMergeProgress"] == null)
                {
                    _dsStatus = objinquirymanager.GetInquiryStatus(_propertyids, _EnquirySesionIDcheck, "M");
                }
                else
                {
                    _dsStatus = objinquirymanager.GetInquiryStatus(_propertyids, _EnquirySesionIDcheck, "U");
                }


                BindComments(_dsStatus);//bind to the grids

                //Select records with status 'P' ( Completed )
                DataTable _dt = new DataTable();
                _dt = _dsStatus.Tables[0];
                DataRow[] _drStatus = _dt.Select("Status = 'E'");

                DataRow[] _drOriginStatus = _dt.Select("Status = 'O'");

                if (Session["UniversalMergeProgress"] == null) //Universal Merge Button Not Clicked
                {
                    if (_drOriginStatus.Length == 0)
                    {
                        if (_dt.Select("Status <> 'P'").Count() == 0)
                        {
                            MergeComplete();
                            UpdateTimer1.Enabled = false;
                            StopTimer = true;
                            Imgajaxtimer1.Visible = false;
                            Imgajaxtimer2.Visible = false;
                        }
                        else if (_drStatus.Length > 0)//incomplete merge
                        {
                            string _StatusError = string.Empty;
                            _StatusError = Convert.ToString(_drStatus[0]["LongStatus"]);
                            MergeError(_StatusError);
                            UpdateTimer1.Enabled = false;
                            StopTimer = true;
                            Imgajaxtimer1.Visible = false;
                            Imgajaxtimer2.Visible = false;
                        }
                    }
                    //else if (_dt.Select("Status <> 'P'").Count() > 0)//incomplete merge
                    //{
                    //    IncompleteMerge();
                    //    UpdateTimer1.Enabled = true;
                    //}

                }
                else //Universal Merge Button Clicked
                {
                    if (_dt.Rows.Count > 0)
                    {
                        if (_drOriginStatus.Length == 0)
                        {
                            if (_dt.Select("Status <> 'P'").Count() == 0)
                            {
                                UniversalMergeComplete();
                                UpdateTimer1.Enabled = false;
                                StopTimer = true;
                                Session["UniversalMergeProgress"] = null;
                                Imgajaxtimer1.Visible = false;
                                Imgajaxtimer2.Visible = false;
                            }
                            else if (_drStatus.Length > 0)//incomplete merge
                            {
                                string _StatusError = string.Empty;
                                _StatusError = Convert.ToString(_drStatus[0]["LongStatus"]);
                                
                                UniversalMergeError(_StatusError);
                                UpdateTimer1.Enabled = false;
                                StopTimer = true;
                                Session["UniversalMergeProgress"] = null;
                                imgMergeinUniverse.Visible = true;
                                Imgajaxtimer1.Visible = false;
                                Imgajaxtimer2.Visible = false;
                            }
                            //else if (_dt.Select("Status <> 'P'").Count() > 0)//incomplete merge
                            //{
                            //    UpdateTimer1.Enabled = false;
                            //    StopTimer = true;
                            //    Session["UniversalMergeProgress"] = null;
                            //    imgMergeinUniverse.Visible = true;
                            //}
                        }
                    }
                    else
                    {
                        imgMergeinUniverse.Visible = false;
                        setvisibility();
                    }

                }
            }
            if (!StopTimer)
            {
                //restart timer
                UpdateTimer1.Enabled = true;
            }
        }


        private void InsertinquiryMergeAction()
        {
            MergeAccountManager objMergeAccountManager = new MergeAccountManager();
            DataSet dsProperties = objMergeAccountManager.GetPropertiesToMerge(VictimPlayerID, SurvivorPlayerID);

            //get the MeregeEnquirySessionId and insert inquiry records in MergeActionTable

            if (Session["MergeEnquirySessionID"] != null)
            {
                long _EnquirySesionID = Convert.ToInt64(Session["MergeEnquirySessionID"].ToString());

                if (!UniversalMergeOnly)
                {
                    for (int i = 0; i < dsProperties.Tables[0].Rows.Count; i++)
                    {
                        long _propertyID = Convert.ToInt64(dsProperties.Tables[0].Rows[i]["PropertyID"].ToString());
                        _propertyids = _propertyids + dsProperties.Tables[0].Rows[i]["PropertyID"].ToString() + ",";
                        Session["Propertyid"] = _propertyids;
                        objinquirymanager.InsertMergeInquiryAction(_EnquirySesionID, _propertyID, 'M', 'O', VictimPlayerID, 'O', SurvivorPlayerID, 'O');

                    }
                }
                else
                {
                    long universalPropertyId = objMergeAccountManager.GetUniversalPropertyId();

                    objinquirymanager.InsertMergeInquiryAction(_EnquirySesionID, universalPropertyId, 'M', 'O', VictimPlayerID, 'O', SurvivorPlayerID, 'O');
                }
            }
        }

        private void executeMergeUniverse()
        {
            MergeAccountManager objMergeAccountManager = new MergeAccountManager();
            if (Session["MergeEnquirySessionID"] != null)
            {
                long _EnquirySesionID = Convert.ToInt64(Session["MergeEnquirySessionID"].ToString());
                objinquirymanager.executeMergeUniverse(_EnquirySesionID, VictimPlayerID, SurvivorPlayerID);
            }
        }

        protected void BtnRetry_Click(object sender, EventArgs e)
        {
            InsertinquiryMergeAction();//start merge process again

            setvisibility();
            UpdateTimer1.Enabled = true;

            tdAccountbadge.BgColor = "#009900";
            lblMergeAccountbadgeStatus.Text = "Processing <br/> Merge Inquiry";

            imgbtnStop.Visible = true;
            BtnRetry.Visible = false;
            imgMergeinUniverse.Visible = false;

            btnMergeAccountClose.Visible = false;
        }

        protected void imgbtnStop_Click(object sender, EventArgs e)
        {
            BtnRetry.Visible = true;
            imgbtnStop.Visible = false;
            imgMergeinUniverse.Visible = false;
            UpdateTimer1.Enabled = false;
            btnMergeAccountClose.Visible = false;
            //both timer and grid false since no merge process
            Imgajaxtimer1.Visible = false;
            Imgajaxtimer2.Visible = false;
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisableTimer", "DisableTimer();", true);
            GVVictim.Visible = false;
            GVSurvivor.Visible = false;


        }



        protected void UpdateTimer1_Tick(object sender, EventArgs e)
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
                //UpdateTimer1.Enabled = false;

                BtnRetry.Visible = true;
                Imgajaxtimer1.Visible = false;
                Imgajaxtimer2.Visible = false;
                btnMergeAccountClose.Visible = false;
            }
            if (!UniversalMergeOnly)
            {
                MergeInquiryPropertyStatuscheck();
            }
            
            else
            {
                MergeInquiryUniversalOnlyStatuscheck();
            }
        }

        private void BindUniversalOnlySuccessStatus(UniversalMergeStatus ums)
        {
            GVSurvivor.Visible = true;
            GVVictim.Visible = true;

            string status = "";

            switch(ums)
            {
                case UniversalMergeStatus.Error:
                    status = "Universal Merge Error";
                    break;
                case UniversalMergeStatus.Ready:
                    status = "Universal Merge ready to begin";
                    break;
                case UniversalMergeStatus.Success:
                    status = "Universal Merge Success";
                    break;
            }

            DataSet dsVInquiry = new DataSet();
            DataTable dtVInquiry = new DataTable();
            DataColumn dcVictim = new DataColumn("VictimReasonComment", typeof(string));
            dtVInquiry.Columns.Add(dcVictim);
            DataRow drVInquiry = dtVInquiry.NewRow();
            drVInquiry["VictimReasonComment"] = status;
            dtVInquiry.Rows.Add(drVInquiry);
            dsVInquiry.Tables.Add(dtVInquiry);

            GVVictim.DataSource = dsVInquiry;
            GVVictim.DataBind();

            DataSet dsSInquiry = new DataSet();
            DataTable dtSInquiry = new DataTable();
            DataColumn dcSVictim = new DataColumn("SurvivorReasonComment", typeof(string));
            dtSInquiry.Columns.Add(dcSVictim);
            DataRow drSInquiry = dtSInquiry.NewRow();
            drSInquiry["SurvivorReasonComment"] = status;
            dtSInquiry.Rows.Add(drSInquiry);
            dsSInquiry.Tables.Add(dtSInquiry);

            GVSurvivor.DataSource = dsSInquiry;
            GVSurvivor.DataBind();

        }

        private void MergeInquiryUniversalOnlyStatuscheck()
        {
            if (Session["MergeEnquirySessionID"] != null)
            {
                if (Session["UniversalMergeProgress"] == null) //Universal Merge only before clicking universal merge
                {
                    BindUniversalOnlySuccessStatus(UniversalMergeStatus.Ready);

                    tdAccountbadge.BgColor = "#009900";
                    lblMergeAccountbadgeStatus.Text = "Property Merge Disabled";

                    BtnRetry.Visible = false;
                    imgbtnStop.Visible = false;
                    imgMergeinUniverse.Visible = true;
                    Imgajaxtimer1.Visible = false;//remove timer images show only grid bind
                    Imgajaxtimer2.Visible = false;
                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisableTimer", "DisableTimer();", true);
                    btnMergeAccountCancel.Visible = true;//onlycancel button should be visible when full success merge
                    btnMergeAccountClose.Visible = false;
                    UpdateTimer1.Enabled = false;

                    Imgajaxtimer1.Visible = false;
                    Imgajaxtimer2.Visible = false;
                }
                else // universal merge only after clicking universal merge
                {

                    MergeAccountManager objMergeAccountManager = new MergeAccountManager();
                    DataSet dsProperties = objMergeAccountManager.GetPropertiesToMerge(VictimPlayerID, SurvivorPlayerID);

                    long _EnquirySesionIDcheck = Convert.ToInt64(Session["MergeEnquirySessionID"].ToString());
                    for (int i = 0; i < dsProperties.Tables[0].Rows.Count; i++)
                    {
                        _propertyids = _propertyids + dsProperties.Tables[0].Rows[i]["PropertyID"].ToString() + ",";
                    }

                    long universalPropertyId = objMergeAccountManager.GetUniversalPropertyId();

                    _dsStatus = objinquirymanager.GetInquiryStatus(universalPropertyId.ToString(), _EnquirySesionIDcheck, "U");


                    //BindComments(_dsStatus);//bind to the grids

                    //Select records with status 'P' ( Completed )
                    DataTable _dt = new DataTable();
                    _dt = _dsStatus.Tables[0];
                    DataRow[] _drStatus = _dt.Select("Status = 'E'");

                    DataRow[] _drOriginStatus = _dt.Select("Status = 'O'");

                    if (_dt.Rows.Count > 0)
                    {
                        if (_drOriginStatus.Length == 0)
                        {
                            if (_dt.Select("Status <> 'P'").Count() == 0)
                            {
                                BindUniversalOnlySuccessStatus(UniversalMergeStatus.Success);

                                UniversalMergeComplete();
                                UpdateTimer1.Enabled = false;                               
                                Session["UniversalMergeProgress"] = null;
                                Imgajaxtimer1.Visible = false;
                                Imgajaxtimer2.Visible = false;

                            }
                            else if (_drStatus.Length > 0)//incomplete merge
                            {
                                string _StatusError = string.Empty;
                                _StatusError = Convert.ToString(_drStatus[0]["LongStatus"]);
                                BindUniversalOnlySuccessStatus(UniversalMergeStatus.Error);
                                UniversalMergeError(_StatusError);
                                UpdateTimer1.Enabled = false;
                                Session["UniversalMergeProgress"] = null;
                                imgMergeinUniverse.Visible = true;
                                Imgajaxtimer1.Visible = false;
                                Imgajaxtimer2.Visible = false;
                            }
                            //else if (_dt.Select("Status <> 'P'").Count() > 0)//incomplete merge
                            //{
                            //    UpdateTimer1.Enabled = false;
                            //    StopTimer = true;
                            //    Session["UniversalMergeProgress"] = null;
                            //    imgMergeinUniverse.Visible = true;
                            //}
                        }
                    }
                    else
                    {
                        imgMergeinUniverse.Visible = false;
                        setvisibility();
                    }

                }
            }
        }

        protected void btnMergeAccountCancel_Click(object sender, EventArgs e)
        {
            //Session.Remove("VictimPlayerID");
            //Session.Remove("MergeEnquirySessionID");
            //Session.Remove("SurvivorDetails");
            //Session.Remove("VictimDetails");
            //Session.Remove("SurvivorPlayerID");
            //Session.Remove("MergeOK");
            //Session.Remove("UniversalMergeProgress");
            UpdateTimer1.Enabled = false;
            btnMergeAccountClose.Visible = false;
            ScriptManager.RegisterStartupScript(this, typeof(string), "PageTransfertoStart", "Cancel();", true);


        }

        protected void btnMergeAccountClose_Click(object sender, EventArgs e)
        {
            UpdateTimer1.Enabled = false;
            btnMergeAccountClose.Visible = false;
            ScriptManager.RegisterStartupScript(this, typeof(string), "Close", "Close();", true);
        }

        protected void imgMergeinUniverse_Click(object sender, EventArgs e)
        {

            //InsertinquiryMergeAction();
            imgMergeinUniverse.Visible = false;
            setvisibility();
            Session["UniversalMergeProgress"] = "Yes";
            UpdateTimer1.Enabled = true;
            executeMergeUniverse();

        }




    }
}
