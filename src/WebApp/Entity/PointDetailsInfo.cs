using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class PointDetailsInfo
    {
        public long TransactionID
        {
            get;
            set;
        }
        public DateTime TransactionDate
        {
            get;
            set;
        }

        public long PropertyID
        {
            get;
            set;
        }
        public string Property
        {
            get;
            set;
        }
        public string Outlet
        {
            get;
            set;
        }
        public string Status
        {
            get;
            set;
        }
        public decimal Amount
        {
            get;
            set;
        }
        public string DollarValue
        {
            get;
            set;
        }

        public string Type
        {
            get;
            set;
        }
        public bool Voidable
        {
            get;
            set;
        }

    }
}
