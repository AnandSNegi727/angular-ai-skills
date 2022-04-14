using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class TripData : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void imgAddOne_Command(object sender, CommandEventArgs e)
        {
            string parameter = e.CommandArgument.ToString();
            ListBox listBox1;
            ListBox listBox2;
            List<ListBox> lstBox = GetListBox(parameter);
            if (lstBox != null && lstBox.Any())
            {
                listBox1 = lstBox[0];
                listBox2 = lstBox[1];
                for (int i = listBox1.Items.Count - 1; i >= 0; i--)
                {
                    if (listBox1.Items[i].Selected)
                    {
                        listBox2.Items.Add(listBox1.Items[i]);
                        listBox2.ClearSelection();
                        listBox1.Items.Remove(listBox1.Items[i]);
                    }
                }
            }
        }

        protected void imgAddAll_Command(object sender, CommandEventArgs e)
        {
            string parameter = e.CommandArgument.ToString();
            ListBox listBox1;
            ListBox listBox2;
            List<ListBox> lstBox = GetListBox(parameter);
            if (lstBox != null && lstBox.Any())
            {
                listBox1 = lstBox[0];
                listBox2 = lstBox[1];
                while (listBox1.Items.Count != 0)
                {
                    for (int i = 0; i < listBox1.Items.Count; i++)
                    {
                        listBox2.Items.Add(listBox1.Items[i]);
                        listBox1.Items.Remove(listBox1.Items[i]);
                    }
                }
            }
        }

        protected void imgRemoveOne_Command(object sender, CommandEventArgs e)
        {
            string parameter = e.CommandArgument.ToString();
            ListBox listBox1;
            ListBox listBox2;
            List<ListBox> lstBox = GetListBox(parameter);
            if (lstBox != null && lstBox.Any())
            {
                listBox1 = lstBox[0];
                listBox2 = lstBox[1];
                for (int i = listBox2.Items.Count - 1; i >= 0; i--)
                {
                    if (listBox2.Items[i].Selected)
                    {
                        ListItem item = listBox2.Items[i];
                        listBox1.Items.Add(item);
                        listBox1.ClearSelection();
                        listBox2.Items.Remove(item);
                    }
                }
            }
        }

        protected void imgRemoveAll_Command(object sender, CommandEventArgs e)
        {
            string parameter = e.CommandArgument.ToString();
            ListBox listBox1;
            ListBox listBox2;
            List<ListBox> lstBox = GetListBox(parameter);
            if (lstBox != null && lstBox.Any())
            {
                listBox1 = lstBox[0];
                listBox2 = lstBox[1];
                while (listBox2.Items.Count != 0)
                {
                    for (int i = 0; i < listBox2.Items.Count; i++)
                    {
                        listBox1.Items.Add(listBox2.Items[i]);
                        listBox2.Items.Remove(listBox2.Items[i]);
                    }
                }
            }
        }
        private List<ListBox> GetListBox(string paramterName)
        {
            List<ListBox> lstBox = new List<ListBox>();           
            if (paramterName == "TripViews")
            {
                lstBox.Insert(0, lstDoNotDisplay);
                lstBox.Insert(1, lstDisplay);
            }
            return lstBox;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}