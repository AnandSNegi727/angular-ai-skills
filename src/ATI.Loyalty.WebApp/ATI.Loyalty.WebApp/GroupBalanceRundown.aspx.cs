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
using Ati.Buckets.Models.BO.Earnings;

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
                    //BindCustomGrid(DBUtil.ListToDataTable<GroupBalance>(GetBalanceFromAPI()));
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        public bool IsGroupSaved()
        {
            return (Session["GroupMasterId"] != null && Convert.ToInt32(Session["GroupMasterId"]) > 0);
        }
        private List<GroupBalance> GetBalanceFromAPI()
        {
            List<GroupBalance> groupBalances = new List<GroupBalance>();
            groupBalances.Add(new GroupBalance()
            {
                AvailableBalance = 1,
                PlayerId = 1,
                UniversalPlayerID = "CX000001000",
                TransactionDateTime = DateTime.Now,
                TransactionTypeId = TransactionTypesEnum.Adjustment,
                TransctionAmount = 10,
            });
            groupBalances.Add(new GroupBalance()
            {
                AvailableBalance = 11,
                PlayerId = 2,
                UniversalPlayerID = "CX000001001",
                TransactionDateTime = DateTime.Now,
                TransactionTypeId = TransactionTypesEnum.Earning,
                TransctionAmount = 13,
            });
            groupBalances.Add(new GroupBalance()
            {
                AvailableBalance = 50,
                PlayerId = 3,
                UniversalPlayerID = "CX000001004",
                TransactionDateTime = DateTime.Now,
                TransactionTypeId = TransactionTypesEnum.Adjustment,
                TransctionAmount = 16,
            });
            groupBalances.Add(new GroupBalance()
            {
                AvailableBalance = 101,
                PlayerId = 4,
                UniversalPlayerID = "CX000001004",
                TransactionDateTime = DateTime.Now,
                TransactionTypeId = TransactionTypesEnum.Redeem,
                TransctionAmount = 166,
            });

            return groupBalances;
        }

        private void BindCustomGrid(DataTable data)
        {
            grid_GroupBalance.DataSource = data;
            grid_GroupBalance.DataKeyNames = new string[] { "PlayerId" };
            grid_GroupBalance.DataBind();
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
        }
        protected void btnAdjustGroupBalance_Click(object sender, EventArgs e)
        {
        }

        protected void ddlTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void grid_GroupList_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }

    //TODO: Move to model
    public class GroupBalance
    {
        public long PlayerId { get; set; }
        public string UniversalPlayerID { get; set; }        
        public TransactionTypesEnum TransactionTypeId { get; set; }      
        public DateTime TransactionDateTime { get; set; }
        public decimal TransctionAmount { get; set; }
        public decimal AvailableBalance { get; set; }
    }
}