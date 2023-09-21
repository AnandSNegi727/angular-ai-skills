using System;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using System.Globalization;
using System.Web;

namespace ATI.Loyalty.WebApp
{
    public partial class SearchPlayer : System.Web.UI.Page
    {       
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserSessionData"] == null)
                    Response.Redirect("Login.aspx",false);
                if (Session["PlayerDashBoard"] != null && Convert.ToString(Session["PlayerDashBoard"]) == "1")
                    Session["PlayerDashBoard"] = null;
                DataSet dsplayerinfo = GetData();
                if (dsplayerinfo.Tables.Count > 0)
                {
                    if (dsplayerinfo.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsplayerinfo.Tables[0].Rows.Count; i++)
                        {
                            dsplayerinfo.Tables[0].Rows[i]["FirstName"] = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dsplayerinfo.Tables[0].Rows[i]["FirstName"].ToString());
                            dsplayerinfo.Tables[0].Rows[i]["LastName"] = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dsplayerinfo.Tables[0].Rows[i]["LastName"].ToString());
                            dsplayerinfo.Tables[0].Rows[i]["MiddleName"] = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dsplayerinfo.Tables[0].Rows[i]["MiddleName"].ToString());
                        }

                        wdgPlayerDetails.DataSource = dsplayerinfo;
                        wdgPlayerDetails.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "SearchPlayer", ex.Message);
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Session["PlayerSearchSessionData"] = null;
            Session["IsPlayerSearched"] = true;
            Session["IsCloseButton"] = null;
            Response.Redirect(hdnurl.Value);
        }
        private DataSet ModifySearchResultWithDAPPlan(DataSet ds)
        {
            DataSet dsDapPlan = ds;
            //style='color:#BA0202;'
            string _FontColorRedPreTag = ""; // "<font class = 'blink' style='color:#BA0202;'>";
            string _FontColorRedPostTag = ""; // "</font>";

            if (!dsDapPlan.Tables[0].Columns.Contains("BirthdayString"))
            {
                dsDapPlan.Tables[0].Columns.Add("BirthdayString", typeof(string));
            }
            if (!dsDapPlan.Tables[0].Columns.Contains("PlayerIDString"))
                dsDapPlan.Tables[0].Columns.Add("PlayerIDString", typeof(string));
            if (!dsDapPlan.Tables[0].Columns.Contains("PropertyString"))
                dsDapPlan.Tables[0].Columns.Add("PropertyString", typeof(string));
            for (int i = 0; i < dsDapPlan.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(dsDapPlan.Tables[0].Rows[i]["HasDAPPlan"]))
                {
                    dsDapPlan.Tables[0].Rows[i]["PlayerIDString"] = _FontColorRedPreTag + Convert.ToString(dsDapPlan.Tables[0].Rows[i]["UniversalPlayerID"]) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["FirstName"] = _FontColorRedPreTag + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dsDapPlan.Tables[0].Rows[i]["FirstName"].ToString()) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["LastName"] = _FontColorRedPreTag + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dsDapPlan.Tables[0].Rows[i]["LastName"].ToString()) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["MiddleName"] = _FontColorRedPreTag + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dsDapPlan.Tables[0].Rows[i]["MiddleName"].ToString()) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["State"] = _FontColorRedPreTag + Convert.ToString(dsDapPlan.Tables[0].Rows[i]["State"]) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["StateCode"] = _FontColorRedPreTag + Convert.ToString(dsDapPlan.Tables[0].Rows[i]["StateCode"]) + _FontColorRedPostTag;
                    if (dsDapPlan.Tables[0].Rows[i]["Birthday"] != DBNull.Value)
                    {
                        dsDapPlan.Tables[0].Rows[i]["BirthdayString"] = _FontColorRedPreTag + Convert.ToDateTime(dsDapPlan.Tables[0].Rows[i]["Birthday"]).ToString(GetDateFormat()) + _FontColorRedPostTag;
                    }
                    dsDapPlan.Tables[0].Rows[i]["City"] = _FontColorRedPreTag + Convert.ToString(dsDapPlan.Tables[0].Rows[i]["City"]) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["PropertyString"] = _FontColorRedPreTag + Convert.ToString(dsDapPlan.Tables[0].Rows[i]["PropertyName"]) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["TierName"] = _FontColorRedPreTag + Convert.ToString(dsDapPlan.Tables[0].Rows[i]["TierName"]) + _FontColorRedPostTag;
                }
                else
                {
                    dsDapPlan.Tables[0].Rows[i]["PlayerIDString"] = Convert.ToString(dsDapPlan.Tables[0].Rows[i]["UniversalPlayerID"]);
                    if (dsDapPlan.Tables[0].Rows[i]["Birthday"] != DBNull.Value)
                    {                       
                        dsDapPlan.Tables[0].Rows[i]["BirthdayString"] = Convert.ToDateTime(dsDapPlan.Tables[0].Rows[i]["Birthday"]).ToString(GetDateFormat());
                    }
                    dsDapPlan.Tables[0].Rows[i]["PropertyString"] = Convert.ToString(dsDapPlan.Tables[0].Rows[i]["PropertyName"]);
                }
            }
            return dsDapPlan;
        }               
        private DataSet ModifySearchResultWithMERGE(DataSet ds)
        {
            DataSet dsDapPlan = ds;
            //style='color:#BA0202;'
            string _FontColorRedPreTag = "<font style='color:#4169E1;'>";
            string _FontColorRedPostTag = "</font>";


            for (int i = 0; i < dsDapPlan.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(dsDapPlan.Tables[0].Rows[i]["IsPlayerMerged"]))
                {
                    dsDapPlan.Tables[0].Rows[i]["PlayerIDString"] = _FontColorRedPreTag + Convert.ToString(dsDapPlan.Tables[0].Rows[i]["UniversalPlayerID"]) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["FirstName"] = _FontColorRedPreTag + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dsDapPlan.Tables[0].Rows[i]["FirstName"].ToString()) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["LastName"] = _FontColorRedPreTag + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dsDapPlan.Tables[0].Rows[i]["LastName"].ToString()) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["MiddleName"] = _FontColorRedPreTag + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dsDapPlan.Tables[0].Rows[i]["MiddleName"].ToString()) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["StateCode"] = _FontColorRedPreTag + Convert.ToString(dsDapPlan.Tables[0].Rows[i]["StateCode"]) + _FontColorRedPostTag;
                    if (dsDapPlan.Tables[0].Rows[i]["Birthday"] != DBNull.Value)
                    {
                        dsDapPlan.Tables[0].Rows[i]["BirthdayString"] = _FontColorRedPreTag + Convert.ToDateTime(dsDapPlan.Tables[0].Rows[i]["Birthday"]).ToString(GetDateFormat()) + _FontColorRedPostTag;
                    }
                    dsDapPlan.Tables[0].Rows[i]["City"] = _FontColorRedPreTag + Convert.ToString(dsDapPlan.Tables[0].Rows[i]["City"]) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["PropertyString"] = _FontColorRedPreTag + Convert.ToString(dsDapPlan.Tables[0].Rows[i]["PropertyName"]) + _FontColorRedPostTag;
                    dsDapPlan.Tables[0].Rows[i]["TierName"] = _FontColorRedPreTag + Convert.ToString(dsDapPlan.Tables[0].Rows[i]["TierName"]) + _FontColorRedPostTag;
                }

            }
            return dsDapPlan;
        }

        private DataSet ModifySearchResultWithIsArchived(DataSet ds)
        {
            DataSet dsDapPlan = ds;
            string _FontColorBrownPreTag = "<font style='color:#8b4513;'>";
            string _FontColorBrownPostTag = "</font>";

            //Refractored code for fast retrieval archive updated row
            var archivedRows = dsDapPlan.Tables[0].AsEnumerable().Where(row => row["Archived"].ToString().Equals(Boolean.TrueString, StringComparison.OrdinalIgnoreCase) || row["Archived"].ToString() == "1");
            foreach (var archiveRow in archivedRows)
            {
                archiveRow.SetField("PlayerIDString", _FontColorBrownPreTag + Convert.ToString(archiveRow["UniversalPlayerID"]) + _FontColorBrownPostTag);
                archiveRow.SetField("FirstName", _FontColorBrownPreTag + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(archiveRow["FirstName"].ToString()) + _FontColorBrownPostTag);
                archiveRow.SetField("LastName", _FontColorBrownPreTag + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(archiveRow["LastName"].ToString()) + _FontColorBrownPostTag);
                archiveRow.SetField("MiddleName", _FontColorBrownPreTag + CultureInfo.CurrentCulture.TextInfo.ToTitleCase(archiveRow["MiddleName"].ToString()) + _FontColorBrownPostTag);
                archiveRow.SetField("StateCode", _FontColorBrownPreTag + Convert.ToString(archiveRow["StateCode"]) + _FontColorBrownPostTag);
                if (archiveRow["Birthday"] != DBNull.Value)
                {
                    archiveRow.SetField("BirthdayString", _FontColorBrownPreTag + Convert.ToDateTime(archiveRow["Birthday"]).ToString(GetDateFormat()) + _FontColorBrownPostTag);
                }
                archiveRow.SetField("City", _FontColorBrownPreTag + Convert.ToString(archiveRow["City"]) + _FontColorBrownPostTag);
                archiveRow.SetField("PropertyString", _FontColorBrownPreTag + Convert.ToString(archiveRow["PropertyName"]) + _FontColorBrownPostTag);
                archiveRow.SetField("TierName", _FontColorBrownPreTag + Convert.ToString(archiveRow["TierName"]) + _FontColorBrownPostTag);
                archiveRow.SetField("IsInHousePlayer", _FontColorBrownPreTag + Convert.ToString(archiveRow["IsInHousePlayer"]) + _FontColorBrownPostTag);
            }

            return dsDapPlan;
        }
        private DataSet GetData()
        {
            string[] strval = new string[8];

            if (Request.QueryString["Searchvalues"] != null)
                strval = Request.QueryString["Searchvalues"].Split(',');
            //DataSet dsplayerinfo = PlayerDAL.PlayerAlphaFind("", strval[1], strval[2], strval[3], strval[4],
            //    strval[5], Convert.ToDateTime(strval[6]), Convert.ToInt64(strval[7]), 100);
            DataSet dsplayerinfo = new DataSet();
            if (Session["PlayerSearchSessionData"] != null)
            {
                dsplayerinfo = (DataSet)Session["PlayerSearchSessionData"];
            }

            if (dsplayerinfo.Tables.Count > 0)
            {
                if (dsplayerinfo.Tables[0].Rows.Count > 0)
                {
                    dsplayerinfo = ModifySearchResultWithDAPPlan(dsplayerinfo);
                    dsplayerinfo = ModifySearchResultWithIsArchived(dsplayerinfo);
                    // dsplayerinfo = ModifySearchResultWithMERGE(dsplayerinfo);
                    GroupPermissionInfo objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    if (!objGroupPermission.VIEWDISCREET)
                    {
                        //DataRow[] dr = dsplayerinfo.Tables[0].Select("IsDiscreet is null");
                        DataRow[] dr = dsplayerinfo.Tables[0].Select("Discreet=False");
                        dsplayerinfo.Tables.Clear();
                        dsplayerinfo.Tables.Add(dr.CopyToDataTable());

                    }
                }
            }
            return dsplayerinfo;
        }

        protected void wdgPlayerDetails_InitializeRow(object sender, Infragistics.Web.UI.GridControls.RowEventArgs e)
        {
            if (Convert.ToString(e.Row.Items[wdgPlayerDetails.Columns.FromKey("IsInHousePlayer").Index].Value).ToUpper() == "YES")
            {
                e.Row.CssClass = "InHousecolor";
            }
            if ((Convert.ToString(e.Row.Items[wdgPlayerDetails.Columns.FromKey("HasDAPPlan").Index].Value).ToUpper() == "TRUE") || (Convert.ToString(e.Row.Items[wdgPlayerDetails.Columns.FromKey("HasDAPPlan").Index].Value).ToUpper() == "1"))
            {
                e.Row.CssClass = "txtblink dapcolor";
            }
            if (Convert.ToString(e.Row.Items[wdgPlayerDetails.Columns.FromKey("IsPlayerMerged").Index].Value).ToUpper() == "TRUE")
            {
                e.Row.CssClass = "mergecolor";
            }
            if (Convert.ToString(e.Row.Items[wdgPlayerDetails.Columns.FromKey("IsPropertyDap").Index].Value).ToUpper() == "TRUE")
            {
                e.Row.CssClass = "txtblink property86ecolor";
            }
            if ((Convert.ToString(e.Row.Items[wdgPlayerDetails.Columns.FromKey("HasDAPPlan").Index].Value).ToUpper() == "TRUE") || (Convert.ToString(e.Row.Items[wdgPlayerDetails.Columns.FromKey("HasDAPPlan").Index].Value).ToUpper() == "1") && (Convert.ToString(e.Row.Items[wdgPlayerDetails.Columns.FromKey("IsPropertyDap").Index].Value).ToUpper() == "TRUE"))
            {
                e.Row.CssClass = "txtblink dapcolor";
            }
        }

        protected void wdgPlayerDetails_CellSelectionChanged(object sender, Infragistics.Web.UI.GridControls.SelectedCellEventArgs e)
        {
            LinkButton1_Click(null, null);
        }

        private string GetDateFormat()
        {
            CultureInfo cultureInfo = new CultureInfo(HttpContext.Current.Request.UserLanguages[0]);
            return cultureInfo.DateTimeFormat.ShortDatePattern;
        }
    }
}
