using System;
using BulkCardPrintCardPrint.Utility;

namespace BulkCardPrintCardPrint.Entities
{
    public class SearchBatch : BindableBase
    {
        //Batch Info
        private string _batchId ;
        public string BatchId { get { return _batchId; } set { SetProperty(ref _batchId, value, "BatchId"); } }
        
        private string _batchName = null;
        public string BatchName { get { return _batchName; } set { SetProperty(ref _batchName, value, "BatchName"); } }

        private long _propertyId;
        public long PropertyId { get { return _propertyId; } set { SetProperty(ref _propertyId, value, "PropertyId"); } }

        private DateTime? _dateFrom = null;
        public DateTime? DateFrom { get { return _dateFrom; } set { SetProperty(ref _dateFrom, value, "DateFrom"); } }

        private DateTime? _dateTo = null;
        public DateTime? DateTo { get { return _dateTo; } set { SetProperty(ref _dateTo, value, "DateTo"); } }

        private string _issuedBy = null;
        public string IssuedBy { get { return _issuedBy; } set { SetProperty(ref _issuedBy, value, "IssuedBy"); } }
    }
}