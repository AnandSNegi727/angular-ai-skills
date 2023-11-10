using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.UserControls;
using ATI.Loyalty.WebApp.Common;
using System.Text.RegularExpressions;
using Group = ATI.Loyalty.Models.BO.Group.Group;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.WebApp.Utils;
using Ati.Buckets.Models.BO.BucketView;
using System.IO;

namespace ATI.Loyalty.WebApp
{
    public partial class GroupProfitability : BasePage
    {
        public bool IsGroupSaved()
        {
            return (Session["GroupMasterId"] != null && Convert.ToInt32(Session["GroupMasterId"]) > 0);
        }
        private Group GroupInfo
        {
            get
            {
                return (Group)Session["GroupInfo"];
            }
        }


        #region Constants and Private Fields
        private const string VIEW_GROUP_PROFITABILITY_TAB_PERMISSION = "VIEWGROUPMANAGEMENT";
        private const string PROFITABILITY_DETAIL_KEY = "ProfitabilityDetail";
        private const string REVENUE_KEY = "Revenue";
        private const string EXPENSE_KEY = "Expense";
        private const string AMOUNT_KEY = "Amount";
        private const string COMPLETE_AMOUNT_KEY = "CompleteAmount";
        private const string COMPLETE_NAME_KEY = "CompleteName";
        private const string CONTACTADMINONERROR = "ContactAdminOnError";


        private SessionInfo objSessionInfo;
        private GroupPermissionInfo objGroupPermission;

        private enum RevenueRowIndex { No = 0, Revenue = 1, Amount = 2, CompleteAmount = 3, CompleteName = 4, Action = 5 };
        private enum ExpenseRowIndex { No = 0, Expense = 1, Amount = 2, CompleteAmount = 3, CompleteName = 4, Action = 5 };
        #endregion

        #region Page Event Handlers
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {                
                if (this.ValidatePageOnInitialization(VIEW_GROUP_PROFITABILITY_TAB_PERMISSION, Localize(PROFITABILITY_DETAIL_KEY), ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {                    
                    errormessage.Visible = false;
                    if (!IsPostBack)
                    {
                        this.OnGroupProfitabilityInitialize();
                    }
                    else
                    {
                        this.BindExpenseRevenues(this.ViewState[EXPENSE_KEY] as List<ExpenseRevenue>, expenseGrid, lblExpenseOnGrid, false);
                        this.BindExpenseRevenues(this.ViewState[REVENUE_KEY] as List<ExpenseRevenue>, revenueGrid, lblRevenueOnGrid);
                    }                                            
                }
                else
                {
                    this.OnErrorWhileLoadingPage();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnGetResult control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnGetResult_Click(object sender, EventArgs e)
        {                          
            BindDataGrid();            
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                DataView expense = (DataView)expenseGrid.DataSource;
                DataTable dtExpense = expense != null ? expense.ToTable() : null;
                if (dtExpense != null)
                {

                    dtExpense.Columns.Remove(ExpenseRowIndex.Amount.ToString());
                    dtExpense.Columns.Remove(ExpenseRowIndex.Expense.ToString());
                    dtExpense.Columns[ExpenseRowIndex.CompleteName.ToString()].ColumnName = ExpenseRowIndex.Expense.ToString();
                    dtExpense.Columns[ExpenseRowIndex.CompleteAmount.ToString()].ColumnName = ExpenseRowIndex.Amount.ToString();
                    dtExpense.Columns[ExpenseRowIndex.Expense.ToString()].SetOrdinal(0);
                    dtExpense.Columns[ExpenseRowIndex.Amount.ToString()].SetOrdinal(1);
                }
                else
                {
                    dtExpense = new DataTable();
                    dtExpense.Columns.Add(ExpenseRowIndex.Expense.ToString());
                    dtExpense.Columns.Add(ExpenseRowIndex.Amount.ToString());
                }

                DataView revenue = (DataView)revenueGrid.DataSource;
                DataTable dtrevenue = revenue != null ? revenue.ToTable() : null;
                if (dtrevenue != null)
                {
                    dtrevenue.Columns.Remove(RevenueRowIndex.Amount.ToString());
                    dtrevenue.Columns.Remove(RevenueRowIndex.Revenue.ToString());
                    dtrevenue.Columns[RevenueRowIndex.CompleteName.ToString()].ColumnName = RevenueRowIndex.Revenue.ToString();
                    dtrevenue.Columns[RevenueRowIndex.CompleteAmount.ToString()].ColumnName = RevenueRowIndex.Amount.ToString();
                    dtrevenue.Columns[RevenueRowIndex.Revenue.ToString()].SetOrdinal(0);
                    dtrevenue.Columns[RevenueRowIndex.Amount.ToString()].SetOrdinal(1);
                }
                else
                {
                    dtrevenue = new DataTable();
                    dtrevenue.Columns.Add(RevenueRowIndex.Revenue.ToString());
                    dtrevenue.Columns.Add(RevenueRowIndex.Amount.ToString());
                }

                DataSet profitability = new DataSet();

                DataTable grpProfitability = new DataTable();
                grpProfitability.Columns.Add(Localize("Revenue"));
                grpProfitability.Columns.Add(Localize("Expense"));
                grpProfitability.Columns.Add(Localize("GroupProfitability"));
                grpProfitability.Rows.Add(new Object[] { txtRevenue.Text, txtExpense.Text, txtGroupProfitability.Text });
                profitability.Tables.Add(grpProfitability);
                profitability.Tables.Add(dtrevenue);
                profitability.Tables.Add(dtExpense);
                ExportDataToExcel(profitability);
                updDashTier.Update();
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Cancels the profitability view.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void CancelProfitabilityView(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }       

        /// <summary>
        /// Handles the RowDataBound event of the expenseGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="GridViewRowEventArgs"/> instance containing the event data.</param>
        protected void expenseGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    e.Row.Cells[(int)ExpenseRowIndex.Expense].Visible = true;
                    e.Row.Cells[(int)ExpenseRowIndex.Amount].Visible = true;
                    e.Row.Cells[(int)ExpenseRowIndex.CompleteAmount].Visible = false;
                    e.Row.Cells[(int)ExpenseRowIndex.CompleteName].Visible = false;
                    e.Row.Cells[(int)ExpenseRowIndex.Action].Visible = false;
                    e.Row.Cells[(int)ExpenseRowIndex.Expense].Width = Unit.Percentage(5);
                    e.Row.Cells[(int)ExpenseRowIndex.Amount].Width = Unit.Percentage(5);
                    e.Row.Cells[(int)ExpenseRowIndex.Expense].Attributes.Add("style", "text-align:left;");
                    e.Row.Cells[(int)ExpenseRowIndex.CompleteAmount].Width = Unit.Percentage(0);
                    e.Row.Cells[(int)ExpenseRowIndex.CompleteName].Width = Unit.Percentage(0);
                }
                else if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    e.Row.Cells[(int)ExpenseRowIndex.Expense].Visible = true;
                    e.Row.Cells[(int)ExpenseRowIndex.Amount].Visible = true;
                    e.Row.Cells[(int)ExpenseRowIndex.CompleteAmount].Visible = false;
                    e.Row.Cells[(int)ExpenseRowIndex.CompleteName].Visible = false;
                    e.Row.Cells[(int)ExpenseRowIndex.Action].Visible = false;
                    e.Row.Cells[(int)ExpenseRowIndex.Expense].Width = Unit.Percentage(5);
                    e.Row.Cells[(int)ExpenseRowIndex.Amount].Width = Unit.Percentage(5);
                    e.Row.Cells[(int)ExpenseRowIndex.CompleteAmount].Width = Unit.Percentage(0);
                    e.Row.Cells[(int)ExpenseRowIndex.CompleteName].Width = Unit.Percentage(0);
                    e.Row.Cells[(int)ExpenseRowIndex.Expense].Attributes.Add("style", "text-align:left;");
                    e.Row.Cells[(int)ExpenseRowIndex.Amount].Attributes.Add("style", "text-align:center;");
                    e.Row.Cells[(int)ExpenseRowIndex.Expense].ToolTip = e.Row.Cells[(int)ExpenseRowIndex.CompleteName].Text;

                    if (Regex.IsMatch(e.Row.Cells[(int)ExpenseRowIndex.Amount].Text, GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                    {
                        e.Row.Cells[(int)ExpenseRowIndex.Amount].ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the RowDataBound event of the revenueGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="GridViewRowEventArgs"/> instance containing the event data.</param>
        protected void revenueGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    e.Row.Cells[(int)RevenueRowIndex.Revenue].Visible = true;
                    e.Row.Cells[(int)RevenueRowIndex.Amount].Visible = true;
                    e.Row.Cells[(int)RevenueRowIndex.CompleteAmount].Visible = false;
                    e.Row.Cells[(int)RevenueRowIndex.CompleteName].Visible = false;
                    e.Row.Cells[(int)RevenueRowIndex.Action].Visible = false;
                    e.Row.Cells[(int)RevenueRowIndex.Revenue].Width = Unit.Percentage(5);
                    e.Row.Cells[(int)RevenueRowIndex.Amount].Width = Unit.Percentage(5);
                    e.Row.Cells[(int)RevenueRowIndex.Revenue].Attributes.Add("style", "text-align:left;");
                    e.Row.Cells[(int)RevenueRowIndex.CompleteAmount].Width = Unit.Percentage(0);
                    e.Row.Cells[(int)RevenueRowIndex.CompleteName].Width = Unit.Percentage(0);
                }
                else if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    e.Row.Cells[(int)RevenueRowIndex.Revenue].Visible = true;
                    e.Row.Cells[(int)RevenueRowIndex.Amount].Visible = true;
                    e.Row.Cells[(int)RevenueRowIndex.CompleteAmount].Visible = false;
                    e.Row.Cells[(int)RevenueRowIndex.CompleteName].Visible = false;
                    e.Row.Cells[(int)RevenueRowIndex.Action].Visible = false;
                    e.Row.Cells[(int)RevenueRowIndex.Revenue].Width = Unit.Percentage(5);
                    e.Row.Cells[(int)RevenueRowIndex.Amount].Width = Unit.Percentage(5);
                    e.Row.Cells[(int)RevenueRowIndex.CompleteAmount].Width = Unit.Percentage(0);
                    e.Row.Cells[(int)RevenueRowIndex.CompleteName].Width = Unit.Percentage(0);
                    e.Row.Cells[(int)RevenueRowIndex.Revenue].Attributes.Add("style", "text-align:left;");
                    e.Row.Cells[(int)RevenueRowIndex.Amount].Attributes.Add("style", "text-align:center;");
                    e.Row.Cells[(int)RevenueRowIndex.Revenue].ToolTip = e.Row.Cells[(int)RevenueRowIndex.CompleteName].Text;
                    if (Regex.IsMatch(e.Row.Cells[(int)RevenueRowIndex.Amount].Text, GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                    {
                        e.Row.Cells[(int)RevenueRowIndex.Amount].ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Binds the data grid.
        /// </summary>
        private void BindDataGrid()
        {
            try
            {
                List<ExpenseRevenue> expenses = null;
                List<ExpenseRevenue> revenues = null;

                // Get Revenues and Expenses
                int.TryParse(Session["LoginUserId"]?.ToString(), out var userId);
                var propertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));
                List<BucketViewInfo> allValidBucketViewsForProfitability  = new ExpenseRevenueDAL().GetAllValidBucketViewsForProfitability(userId, this.GetAdGroupIds(), propertyDateTime);
                IEnumerable<int> bucketViewIds = new List<int>();
                if (!allValidBucketViewsForProfitability.IsNullOrEmpty())
                {
                    bucketViewIds = allValidBucketViewsForProfitability.Select(b => b.Id);
                }

                var groupProfitabilityData = ApiHelper.RestApiAccess.GetGroupProfitability(GroupInfo.GroupMasterID, txtUniversalPlayerId.Text, string.Join<int>(",", bucketViewIds));
                List<ExpenseRevenue> expenseRevenueList = new List<ExpenseRevenue>();
                foreach (var groupProfitability in groupProfitabilityData.GroupProfitabilityList)
                {
                    expenseRevenueList.Add(new ExpenseRevenue()
                    {
                        Name = groupProfitability.DataPoint,
                        FormattedAmount = FormatUtility.GetFormattedAmount(groupProfitability.ProfitabilityDataPointAmount.HasValue?groupProfitability.ProfitabilityDataPointAmount.Value:0, groupProfitabilityData.Precision, groupProfitabilityData.CurrencySymbol),
                        ProfitabilityType = groupProfitability.ProfitabilityDataPointType

                    });

                }
                // Fill UI
                txtGroupProfitability.Text = FormatUtility.GetFormattedAmount(groupProfitabilityData.Profitability.HasValue?groupProfitabilityData.Profitability.Value:0, groupProfitabilityData.Precision, groupProfitabilityData.CurrencySymbol);
                txtRevenue.Text = FormatUtility.GetFormattedAmount(groupProfitabilityData.Revenue.HasValue?groupProfitabilityData.Revenue.Value:0, groupProfitabilityData.Precision, groupProfitabilityData.CurrencySymbol);
                txtExpense.Text = FormatUtility.GetFormattedAmount(groupProfitabilityData.Expense.HasValue?groupProfitabilityData.Expense.Value:0, groupProfitabilityData.Precision, groupProfitabilityData.CurrencySymbol);

                this.SetAmountTextBoxStyle(txtGroupProfitability);
                this.SetAmountTextBoxStyle(txtRevenue);
                this.SetAmountTextBoxStyle(txtExpense);


                this.ViewState[REVENUE_KEY] = revenues = expenseRevenueList.Where(x => x.ProfitabilityType == "R")?.ToList();
                this.ViewState[EXPENSE_KEY] = expenses = expenseRevenueList.Where(x => x.ProfitabilityType == "E")?.ToList();
                this.BindExpenseRevenues(expenses, expenseGrid, lblExpenseOnGrid, false);
                this.BindExpenseRevenues(revenues, revenueGrid, lblRevenueOnGrid);
            }
            catch(Exception ex)
            {
                lblErrorMessage.Text = Globalize(CONTACTADMINONERROR);
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void BindExpenseRevenues(List<ExpenseRevenue> expenseRevenues, uc_CustomGridview grid, Label lblToUpdate, bool isRevenue = true)
        {
            try
            {
                DataTable dataPointDetailTable = new DataTable();
                dataPointDetailTable.Columns.Add(Localize(isRevenue ? REVENUE_KEY : EXPENSE_KEY));
                dataPointDetailTable.Columns.Add(Localize(AMOUNT_KEY));
                dataPointDetailTable.Columns.Add(COMPLETE_AMOUNT_KEY);
                dataPointDetailTable.Columns.Add(COMPLETE_NAME_KEY);
                DataView dataPointDetailView = null;
                lblToUpdate.Visible = expenseRevenues.IsNullOrEmpty();
                if (!lblToUpdate.Visible)
                {
                    foreach (ExpenseRevenue mapItem in expenseRevenues)
                    {
                        var row = dataPointDetailTable.NewRow();
                        row[Localize(isRevenue ? REVENUE_KEY : EXPENSE_KEY)] = mapItem.TruncatedName;
                        row[Localize(AMOUNT_KEY)] = mapItem.FormattedAmount;
                        row[COMPLETE_AMOUNT_KEY] = mapItem.FormattedAmount;
                        row[COMPLETE_NAME_KEY] = mapItem.Name;
                        dataPointDetailTable.Rows.Add(row);
                    }
                    dataPointDetailView = dataPointDetailTable.DefaultView;
                }

                grid.ClearDataSource();
                grid.DataSource = dataPointDetailView;
                grid.DataKeyNames = new string[] { Localize(isRevenue ? REVENUE_KEY : EXPENSE_KEY) };
                grid.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Sets the amount text box style.
        /// </summary>
        /// <param name="txtbox">The txtbox.</param>
        private void SetAmountTextBoxStyle(TextBox txtbox)
        {
            if (Regex.IsMatch(txtbox.Text, GlobalConstants.INSIDE_PARENTHESIS_REGEX))
            {
                txtbox.ForeColor = Color.Red;
            }
            else
            {
                txtbox.ForeColor = Color.Black;
            }
        }
     
        private void OnGroupProfitabilityInitialize()
        {            
            BindDataGrid();
            updDashTier.Update();
        }


        /// <summary>
        /// Called when [error while loading page].
        /// </summary>
        private void OnErrorWhileLoadingPage()
        {
            updDashTier.Visible = false;
        }
              
        #endregion

        protected void revenueGrid_PageIndexChanging(object sender, EventArgs e)
        {
            this.BindExpenseRevenues(this.ViewState[REVENUE_KEY] as List<ExpenseRevenue>, revenueGrid, lblRevenueOnGrid);
        }

        protected void expenseGrid_PageIndexChanging(object sender, EventArgs e)
        {
            this.BindExpenseRevenues(this.ViewState[EXPENSE_KEY] as List<ExpenseRevenue>, expenseGrid, lblExpenseOnGrid, false);
        }
        private List<long> GetAdGroupIds()
        {
            List<long> adGroupIds = null;
            try
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                if (objSessionInfo != null)
                {
                    AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                    adGroupIds = objaccesscontrolmanager.GetAdGroupList(objSessionInfo.lstActiveDirGrpInfo, objSessionInfo.ADGroups.ToString().Split(',').ToList(), objSessionInfo.GlobalPrivilege);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return adGroupIds;
        }
        private void ExportDataToExcel(DataSet ds)
        {
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", $"GroupProfitability-{DateTime.Now}.xls"));
            Response.Clear();

            MemoryStream result = null;
            try
            {
                ExcelHandler exclhndlr = new ExcelHandler();
                result = exclhndlr.ExportMultiDataToExcel(ds);
                Response.BinaryWrite(result.GetBuffer());
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                if (result != null)
                {
                    result.Dispose();
                }
            }
        }

    }
}