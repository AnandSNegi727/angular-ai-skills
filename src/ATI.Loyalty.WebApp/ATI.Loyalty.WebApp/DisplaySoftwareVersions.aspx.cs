using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using Entity;
using System.IO;
using System.Configuration;
using ATI.Loyalty.WebApp.Resources;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class DisplaySoftwareVersions : BasePage
    {
        #region Private Constants
        private const string OASIS_LOYALTY_DB = "Oasis Loyalty DB";
        private const string OASIS_LOYALTY = "Oasis Loyalty";
        private const string WEB_CONFIG = "Web.config";
        private const string APP_VERSION = "AppVersion";
        private const string MAJOR = "Major";
        private const string MINOR = "Minor";
        private const string REVISION = "Revision";
        private const string BUILD = "Build";
        private const string RUN_DATE_TIME = "RunDateTime";


        SessionInfo objSessionInfo;
        GroupPermissionInfo groupPermission ;
        #endregion
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {

            if (this.ValidatePageOnInitialization("VIEWSOFTWAREVERSIONS", "VIEW SOFTWARE VERSIONS", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;
                }
                BindGrid();
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #region BindGrid

        /// <summary>
        /// Binds the grid.
        /// </summary>
        private void BindGrid()
        {
            try
            {
                SoftwareVersionManager _softwareVersionManager = new SoftwareVersionManager();
                List<SoftwareVersion> _lstSoftwareVersion = new List<SoftwareVersion>();
                SoftwareVersion _softwareVersion = new SoftwareVersion();

                //Getting the db version 
                DataSet dsSoftwareVersions = _softwareVersionManager.GetSoftwareVersions();
                if(dsSoftwareVersions != null && dsSoftwareVersions.Tables.Count > 0)
                {
                    _softwareVersion.Name = OASIS_LOYALTY_DB;
                    _softwareVersion.InstallationDate = Convert.ToDateTime(dsSoftwareVersions.Tables[0].Rows[0][RUN_DATE_TIME]);
                    _softwareVersion.version = dsSoftwareVersions.Tables[0].Rows[0][MAJOR].ToString() + "." + dsSoftwareVersions.Tables[0].Rows[0][MINOR].ToString() + "." + dsSoftwareVersions.Tables[0].Rows[0][REVISION].ToString() + "." + dsSoftwareVersions.Tables[0].Rows[0][BUILD].ToString();
                    _lstSoftwareVersion.Add(_softwareVersion);
                }
                                
                //Getting the application version
                _softwareVersion = new SoftwareVersion();

                _softwareVersion.Name = OASIS_LOYALTY;
                _softwareVersion.version = ConfigurationManager.AppSettings[APP_VERSION].ToString();
                string strFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, WEB_CONFIG);
                DateTime lastModified = System.IO.File.GetLastWriteTime(strFilePath);
                _softwareVersion.InstallationDate = lastModified;
                _lstSoftwareVersion.Add(_softwareVersion);


                if (_lstSoftwareVersion.Any())
                {
                    wdgSWVersions.DataSource = _lstSoftwareVersion;
                    wdgSWVersions.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Resource.Bind_Grid, Resource.Display_Software_Versions, ex.Message);
            }
        }
        #endregion


    }
}
