using Ati.Buckets.Models.BO.TripConfiguration.TripCriteria;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using ClosedXML.Excel;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.Host;
using Group = ATI.Loyalty.Models.BO.Group.Group;
using System.Runtime.Serialization.Json;
using Ati.Buckets.Models.Enums;
using System.Reflection;
using Api.ResponseModel;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.Common.Data.BackendAPIHelper;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages;

namespace ATI.Loyalty.WebApp
{
    public partial class GroupBalanceRundown : BasePage
    {

        #region CommonConstants
      
        #endregion

        #region ResxKeys
    
        #endregion

        private GroupPermissionInfo groupPermission = null;         

        
        protected void Page_Load(object sender, EventArgs e)
        {            
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }           

            if (groupPermission != null && (groupPermission.GROUPMANAGEMENT || groupPermission.VIEWGROUPMANAGEMENT))
            {               
                if (!IsPostBack)
                {                                     
                }                
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }        
    }
}