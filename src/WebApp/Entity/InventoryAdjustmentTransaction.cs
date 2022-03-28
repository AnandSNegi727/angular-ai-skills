using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class InventoryAdjustmentTransaction
    {
        public long ID { get; set; }

        public DateTime Date { get; set; }

        public string UserID { get; set; }

        public long PrizeID { get; set; }

        public long Quantity { get; set; }

        public long AdjustInventoryReasonID { get; set; }

        public string InventoryType { get; set; }

    }

}
