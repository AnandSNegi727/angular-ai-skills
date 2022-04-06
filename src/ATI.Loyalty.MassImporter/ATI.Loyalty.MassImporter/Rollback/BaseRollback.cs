using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.IO;
using HALo.BulkUpdateUtility.DAL;
using HALo.BulkUpdateUtility.Entities;
using HALo.BulkUpdateUtility.Interfaces;

namespace HALo.BulkUpdateUtility.Rollback
{
    public abstract class BaseRollback : IRollBack
    {
        public abstract long RollBack(long runId);     
    }
}
