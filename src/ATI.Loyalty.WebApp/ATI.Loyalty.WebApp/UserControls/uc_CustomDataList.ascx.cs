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
    public partial class uc_CustomDataList : BaseUserControl
    {
        #region Events & Delegates
        public delegate void OnDeleteEventHandler(object sender, EventArgs e);
        public event OnDeleteEventHandler Deleting;
        #endregion

        #region Properties

        public object DataSource { get; set; }
        public string DataKeyName { get; set; }
        public string DisplayFieldName { get; set; }
        public bool DeleteVisible { get; set; } = true;
        public int RepeatColumns { get; set; } = 5;
        public bool IsRepeatHorizontal { get; set; } = true;
        public string ControlHeight { get; set; } = "100px";
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        public override void DataBind()
        {
            divDataList.Style.Add("Height", ControlHeight);
            uc_DataList.DataSource = DataSource;
            uc_DataList.DataKeyField = DataKeyName;
            uc_DataList.RepeatColumns = RepeatColumns;
            uc_DataList.RepeatDirection = IsRepeatHorizontal ? RepeatDirection.Horizontal : RepeatDirection.Vertical;
            
            uc_DataList.DataBind();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Deleting?.Invoke(sender, e);
        }

        protected void uc_DataList_ItemDataBound(object sender, DataListItemEventArgs e)
        {

            Button lblAction = (Button)e.Item.FindControl("btnDelete");
            if (lblAction != null)
                lblAction.Visible = DeleteVisible;
        }

        public void ClearDataSource()
        {
            uc_DataList.DataSource = null;
            uc_DataList.DataBind();
        }
    }
}
