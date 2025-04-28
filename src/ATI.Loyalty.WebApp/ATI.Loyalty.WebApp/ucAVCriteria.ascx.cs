using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data.Achiever;

namespace ATI.Loyalty.WebApp
{
    public partial class ucAVCriteria : System.Web.UI.UserControl
    {

        //private AchieverDAL dal = new AchieverDAL();
        ////public AVAchieverCriteria _criteria;

        //private AVCriteriaType _criteriaType;
        //private AVCriteria _criteria;
        //private string _criteriaValue;

        //public class CriteriaEventArgs : EventArgs
        //{
        //    public AVCriteriaType CriteriaType { get; set; }
        //    public AVCriteria Criteria { get; set; }
        //    public string CriteriaValue { get; set; }
        //}

        //public delegate void CriteriaEventHandler(object sender, CriteriaEventArgs e);
        //public event CriteriaEventHandler CriteriaEvent;

        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    if (!Page.IsPostBack)
        //    {

        //    }
        //}
        //public void LoadCriteria(AVCriteriaType criteriaType, AVCriteria criteria, string criteriaValue)
        //{
        //    _criteria = criteria;
        //    _criteriaType = criteriaType;
        //    _criteriaValue = criteriaValue;
        //    //hidAchieverID.Value = one.AchieverID.ToString();
        //    //hidID.Value = one.ID.ToString();
        //    BindCriteriaType();
        //    ddlAVCriteriaType.SelectedValue = _criteriaType.ID.ToString();
        //    ddlAVCriteriaType_SelectedIndexChanged(null, null);
        //    if (_criteria.ID != 0)
        //    {
        //        ddlAVCriteria.SelectedValue = _criteria.ID.ToString();
        //        if (_criteria.DataEntryType == AVDataEntryType.DropDown)
        //        {
        //            ddlAVCriteriaValue.Visible = true;
        //            ddlAVCriteriaValue.DataSource = dal.GetAVCriteriaValueList(_criteria.ListQuery);
        //            ddlAVCriteriaValue.DataTextField = "Name";
        //            ddlAVCriteriaValue.DataValueField = "ID";
        //            ddlAVCriteriaValue.DataBind();
        //            ddlAVCriteriaValue.SelectedValue = _criteriaValue;
        //            txtAVCriteriaValue.Visible = false;
        //        }
        //        else
        //        {
        //            ddlAVCriteriaValue.Visible = false;
        //            txtAVCriteriaValue.Visible = true;
        //            txtAVCriteriaValue.Text = _criteriaValue;
        //        }
        //    }
        //}

        //private void BindCriteriaType()
        //{
        //    ddlAVCriteriaType.DataSource = dal.GetAVCriteriaType();
        //    ddlAVCriteriaType.DataTextField = "Name";
        //    ddlAVCriteriaType.DataValueField = "ID";
        //    ddlAVCriteriaType.DataBind();
        //}

        //protected void btnAVCriteriaSave_Click(object sender, ImageClickEventArgs e)
        //{
        //}

        //protected void ddlAVCriteriaType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    AVCriteriaType one = dal.GetAVCriteriaType().Find(xx => xx.ID == Convert.ToInt64(ddlAVCriteriaType.SelectedValue));
        //    ddlAVCriteria.DataSource = one.CriteriaList;
        //    ddlAVCriteria.DataTextField = "Name";
        //    ddlAVCriteria.DataValueField = "ID";
        //    ddlAVCriteria.DataBind();
        //    txtAVCriteriaValue.Text = "";
        //    ddlAVCriteria_SelectedIndexChanged(null, null);
        //}

        //protected void ddlAVCriteria_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    AVCriteriaType one = dal.GetAVCriteriaType().Find(xx => xx.ID == Convert.ToInt64(ddlAVCriteriaType.SelectedValue));
        //    AVCriteria one1 = one.CriteriaList.Find(xx => xx.ID == Convert.ToInt64(ddlAVCriteria.SelectedValue));
        //    if (one1.DataEntryType == AVDataEntryType.DropDown)
        //    {
        //        ddlAVCriteriaValue.Visible = true;
        //        ddlAVCriteriaValue.DataSource = dal.GetAVCriteriaValueList(one1.ListQuery);
        //        ddlAVCriteriaValue.DataTextField = "Name";
        //        ddlAVCriteriaValue.DataValueField = "ID";
        //        ddlAVCriteriaValue.DataBind();
        //        txtAVCriteriaValue.Visible = false;
        //    }
        //    else
        //    {
        //        ddlAVCriteriaValue.Visible = false;
        //        txtAVCriteriaValue.Visible = true;
        //        txtAVCriteriaValue.Text = "";
        //    }
        //}

        //protected void btnAVCriteriaSave_Click1(object sender, EventArgs e)
        //{
        //    //AVCriteriaType one = dal.GetAVCriteriaType().Find(xx => xx.ID == Convert.ToInt64(ddlAVCriteriaType.SelectedValue));
        //    //AVCriteria one1 = one.CriteriaList.Find(xx => xx.ID == Convert.ToInt64(ddlAVCriteria.SelectedValue));

        //    //AVAchieverCriteria one2 = new AVAchieverCriteria();
        //    //one2.AchieverID = Convert.ToInt64(hidAchieverID.Value);
        //    //one2.ID = Convert.ToInt64(hidID.Value);
        //    //one2.CriteriaType = one;
        //    //one2.Active = true;
        //    //one2.Criteria = one1;
        //    //one2.CriteriaValue = (one1.DataEntryType == AVDataEntryType.DropDown) ? ddlAVCriteriaValue.Text : txtAVCriteriaValue.Text;

        //    CriteriaEventArgs args = new CriteriaEventArgs();
        //    args.CriteriaType = dal.GetAVCriteriaType().Find(xx => xx.ID == Convert.ToInt64(ddlAVCriteriaType.SelectedValue));
        //    args.Criteria = args.CriteriaType.CriteriaList.Find(xx => xx.ID == Convert.ToInt64(ddlAVCriteria.SelectedValue));
        //    args.CriteriaValue = (args.Criteria.DataEntryType == AVDataEntryType.DropDown) ? ddlAVCriteriaValue.Text : txtAVCriteriaValue.Text;
        //    CriteriaEvent(this, args);
        //}

        //protected void btnAVCriteriaCancel_Click(object sender, EventArgs e)
        //{
        //    CriteriaEvent(this, null);
        //}
    }
}