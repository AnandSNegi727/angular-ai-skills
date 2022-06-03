using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Lounge.Data;
using ATI.Loyalty.Flex.DAL;
using ATI.Loyalty.Flex.Data.Achiever;

namespace LoungeTest
{
    public partial class webDialog : System.Web.UI.Page
    {
        private AchieverDAL dal = new AchieverDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                AVAchieverCriteria one=dal.GetAVAchieverCriteriaList()[0];
                ucAVCriteria1.LoadCriteria(one.CriteriaType, one.Criteria, one.CriteriaValue);
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            AVAchieverCriteria one = dal.GetAVAchieverCriteriaList()[1];
            ucAVCriteria1.LoadCriteria(one.CriteriaType, one.Criteria, one.CriteriaValue);
            wdwAVCriteria.Visible = true;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            wdwAVCriteria.Visible = false;
            //Label1.Text = TextBox1.Text;
        }

        protected void ucAC_OnCriteria(object sender, LoungeTest.ucAVCriteria.CriteriaEventArgs e)
        {
            if (e != null)
            {
                Label1.Text = e.CriteriaValue;
            }
            wdwAVCriteria.Visible = false;
        }
             
    }
}