using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class uc_TripDataPoints : System.Web.UI.UserControl
    {
        //TO DO : need to move in common shared 
        private const char TripDataPntType = 'S';


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BindTripDataPoints();
            }
        }

        protected void imgAddOne_Command(object sender, CommandEventArgs e)
        {

            for (int i = lstDoNotDisplay.Items.Count - 1; i >= 0; i--)
            {
                if (lstDoNotDisplay.Items[i].Selected)
                {
                    lstDisplay.Items.Add(lstDoNotDisplay.Items[i]);
                    lstDisplay.ClearSelection();
                    lstDoNotDisplay.Items.Remove(lstDoNotDisplay.Items[i]);
                }
            }
        }

        protected void imgAddAll_Command(object sender, CommandEventArgs e)
        {
            while (lstDoNotDisplay.Items.Count != 0)
            {
                for (int i = 0; i < lstDoNotDisplay.Items.Count; i++)
                {
                    lstDisplay.Items.Add(lstDoNotDisplay.Items[i]);
                    lstDoNotDisplay.Items.Remove(lstDoNotDisplay.Items[i]);
                }
            }
        }

        protected void imgRemoveOne_Command(object sender, CommandEventArgs e)
        {
            for (int i = lstDisplay.Items.Count - 1; i >= 0; i--)
            {
                if (lstDisplay.Items[i].Selected)
                {
                    ListItem item = lstDisplay.Items[i];
                    lstDoNotDisplay.Items.Add(item);
                    lstDoNotDisplay.ClearSelection();
                    lstDisplay.Items.Remove(item);
                }
            }
        }

        protected void imgRemoveAll_Command(object sender, CommandEventArgs e)
        {
            while (lstDisplay.Items.Count != 0)
            {
                for (int i = 0; i < lstDisplay.Items.Count; i++)
                {
                    lstDoNotDisplay.Items.Add(lstDisplay.Items[i]);
                    lstDisplay.Items.Remove(lstDisplay.Items[i]);
                }
            }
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

        private void BindTripDataPoints()
        {
            try
            {

                List<TripDataPoints> tripDataPoints = ApiHelper.RestApiAccess.GetAllTripDataPoints(TripDataPntType).ToList();
                lstDoNotDisplay.Items.Clear();
                if (tripDataPoints != null && tripDataPoints.Count > 0)
                {
                    lstDoNotDisplay.DataSource = tripDataPoints.OrderBy(t => t.TripDataPointDisplayName);
                    lstDoNotDisplay.DataTextField = "TripDataPointDisplayName";
                    lstDoNotDisplay.DataValueField = "TripDataPointID";
                    lstDoNotDisplay.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
    }
}