using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared.Entity;
using BUSINESS.Manager;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.UserControls;
using ATI.Loyalty.WebApp.Utils;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Common.Utility.Utilities;
using Newtonsoft.Json;
using ATI.Loyalty.Common.Shared.BusinessObjects.Hotel;
using BUSINESS;
using NPOI.SS.Formula.Functions;

namespace ATI.Loyalty.WebApp
{
    public partial class GroupProfitability : BasePage
    {
        public bool IsGroupSaved()
        {
            return (Session["GroupMasterId"] != null && Convert.ToInt32(Session["GroupMasterId"]) > 0);
        }

       

        #region Constants and Private Fields
        private const string NO_KEY = "NO";
        private const string TRIPS_KEY = "Trips";
        private const string PROPERTY_REQUIRED_KEY = "PropertyRequired";
        private const string INVALID_CUSTOM_DATE_FORMAT_KEY = "CustomDate_Format";
        private const string CUSTOM_START_END_DATE_ERROR_KEY = "StartDate_EndDate_Error";
        private const string VIEW_PROFITABILITY_TAB_PERMISSION = "VIEWPROFITABILITYTAB";
        private const string PROFITABILITY_DETAIL_KEY = "ProfitabilityDetail";
        private const string REVENUE_KEY = "Revenue";
        private const string EXPENSE_KEY = "Expense";
        private const string AMOUNT_KEY = "Amount";
        private const string COMPLETE_AMOUNT_KEY = "CompleteAmount";
        private const string COMPLETE_NAME_KEY = "CompleteName";
        private const string INVALID_BUCKET_RESULTED = "InvalidBucketResulted";

        private ExpenseRevenueManager _expenseRevenueManager;
        private ExclusionManagementManager _manager;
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
                if (this.ValidatePageOnInitialization(VIEW_PROFITABILITY_TAB_PERMISSION, Localize(PROFITABILITY_DETAIL_KEY), ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    if (this.IsPageAccessibleOnInactivePlayer())
                    {
                        errormessage.Visible = false;
                        if (!IsPostBack)
                        {
                            this.OnDashboardProfitabilityInitialize();
                        }
                        else
                        {
                            this.BindExpenseRevenues(this.ViewState[EXPENSE_KEY] as List<ExpenseRevenue>, expenseGrid, lblExpenseOnGrid, false);
                            this.BindExpenseRevenues(this.ViewState[REVENUE_KEY] as List<ExpenseRevenue>, revenueGrid, lblRevenueOnGrid);
                        }
                        
                    }
                    else
                    {
                        Session["IsCloseButton"] = null;
                        Response.Redirect($"PlayerDashBoard.aspx?UPlayerId={Session[GlobalConstants.UniversalPlayerId_Str].ToString()}&PlayerId={Session[GlobalConstants.PLAYER_ID].ToString()}&Searched=true");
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
            //if (this.ValidateInputs())
            //{
                this.BindDataGrid();
            //}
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
        /// Validates the inputs.
        /// </summary>
        /// <returns></returns>
        //private bool ValidateInputs()
        //{
        //    bool isValidInput = true;
        //    DateTime startDate, endDate;
        //    string errorMessageStr = string.Empty;
        //    ListItem[] items = new ListItem[lstProperty.Items.Count];
        //    lstProperty.Items.CopyTo(items, 0);
        //    if (items.All(x => !x.Selected))
        //    {
        //        errorMessageStr = Localize(PROPERTY_REQUIRED_KEY);
        //    }
        //    else if (ddlTimeFrame.SelectedValue.Equals(((int)ProfitabilityDateFilter.Custom).ToString()))
        //    {
        //        txtStartDate.Text = this.PadToDate(txtStartDate.Text);
        //        txtEndDate.Text = this.PadToDate(txtEndDate.Text);
        //        if (!DateTime.TryParseExact(txtStartDate.Text, GlobalConstants.MM_DD_YYYY_DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate)
        //        || !DateTime.TryParseExact(txtEndDate.Text, GlobalConstants.MM_DD_YYYY_DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
        //        {
        //            errorMessageStr = Localize(INVALID_CUSTOM_DATE_FORMAT_KEY);
        //        }
        //        else if (startDate > endDate)
        //        {
        //            errorMessageStr = Localize(CUSTOM_START_END_DATE_ERROR_KEY);
        //        }
        //    }

        //    if (!string.IsNullOrWhiteSpace(errorMessageStr))
        //    {
        //        isValidInput = false;
        //        errormessage.Visible = true;
        //        errormessage.Focus();
        //        lblErrorMessage.Text = errorMessageStr;
        //    }

        //    return isValidInput;
        //}

        private string PadToDate(string dateString)
        {
            var dateParts = dateString.Split('/');
            return (dateParts != null && dateParts.Length == 3) ? $"{dateParts[0].PadLeft(2, '0')}/{dateParts[1].PadLeft(2, '0')}/{dateParts[2].PadLeft(4, '0')}" : dateString;
        }

        /// <summary>
        /// Binds the properties.
        /// </summary>
        private void BindProperties()
        {
            _manager = new ExclusionManagementManager();
            var properties = _manager.GetAllProperties(true);
            lstProperty.DataSource = properties;
            lstProperty.DataTextField = "PropertyName";
            lstProperty.DataValueField = "PropertyId";
            lstProperty.DataBind();
        }       

        /// <summary>
        /// Binds the data grid.
        /// </summary>
        private void BindDataGrid()
        {
            _expenseRevenueManager = new ExpenseRevenueManager();
            //long playerId = 24613;
            StringBuilder builder = new StringBuilder();
            foreach (ListItem property in lstProperty.Items)
            {
                if (property.Selected)
                {
                    builder.Append(Convert.ToInt64(property.Value));
                    builder.Append(",");
                }
            }

            if (builder.Length > 0)
            {
                builder.Remove(builder.Length - 1, 1);
            }            
            

            // Get Revenues and Expenses
            int.TryParse(Session["LoginUserId"]?.ToString(), out var userId);
            var propertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));
            //var playerProfitabilityData = _expenseRevenueManager.GetPlayerProfitabilityData(playerId, builder.ToString(), propertyDateTime, DateTime.Now.AddDays(-100), DateTime.Now, 50, userId, this.GetAdGroupIds(), false);
            //TODO
            var playerProfitabilityData = JsonConvert.DeserializeObject<PlayerProfitabilityData>("{\"Revenues\":[{\"ID\":0,\"Name\":\"Table Actual Win\",\"TruncationLength\":50,\"TruncatedName\":\"Table Actual Win\",\"ProfitabilityType\":\"R\",\"Active\":false,\"Amount\":0.6000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.60\",\"TruncatedFormattedAmount\":\"$0.60\"},{\"ID\":0,\"Name\":\"Table Theo Win\",\"TruncationLength\":50,\"TruncatedName\":\"Table Theo Win\",\"ProfitabilityType\":\"R\",\"Active\":false,\"Amount\":0.1130,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.11\",\"TruncatedFormattedAmount\":\"$0.11\"},{\"ID\":0,\"Name\":\"Hotel Net Spend\",\"TruncationLength\":50,\"TruncatedName\":\"Hotel Net Spend\",\"ProfitabilityType\":\"R\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Slot Actual Win\",\"TruncationLength\":50,\"TruncatedName\":\"Slot Actual Win\",\"ProfitabilityType\":\"R\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmoun t\":\"$0.00\"},{\"ID\":0,\"Name\":\"Slot Theo Win\",\"TruncationLength\":50,\"TruncatedName\":\"Slot Theo Win\",\"ProfitabilityType\":\"R\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"}],\"Expenses\":[{\"ID\":0,\"Name\":\"Comps Event Management Tickets Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Comps Event Management Tickets Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Comps Prizes Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Comps Prizes Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Comps Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Comps Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketT ypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Comps Transportation Management Bucket Awards Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Comps Transportation Management Bucket Awards Rede...\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Kiosk Offers Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Kiosk Offers Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Offers Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Offers Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Points Bucket Awards Redeemed\",\"TruncationLength\":50,\"Trunca tedName\":\"Points Bucket Awards Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Points Downloaded\",\"TruncationLength\":50,\"TruncatedName\":\"Points Downloaded\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Points Event Management Tickets Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Points Event Management Tickets Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Points Prizes Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Points Prizes Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"0.00\"},{\"ID\":0,\"Name\":\"Points Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Points Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Points Transportation Management Bucket Awards Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Points Transportation Management Bucket Awards Red...\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Transportation Management Offers Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Transportation Management Offers Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Universal Promo Bucket Awards Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Universal P romo Bucket Awards Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Universal Promo Downloaded\",\"TruncationLength\":50,\"TruncatedName\":\"Universal Promo Downloaded\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Universal Promo Kiosk Offers Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Universal Promo Kiosk Offers Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Universal Promo Offers Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Universal Promo Offers Redeemed\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFor mattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Universal Promo Transportation Management Bucket Awards Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Universal Promo Transportation Management Bucket A...\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"},{\"ID\":0,\"Name\":\"Universal Promo Transportation Management Offers Redeemed\",\"TruncationLength\":50,\"TruncatedName\":\"Universal Promo Transportation Management Offers R...\",\"ProfitabilityType\":\"E\",\"Active\":false,\"Amount\":0.0000,\"BucketTypeId\":null,\"FormattedAmount\":\"$0.00\",\"TruncatedFormattedAmount\":\"$0.00\"}],\"CurrencySymbol\":\"$\",\"Precision\":2,\"TotalRevenue\":\"$0.71\",\"TotalExpense\":\"$0.00\",\"Profitability\":\"$0.71\",\"TruncatedTotalRevenue\":\"$0.71\",\"TruncatedTotalExpense\":\"$0.00\",\"TruncatedProfitability\":\"$0.71\",\"TripsCount\":1,\"HasWrongBucketView\":false}");
            // Fill UI
            txtPlayerProfitability.Text = playerProfitabilityData.Profitability;
            txtRevenue.Text = playerProfitabilityData.TotalRevenue;
            txtExpense.Text = playerProfitabilityData.TotalExpense;

            this.SetAmountTextBoxStyle(txtPlayerProfitability);
            this.SetAmountTextBoxStyle(txtRevenue);
            this.SetAmountTextBoxStyle(txtExpense);
            
            this.ViewState[REVENUE_KEY] = playerProfitabilityData.Revenues;
            this.ViewState[EXPENSE_KEY] = playerProfitabilityData.Expenses;
            this.BindExpenseRevenues(playerProfitabilityData.Expenses, expenseGrid, lblExpenseOnGrid, false);
            this.BindExpenseRevenues(playerProfitabilityData.Revenues, revenueGrid, lblRevenueOnGrid);
            if (playerProfitabilityData.HasWrongBucketView)
            {
                errormessage.Visible = true;
                errormessage.Focus();
                lblErrorMessage.Text = Localize(INVALID_BUCKET_RESULTED);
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

        /// <summary>
        /// Called when [dashboard profitability initialize].
        /// </summary>
        private void OnDashboardProfitabilityInitialize()
        {
            BindProperties();
            foreach (ListItem propItem in lstProperty.Items)
            {
                propItem.Selected = true;
            }            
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

        private bool IsPageAccessibleOnInactivePlayer()
        {
            bool isDap, isDeceased, isVictim, isTempPlayer, isArchieved;
            bool isPageNotAccessible = (bool.TryParse(Session["DAP"]?.ToString(), out isDap) && isDap)
                || (bool.TryParse(Session["Deceased"]?.ToString(), out isDeceased) && isDeceased)
                || (bool.TryParse(Session["IsMergeVictim"]?.ToString(), out isVictim) && isVictim)
                || (bool.TryParse(Session["TempPlayer"]?.ToString(), out isTempPlayer) && isTempPlayer)
                || (bool.TryParse(Session["Archived"]?.ToString(), out isArchieved) && isArchieved);
            return !isPageNotAccessible;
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
        #endregion

        protected void revenueGrid_PageIndexChanging(object sender, EventArgs e)
        {
            this.BindExpenseRevenues(this.ViewState[REVENUE_KEY] as List<ExpenseRevenue>, revenueGrid, lblRevenueOnGrid);
        }

        protected void expenseGrid_PageIndexChanging(object sender, EventArgs e)
        {
            this.BindExpenseRevenues(this.ViewState[EXPENSE_KEY] as List<ExpenseRevenue>, expenseGrid, lblExpenseOnGrid, false);
        }


    }
}