using ATI.Loyalty.WebApp.Entity;
using HA.HALo.WebApp.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class TripData : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                string previousPage = HttpContext.Current.Request.UrlReferrer.AbsolutePath;
                if (previousPage.Contains("/DashBoardTrips.aspx"))
                {
                    PopulateMasterTripDetailViewData();
                }
                else
                {
                    PopulateMasterTripSummaryViewData();
                }
            }
            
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

        private void PopulateMasterTripDetailViewData()
        {
            List<TripViewsEntities> lstDonotDisplayEntities = new List<TripViewsEntities>();
            lstDonotDisplayEntities.Add(new TripViewsEntities { ID = 1, Name = "Number of Days Played" });
            lstDonotDisplayEntities.Add(new TripViewsEntities { ID = 2, Name = "Total Actual" });
            lstDonotDisplayEntities.Add(new TripViewsEntities { ID = 3, Name = "Average Daily Theo" });

            List<TripViewsEntities> lstDisplayEntities = new List<TripViewsEntities>();
            lstDisplayEntities.Add(new TripViewsEntities { ID = 4, Name = "Average Pit Daily Theo" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 5, Name = "Non Gaming Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 6, Name = "Others Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 7, Name = "Adjusted" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 8, Name = "Total Theo" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 9, Name = "Universal Promo Adjusted" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 10, Name = "Total Slot Theo" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 11, Name = "Non Gaming Spend" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 12, Name = "Slot Earned" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 13, Name = "Award Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 9, Name = "Universal Promo Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 10, Name = "Average Slot Daily Theo" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 11, Name = "Offer Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 12, Name = "Slot Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 13, Name = "Tier Points" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 12, Name = "Prize Redeemed" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 13, Name = "Non Gaming Earned" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 12, Name = "Other Earned" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 13, Name = "Total Coin In" });

            lstDoNotDisplay.DataSource = lstDonotDisplayEntities;
            lstDoNotDisplay.DataTextField = "Name";
            lstDoNotDisplay.DataValueField = "ID";
            lstDoNotDisplay.DataBind();

            lstDisplay.DataSource = lstDisplayEntities;
            lstDisplay.DataTextField = "Name";
            lstDisplay.DataValueField = "ID";
            lstDisplay.DataBind();
        }
        private void PopulateMasterTripSummaryViewData()
        {

            List<TripViewsEntities> lstDonotDisplayEntities = new List<TripViewsEntities>();
            lstDonotDisplayEntities.Add(new TripViewsEntities { ID = 1, Name = "Average Daily Bet" });
            lstDonotDisplayEntities.Add(new TripViewsEntities { ID = 2, Name = "Average Time Played" });
            lstDonotDisplayEntities.Add(new TripViewsEntities { ID = 3, Name = "Universal Promo Redeemed" });

            List<TripViewsEntities> lstDisplayEntities = new List<TripViewsEntities>();
            lstDisplayEntities.Add(new TripViewsEntities { ID = 4, Name = "Property" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 5, Name = "Rated Days" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 6, Name = "Number of Trips" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 7, Name = "Total Time Played" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 8, Name = "Total Actual Win/Loss" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 9, Name = "Total Theo" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 10, Name = "ADT" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 11, Name = "ADW" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 12, Name = "Comps Used" });
            lstDisplayEntities.Add(new TripViewsEntities { ID = 13, Name = "Discretionary Comps" });

            lstDoNotDisplay.DataSource = lstDonotDisplayEntities;
            lstDoNotDisplay.DataTextField = "Name";
            lstDoNotDisplay.DataValueField = "ID";
            lstDoNotDisplay.DataBind();

            lstDisplay.DataSource = lstDisplayEntities;
            lstDisplay.DataTextField = "Name";
            lstDisplay.DataValueField = "ID";
            lstDisplay.DataBind();
        }

        protected void btnExtUp_Click(object sender, EventArgs e)
        {
            try
            {
                MoveUp();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void MoveUp()
        {
            if (lstDisplay.Items.Count == 1)
            {
                return;
            }

            if (lstDisplay.SelectedIndex != -1)
            {
                int selectedItemIndex = lstDisplay.SelectedIndex;
                List<ListItem> selectedItems = new List<ListItem>();
                int repositionIndex = 0;

                foreach (ListItem item in lstDisplay.Items)
                {
                    if (item.Selected)
                    {
                        selectedItems.Add(item);
                    }
                }

                repositionIndex = selectedItemIndex - 1;
                foreach (ListItem item in selectedItems)
                {
                    lstDisplay.Items.Remove(item);
                    if (selectedItemIndex != 0)
                        lstDisplay.Items.Insert(repositionIndex, item);
                    repositionIndex++;
                }

                if (selectedItemIndex == 0)
                {
                    repositionIndex = lstDisplay.Items.Count;
                    foreach (ListItem item in selectedItems)
                    {
                        lstDisplay.Items.Insert(repositionIndex, item);
                        repositionIndex++;
                    }
                }
            }
        }

        protected void btnExtDown_Click(object sender, EventArgs e)
        {
            try
            {
                MoveDown();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void MoveDown()
        {
            if (lstDisplay.Items.Count == 1)
            {
                return;
            }

            if (lstDisplay.SelectedIndex != -1)
            {
                int selectedItemIndex = lstDisplay.SelectedIndex;
                List<ListItem> selectedItems = new List<ListItem>();
                int repositionIndex = 0;
                bool isContainLastElement = false;
                foreach (ListItem item in lstDisplay.Items)
                {
                    if (item.Selected)
                    {
                        if (lstDisplay.Items.IndexOf(item) == lstDisplay.Items.Count - 1)
                        {
                            isContainLastElement = true;
                        }

                        selectedItems.Add(item);
                    }
                }

                repositionIndex = selectedItemIndex + 1;
                foreach (ListItem item in selectedItems)
                {
                    lstDisplay.Items.Remove(item);
                }

                repositionIndex = isContainLastElement ? 0 : repositionIndex;
                foreach (ListItem item in selectedItems)
                {
                    lstDisplay.Items.Insert(repositionIndex, item);
                    repositionIndex++;
                }
            }
        }
    }
}