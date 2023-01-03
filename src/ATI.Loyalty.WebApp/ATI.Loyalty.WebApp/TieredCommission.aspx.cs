using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using System.Data.SqlTypes;
using Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class TieredCommission : System.Web.UI.Page
    {
        private SessionInfo _objSessionInfo = new SessionInfo();
        private TieredCommissionDAL _tieredDal = null;
        private TieredCommisionStrategy _tierCommission = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
                BindList();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
        }

        private List<CommissionDetail> CommissionDetails()
        {
            return new List<CommissionDetail>
            {
                new CommissionDetail
                {
                     MinAvgRange="$0.00",
                    MaxAvgRange="$199.00",
                    CommissionValue="$0.00"
                },
                new CommissionDetail
                {
                    MinAvgRange="$200.00",
                    MaxAvgRange="$349.00",
                    CommissionValue="$3.00"
                }
            };

        }

        private void BindGrid()
        {
            grdTieredCommission.DataSource = CommissionDetails();
            grdTieredCommission.DataBind();
        }
        private void BindList()
        {
            _tieredDal = new TieredCommissionDAL();
            this.ListView1.DataSource = _tieredDal.GetAllCommissionTypes(); ;
            this.ListView1.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            ClientScript.RegisterStartupScript(Page.GetType(), "key", "AddTier()", true);

        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            CommissionDetail objCommissionDetail = null;


            List<CommissionDetail> listCommissionDetails = new List<CommissionDetail>();
            foreach (GridViewRow gRow in grdTieredCommission.Rows)
            {
                if (gRow.RowType == DataControlRowType.DataRow)
                {
                    objCommissionDetail = new CommissionDetail();
                    objCommissionDetail.MinAvgRange = gRow.Cells[0].Text.ToString();
                    objCommissionDetail.MaxAvgRange = gRow.Cells[1].Text.ToString();
                    objCommissionDetail.CommissionValue = gRow.Cells[2].Text.ToString();

                    listCommissionDetails.Add(objCommissionDetail);
                }
            }
            listCommissionDetails.Add(objCommissionDetail);

            grdTieredCommission.DataSource = null;
            grdTieredCommission.DataBind();
            objCommissionDetail = new CommissionDetail();
            objCommissionDetail.MinAvgRange = txtMinAverageRange.Text;
            objCommissionDetail.MaxAvgRange = txtMaxAverageRange.Text;
            objCommissionDetail.CommissionValue = txtCommissionPerCutomer.Text;
            listCommissionDetails.Add(objCommissionDetail);
            grdTieredCommission.DataSource = listCommissionDetails;
            grdTieredCommission.DataBind();

        }

        //protected void grdTieredCommission_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    int index = Convert.ToInt32(e.CommandArgument);

        //    if (e.CommandName == "Delete")
        //    {
        //        grdTieredCommission.DeleteRow(index);
        //    }
        //}

        protected void Button3_Click(object sender, EventArgs e)
        {
            //Mapping the object to ui controls
            PopulateTierObject();

            //database call
            _tieredDal.InsertTierDetails(_tierCommission);

            //Refreshing the grid view
            //RefreshGridView();
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Cancel", "Cancel();", true);
        }

        private void PopulateTierObject()
        {
            _tierCommission = new TieredCommisionStrategy();

            _tierCommission.Name = TextBox1.Text;
            _tierCommission.Description = TextBox2.Text;
            _tierCommission.Active = CheckBox1.Checked;
            _tierCommission.Property = DropDownList1.SelectedItem.ToString();
            _tierCommission.MinAverageRange = Convert.ToDecimal(grdTieredCommission.Rows[0].Cells[0].Text);
            _tierCommission.MaxAverageRange = Convert.ToDecimal(grdTieredCommission.Rows[0].Cells[1].Text);
            _tierCommission.CommissionPerCustomer = Convert.ToDecimal(grdTieredCommission.Rows[0].Cells[2].Text);
            _tierCommission.CreatedBy = _objSessionInfo.LoginName;
            _tierCommission.UpdatedBy = _objSessionInfo.LoginName;
        }

        private void RefreshGridView()
        {
            //  ScriptManager.RegisterStartupScript(Page, this.GetType(), "RefreshGrid", "RefreshGrid();", true);
        }
    }

    public class CommissionDetail
    {
        public string MinAvgRange { get; set; }
        public string MaxAvgRange { get; set; }
        public string CommissionValue { get; set; }
    }

}