using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.OfferImport.Entities
{
    public class PlayerBarcode
    {
        public int? Id { get; set; }

        public long? RunId { get; set; }

        public string ProcessStatus { get; set; }

        public DateTime? ProcessStatusDate { get; set; }

        public long? TransactionId { get; set; }

        public string Comments { get; set; }

        public string CasinoNumber { get; set; }

        public long OfferId { get; set; }

        public string Barcode { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
        public int RowNo { get; set; }
    }
}
