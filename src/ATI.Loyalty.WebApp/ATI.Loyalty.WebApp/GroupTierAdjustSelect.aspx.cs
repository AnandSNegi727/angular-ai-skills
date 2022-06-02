using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.IO;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class GroupTierAdjustSelect : System.Web.UI.Page
    {
        GroupTierAdjustSelectManager objGroupSelect = new GroupTierAdjustSelectManager();

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["PlayerId"] != null)
                    Session["PlayerId"] = null;
                webTabGroupTier.Tabs[0].TabCssClasses.Reset();
                webTabGroupTier.Tabs[0].TabCssClasses.CenterCssClass = "igtab_THTailSelRight2";
                webTabGroupTier.Tabs[0].TabCssClasses.TailCssClass = "igtab_THTails";
                webTabGroupTier.Tabs[1].TabCssClasses.Reset();
                webTabGroupTier.Tabs[1].TabCssClasses.CenterCssClass = "igtab_THCenterArrow2";
                webTabGroupTier.Tabs[1].TabCssClasses.TailCssClass = "igtab_THTails";
                webTabGroupTier.Tabs[2].TabCssClasses.Reset();
                webTabGroupTier.Tabs[2].TabCssClasses.CenterCssClass = "igtab_THCenterArrow2";
                webTabGroupTier.Tabs[2].TabCssClasses.TailCssClass = "igtab_THTails";
                webTabGroupTier.Tabs[3].TabCssClasses.Reset();
                webTabGroupTier.Tabs[3].TabCssClasses.CenterCssClass = "igtab_THCenterGray2";
                webTabGroupTier.Tabs[3].TabCssClasses.TailCssClass = "igtab_THTabGrey2";

                transferPage(1);
                //flGroupTier.
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (flupGroupTier.PostedFile.FileName == "")
                Response.Redirect("Home.aspx", false);
            try
            {
               var res =  flupGroupTier.PostedFile.FileName.Remove(0);
            }
            catch (Exception) 
            {
            }
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            try
            {
                string strExtension = string.Empty;
                if (flupGroupTier.PostedFile.ContentLength > 0 && flupGroupTier.PostedFile != null)
                {
                    strExtension = System.IO.Path.GetExtension(flupGroupTier.PostedFile.FileName);
                    if (strExtension == ".csv" || strExtension == ".txt")
                    {
                        DataTable dtGroupTiers = csvToDataTable();
                        InsertBulkData(dtGroupTiers);
                        if (dtGroupTiers.Rows.Count != 0)
                            Session["dtGroupTiers"] = dtGroupTiers;
                        webTabGroupTier.SelectedIndex = 1;
                        transferPage(webTabGroupTier.SelectedIndex);
                        ToggleTabImages();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Add", "PumaMessage('Only upload .csv or .txt file','Group Tier Adjust');", true);
                    }
                }
                else
                {
                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Add", "PumaMessage('Please select a .csv or .txt file','Group Tier Adjust');", true);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Add2", "PumaMessage('Please select a .csv or .txt file','Group Tier Adjust');", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnNext_Click", "GroupTierAdjustSelect", ex.Message);
            }

        }

        protected void lnkGroupTierCancel_Click(object sender, EventArgs e)
        {
            try
            {
                if (webTabGroupTier.SelectedIndex == 3)
                {
                    webTabGroupTier.SelectedIndex = 0;

                }
                else
                {
                    int oldIdx = webTabGroupTier.SelectedIndex;
                    webTabGroupTier.SelectedIndex = webTabGroupTier.SelectedIndex + 1;
                    transferPage(webTabGroupTier.SelectedIndex);

                }
                ToggleTabImages();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkGroupTierCancel_Click", "GroupTierAdjustSelect", ex.Message);
            }
        }

        protected void webTabGroupTier_SelectedIndexChanged(object sender, Infragistics.Web.UI.LayoutControls.TabSelectedIndexChangedEventArgs e)
        {
            ToggleTabImages();
            transferPage(e.NewIndex);

        }

        protected void lnkTab3_Click(object sender, EventArgs e)
        {
            string strConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            SessionInfo objgetSessionInfo = new SessionInfo();
            objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (webTabGroupTier.SelectedIndex == 3)
            {
                objGroupSelect.ClearTempTable(strConnectionString, Convert.ToString(objgetSessionInfo.LoginName));
                webTabGroupTier.SelectedIndex = 0;
                transferPage(webTabGroupTier.SelectedIndex);
            }
            else if (webTabGroupTier.SelectedIndex == 2)
            {
                objGroupSelect.ClearTempTable(strConnectionString, Convert.ToString(objgetSessionInfo.LoginName));
                webTabGroupTier.SelectedIndex = 0;
                transferPage(webTabGroupTier.SelectedIndex);
            }
            else if (webTabGroupTier.SelectedIndex == 1)
            {
                objGroupSelect.ClearTempTable(strConnectionString, Convert.ToString(objgetSessionInfo.LoginName));
                webTabGroupTier.SelectedIndex = 0;
                transferPage(webTabGroupTier.SelectedIndex);
            }

            ToggleTabImages();
        }
        #endregion

        #region Userdefined Functions

        private void ToggleTabImages()
        {
            try
            {
                if (webTabGroupTier.SelectedIndex == 0)
                {

                    webTabGroupTier.Tabs[0].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[0].TabCssClasses.CenterCssClass = "igtab_THTailSelRight2";
                    webTabGroupTier.Tabs[0].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[1].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[1].TabCssClasses.CenterCssClass = "igtab_THCenterArrow2";
                    webTabGroupTier.Tabs[1].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[2].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[2].TabCssClasses.CenterCssClass = "igtab_THCenterArrow2";
                    webTabGroupTier.Tabs[2].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[3].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[3].TabCssClasses.CenterCssClass = "igtab_THCenterGray2";
                    webTabGroupTier.Tabs[3].TabCssClasses.TailCssClass = "igtab_THTabGrey2";
                }
                else if (webTabGroupTier.SelectedIndex == 1)
                {
                    webTabGroupTier.Tabs[0].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[0].TabCssClasses.CenterCssClass = "igtab_THCenterOver2";
                    webTabGroupTier.Tabs[0].TabCssClasses.CssClass = "igtab_THTabNew2";
                    webTabGroupTier.Tabs[0].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[1].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[1].TabCssClasses.CenterCssClass = "igtab_THTailSelRight2";
                    webTabGroupTier.Tabs[1].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[2].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[2].TabCssClasses.CenterCssClass = "igtab_THCenterArrow2";
                    webTabGroupTier.Tabs[2].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[3].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[3].TabCssClasses.CenterCssClass = "igtab_THCenterGray2";
                    webTabGroupTier.Tabs[3].TabCssClasses.TailCssClass = "igtab_THTabGrey2";


                }
                else if (webTabGroupTier.SelectedIndex == 2)
                {
                    webTabGroupTier.Tabs[0].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[0].TabCssClasses.CenterCssClass = "igtab_THCenterArrow2";
                    webTabGroupTier.Tabs[0].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[1].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[1].TabCssClasses.CenterCssClass = "igtab_THCenterOver2";
                    webTabGroupTier.Tabs[1].TabCssClasses.CssClass = "igtab_THTabNew2";
                    webTabGroupTier.Tabs[1].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[2].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[2].TabCssClasses.CenterCssClass = "igtab_THTailSelRight2";
                    webTabGroupTier.Tabs[2].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[3].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[3].TabCssClasses.CenterCssClass = "igtab_THCenterGray2";
                    webTabGroupTier.Tabs[3].TabCssClasses.TailCssClass = "igtab_THTabGrey2";
                }
                else if (webTabGroupTier.SelectedIndex == 3)
                {
                    webTabGroupTier.Tabs[0].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[0].TabCssClasses.CenterCssClass = "igtab_THCenterArrow2";
                    webTabGroupTier.Tabs[0].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[1].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[1].TabCssClasses.CenterCssClass = "igtab_THCenterArrow2";
                    webTabGroupTier.Tabs[1].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[2].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[2].TabCssClasses.CenterCssClass = "igtab_THCenterOver2";
                    webTabGroupTier.Tabs[2].TabCssClasses.CssClass = "igtab_THTabNew2";
                    webTabGroupTier.Tabs[2].TabCssClasses.TailCssClass = "igtab_THTails";
                    webTabGroupTier.Tabs[3].TabCssClasses.Reset();
                    webTabGroupTier.Tabs[3].TabCssClasses.CenterCssClass = "igtab_THCenterRed2";
                    webTabGroupTier.Tabs[3].TabCssClasses.TailCssClass = "igtab_THTabNew2";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ToggleTabImages", "GroupTierAdjustSelect", ex.Message);
            }
        }

        private void transferPage(int index)
        {
            try
            {
                if (index == 1)
                {

                    iFrame.Attributes.Add("src", "GroupTieAdjustReview.aspx");
                    iFrame1.Attributes.Remove("src");
                    iFrame2.Attributes.Remove("src");
                }
                else if (index == 2)
                {
                    iFrame1.Attributes.Add("src", "GroupTierAdjustConfirm.aspx");
                    iFrame.Attributes.Remove("src");
                    iFrame2.Attributes.Remove("src");
                }
                else if (index == 3)
                {
                    iFrame1.Attributes.Remove("src");
                    iFrame.Attributes.Remove("src");
                    iFrame2.Attributes.Add("src", "GroupTierAdjustSend.aspx");
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("transferPage", "GroupTierAdjustSelect", ex.Message);
            }
        }

        #region csvToDataTable

        public DataTable csvToDataTable()
        {
            DataTable csvDataTable = new DataTable();
            try
            {
                string strSessionId = string.Empty;
                bool isRowOneHeader = false;
                SessionInfo objgetSessionInfo = new SessionInfo();
                objgetSessionInfo = (SessionInfo)Session["UserSessionData"];

                string strpath = Server.MapPath(@"~\Uploads");
                string fname = objgetSessionInfo.SessionId + System.IO.Path.GetFileName(flupGroupTier.PostedFile.FileName);
                string strActualPath = strpath + "\\" + fname;
                flupGroupTier.PostedFile.SaveAs(strActualPath);
                String[] csvData = File.ReadAllLines(strActualPath);


                //if no data in file ‘manually’ throw an exception
                if (csvData.Length == 0)
                {
                    throw new Exception("CSV File Appears to be Empty");
                }

                String[] headings = csvData[0].Split(',');
                int index = 0; //will be zero or one depending on isRowOneHeader

                if(headings.Length >0 )
                {
                    isRowOneHeader = true;
                }

                if (isRowOneHeader ) //if first record lists headers
                {
                    index = 1; //so we won’t take headings as data

                    //for each heading
                    for (int i = 0; i < headings.Length; i++)
                    {
                        //replace spaces with underscores for column names
                        headings[i] = headings[i].Replace(" ", "_");

                        //add a column for each heading
                        csvDataTable.Columns.Add(headings[i], typeof(string));
                    }
                }
                else //if no headers just go for col1, col2 etc.
                {
                   
                    DataColumn dcol1 = new DataColumn("PlayerID", typeof(string));
                    csvDataTable.Columns.Add(dcol1);
                    DataColumn dcol2 = new DataColumn("TierID", typeof(string));
                    csvDataTable.Columns.Add(dcol2);
                    DataColumn dcol3 = new DataColumn("LockUntilDate", typeof(string));
                    csvDataTable.Columns.Add(dcol3);
                    DataColumn dcol4 = new DataColumn("TierReasonID", typeof(string));
                    csvDataTable.Columns.Add(dcol4);
                    DataColumn dcol5 = new DataColumn("TierLockTypeID", typeof(string));
                    csvDataTable.Columns.Add(dcol5);
                   
                }

                //populate the DataTable
                for (int i = index; i < csvData.Length; i++)
                {
                    //create new rows
                    DataRow row = csvDataTable.NewRow();

                    for (int j = 0; j < headings.Length; j++)
                    {
                        //fill them
                        row[j] = csvData[i].Split(',')[j];
                    }

                    //add rows to over DataTable
                    csvDataTable.Rows.Add(row);
                }

                strSessionId = objgetSessionInfo.LoginName;
                csvDataTable.Columns.Add("Comments", typeof(string));
                csvDataTable.Columns.Add("TierAdjFlag", typeof(string));
                csvDataTable.Columns.Add("SessionID", typeof(string));
                csvDataTable.Columns.Add("Status", typeof(string));
                foreach (DataRow dr in csvDataTable.Rows)
                {
                    dr["Comments"] = "";
                    dr["TierAdjFlag"] = "False";
                    dr["SessionID"] = Convert.ToString(strSessionId);
                    dr["Status"] = "N";
                }
                csvDataTable.AcceptChanges();
                //return the CSV DataTable
                System.IO.File.Delete(strActualPath);

            }
            catch (Exception ex)
            {

                ErrorLoggerDAL.ErrorLog("csvToDataTable", "GroupTierAdjustSelect", ex.Message);
            }

            return csvDataTable;

        }

        #endregion

        #region InsertBulkData

        private void InsertBulkData(DataTable dt)
        {
            string strConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            try
            {
                SessionInfo objgetSessionInfo = new SessionInfo();
                objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
                if (objGroupSelect.ClearTempTable(strConnectionString, Convert.ToString(objgetSessionInfo.LoginName)))
                    objGroupSelect.InsertBulkParameterTemp(dt, strConnectionString);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertBulkData", "GroupTierAdjustSelect", ex.Message);
            }
        }

        #endregion

        #endregion


    }
}
