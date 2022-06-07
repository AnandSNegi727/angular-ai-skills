using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PopupManagerInfo
    {
        #region Public Properties

        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Value { get; set; }
        public string DisplayValue { get; set; }

        public string TotalPromoAvailable { get; set; }
        public string PromoAvailableUniversally { get; set; }
        public string PromoAvailableLocalOnly { get; set; }

        public string Base { get; set; }
        public string Bonus { get; set; }
        public string Promo { get; set; }

        #endregion
    }
}
