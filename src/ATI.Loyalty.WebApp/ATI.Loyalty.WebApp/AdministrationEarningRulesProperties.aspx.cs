using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp
{
    public partial class AdministrationEarningRulesProperties : System.Web.UI.Page
    {
        #region "Member Variables"
        PropertyManager objPropertyManager = new PropertyManager();
        DataSet dsProperty = new DataSet();
        DataSet dsDate = new DataSet();
        int ruleID = 0;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            EarningRuleInfo objEarningRuleInfo = new EarningRuleInfo();
            ScriptManager.RegisterStartupScript(this, typeof(string), "Progress", "setEarningRuleProgress();", true);
            if (!IsPostBack)
            {

                //Session["EarningRuleObj"] = 13;

                if (Session["EarningRuleObj"] != null)
                {
                    try
                    {
                        //txtFromDayMSK.Text = objEarningRuleInfo.EarningRuleStartDate.ToString("MM/dd/yyyy");
                        //txtToDayMSK.Text = objEarningRuleInfo.EarningRuleEndDate.ToString("MM/dd/yyyy");
                        objEarningRuleInfo = (EarningRuleInfo)Session["EarningRuleObj"];
                        if (objEarningRuleInfo.EarningRulePropertyInfo == null)
                        {
                            LoadPreviousProperties();

                        }
                        else
                        {
                            if (objEarningRuleInfo.EarningRulePropertyInfo.Count <= 0)
                            {
                                LoadPreviousProperties();
                            }
                            else
                            {
                                LoadPropertiesFromSession();
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("Page_Load", "AdministrationEarningRulesProperties", ex.Message);
                    }
                }
                else
                {
                    LoadAllProperties(ruleID);
                }

            }

        }

        #region "Private functions"

        /// <summary>
        /// Load all properties to first list
        /// </summary>
        private void LoadAllProperties(int ruleID)
        {
            try
            {
                dsProperty.Clear();
                dsProperty = objPropertyManager.GetAllProperty(ruleID);
                ListActiveFrom.DataSource = dsProperty;
                ListActiveFrom.DataTextField = "PropertyDesc";
                ListActiveFrom.DataValueField = "PropertyID";
                ListActiveFrom.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadAllProperties", "AdministrationEarningRulesProperties", ex.Message);
            }

        }


        private void LoadPreviousProperties()
        {
            try
            {
                DataSet dsoldLoad = new DataSet();
                DataSet dsoldLoad1 = new DataSet();
                EarningRuleInfo objEarningRuleInfo = new EarningRuleInfo();
                objEarningRuleInfo = (EarningRuleInfo)Session["EarningRuleObj"];

                if (IsValidate(objEarningRuleInfo.EarningRuleStartDate.ToShortDateString()))
                {
                    txtFromDayMSK.Text = objEarningRuleInfo.EarningRuleStartDate.ToString("MM/dd/yyyy hh:mm");
                }
                if (IsValidate(objEarningRuleInfo.EarningRuleEndDate.ToShortDateString()))
                {
                    txtToDayMSK.Text = objEarningRuleInfo.EarningRuleEndDate.ToString("MM/dd/yyyy hh:mm");
                }

                PropertyManager objPropertyManager = new PropertyManager();
                dsoldLoad1.Clear();
                dsoldLoad1 = objPropertyManager.GetAllProperty(Convert.ToInt32(objEarningRuleInfo.EarningRuleID));
                if (dsoldLoad1.Tables.Count > 0)
                {
                    ListActiveFrom.Items.Clear();
                    ListActiveFrom.DataSource = dsoldLoad1;
                    ListActiveFrom.DataTextField = "PropertyDesc";
                    ListActiveFrom.DataValueField = "PropertyID";
                    ListActiveFrom.DataBind();
                }

                dsoldLoad.Clear();
                dsoldLoad = objPropertyManager.GetPropertyByRuleID(Convert.ToInt32(objEarningRuleInfo.EarningRuleID));

                if (dsoldLoad.Tables.Count > 0)
                {
                    ListActiveTo.Items.Clear();
                    ListActiveTo.DataSource = dsoldLoad;
                    ListActiveTo.DataTextField = "PropertyDesc";
                    ListActiveTo.DataValueField = "PropertyID";
                    ListActiveTo.DataBind();
                }
                objEarningRuleInfo = (EarningRuleInfo)Session["EarningRuleObj"];
                objEarningRuleInfo.EarningRulePropertyInfo = new List<EarningRulePropertyInfo>();
                foreach (ListItem item in ListActiveTo.Items)
                {
                    try
                    {
                        EarningRulePropertyInfo _ObjEarningRulePropertyInfo = new EarningRulePropertyInfo();
                        _ObjEarningRulePropertyInfo.PropertyID = Convert.ToInt64(item.Value);
                        _ObjEarningRulePropertyInfo.PropertyName = item.Text;
                        objEarningRuleInfo.EarningRulePropertyInfo.Add(_ObjEarningRulePropertyInfo);

                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("LoadPreviousProperties", "AdministrationEarningRulesProperties", ex.Message);

                    }

                }
                Session["EarningRuleObj"] = objEarningRuleInfo;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadPreviousProperties", "AdministrationEarningRulesProperties", ex.Message);

            }


        }


        #region LOADING RIGHT SIDE FROM SESSION OBJECT
        private void LoadPropertiesFromSession()
        {
            try
            {
                DataSet dsoldLoad = new DataSet();
                DataSet dsoldLoad1 = new DataSet();
                EarningRuleInfo objEarningRuleInfo = new EarningRuleInfo();
                objEarningRuleInfo = (EarningRuleInfo)Session["EarningRuleObj"];

                if (IsValidate(objEarningRuleInfo.EarningRuleStartDate.ToShortDateString()))
                {
                    txtFromDayMSK.Text = objEarningRuleInfo.EarningRuleStartDate.ToString("MM/dd/yyyy hh:mm");
                }
                if (IsValidate(objEarningRuleInfo.EarningRuleEndDate.ToShortDateString()))
                {
                    txtToDayMSK.Text = objEarningRuleInfo.EarningRuleEndDate.ToString("MM/dd/yyyy hh:mm");
                }

                PropertyManager objPropertyManager = new PropertyManager();
                dsoldLoad1.Clear();
                dsoldLoad1 = objPropertyManager.GetAllProperty(0);
                string PropertyList = string.Empty;

                foreach (EarningRulePropertyInfo obj in objEarningRuleInfo.EarningRulePropertyInfo)
                {
                    PropertyList = PropertyList + Convert.ToString(obj.PropertyID) + ",";
                }
                if (string.IsNullOrEmpty(PropertyList) == false)
                {
                    PropertyList = PropertyList + "0";
                }

                DataView DvLeft = dsoldLoad1.Tables[0].DefaultView;
                DvLeft.RowFilter = "PropertyID Not in (" + PropertyList + ")";
                //dv.RowFilter = "AccessPage='TaxCalculator'";

                //.Select("PropertyID in (" + PropertyList + ")");
                if (DvLeft.Count > 0)
                {
                    ListActiveFrom.Items.Clear();
                    ListActiveFrom.DataSource = DvLeft;
                    ListActiveFrom.DataTextField = "PropertyDesc";
                    ListActiveFrom.DataValueField = "PropertyID";
                    ListActiveFrom.DataBind();
                }

                DataView DvRight = dsoldLoad1.Tables[0].DefaultView;
                DvRight.RowFilter = "PropertyID in (" + PropertyList + ")";

                if (DvRight.Count > 0)
                {
                    ListActiveTo.Items.Clear();
                    ListActiveTo.DataSource = DvRight;
                    ListActiveTo.DataTextField = "PropertyDesc";
                    ListActiveTo.DataValueField = "PropertyID";
                    ListActiveTo.DataBind();
                }
                objEarningRuleInfo = (EarningRuleInfo)Session["EarningRuleObj"];
                objEarningRuleInfo.EarningRulePropertyInfo = new List<EarningRulePropertyInfo>();
                foreach (ListItem item in ListActiveTo.Items)
                {
                    try
                    {
                        EarningRulePropertyInfo _ObjEarningRulePropertyInfo = new EarningRulePropertyInfo();
                        _ObjEarningRulePropertyInfo.PropertyID = Convert.ToInt64(item.Value);
                        _ObjEarningRulePropertyInfo.PropertyName = item.Text;
                        objEarningRuleInfo.EarningRulePropertyInfo.Add(_ObjEarningRulePropertyInfo);

                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("LoadPropertiesFromSession", "AdministrationEarningRulesProperties", ex.Message);

                    }

                }
                //Session["EarningRuleObj"] = objEarningRuleInfo;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadPropertiesFromSession", "AdministrationEarningRulesProperties", ex.Message);

            }


        }
        #endregion

        #endregion


        public static bool IsValidate(string date)
        {
            try
            {
                string[] dateParts = date.Split('/');
                DateTime testDate = new
                    DateTime(Convert.ToInt32(dateParts[2]),
                    Convert.ToInt32(dateParts[0]),
                    Convert.ToInt32(dateParts[1]));

                return true;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// Set all values to EarningRulePropertyInfo 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void BtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["EarningRuleObj"] != null)
                {
                    EarningRuleInfo objEarningRuleInfo = (EarningRuleInfo)Session["EarningRuleObj"];

                    /////EarningRuleInfo objEarningRuleInfo = new EarningRuleInfo();

                    if (txtFromDayMSK.Text != null)
                    {
                        if (IsValidate(txtFromDayMSK.Text))
                        {
                            objEarningRuleInfo.EarningRuleStartDate = Convert.ToDateTime(txtFromDayMSK.Text);
                        }
                    }
                    if (txtToDayMSK.Text != null)
                    {
                        if (IsValidate(txtToDayMSK.Text))
                        {
                            objEarningRuleInfo.EarningRuleEndDate = Convert.ToDateTime(txtToDayMSK.Text);
                        }
                    }

                    objEarningRuleInfo.EarningRulePropertyInfo = new List<EarningRulePropertyInfo>();
                    //foreach (ListItem item in ListActiveTo.Items)
                    //{

                    //    EarningRulePropertyInfo _ObjEarningRulePropertyInfo = new EarningRulePropertyInfo();
                    //    _ObjEarningRulePropertyInfo.PropertyID = Convert.ToInt64(item.Value);
                    //    _ObjEarningRulePropertyInfo.PropertyName = item.Text;
                    //    objEarningRuleInfo.EarningRulePropertyInfo.Add(_ObjEarningRulePropertyInfo);

                    //}
                    if (ListActiveTo.Items.Count > 0)
                    {
                        for (int i = 0; i < ListActiveTo.Items.Count; i++)
                        {
                            EarningRulePropertyInfo _ObjEarningRulePropertyInfo = new EarningRulePropertyInfo();
                            _ObjEarningRulePropertyInfo.PropertyID = Convert.ToInt64(ListActiveTo.Items[i].Value);
                            _ObjEarningRulePropertyInfo.PropertyName = ListActiveTo.Items[i].Text;
                            objEarningRuleInfo.EarningRulePropertyInfo.Add(_ObjEarningRulePropertyInfo);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < ListActiveFrom.Items.Count; i++)
                        {
                            EarningRulePropertyInfo _ObjEarningRulePropertyInfo = new EarningRulePropertyInfo();
                            _ObjEarningRulePropertyInfo.PropertyID = Convert.ToInt64(ListActiveFrom.Items[i].Value);
                            _ObjEarningRulePropertyInfo.PropertyName = ListActiveFrom.Items[i].Text;
                            objEarningRuleInfo.EarningRulePropertyInfo.Add(_ObjEarningRulePropertyInfo);
                        }
                    }
                    Session["EarningRuleObj"] = objEarningRuleInfo;
                    ScriptManager.RegisterStartupScript(this, typeof(string), "PageTransfer", "ValidateRules();", true);
                }
            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnNext_Click", "AdministrationEarningRulesProperties", ex.Message);

            }


        }

        protected void BtnfnCancel_Click(object sender, ImageClickEventArgs e)
        {
            //Session["EarningRuleObj"]=null;
            //Response.Redirect("Home.aspx");

        }

        /// <summary>
        /// Remove items from second list to first list
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Btnremove_Click1(object sender, ImageClickEventArgs e)
        {
            for (int i = ListActiveTo.Items.Count - 1; i >= 0; i--)
            {
                if (ListActiveTo.Items[i].Selected)
                {
                    ListActiveFrom.Items.Add(ListActiveTo.Items[i]);
                    ListActiveTo.Items.Remove(ListActiveTo.Items[i]);
                }
            }
            ListActiveTo.ClearSelection();
            ListActiveFrom.ClearSelection();



        }
        /// <summary>
        /// Add list one item to list two
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void BtnAdd_Click1(object sender, ImageClickEventArgs e)
        {

            for (int i = ListActiveFrom.Items.Count - 1; i >= 0; i--)
            {
                if (ListActiveFrom.Items[i].Selected)
                {
                    ListActiveTo.Items.Add(ListActiveFrom.Items[i]);
                    ListActiveFrom.Items.Remove(ListActiveFrom.Items[i]);
                }
            }
            ListActiveTo.ClearSelection();
            ListActiveFrom.ClearSelection();

        }
    }
}
