using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Web.Script.Services;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp
{
    public partial class LimitCompsByTierOutlet : System.Web.UI.Page
    {
        #region Page load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HttpContext.Current.Session["GetTierList"] = null;
                HttpContext.Current.Session["GetTierListExcluded"] = null;
            }
        }
        #endregion Page load

        #region Limit by Tier

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<CompTierLimit> GetTierList()
        {
            List<CompTierLimit> lstCompTierLimit = new List<CompTierLimit>();
            try
            {
                if (HttpContext.Current.Session["GetTierList"] == null)
                {
                    lstCompTierLimit = CompDAL.GetTierList();
                    HttpContext.Current.Session["sessionLableCount"] = lstCompTierLimit.Count;
                    HttpContext.Current.Session["GetTierList"] = lstCompTierLimit;
                }
                else
                {
                    lstCompTierLimit = (List<CompTierLimit>)HttpContext.Current.Session["GetTierList"];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierList", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return lstCompTierLimit;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<CompTierLimit> GetTierListExcluded()
        {
            List<CompTierLimit> lstCompTierLimit = new List<CompTierLimit>();
            try
            {
                if (HttpContext.Current.Session["GetTierListExcluded"] == null)
                {
                    lstCompTierLimit = CompDAL.AddTierList();
                    HttpContext.Current.Session["GetTierListExcluded"] = lstCompTierLimit;
                }
                else
                {
                    lstCompTierLimit = (List<CompTierLimit>)HttpContext.Current.Session["GetTierListExcluded"];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierListExcluded", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return lstCompTierLimit;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<CompTierLimit> GetTierLimitList()
        {
            List<CompTierLimit> lstCompTierLimit = new List<CompTierLimit>();
            try
            {
                lstCompTierLimit = CompDAL.GetTierLimitList();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierLimitList", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return lstCompTierLimit;
        }

        [WebMethod]
        public static int DeleteTierData(long ID)
        {
            int record = 0;
            try
            {
                record = CompDAL.DeleteTierLimit(ID);
                HttpContext.Current.Session["GetTierListExcluded"] = null;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteTierData", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return record;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<TypeInfo> GetPropertyLimitComp()
        {
            List<TypeInfo> lstTypeInfo = new List<TypeInfo>();
            try
            {
                lstTypeInfo = CompDAL.GetPropertyLimitComp();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyLimitComp", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return lstTypeInfo;
        }

        #endregion Limit by Tier

        #region Limit by Outlet

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<CompOutletLimit> GetOutletList()
        {
            List<CompOutletLimit> lstCompOutletLimit = new List<CompOutletLimit>();
            try
            {
                lstCompOutletLimit = CompDAL.GetOutletList().Where(a => a.Active).ToList();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOutletList", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return lstCompOutletLimit;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<CompOutletLimit> GetOutletListforProperty(long? PropertyID)
        {
            List<CompOutletLimit> lstCompOutletLimit = new List<CompOutletLimit>();
            try
            {
                if (PropertyID != 0 && PropertyID != null)
                {
                    lstCompOutletLimit =
                        CompDAL.GetOutletList().Where(a => a.Active && a.PropertyID == PropertyID).ToList();
                }
                else
                {
                    lstCompOutletLimit =
                       CompDAL.GetOutletList().Where(a => a.Active).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOutletList", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return lstCompOutletLimit;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<CompOutletLimit> GetOutletListExcluded(long? PropertyID)
        {
            List<CompOutletLimit> lstCompOutletLimit = new List<CompOutletLimit>();
            try
            {
                if (PropertyID == 0)
                    PropertyID = null;
                lstCompOutletLimit = CompDAL.GetOutletListExcluded(PropertyID);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOutletListExcluded", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return lstCompOutletLimit;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<CompOutletLimit> GetOutletLimitList(long? PropertyID)
        {
            List<CompOutletLimit> lstCompOutletLimit = new List<CompOutletLimit>();
            try
            {
                if (PropertyID == 0)
                    PropertyID = null;
                lstCompOutletLimit = CompDAL.GetOutletLimitList(PropertyID);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOutletLimitList", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return lstCompOutletLimit;
        }

        [WebMethod]
        public static int SaveTierOutletData(List<CompTierLimit> lstCompTierLimit, List<CompOutletLimit> lstCompOutletLimit, List<CompItemLimit> lstCompItemLimit)
        {
            int record = 0;
            SessionInfo objSessionInfo = new SessionInfo();
            objSessionInfo = (SessionInfo)HttpContext.Current.Session["UserSessionData"];
            string strUserName = Convert.ToString(objSessionInfo.LoginName);

            try
            {
                if (lstCompTierLimit != null && lstCompTierLimit.Count > 0)
                {
                    foreach (var CompTierLimit in lstCompTierLimit)
                        record = CompDAL.InsUpdTierLimit(CompTierLimit, strUserName);
                }

                if (lstCompOutletLimit != null && lstCompOutletLimit.Count > 0)
                {
                    foreach (var compOutletLimit in lstCompOutletLimit)
                        record = CompDAL.InsUpdOutletLimit(compOutletLimit, strUserName);
                }

                if (lstCompItemLimit != null && lstCompItemLimit.Count > 0)
                {
                    foreach (var compItemLimit in lstCompItemLimit)
                        record = CompDAL.InsUpdCompItemTierLimit(compItemLimit, strUserName);
                }
                HttpContext.Current.Session["GetTierList"] = null;
                HttpContext.Current.Session["GetTierListExcluded"] = null;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SaveTierOutletData", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return record;
        }

        [WebMethod]
        public static int DeleteOutletData(long OutletID)
        {
            int record = 0;
            try
            {
                record = CompDAL.DeleteOutletLimit(OutletID);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteOutletData", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return record;
        }

        #endregion Limit by Outlet

        #region Limit by comp item

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<CompItemLimit> GetCompItemList()
        {
            List<CompItemLimit> lstCompItemLimit = new List<CompItemLimit>();
            try
            {
                lstCompItemLimit = CompDAL.GetCompItemsList();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompItemList", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return lstCompItemLimit;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<CompItemLimit> GetCompItemListExcluded(long? OutletID)
        {
            List<CompItemLimit> lstCompItemLimit = new List<CompItemLimit>();
            try
            {
                if (OutletID == 0)
                    OutletID = null;
                lstCompItemLimit = CompDAL.GetCompItemListExcluded(OutletID);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompItemListExcluded", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return lstCompItemLimit;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<CompItemLimit> GetCompItemLimitList(long? OutletID, long? PropertyID)
        {

            List<CompItemLimit> lstCompItemLimit = new List<CompItemLimit>();
            try
            {
                if (OutletID == 0)
                    OutletID = null;
                if (PropertyID == 0)
                    PropertyID = null;
                lstCompItemLimit = CompDAL.GetCompItemLimitList(OutletID, PropertyID);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompItemLimitList", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return lstCompItemLimit;
        }

        [WebMethod]
        public static int DeleteCompItemData(long CompItemID)
        {
            int record = 0;
            try
            {
                record = CompDAL.DeleteCompItemLimit(CompItemID);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteCompItemData", "LimitCompsByTierOutlet.aspx.cs", ex.Message);
            }
            return record;
        }

        #endregion Limit by comp item
    }
}