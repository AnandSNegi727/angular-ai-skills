using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_CustomGridview : BaseUserControl
    {
        #region Events & Delegates
        public delegate void OnSelectedIndexChangedEventHandler(object sender, EventArgs e);
        public event OnSelectedIndexChangedEventHandler SelectedIndexChanged;

        public delegate void OnPageIndexChangingEventHandler(object sender, GridViewPageEventArgs e);
        public event OnPageIndexChangingEventHandler PageIndexChanging;

        public delegate void OnDeleteEventHandler(object sender, EventArgs e);
        public event OnDeleteEventHandler Deleting;

        public delegate void OnPositiveClickEventHandler(object sender, EventArgs e);
        public event OnPositiveClickEventHandler PositiveClicking;

        public delegate void OnNegetiveClickEventHandler(object sender, EventArgs e);
        public event OnNegetiveClickEventHandler NegetiveClicking;

        public delegate void OnRowDataBoundEventHander(object sender, GridViewRowEventArgs e);
        public event OnRowDataBoundEventHander RowDataBound;

        public delegate void PageIndexChangedEventHandler(object sender, EventArgs e);
        public event PageIndexChangedEventHandler PageIndexChanged;

        public delegate void OnCheckedChangedEventHandler(object sender, EventArgs e);
        public event OnCheckedChangedEventHandler CheckedChanged;

        public delegate void OnLinkDownloadAction(object sender, EventArgs e);
        public event OnLinkDownloadAction lnkDownloadClick;

        #endregion

        #region Properties
        public bool CheckBoxVisible { get; set; } = false;
        public bool CheckBoxChecked { get; set; } = false;
        public bool CheckBoxEnabled { get; set; } = true;
        public object DataSource { get; set; }
        public string[] DataKeyNames { get; set; }
        public bool ActionVisible { get; set; } = true;
        public bool ActionEnabled { get; set; } = true;
        public bool ActionHeaderVisible { get; set; } = true;
        public string ActionCss { get; set; } = "btn btn-danger";
        public string ActionText { get; set; } = "Delete";
        public bool PositiveActionVisible { get; set; } = false;
        public bool NegativeActionVisible { get; set; } = false;
        public bool ShowFooter { get; set; } = true;
        public string ActionPositiveCss { get; set; } = "btn btn-info";
        public string ActionPositiveText { get; set; } = "Redeem";
        public string ActionNegetiveText { get; set; } = "Void";
        public string EmptyDataText { get; set; } = "No Data Available";
        public bool DownloadVisible { get; set; } = false;
        public bool DownloadEnabled { get; set; } = true;
        public string DownloadFileName { get; set; } = "OasisLoyaltyData.xls";
        public int PageSize { get; set; }
        /// <summary>
        /// Custom grid all data for download
        /// </summary>
        public DataTable DownloadGridData { get; set; }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        private void ConfigurePageSize()
        {
            if (PageSize < 1)
            {
                PageSize = uc_GridView.PageSize;
            }
            else
            {
                uc_GridView.PageSize = PageSize;
            }
        }

        public override void DataBind()
        {
            if (DataSource != null && DataSource.GetType() == typeof(DataTable))
            {
                DataTable dtGrid = (DataTable)DataSource;
                if (!dtGrid.Columns.Contains("Active") && CheckBoxVisible)
                {
                    dtGrid.Columns.AddRange(new DataColumn[] {
                                        new DataColumn("Active", typeof(bool))
                                     });
                }
            }
            this.ConfigurePageSize();
            uc_GridView.DataSource = DataSource;
            uc_GridView.DataKeyNames = DataKeyNames;
            uc_GridView.ShowFooter = ShowFooter;
            uc_GridView.DataBind();
        }        

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Deleting?.Invoke(sender, e);
        }
        protected void btnPositive_Click(object sender, EventArgs e)
        {
            PositiveClicking?.Invoke(sender, e);
        }
        protected void btnNegetive_Click(object sender, EventArgs e)
        {
            NegetiveClicking?.Invoke(sender, e);
        }
        protected void OnSelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in uc_GridView.Rows)
            {
                if (row.RowIndex == uc_GridView.SelectedIndex)
                {
                    row.BackColor = ColorTranslator.FromHtml("#17a2b8");
                    row.ToolTip = string.Empty;
                }
                else
                {
                    row.BackColor = Color.White;
                }
            }

            SelectedIndexChanged?.Invoke(sender, e);
        }

        protected void cstmgdvw_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            uc_GridView.PageIndex = e.NewPageIndex;
            PageIndexChanging?.Invoke(sender, e);
        }
        protected override void Render(HtmlTextWriter writer)
        {
            foreach (GridViewRow row in uc_GridView.Rows)
            {
                this.Page.ClientScript.RegisterForEventValidation(uc_GridView.UniqueID.ToString(), "Select$" + row.RowIndex);
            }
            base.Render(writer);
        }

        protected void cstmgdvw_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(uc_GridView, "Select$" + e.Row.RowIndex);

                if (e.Row.RowIndex == -1)
                {
                    return;
                }
            }
            if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.Footer)
            {
                TableCell actionCell = e.Row.Cells[1];
                TableCell downloadCell = e.Row.Cells[2];
                e.Row.Cells.RemoveAt(2);
                e.Row.Cells.RemoveAt(1);
                int cellCount = e.Row.Cells.Count;
                e.Row.Cells.Add(actionCell);
                e.Row.Cells.Add(downloadCell);
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkActive = (CheckBox)e.Row.FindControl("chkActive");
                    chkActive.Visible = CheckBoxVisible;
                    chkActive.Enabled = CheckBoxEnabled;

                    LinkButton lblAction = (LinkButton)e.Row.FindControl("btnDelete");
                    lblAction.CssClass = ActionCss;
                    lblAction.Visible = ActionVisible;
                    lblAction.Enabled = ActionEnabled;
                    lblAction.Text = ActionText;
                    LinkButton lblPositiveAction = (LinkButton)e.Row.FindControl("btnPositive");
                    lblPositiveAction.CssClass = ActionPositiveCss;
                    lblPositiveAction.Visible = PositiveActionVisible;
                    lblPositiveAction.Text = ActionPositiveText;
                    LinkButton lblNegetiveAction = (LinkButton)e.Row.FindControl("btnNegetive");
                    lblNegetiveAction.CssClass = ActionCss;
                    lblNegetiveAction.Visible = NegativeActionVisible;
                    lblNegetiveAction.Text = ActionNegetiveText;
                    uc_GridView.Columns[uc_GridView.Columns.Count - 1].Visible = DownloadVisible;
                    uc_GridView.Columns[uc_GridView.Columns.Count - 2].Visible = ActionHeaderVisible;
                }
                else if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnDownload = (LinkButton)e.Row.FindControl("lnkDownload");
                    lnDownload.Visible = DownloadVisible;
                    lnDownload.Enabled = DownloadEnabled;
                    if (lnDownload != null && lnDownload.Visible)
                        ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(lnDownload);

                    uc_GridView.Columns[uc_GridView.Columns.Count - 1].Visible = DownloadVisible;
                    uc_GridView.Columns[uc_GridView.Columns.Count-2].Visible = ActionHeaderVisible;
                }
            }

            RowDataBound?.Invoke(sender, e);
        }
        protected void uc_GridView_PageIndexChanged(object sender, EventArgs e)
        {
            PageIndexChanged?.Invoke(sender, e);
        }

        public void ClearDataSource()
        {
            uc_GridView.DataSource = null;
            uc_GridView.DataBind();
        }

        public void SetSelectedIndex(int SelectedIndex)
        {
            uc_GridView.SelectedIndex = SelectedIndex;            
        }

        protected void upDownload_Unload(object sender, EventArgs e)
        {
            try
            {
                if (((UpdatePanel)sender).FindControl("lnkDownload") != null)
                {
                    MethodInfo methodInfo = typeof(ScriptManager).GetMethods(BindingFlags.NonPublic | BindingFlags.Instance)
                .Where(i => i.Name.Equals("System.Web.UI.IScriptManagerInternal.RegisterUpdatePanel")).First();
                    methodInfo.Invoke(ScriptManager.GetCurrent(Page), new object[] { sender as UpdatePanel });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        public void ResetPageIndex()
        {
            uc_GridView.PageIndex = 0;
        }

        protected void chkActive_CheckedChanged(object sender, EventArgs e)
        {
            CheckedChanged?.Invoke(sender, e);
        }

        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            lnkDownloadClick?.Invoke(sender, e);

            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", DownloadFileName));
            Response.Clear();

            MemoryStream result = null;
            try
            {
                ExcelHandler exclhndlr = new ExcelHandler();
                result = exclhndlr.ExportDataToExcel(FetchGridData());
                Response.BinaryWrite(result.GetBuffer());
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            finally
            {
                if (result != null)
                {
                    result.Dispose();
                }
            }
        }

        private DataSet FetchGridData()
        {
            DataTable dtGridData = new DataTable();
            DataSet dsGridData = new DataSet();
            try
            {
                if (DownloadGridData != null && DownloadGridData.Rows.Count > 0)
                {
                    dsGridData.Tables.Add(DownloadGridData);
                }
                else
                {
                    //Add the columns to the datatable            
                    uc_GridView.AllowPaging = false;
                    if (uc_GridView.DataSource != null)
                        DataBind();
                    if (uc_GridView.HeaderRow != null)
                    {
                        for (int header = 1; header < uc_GridView.HeaderRow.Cells.Count - 2; header++)
                        {
                            if (uc_GridView.HeaderRow.Cells[header].Visible)
                                dtGridData.Columns.Add(uc_GridView.HeaderRow.Cells[header].Text);
                        }
                    }

                    //Add each of the data rows to the table
                    foreach (GridViewRow row in uc_GridView.Rows)
                    {
                        DataRow dr;
                        int rowNumber = 0;
                        dr = dtGridData.NewRow();
                        for (int value = 1; value < row.Cells.Count - 2; value++)
                        {
                            if (uc_GridView.HeaderRow.Cells[value].Visible)
                            {
                                dr[rowNumber] = row.Cells[value].Text.Replace("&nbsp;", " ");
                                rowNumber++;
                            }
                        }
                        dtGridData.Rows.Add(dr);
                    }
                    dsGridData.Tables.Add(dtGridData);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return dsGridData;
        }
    }
}
