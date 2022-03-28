using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickMerge.Entities
{
    /// <summary>
    /// Merge Statuses
    /// </summary>
    public enum MergeStatus
    {
        All ,
        Success = 3,
        Pending = 1,
        Failed = 4,
        InProgress = 2,
        UnmergeInProgress = 6,
        UnmergeSuccess = 7,
        UnmergePending = 5,
        UnmergeFailed = 8,
    }

    /// <summary>
    /// Merge Operation Types
    /// </summary>
    public enum MergeOperationType
    {
        All=3,
        SingleMerge=1,
        MassMerge=2
    }
}
