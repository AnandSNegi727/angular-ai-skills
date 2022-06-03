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
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp
{
    public partial class EarningRuleTestAndValidate : System.Web.UI.Page
    {

        #region PUBLIC DECLARATION

        GroupPermissionInfo objGroupPermission;
        EarningRulesTestManager objEarningRulesTestManager = new EarningRulesTestManager();
        EarningRuleInfo objEarningRuleInfo = new EarningRuleInfo();

        #endregion

        #region Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindControls(objEarningRuleInfo);
                    imgCancel.Visible = true;

                    if (chkOK.Checked)
                    {
                        imgSave.Visible = true;
                        imgStop.Visible = false;
                    }
                    else
                    {
                        imgSave.Visible = false;
                        imgStop.Visible = false;
                    }
                   
                }
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                bool ret = setPermissions();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Earning Rules Test and Validate", ex.Message);
            }
        }

        protected void chkOK_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (!setPermissions())
                {
                    return;
                }
                string valMessage = Validation();
                if (chkOK.Checked)
                {
                    if (string.IsNullOrEmpty(valMessage))
                    {
                        imgSave.Visible = true;
                        imgCancel.Visible = true;
                        imgStop.Visible = false;
                    }
                    else
                    {
                        //Call JS Alert
                        //ScriptManager.RegisterStartupScript(this.Page, GetType(), "Javascript", "javascript: ShowValidationSummary('" + valMessage + "'); ", true);
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "ERTV", "PumaMessage('" + valMessage + "','Earning Rule Mandatory Fields');", true);
                        imgSave.Visible = false;
                        imgCancel.Visible = true;
                        imgStop.Visible = false;
                    }
                }
                else
                {
                    imgSave.Visible = false;
                    imgCancel.Visible = true;
                    imgStop.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("chkOK_CheckedChanged", "EarningRuleTestAndValidate", ex.Message);
            }
        }

        protected void imgCancel_Click(object sender, ImageClickEventArgs e)
        {

            Session["EarningRuleObj"] = null;
            Response.Redirect("Home.aspx");
        }

        protected void hdnLnk_Click(object sender, EventArgs e)
        {
            if (hdnSave.Value == "0")
            {
                Save();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Save", "_onunload();", true);
            }
        }


        protected void imgSave_Click(object sender, EventArgs e)
        {
            try
            {
                EnableDisable(false);
                imgStop.Visible = true;
                imgCancel.Visible = false;
                hdnSave.Value = "0";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "doTimer();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("imgSave_Click", "EarningRuleTestAndValidate", ex.Message);
            }
            //Save();
        }

        protected void imgCalculate_Click(object sender, EventArgs e)
        {
            CalculateEarning();
        }
        protected void imgStop_Click(object sender, EventArgs e)
        {
            //if (Session["EarningRuleObj"] != null)
            //    Session["EarningRuleObj"] = null;
            imgCancel.Visible = true;
            hdnSave.Value = "1";
            EnableDisable(true);

        }


        #endregion

        #region UserDefined Functions

        #region BindControls
        /// <summary>
        /// Binds all the controls with corresponding fields from session object
        /// </summary>
        /// <param name="objEarningRuleInfo"></param>

        private void BindControls(EarningRuleInfo objEarningRuleInfo)
        {
            try
            {
                BindPropertyDropDown();
                BindGameTypesDropDown();
                BindRateTypesDropDown();

                if (Session["EarningRuleObj"] != null)
                {
                    objEarningRuleInfo = (EarningRuleInfo)Session["EarningRuleObj"];

                    ltrEarningRuleName.Text = objEarningRuleInfo.EarningRuleName;
                    ltrTierPoint.Text = objEarningRuleInfo.EarningRate.ToString("#,###");
                    ltrBasisValue.Text = objEarningRuleInfo.EarningBasisValue.ToString("#,###");
                    ltrBasis.Text = objEarningRuleInfo.EarningBasisName;

                    ltrFromDate.Text = objEarningRuleInfo.EarningRuleStartDate.ToShortDateString();

                    if (objEarningRuleInfo.EarningRuleStartTime != null)
                        ltrFromTime.Text = objEarningRuleInfo.EarningRuleStartTime.ToString();
                    else
                        ltrFromTime.Text = "00:00:00";

                    ltrToDate.Text = objEarningRuleInfo.EarningRuleEndDate.ToShortDateString();

                    if (objEarningRuleInfo.EarningRuleEndTime != null)
                        ltrToTime.Text = objEarningRuleInfo.EarningRuleEndTime.ToString();
                    else
                        ltrToTime.Text = "00:00:00";

                    List<PopupManagerInfo> lstRateTypeInfo = objEarningRuleInfo.EarningRuleRateTypeInfo;
                    List<EarningRulePropertyInfo> lstPropertyInfo = objEarningRuleInfo.EarningRulePropertyInfo;
                    List<PopupManagerInfo> lstGameTypeInfo = objEarningRuleInfo.EarningRuleGameTypeInfo;

                    lstRatingTypes.DataSource = lstRateTypeInfo;
                    lstRatingTypes.DataTextField = "Name";
                    lstRatingTypes.DataValueField = "Id";
                    lstRatingTypes.DataBind();

                    lstProperties.DataSource = lstPropertyInfo;
                    lstProperties.DataTextField = "PropertyName";
                    lstProperties.DataValueField = "PropertyID";
                    lstProperties.DataBind();

                    lstGameTypes.DataSource = lstGameTypeInfo;
                    lstGameTypes.DataTextField = "Name";
                    lstGameTypes.DataValueField = "Id";
                    lstGameTypes.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindControls", "EarningRuleTestAndValidate", ex.Message);
            }

        }

        #endregion

        #region BindPropertyDropDown
        private void BindPropertyDropDown()
        {
            try
            {
                DataSet dsProperty = new DataSet();
                dsProperty = objEarningRulesTestManager.GetAllProperty();
                if (dsProperty != null)
                {
                    if (dsProperty.Tables[0].Rows.Count > 0)
                    {
                        ddlProperty.DataSource = dsProperty;
                        ddlProperty.DataTextField = "PropertyName";
                        ddlProperty.DataValueField = "PropertyID";
                        ddlProperty.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPropertyDropDown", "EarningRuleTestAndValidate", ex.Message);
            }
        }
        #endregion

        #region BindGameTypesDropDown

        private void BindGameTypesDropDown()
        {
            try
            {
                DataSet dsGameTypes = new DataSet();
                dsGameTypes = objEarningRulesTestManager.GetAllGameTypes();
                if (dsGameTypes != null)
                {
                    if (dsGameTypes.Tables[0].Rows.Count > 0)
                    {
                        ddlGameType.DataSource = dsGameTypes;
                        ddlGameType.DataTextField = "GameTypeName";
                        ddlGameType.DataValueField = "GameTypeID";
                        ddlGameType.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGameTypesDropDown", "EarningRuleTestAndValidate", ex.Message);
            }
        }

        #endregion

        #region BindRateTypesDropDown
        private void BindRateTypesDropDown()
        {
            try
            {
                DataSet dsRateTypes = new DataSet();
                dsRateTypes = objEarningRulesTestManager.GetAllRateTypes();
                if (dsRateTypes != null)
                {
                    if (dsRateTypes.Tables[0].Rows.Count > 0)
                    {
                        ddlRatingType.DataSource = dsRateTypes;
                        ddlRatingType.DataTextField = "RatingType";
                        ddlRatingType.DataValueField = "RatingTypeID";
                        ddlRatingType.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindRateTypesDropDown", "EarningRuleTestAndValidate", ex.Message);
            }
        }
        #endregion

        #region CalculateEarning
        /// <summary>
        /// when the three drop downs are selected and a rating value is entered then the function calculates earning 
        /// according to the formula Earning = (RatingValueEntered/BasisValue) x BaseRate
        /// if the dropdown values selected are not listed in the list boxes below, then the earning value will be 0
        /// </summary>

        private void CalculateEarning()
        {
            bool selctedProperty = false;
            bool selctedRatingType = false;
            bool selctedGameType = false;
            try
            {
                if (Session["EarningRuleObj"] != null)
                {
                    objEarningRuleInfo = (EarningRuleInfo)Session["EarningRuleObj"];
                    List<PopupManagerInfo> lstRateTypeInfo = objEarningRuleInfo.EarningRuleRateTypeInfo;
                    List<EarningRulePropertyInfo> lstPropertyInfo = objEarningRuleInfo.EarningRulePropertyInfo;
                    List<PopupManagerInfo> lstGameTypeInfo = objEarningRuleInfo.EarningRuleGameTypeInfo;

                    //Check whether the selected value in the propertydropdown  is in the session object
                    if (lstPropertyInfo != null)
                    {
                        var LProperty = from _Property in lstPropertyInfo
                                        where (_Property.PropertyID == Convert.ToInt64(ddlProperty.SelectedValue))
                                        select _Property;

                        foreach (EarningRulePropertyInfo item in LProperty)
                        {
                            selctedProperty = true;
                        }
                    }

                    //Check whether the selected value in the Rating dropdown  is in the session object
                    if (lstRateTypeInfo != null)
                    {
                        var LRatingType = from _RatingType in lstRateTypeInfo
                                          where (_RatingType.Id == Convert.ToInt64(ddlRatingType.SelectedValue))
                                          select _RatingType;

                        foreach (PopupManagerInfo item in LRatingType)
                        {
                            selctedRatingType = true;
                        }
                    }

                    //Check whether the selected value in the GameType dropdown  is in the session object
                    if (lstGameTypeInfo != null)
                    {
                        var LGameType = from _GameType in lstGameTypeInfo
                                        where (_GameType.Id == Convert.ToInt64(ddlGameType.SelectedValue))
                                        select _GameType;

                        foreach (PopupManagerInfo item in LGameType)
                        {
                            selctedGameType = true;
                        }
                    }

                    if (selctedProperty == true && selctedRatingType == true && selctedGameType == true)
                    {
                        string strCalculated = string.Empty;
                        decimal ratingValue = 0;
                        decimal calculatedValue = 0;

                        if (txtRatingValue.Text != "")
                            ratingValue = Convert.ToDecimal(txtRatingValue.Text);

                        calculatedValue = (objEarningRuleInfo.EarningRate) * (ratingValue / objEarningRuleInfo.EarningBasisValue);


                        strCalculated = calculatedValue.ToString("#,###") + " Tier Points to Tier Point Bucket";
                        txtErnRule.Text = strCalculated;
                    }

                    else
                    {
                        txtErnRule.Text = "0";
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CalculateEarning", "EarningRuleTestAndValidate", ex.Message);
            }

        }
        #endregion

        #region Validation
        /// <summary>
        /// To Validate whether the session object Session["EarningRuleObj"] contains all mandatory fields
        /// </summary>
        /// <returns>string message value</returns>
        private string Validation()
        {
            string ret = string.Empty;
            try
            {

                List<PopupManagerInfo> lstRateTypeInfo = objEarningRuleInfo.EarningRuleRateTypeInfo;
                List<EarningRulePropertyInfo> lstPropertyInfo = objEarningRuleInfo.EarningRulePropertyInfo;
                List<PopupManagerInfo> lstGameTypeInfo = objEarningRuleInfo.EarningRuleGameTypeInfo;

                if (Session["EarningRuleObj"] != null)
                {
                    objEarningRuleInfo = (EarningRuleInfo)Session["EarningRuleObj"];

                    if (string.IsNullOrEmpty(objEarningRuleInfo.EarningRuleName))
                        ret = ret + "Earning Rule Name";

                    if (objEarningRuleInfo.EarningBasisValue == 0)
                        ret = ret + "<br/>" + "Earning Basis Value";

                    if (objEarningRuleInfo.EarningRate == 0)
                        ret = ret + "<br/>" + "Earning Rate";

                    if (objEarningRuleInfo.EarningRuleStartDate == DateTime.MinValue)
                        ret = ret + "<br/>" + "Earning Rule Start Date";

                    if (objEarningRuleInfo.EarningRuleEndDate == DateTime.MinValue)
                        ret = ret + "<br/>" + "Earning Rule End Date";

                    if (lstPropertyInfo != null)
                    {
                        if (lstPropertyInfo.Count == 0)
                        {
                            ret = ret + "<br/>" + "Properties";
                        }
                    }

                    if (lstRateTypeInfo != null)
                    {
                        if (lstRateTypeInfo.Count == 0)
                        {
                            ret = ret + "<br/>" + "Rate Types";
                        }
                    }

                    if (lstGameTypeInfo != null)
                    {
                        if (lstGameTypeInfo.Count == 0)
                        {
                            ret = ret + "<br/>" + "Game Types";
                        }
                    }
                    ret = ret.Trim();
                }


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Validation", "EarningRuleTestAndValidate", ex.Message);
            }
            return ret;
        }
        #endregion

        #region Save
        /// <summary>
        /// Inserts / Updates into Earning Rule to Database
        /// </summary>

        private void Save()
        {
            string UserName = string.Empty;

            try
            {

                SessionInfo objgetSessionInfo = new SessionInfo();
                objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
                UserName = objgetSessionInfo.LoginName;


                if (Session["EarningRuleObj"] != null)
                {
                    objEarningRuleInfo = (EarningRuleInfo)Session["EarningRuleObj"];
                    objEarningRuleInfo.CreatedBy = UserName;
                    objEarningRuleInfo.Active = true;
                    objEarningRulesTestManager.InsertEarningRules(objEarningRuleInfo);
                    Session["EarningRuleObj"] = null;

                    EnableDisable(false);


                }


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "EarningRuleTestAndValidate", ex.Message);
            }
        }

        #endregion

        #region EnableDisable
        /// <summary>
        /// Enable or Disable OK Panel controls
        /// </summary>
        /// <param name="activate"></param>
        private void EnableDisable(bool activate)
        {
            chkOK.Enabled = activate;
            lstProperties.Enabled = activate;
            lstRatingTypes.Enabled = activate;
            lstGameTypes.Enabled = activate;
            imgSave.Enabled = activate;

            if (imgStop.Visible == true)
            {
                imgStop.Visible = false;
                imgCancel.Visible = true;


            }
            if (imgCancel.Visible == true)
            {
                lstProperties.Enabled = true;
                lstRatingTypes.Enabled = true;
                lstGameTypes.Enabled = true;
                imgSave.Enabled = true;
            }

        }
        #endregion


        #endregion


        #region SET PERMISSIONS

        private bool setPermissions()
        {
            if (!objGroupPermission.EDITEARNINGRULES)
            {
                imgSave.Visible = false;
            }
            return objGroupPermission.EDITEARNINGRULES;
            //if (!objGroupPermission.ADDEXPIRATIONRULES)
            //{
            //    btnSave.Visible = false;
            //}
        }

        #endregion

    }
}
