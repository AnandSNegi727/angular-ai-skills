using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ATI.Loyalty.Lite.Entity.Enums
{   

        public enum TransactionType
        {
            [Description("Add funds to a bucket as a reward for play.")]
            Reward = 1,

            [Description("Add funds to a bucket, not as a result of play or from a related source.")]
            Deposit = 2,

            [Description("Add or deduct funds from a bucket by a Property Employee.")]
            Adjustment = 3,

            [Description("Deduct funds from a bucket in exchange for something.")]
            Redeem = 4,

            [Description("Cash downloaded to an EGM")]
            WATIn = 5,

            [Description("Cash uploaded from an EGM")]
            WATOut = 6,

            [Description("Cashable Promo downloaded to an EGM")]
            [Display(Name = "Download")]
            CEPIn = 7,

            [Description("Cashable Promo uploaded from an EGM")]
            CEPOut = 8,

            [Description("NonCashable ?Promo downloaded to an EGM")]
            [Display(Name = "NCEP In")]
            NCEPIn = 9,

            [Description("NonCashable ?Promo uploaded from an EGM")]
            [Display(Name = "NCEP Out")]
            NCEPOut = 10,

            [Description("Issue Comp")]
            Issue = 11,

            [Description("Void Comp")]
            Void = 12,

            [Description("Expired")]
            Expired = 13,

            [Description("Archive")]
            Archive = 14,

            [Description("Unarchive")]
            Unarchive = 15,

            [Description("Slot-Edited")]
            Slot_Edited = 20019,

            [Description("Table-Edited")]
            Table_Edited = 20020,

            [Description("Slot-Reprocessed")]
            Slot_Reprocessed = 20021,

            [Description("Table-Reprocessed")]
            Table_Reprocessed = 20022,

            [Description("Hotel-Reprocessed")]
            Hotel_Reprocessed = 20023,

            [Description("Retail-Rating-Reprocessed")]
            Retail_Rating_Reprocessed = 20024,

            [Description("Parimutual-Reprocessed")]
            Parimutual_Reprocessed = 20025,

            [Description("Kiosk Rewards")]
            Kiosk_Rewards = 20026,

            [Description("Retail Rating - Update")]
            Retail_Rating_Update = 20027,

            [Description("Promo Deleted")]
            Deleted
        
    }
}
