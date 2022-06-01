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
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.Common.Shared.Entity;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class ExpirationRulesAssociate : System.Web.UI.Page
    {
        #region MemberVariables

        /// <summary>
        /// The object expiration rule information
        /// </summary>
        ExpirationRuleInfo objExpirationRuleInfo = new ExpirationRuleInfo();
        /// <summary>
        /// The object trans type information
        /// </summary>
        ExpirationRuleTransactionTypeInfo objTransTypeInfo = new ExpirationRuleTransactionTypeInfo();
        /// <summary>
        /// The ds trans type
        /// </summary>
        DataSet dsTransType = new DataSet();

        /// <summary>
        /// The rule identifier
        /// </summary>
        int ruleID = 0;

        #endregion

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if ( Session["ExpirationRuleObj"] != null)
                {
                    try
                    {                        
                        objExpirationRuleInfo = (ExpirationRuleInfo) Session["ExpirationRuleObj"];
                        if (objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo == null)
                        {
                            LoadPreviousAssosciations();
                        }
                        else
                        {
                            if (objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo.Count <= 0)
                            {
                                LoadPreviousAssosciations();
                            }
                            else
                            {
                                LoadAssosciationsFromSession();
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("Page_Load", "ExpirationRulesAssociate", ex.Message);
                    }
                }
                else
                {
                    LoadAllUnassosciatedList(ruleID); // ruleID=0
                }

            }
        }

        #region Private Functions

        /// <summary>
        /// Loads Previousouly UNAssosciated Transaction Types
        /// </summary>
        /// <param name="ExpirationRuleID">The expiration rule identifier.</param>
        private void LoadAllUnassosciatedList(int ExpirationRuleID)
        {
            ExpirationRulesAssosciateTransTypeManager _expirationRulesAssociatemgr = new ExpirationRulesAssosciateTransTypeManager();
            try
            {
                DataSet dsTransType = new DataSet();
                dsTransType = _expirationRulesAssociatemgr.GetAllTransactionsWithoutExpRule(ExpirationRuleID);
                lstUnAssosciatedTrans.DataSource = dsTransType;
                lstUnAssosciatedTrans.DataTextField = "TransactionTypeName";
                lstUnAssosciatedTrans.DataValueField = "TransactionTypeID";
                lstUnAssosciatedTrans.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "LoadAllUnassosciatedList", ex.Message);
            }
        }

        /// <summary>
        /// Loads Previousouly Assosciated Transaction Types
        /// </summary>
        private void LoadPreviousAssosciations()
        {
            ExpirationRulesAssosciateTransTypeManager _expirationRulesAssociatemgr = new ExpirationRulesAssosciateTransTypeManager();
            try
            {
                DataSet dsoldTransType = new DataSet();
                DataSet dsCurrentTransType = new DataSet();
                ExpirationRuleInfo objExpirationRuleInfo = new ExpirationRuleInfo();
                objExpirationRuleInfo = (ExpirationRuleInfo)Session["ExpirationRuleObj"];


                dsoldTransType.Clear();
                dsoldTransType = _expirationRulesAssociatemgr.GetAllTransactionsWithoutExpRule(objExpirationRuleInfo.ExpirationRuleID);
                if (dsoldTransType.Tables.Count > 0)
                {
                    lstUnAssosciatedTrans.Items.Clear();
                    lstUnAssosciatedTrans.DataSource = dsoldTransType;
                    lstUnAssosciatedTrans.DataTextField = "TransactionTypeName";
                    lstUnAssosciatedTrans.DataValueField = "TransactionTypeID";
                    lstUnAssosciatedTrans.DataBind();
                }

                dsCurrentTransType.Clear();
                dsCurrentTransType = _expirationRulesAssociatemgr.GetAllTransactionsByExpRuleId(Convert.ToInt32(objExpirationRuleInfo.ExpirationRuleID));

                if (dsCurrentTransType.Tables.Count > 0)
                {
                    lstAssosciatedTrans.Items.Clear();
                    lstAssosciatedTrans.DataSource = dsCurrentTransType;
                    lstAssosciatedTrans.DataTextField = "TransactionTypeName";
                    lstAssosciatedTrans.DataValueField = "TransactionTypeID";
                    lstAssosciatedTrans.DataBind();
                }

                objExpirationRuleInfo = (ExpirationRuleInfo)Session["ExpirationRuleObj"];
                objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo = new List<ExpirationRuleTransactionTypeInfo>();
                foreach (ListItem item in lstAssosciatedTrans.Items)
                {
                    try
                    {
                        ExpirationRuleTransactionTypeInfo objTransTypeInfo = new ExpirationRuleTransactionTypeInfo();
                        objTransTypeInfo.TransactionTypeID = Convert.ToInt64(item.Value);
                        objTransTypeInfo.TransactionTypeDesc = item.Text;
                        objTransTypeInfo.TransactionTypeName = item.Text;
                        objTransTypeInfo.TransactionIDAndName = item.Value.ToString() + ", " + item.Text;
                        objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo.Add(objTransTypeInfo);

                    }
                    catch (Exception)
                    {

                    }

                }
                Session["ExpirationRuleObj"] = objExpirationRuleInfo;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "LoadPreviousAssosciations", ex.Message);
            }
        }

        /// <summary>
        /// Loads Unassosciated and Assosciated Transaction Types from Session
        /// </summary>
        private void LoadAssosciationsFromSession()
        {
            ExpirationRulesAssosciateTransTypeManager _expirationRulesAssociatemgr = new ExpirationRulesAssosciateTransTypeManager();
            try
            {
                DataSet dsoldTransType = new DataSet();

                DataSet dsCurrentTransType = new DataSet();
                ExpirationRuleInfo objExpirationRuleInfo = new ExpirationRuleInfo();
                objExpirationRuleInfo = (ExpirationRuleInfo)Session["ExpirationRuleObj"];



                dsoldTransType.Clear();
                dsoldTransType = _expirationRulesAssociatemgr.GetAllTransactionsWithoutExpRule(0);
                string TransTypeList = string.Empty;

                foreach (ExpirationRuleTransactionTypeInfo objTransTypeInfo in objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo)
                {
                    TransTypeList = TransTypeList + Convert.ToString(objTransTypeInfo.TransactionTypeID) + ",";
                }
                if (string.IsNullOrEmpty(TransTypeList) == false)
                {
                    TransTypeList = TransTypeList + "0";
                }

                DataView dvleft = dsoldTransType.Tables[0].DefaultView;
                dvleft.RowFilter = "TransactionTypeID Not in (" + TransTypeList + ")";
                //dv.RowFilter = "AccessPage='TaxCalculator'";

                //.Select("PropertyID in (" + PropertyList + ")");
                if (dvleft.Count > 0)
                {
                    lstUnAssosciatedTrans.Items.Clear();
                    lstUnAssosciatedTrans.DataSource = dvleft;
                    lstUnAssosciatedTrans.DataTextField = "TransactionTypeName";
                    lstUnAssosciatedTrans.DataValueField = "TransactionTypeID";
                    lstUnAssosciatedTrans.DataBind();
                }

                DataView dvRight = dsoldTransType.Tables[0].DefaultView;
                dvRight.RowFilter = "TransactionTypeID in (" + TransTypeList + ")";

                if (dvRight.Count > 0)
                {
                    
                    lstAssosciatedTrans.Items.Clear();
                    lstAssosciatedTrans.DataSource = dvRight;
                    lstAssosciatedTrans.DataTextField = "TransactionTypeName";
                    lstAssosciatedTrans.DataValueField = "TransactionTypeID";
                    lstAssosciatedTrans.DataBind();
                }
                objExpirationRuleInfo = (ExpirationRuleInfo)Session["ExpirationRuleObj"];
                objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo = new List<ExpirationRuleTransactionTypeInfo>();
                foreach (ListItem item in lstAssosciatedTrans.Items)
                {
                    try
                    {
                        ExpirationRuleTransactionTypeInfo objTransTypeInfo = new ExpirationRuleTransactionTypeInfo();
                        objTransTypeInfo.TransactionTypeID = Convert.ToInt64(item.Value);
                        objTransTypeInfo.TransactionTypeDesc = item.Text;
                        objTransTypeInfo.TransactionTypeName = item.Text;
                        objTransTypeInfo.TransactionIDAndName = item.Value.ToString() + ", " + item.Text;
                        objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo.Add(objTransTypeInfo);

                    }
                    catch (Exception)
                    {

                    }

                }
                //Session["ExpirationRuleObj"] = objExpirationRuleInfo;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "LoadAssosciationsFromSession", ex.Message);
            }            

        }

        #endregion

        #region Button Events

        /// <summary>
        /// Add list one item to list two
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnAdd_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                for (int i = lstUnAssosciatedTrans.Items.Count - 1; i >= 0; i--)
                {
                    if (lstUnAssosciatedTrans.Items[i].Selected)
                    {
                        lstAssosciatedTrans.Items.Add(lstUnAssosciatedTrans.Items[i]);
                        lstUnAssosciatedTrans.Items.Remove(lstUnAssosciatedTrans.Items[i]);
                    }
                }
                lstAssosciatedTrans.ClearSelection();
                lstUnAssosciatedTrans.ClearSelection();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAdd_Click", "LoadAssosciationsFromSession", ex.Message);
            }
        }

        /// <summary>
        /// Remove items from second list to first list
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnRemove_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                for (int i = lstAssosciatedTrans.Items.Count - 1; i >= 0; i--)
                {
                    if (lstAssosciatedTrans.Items[i].Selected)
                    {
                        lstUnAssosciatedTrans.Items.Add(lstAssosciatedTrans.Items[i]);
                        lstAssosciatedTrans.Items.Remove(lstAssosciatedTrans.Items[i]);
                    }
                }
                lstAssosciatedTrans.ClearSelection();
                lstUnAssosciatedTrans.ClearSelection();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnRemove_Click", "LoadAssosciationsFromSession", ex.Message);
            }

        }

        /// <summary>
        /// Set all values to EarningRulePropertyInfo
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void BtnNext_Click(object sender, ImageClickEventArgs e)
        {

            if (Session["ExpirationRuleObj"] != null)
            {
                objExpirationRuleInfo = (ExpirationRuleInfo)Session["ExpirationRuleObj"];

                objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo = new List<ExpirationRuleTransactionTypeInfo>();
                foreach (ListItem item in lstAssosciatedTrans.Items)
                {
                    try
                    {
                        ExpirationRuleTransactionTypeInfo objTransTypeInfo = new ExpirationRuleTransactionTypeInfo();
                        objTransTypeInfo.TransactionTypeID = Convert.ToInt64(item.Value);
                        objTransTypeInfo.TransactionTypeDesc = item.Text;
                        objTransTypeInfo.TransactionTypeName = item.Text;
                        objTransTypeInfo.TransactionIDAndName = item.Value.ToString() + ", " + item.Text;
                        objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo.Add(objTransTypeInfo);
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("BtnNext_Click", "LoadAssosciationsFromSession", ex.Message);
                    }
                }

                Session["ExpirationRuleObj"] = objExpirationRuleInfo;
                ScriptManager.RegisterStartupScript(this, typeof(string), "PageTransfer", "ValidateRules();", true);
            }
        }

        /// <summary>
        /// Handles the Click event of the BtnfnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void BtnfnCancel_Click(object sender, ImageClickEventArgs e)
        {
            //Session["EarningRuleObj"]=null;
            //Response.Redirect("Home.aspx");

        }

        #endregion
    }
}
