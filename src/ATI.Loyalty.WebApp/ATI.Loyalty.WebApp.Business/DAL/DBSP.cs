using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Business
{
    public class DBSP
    {
        public static readonly string USP_UC_ST_Transaction_Insert = "usp_UC_ST_Transaction_Insert";
        public static readonly string USP_uc_st_transactioncontrol_insert = "usp_uc_st_transactioncontrol_insert";
        public static readonly string USP_UC_X_GetNewSequenceNumber = "usp_UC_X_GetNewSequenceNumber";
        public static readonly string USP_UC_X_GetPropertyByID = "usp_UC_X_Property_GetByKey";
        public static readonly string USP_UC_X_InboundTransactionType_GetFirst = "usp_UC_X_InboundTransactionType_GetFirst";
        public static readonly string USP_UC_ST_TierReset_GetStatus = "usp_UC_ST_TierReset_GetStatus";
    }
}
