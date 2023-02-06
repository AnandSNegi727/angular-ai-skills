using System;
using System.Data;
using System.Drawing;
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

        #endregion

        #region Properties
        public bool CheckBoxVisible { get; set; } = false;
        public bool CheckBoxChecked { get; set; } = false;

        public object DataSource { get; set; }
        public string[] DataKeyNames { get; set; }
        public bool ActionVisible { get; set; } = true;
        public string ActionCss { get; set; } = "btn btn-danger";
        public string ActionText { get; set; } = "Delete";
        public bool PositiveActionVisible { get; set; } = false;
        public bool NegativeActionVisible { get; set; } = false;
        public string ActionPositiveCss { get; set; } = "btn btn-info";
        public string ActionPositiveText { get; set; } = "Redeem";
        public string ActionNegetiveText { get; set; } = "Void";
        public string EmptyDataText { get; set; } = "No Data Available";


        public int PageSize { get; set; } = 6;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            uc_GridView.PageSize = PageSize;
        }

        public override void DataBind()
        {
            if(DataSource != null && DataSource.GetType() == typeof(DataTable))
            {
                DataTable dtGrid = (DataTable)DataSource;
                if (!dtGrid.Columns.Contains("Active") && CheckBoxVisible)
                {
                    dtGrid.Columns.AddRange(new DataColumn[] {
                                        new DataColumn("Active", typeof(bool))
                                     });
                }
            }
            
            uc_GridView.DataSource = DataSource;
            uc_GridView.DataKeyNames = DataKeyNames;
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
                TableCell cell = e.Row.Cells[1];
                e.Row.Cells.RemoveAt(1);
                int cellCount = e.Row.Cells.Count;
                e.Row.Cells.Add(cell);
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkActive = (CheckBox)e.Row.FindControl("chkActive");
                    chkActive.Visible = CheckBoxVisible;

                    LinkButton lblAction = (LinkButton)e.Row.FindControl("btnDelete");
                    lblAction.CssClass = ActionCss;
                    lblAction.Visible = ActionVisible;
                    lblAction.Text = ActionText;
                    LinkButton lblPositiveAction = (LinkButton)e.Row.FindControl("btnPositive");
                    lblPositiveAction.CssClass = ActionPositiveCss;
                    lblPositiveAction.Visible = PositiveActionVisible;
                    lblPositiveAction.Text = ActionPositiveText;
                    LinkButton lblNegetiveAction = (LinkButton)e.Row.FindControl("btnNegetive");
                    lblNegetiveAction.CssClass = ActionCss;
                    lblNegetiveAction.Visible = NegativeActionVisible;
                    lblNegetiveAction.Text = ActionNegetiveText;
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

        public void ResetPageIndex()
        {
            uc_GridView.PageIndex = 0;
        }

        protected void chkActive_CheckedChanged(object sender, EventArgs e)
        {
            CheckedChanged?.Invoke(sender, e);
        }
    }
}
