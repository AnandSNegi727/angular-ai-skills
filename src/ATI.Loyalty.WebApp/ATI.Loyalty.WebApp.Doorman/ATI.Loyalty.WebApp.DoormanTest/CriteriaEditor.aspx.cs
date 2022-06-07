using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Doorman.Data;
using Infragistics.Web.UI.GridControls;
using Infragistics.Web.UI.ListControls;
using ATI.Loyalty.Rewards.Data.Achiever;

namespace DoormanTest
{
    public partial class CriteriaEditor : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            BindCritierList();

            ((DropDownProvider)WebDataGrid1.EditorProviders["WebDataGrid1_DropDownProvider1"]).EditorControl.Items.Add(new DropDownItem("Player", "1"));
            ((DropDownProvider)WebDataGrid1.EditorProviders["WebDataGrid1_DropDownProvider1"]).EditorControl.Items.Add(new DropDownItem("Location", "2"));
        }

        private void BindCritierList() {
            List<AVAchieverCriteria> list = GetAVAchieverCriteriaList();
            WebDataGrid1.DataSource = list;
            WebDataGrid1.DataBind();
        }



        private List<AVCriteriaType> GetAVCriteriaType()
        {
            List<AVCriteriaType> list = new List<AVCriteriaType>();
            AVCriteriaType one = new AVCriteriaType();
            one.ID = 1;
            one.Name = "Player";
            one.CriteriaList = GetAVCriteriaList1();
            list.Add(one);
            one = new AVCriteriaType();

            one.ID = 2;
            one.Name = "Property";
            one.CriteriaList = GetAVCriteriaList2();
            list.Add(one);
            return list;
        }
        private List<AVCriteria> GetAVCriteriaList1()
        {
            List<AVCriteria> list = new List<AVCriteria>();
            AVCriteria one = new AVCriteria();
            one.ID = 1;
            one.Name = "Tier Equal";
            one.CriteriaTypeID = 1;
            one.DataEntryType = AVDataEntryType.DropDown;
            list.Add(one);
            one = new AVCriteria();
            one.ID = 2;
            one.CriteriaTypeID = 1;
            one.Name = "Minimum Tier";
            one.DataEntryType = AVDataEntryType.DropDown;
            list.Add(one);
            one = new AVCriteria();
            one.ID = 5;
            one.CriteriaTypeID = 1;
            one.Name = "Minimum Points";
            one.DataEntryType = AVDataEntryType.Textbox;
            list.Add(one);
            return list;
        }
        private AVCriteria GetAVCriteria1()
        {
            AVCriteria one = new AVCriteria();
            one.ID = 1;
            one.Name = "Tier Equal";
            one.CriteriaTypeID = 1;
            one.DataEntryType = AVDataEntryType.DropDown;
            return one;
        }
        private AVCriteria GetAVCriteria11()
        {
            AVCriteria one = new AVCriteria();
            one.ID = 11;
            one.Name = "Property Equal";
            one.CriteriaTypeID = 1;
            one.DataEntryType = AVDataEntryType.DropDown;
            return one;
        }
        private List<AVCriteria> GetAVCriteriaList2()
        {
            List<AVCriteria> list = new List<AVCriteria>();
            AVCriteria one = new AVCriteria();
            one.ID = 11;
            one.Name = "Property Equal";
            one.CriteriaTypeID = 1;
            one.DataEntryType = AVDataEntryType.DropDown;
            list.Add(one);
            return list;
        }
        private List<AVAchieverCriteria> GetAVAchieverCriteriaList()
        {
            List<AVAchieverCriteria> list = new List<AVAchieverCriteria>();
            AVAchieverCriteria one = new AVAchieverCriteria();
            one.Criteria = GetAVCriteria1();
            one.ID = 1;
            one.CriteriaType = GetAVCriteriaType()[0];
            one.CriteriaValue = "Core";
            list.Add(one);

            one = new AVAchieverCriteria();
            one.Criteria = GetAVCriteria1();
            one.ID = 2;
            one.CriteriaType = GetAVCriteriaType()[1];
            one.CriteriaValue = "Mohegan Sun";
            list.Add(one);
            return list;
        }

        protected void buttonOK_Click(object sender, EventArgs e)
        {
           // int i = 0;

        }

        protected void WebDataGrid1_RowUpdating(object sender, RowUpdatingEventArgs e)
        {
           // int i = 0;// e.Row;
        }

        protected void WebDataGrid1_CustomDataBinding(object sender, DataBindingEventArgs e)
        {
           // int i = 0;

        }

        protected void WebDataGrid1_RowUpdated(object sender, RowUpdatedEventArgs e)
        {
          //  int i = 0;

        }

        protected void WebDataGrid1_RowAdding(object sender, RowAddingEventArgs e)
        {
           // int i = 0;
        }

        protected void WebDataGrid1_ItemCommand(object sender, HandleCommandEventArgs e)
        {
          //  int i = 0;

        }

        protected void WebDataGrid1_DataBound(object sender, EventArgs e)
        {
           // int i = 0;

        }

        protected void WebDataGrid1_DataBinding(object sender, EventArgs e)
        {
          // int i = 0;

        }

        protected void WebDataGrid1_InitializeRow(object sender, RowEventArgs e)
        {
          //  int i = 0;

        }
    }
}