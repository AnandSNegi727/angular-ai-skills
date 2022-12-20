using System.Web;
using System.Collections.Generic;
using System.Linq;
//using System.Web.Extensions;
using System.Text;
using Entity;
namespace BUSINESS.Manager
{
    public class PermissionManager
    {
        #region CHECK PERMISSION BY STOP CODE DETAILS
        public bool CheckPermissionByStopCode(List<StopCodeDetailsInfo> lstStopCodeDetailsInfo, string FunctionName, int StopCode, long FunctionId)
        {
            string sFunctionName = string.Empty;
            string nFunctionId = string.Empty;
            bool checkStatus = false;
            if (!string.IsNullOrEmpty(FunctionName))
                sFunctionName = "& _MId.FunctionName ==" + FunctionName;
            if (FunctionId != 0)
                sFunctionName = "& _MId.FunctionId ==" + FunctionId;

            //var StopCodes = from _MId in lstStopCodeDetailsInfo where _MId.StopCode == StopCode & _MId.FunctionId == FunctionId & _MId.FunctionName == FunctionName select _MId;
            var StopCodes = from _MId in lstStopCodeDetailsInfo where _MId.StopCode == StopCode && _MId.FunctionId == FunctionId select _MId;

            foreach (var _StopCodes in StopCodes)
            {
                if (_StopCodes.StopCode > 0)
                    checkStatus = true;
                else
                    checkStatus = false;
            }

            return checkStatus;
        }
        #endregion

        #region CHECK PERMISSION BY RESTRICTION CODE DETAILS
        public bool CheckPermissionByRestrictionCode(List<RestrictionCodeDetailsInfo> lstRestrictionCodeDetailsInfo, string Description, int RestrictionCode, long FunctionId, int SiteId)
        {
            string sFunctionName = string.Empty;
            string nFunctionId = string.Empty;
            string nsiteId = string.Empty;
            string nRestrictionCode = string.Empty;
            bool checkStatus = false;

            if (!string.IsNullOrEmpty(Description))
                sFunctionName = "& _MId.FunctionName ==" + Description;
            if (FunctionId != 0)
                sFunctionName = "& _MId.FunctionId ==" + FunctionId;
            if (FunctionId != 0)
                nsiteId = "& _MId.SiteId ==" + SiteId;
            if (RestrictionCode != 0)
                nRestrictionCode = "& _MId.RestrictionCode ==" + RestrictionCode;

            // var RestrictionCodes = from _MId in lstRestrictionCodeDetailsInfo where _MId.RestrictionCode == RestrictionCode & _MId.FunctionID == FunctionId & _MId.FunctionName == FunctionName & _MId.SiteId == SiteId select _MId;
            var RestrictionCodes = from _MId in lstRestrictionCodeDetailsInfo where _MId.Description == Description && _MId.FunctionID == FunctionId && _MId.SiteId == SiteId select _MId;

            foreach (var _StopCodes in RestrictionCodes)
            {
                if (_StopCodes.RestrictionCode > 0)
                    checkStatus = true;
                else
                    checkStatus = false;
            }

            return checkStatus;


        }
        #endregion
    }
}
