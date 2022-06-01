using System;
using System.Collections;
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
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp
{
    public partial class EarningRulesRules : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["EarningRuleObj"] != null)
                {
                    try
                    {
                        EarningRuleInfo EarningRuleObj = (EarningRuleInfo)Session["EarningRuleObj"];
                        ddlEBasis.SelectedValue = Convert.ToString(EarningRuleObj.EarningBasisID);
                        txtBasisValue.Text = Convert.ToString(EarningRuleObj.EarningBasisValue);
                        txtEarningRate.Text = Convert.ToString(EarningRuleObj.EarningRate);

                        if (EarningRuleObj.EarningRuleRateTypeInfo == null)
                        {
                            PopulateListsWithRuleId(EarningRuleObj.EarningRuleID);

                        }
                        else
                        {
                            if (EarningRuleObj.EarningRuleRateTypeInfo.Count <= 0)
                            {
                                PopulateListsWithRuleId(EarningRuleObj.EarningRuleID);
                            }
                            else
                            {
                                PopulateListsFromSession(EarningRuleObj.EarningRuleID);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("Page_Load", "EarningRulesRules", ex.Message);

                    }
                }
                else
                    PopulateLists();
            }
        }

        private void PopulateLists()
        {
            try
            {
                EarningRuleManager obj = new EarningRuleManager();
                EarningRuleDAL ObjEarningRuleInfo = new EarningRuleDAL();

                //Populate Rating Types ListBox
                lstRatingType.DataSource = ObjEarningRuleInfo.GetRatingTypeInfo(0);
                lstRatingType.DataTextField = "RatingTypeName";
                lstRatingType.DataValueField = "RatingTypeID";
                lstRatingType.DataBind();


                //Populate Game Types ListBox
                lstGameType.DataSource = ObjEarningRuleInfo.GetGameTypeInfo(0);
                lstGameType.DataTextField = "GameTypeName";
                lstGameType.DataValueField = "GameTypeID";
                lstGameType.DataBind();

                //Populate Earning Basis DropDown List
                ddlEBasis.DataSource = ObjEarningRuleInfo.GetEarningBasisInfo();
                ddlEBasis.DataTextField = "EarningBasisName";
                ddlEBasis.DataValueField = "EarningBasisID";
                ddlEBasis.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PopulateLists", "EarningRulesRules", ex.Message);

            }

        }

        private void PopulateListsWithRuleId(long ln_EarningRuleID)
        {   EarningRuleDAL ObjEarningRuleInfo = new EarningRuleDAL();
            EarningRuleInfo EarningRuleObj = (EarningRuleInfo)Session["EarningRuleObj"];
            try
            {
                //EarningRuleManager obj = new EarningRuleManager();
             

                //Populate Rating Types ListBox
                lstRatingType.DataSource = ObjEarningRuleInfo.GetRatingTypeInfo(ln_EarningRuleID);
                lstRatingType.DataTextField = "RatingTypeName";
                lstRatingType.DataValueField = "RatingTypeID";
                lstRatingType.DataBind();

                //Populate Selected Rating Types ListBox
                lstSeRatingType.DataSource = ObjEarningRuleInfo.GetERuleRatingTypeInfo(ln_EarningRuleID);
                lstSeRatingType.DataTextField = "RatingTypeName";
                lstSeRatingType.DataValueField = "RatingTypeID";
                lstSeRatingType.DataBind();

                //Populate Game Types ListBox
                lstGameType.DataSource = ObjEarningRuleInfo.GetGameTypeInfo(ln_EarningRuleID);
                lstGameType.DataTextField = "GameTypeName";
                lstGameType.DataValueField = "GameTypeID";
                lstGameType.DataBind();

                //Populate Game Types ListBox
                lstSeGameTypes.DataSource = ObjEarningRuleInfo.GetERuleGameTypeInfo(ln_EarningRuleID);
                lstSeGameTypes.DataTextField = "GameTypeName";
                lstSeGameTypes.DataValueField = "GameTypeID";
                lstSeGameTypes.DataBind();

                //Populate Earning Basis DropDown List
                    ddlEBasis.DataSource = ObjEarningRuleInfo.GetEarningBasisInfo();
                    ddlEBasis.DataTextField = "EarningBasisName";
                    ddlEBasis.DataValueField = "EarningBasisID";
                    ddlEBasis.DataBind();

            
                EarningRuleObj.EarningRuleRateTypeInfo = new List<PopupManagerInfo>();

                for (int i = 0; i < lstSeRatingType.Items.Count; i++)
                {
                    PopupManagerInfo ObjRatingType = new PopupManagerInfo();
                    ObjRatingType.Id = Convert.ToInt64(lstSeRatingType.Items[i].Value);
                    ObjRatingType.Name = lstSeRatingType.Items[i].Text;
                    EarningRuleObj.EarningRuleRateTypeInfo.Add(ObjRatingType);
                }

                EarningRuleObj.EarningRuleGameTypeInfo = new List<PopupManagerInfo>();
                for (int i = 0; i < lstSeGameTypes.Items.Count; i++)
                {
                    PopupManagerInfo ObjGameTypes = new PopupManagerInfo();
                    ObjGameTypes.Id = Convert.ToInt64(lstSeGameTypes.Items[i].Value);
                    ObjGameTypes.Name = lstSeGameTypes.Items[i].Text;
                    EarningRuleObj.EarningRuleGameTypeInfo.Add(ObjGameTypes);
                }
            }
                         
             catch (Exception ex)
             {
                 ErrorLoggerDAL.ErrorLog("PopulateListsWithRuleId", "EarningRulesRules", ex.Message);
             }
              Session["EarningRuleObj"] = EarningRuleObj;
        }



        #region POPULATE LISTS FROM SESSION
        private void PopulateListsFromSession(long ln_EarningRuleID)
        {
            try
            {
                //EarningRuleManager obj = new EarningRuleManager();
                EarningRuleDAL ObjEarningRuleInfo = new EarningRuleDAL();
                EarningRuleInfo EarningRuleObj = (EarningRuleInfo)Session["EarningRuleObj"];
                DataTable DtRatingType = ObjEarningRuleInfo.GetRatingTypeInfo(0);

                #region RATING INFO DATA TO CSV
                string RatingTypeList = string.Empty;

                foreach (PopupManagerInfo obj in EarningRuleObj.EarningRuleRateTypeInfo)
                {
                    RatingTypeList = RatingTypeList + Convert.ToString(obj.Id) + ",";
                }
                if (string.IsNullOrEmpty(RatingTypeList) == false)
                {
                    RatingTypeList = RatingTypeList + "0";
                }

                #endregion

                DataView DvLeft = DtRatingType.DefaultView;
                DvLeft.RowFilter = "RatingTypeID Not in (" + RatingTypeList + ")";

                //Populate Rating Types ListBox
                lstRatingType.DataSource = DvLeft;
                lstRatingType.DataTextField = "RatingTypeName";
                lstRatingType.DataValueField = "RatingTypeID";
                lstRatingType.DataBind();

                //Populate Selected Rating Types ListBox
                DataView DvRight = DtRatingType.DefaultView;
                DvRight.RowFilter = "RatingTypeID in (" + RatingTypeList + ")";

                lstSeRatingType.DataSource = DvRight;
                lstSeRatingType.DataTextField = "RatingTypeName";
                lstSeRatingType.DataValueField = "RatingTypeID";
                lstSeRatingType.DataBind();

                //Populate Game Types ListBox
                DataTable DtGameType = ObjEarningRuleInfo.GetGameTypeInfo(0);

                #region GAME TYPE INFO DATA TO CSV
                string GameTypeList = string.Empty;

                foreach (PopupManagerInfo obj in EarningRuleObj.EarningRuleGameTypeInfo)
                {
                    GameTypeList = GameTypeList + Convert.ToString(obj.Id) + ",";
                }
                if (string.IsNullOrEmpty(RatingTypeList) == false)
                {
                    GameTypeList = GameTypeList + "0";
                }

                #endregion

                DataView DvLeft1 = DtGameType.DefaultView;
                DvLeft1.RowFilter = "GameTypeID Not in (" + GameTypeList + ")";

                lstGameType.DataSource = DvLeft1;
                lstGameType.DataTextField = "GameTypeName";
                lstGameType.DataValueField = "GameTypeID";
                lstGameType.DataBind();

                //Populate Game Types ListBox
                DataView DvRight1 = DtGameType.DefaultView;
                DvRight1.RowFilter = "GameTypeID  in (" + GameTypeList + ")";

                lstSeGameTypes.DataSource = DvRight1;
                lstSeGameTypes.DataTextField = "GameTypeName";
                lstSeGameTypes.DataValueField = "GameTypeID";
                lstSeGameTypes.DataBind();

                //Populate Earning Basis DropDown List
                ddlEBasis.DataSource = ObjEarningRuleInfo.GetEarningBasisInfo();
                ddlEBasis.DataTextField = "EarningBasisName";
                ddlEBasis.DataValueField = "EarningBasisID";
                ddlEBasis.DataBind();


                EarningRuleObj.EarningRuleRateTypeInfo = new List<PopupManagerInfo>();

                for (int i = 0; i < lstSeRatingType.Items.Count; i++)
                {
                    PopupManagerInfo ObjRatingType = new PopupManagerInfo();
                    ObjRatingType.Id = Convert.ToInt64(lstSeRatingType.Items[i].Value);
                    ObjRatingType.Name = lstSeRatingType.Items[i].Text;
                    EarningRuleObj.EarningRuleRateTypeInfo.Add(ObjRatingType);
                }

                EarningRuleObj.EarningRuleGameTypeInfo = new List<PopupManagerInfo>();
                for (int i = 0; i < lstSeGameTypes.Items.Count; i++)
                {
                    PopupManagerInfo ObjGameTypes = new PopupManagerInfo();
                    ObjGameTypes.Id = Convert.ToInt64(lstSeGameTypes.Items[i].Value);
                    ObjGameTypes.Name = lstSeGameTypes.Items[i].Text;
                    EarningRuleObj.EarningRuleGameTypeInfo.Add(ObjGameTypes);
                }
                //Session["EarningRuleObj"] = EarningRuleObj;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PopulateListsFromSession", "EarningRulesRules", ex.Message);
            }

        }
        #endregion

        private void Add_Or_Remove_ListItem(ListBox lstFrmItems, ListBox lstToItems)
        {
            try
            {
                for (int i = lstFrmItems.Items.Count - 1; i >= 0; i--)
                {
                    if (lstFrmItems.Items[i].Selected)
                    {
                        lstToItems.Items.Add(lstFrmItems.Items[i]);
                        lstFrmItems.Items.Remove(lstFrmItems.Items[i]);
                    }
                }
                lstToItems.ClearSelection();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Add_Or_Remove_ListItem", "EarningRulesRules", ex.Message);
            }
        }

        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            Add_Or_Remove_ListItem(lstRatingType, lstSeRatingType);
        }

        protected void Btnremove_Click(object sender, EventArgs e)
        {
            Add_Or_Remove_ListItem(lstSeRatingType, lstRatingType);
        }

        protected void BtnAddGType_Click(object sender, EventArgs e)
        {
            Add_Or_Remove_ListItem(lstGameType, lstSeGameTypes);
        }

        protected void BtnRemoveGType_Click(object sender, EventArgs e)
        {
            Add_Or_Remove_ListItem(lstSeGameTypes, lstGameType);
        }



        protected void BtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["EarningRuleObj"] != null)
                {
                    EarningRuleInfo EarningRuleObj = (EarningRuleInfo)Session["EarningRuleObj"];
                    EarningRuleObj.EarningRuleRateTypeInfo = new List<PopupManagerInfo>();
                    if (lstSeRatingType.Items.Count > 0)
                    {
                        for (int i = 0; i < lstSeRatingType.Items.Count; i++)
                        {
                            PopupManagerInfo ObjRatingType = new PopupManagerInfo();
                            ObjRatingType.Id = Convert.ToInt64(lstSeRatingType.Items[i].Value);
                            ObjRatingType.Name = lstSeRatingType.Items[i].Text;
                            EarningRuleObj.EarningRuleRateTypeInfo.Add(ObjRatingType);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < lstRatingType.Items.Count; i++)
                        {
                            PopupManagerInfo ObjRatingType = new PopupManagerInfo();
                            ObjRatingType.Id = Convert.ToInt64(lstRatingType.Items[i].Value);
                            ObjRatingType.Name = lstRatingType.Items[i].Text;
                            EarningRuleObj.EarningRuleRateTypeInfo.Add(ObjRatingType);
                        }
                    }

                    EarningRuleObj.EarningRuleGameTypeInfo = new List<PopupManagerInfo>();
                    if (lstSeGameTypes.Items.Count > 0)
                    {
                        for (int i = 0; i < lstSeGameTypes.Items.Count; i++)
                        {
                            PopupManagerInfo ObjGameTypes = new PopupManagerInfo();
                            ObjGameTypes.Id = Convert.ToInt64(lstSeGameTypes.Items[i].Value);
                            ObjGameTypes.Name = lstSeGameTypes.Items[i].Text;
                            EarningRuleObj.EarningRuleGameTypeInfo.Add(ObjGameTypes);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < lstGameType.Items.Count; i++)
                        {
                            PopupManagerInfo ObjGameTypes = new PopupManagerInfo();
                            ObjGameTypes.Id = Convert.ToInt64(lstGameType.Items[i].Value);
                            ObjGameTypes.Name = lstGameType.Items[i].Text;
                            EarningRuleObj.EarningRuleGameTypeInfo.Add(ObjGameTypes);
                        }
                    }

                    EarningRuleObj.EarningBasisID = Convert.ToInt64(ddlEBasis.SelectedValue);
                    EarningRuleObj.EarningBasisName = ddlEBasis.SelectedItem.Text;
                    if (!string.IsNullOrEmpty(txtBasisValue.Text))
                        EarningRuleObj.EarningBasisValue = Convert.ToDecimal(txtBasisValue.Text);
                    if (!string.IsNullOrEmpty(txtEarningRate.Text))
                        EarningRuleObj.EarningRate = Convert.ToDecimal(txtEarningRate.Text);
                    Session["EarningRuleObj"] = EarningRuleObj;

                    ScriptManager.RegisterStartupScript(this, typeof(string), "PageTransfer", "ValidateRules();", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnNext_Click", "EarningRulesRules", ex.Message);
            }

        }      



    }
}
