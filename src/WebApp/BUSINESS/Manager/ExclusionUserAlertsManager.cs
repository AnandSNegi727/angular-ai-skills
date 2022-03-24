using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.DAL;
using Entity;

namespace BUSINESS.Manager
{
    public class ExclusionUserAlertsManager
    {
        public List<ExclusionUserAlertsEntity> GetExclusionUserAlerts(ExclusionUserAlertsEntity objEntity)
        {
            return ExclusionUserAlertsDAL.GetExclusionUserAlerts(objEntity);
        }
        public long InsertExclusionUserAlerts(ExclusionUserAlertsEntity objEntity)
        {
            return ExclusionUserAlertsDAL.InsertExclusionUserAlerts(objEntity);
        }
        public long UpdateExclusionUserAlerts(ExclusionUserAlertsEntity objEntity)
        {
            return ExclusionUserAlertsDAL.UpdateExclusionUserAlerts(objEntity);
        }
        public DataSet GetAllListExclusionPlans(bool Active)
        {
            return ExclusionUserAlertsDAL.GetAllListExclusionPlans(Active);
        }
        public List<ExclusionUserAlertsEntity> GetExclusionUserAlertsSideList(ExclusionUserAlertsEntity objEntity)
        {
            return ExclusionUserAlertsDAL.GetExclusionUserAlertsSideList(objEntity);
        }
    }
}
