using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.BulkUpdateUtility.Interfaces
{
    public interface IRollBack
    {
        long RollBack(long runId);        
    }
}
