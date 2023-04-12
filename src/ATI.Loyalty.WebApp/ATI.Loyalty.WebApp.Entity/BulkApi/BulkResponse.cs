using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity.BulkApi
{
    [Serializable]
    public class BulkResponse
    {
        public Single Single { get; set; }
    }

    public class Single
    {
        public IEnumerable<BulkOperationStatusObject> Responses { get; set; }
    }

    public class BulkOperationStatusObject
    {
        public Guid Id { get; set; }
        public int Status { get; set; }
        public IDictionary<string, string> Headers { get; set; }
        public BulkOperationStatusResponseBody Body { get; set; }
    }

    public class BulkOperationStatusResponseBody
    {
        public Guid BulkId { get; set; }

        public BulkStatus Status { get; set; }
    }

    public enum BulkStatus
    {
        //
        // Summary:
        //     Not Found.
        NotFound,
        //
        // Summary:
        //     Done
        Done,
        //
        // Summary:
        //     Failed
        Failed,
        //
        // Summary:
        //     Queued
        Queued,
        //
        // Summary:
        //     In Progress.
        InProgress,
        //
        // Summary:
        //     Done With Failed Results.
        DoneWithFailedResults
    }
}
