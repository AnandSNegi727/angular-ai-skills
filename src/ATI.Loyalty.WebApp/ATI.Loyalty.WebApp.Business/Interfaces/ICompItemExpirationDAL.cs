using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.CompItemExpiration;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.Interfaces
{
    public interface ICompItemExpirationDAL
    {
        List<TimePeriodEntity> GetTimePeriodOptions(bool isHourRequired);
        List<CompItemExpiration> GetCompItemExpirationRuleList(long? compItemExpirationRuleId);
        CompItemExpirationSchedules GetExpirationScheduleByExpirationRuleId(long compItemExpirationRuleId);
        int InsertUpdateCompItemExpirationRule(CompItemExpiration compItemExpirationRule);
        List<CompItemExpirationOutlets> GetOutletsByExpirationRuleId(short compItemExpirationRuleId);
        List<OutletInfo> GetOutletsByPropertyId(long propertyId);
        int InsertCompItemExpirationSchedule(CompItemExpirationSchedules compItemExpirationSchedule, int userId, long menuId, bool IsUpdate);
        int InsertCompItemExpirationOutlets(List<CompItemExpirationOutlets> compItemExpirationOutlets, short compItemExpirationRuleId, int userId, long menuId);

    }
}
