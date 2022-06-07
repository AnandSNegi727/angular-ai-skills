using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BUSINESS.DAL;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.BUSINESS;
using BUSINESS.Utitlity;
using BUSINESS.Interface;
using ATI.Loyalty.Common.Shared.Entity;
namespace ATI.Loyalty.WebApp.Business
{
    public class CompManager
    {
        CompDAL _compDal = new CompDAL();

        ICompManagerLogger _compManagerLogger = new WebAppCompManagerLogger();
       
        public DataSet GetVoidReason()
        {
            DataSet VoidReason = new DataSet();

            VoidReason = PlayerDAL.USP_UC_X_VoidReason_GetAll();

            return VoidReason;
        }

        public long VoidComp(long lnCompDetailId, string lnCompStatus, string user, DateTime updatedDate)
        {
            long retValue = CompDAL.usp_UC_PL_CompDetail_Update(lnCompDetailId, lnCompStatus, user, updatedDate);
            return retValue;
        }

        public decimal getDiscCompBalance(long playerId, bool getComp)
        {
            decimal retValue = CompDAL.USP_UC_PL_DiscComp_Balance(playerId, getComp);
            return retValue;
        }

        public List<CompItemSearch> GetCompItemDetails(string compItemName, string assignedProperties)
        {
            return CompDAL.GetCompItemDetails(compItemName, assignedProperties);
        }
    }
}
