using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class Rating
    {
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeDesc { get; set; }        
        public decimal Earned { get; set; }
        public long RatingId { get; set; }        
        public string PropertyName { get; set; }
    }

    public class RatingDetail
    {
        public string CheckNumber { get; set; }

        public string RetailOutletID { get; set; }

        public string IssueEmployee { get; set; }

        public string StoreDescription { get; set; }

        public decimal RoomAmount { get; set; }

        public decimal FoodAmount { get; set; }

        public decimal BeverageAmount { get; set; }

        public decimal TransportationAmount { get; set; }

        public decimal SpaAmount { get; set; }

        public decimal RetailAmount { get; set; }

        public decimal MiscAmount { get; set; }

        public decimal Tax { get; set; }

        public decimal Tip { get; set; }

    }

    public class RatingTableDetail
    {
        public long PlayerId { get; set; }

        public string PropertyName { get; set; }

        public string RatingType { get; set; }

        public DateTime GameDate { get; set; }

        public long LocationID { get; set; }

        public string GameID { get; set; }

        public string DeptID { get; set; }

        public string AreaID { get; set; }

        public long TimePlayed { get; set; }

        public decimal MarkerBuyIn { get; set; }

        public decimal CpvBuyIn { get; set; }
        public decimal OtherBuyIn { get; set; }
        public decimal TotalBuyIn { get; set; }
        public decimal CashBuyIn { get; set; }
        public decimal MoneyBuyIn { get; set; }
        public decimal ChipIn { get; set; }
        public decimal ChipOut { get; set; }

        public decimal RedeemCash { get; set; }
        public decimal RedeemChip { get; set; }
        public decimal RatedBy { get; set; }
        public decimal CalcTheoPct { get; set; }
        public decimal TableAveBet { get; set; }
        public decimal TableActualwin { get; set; }
        public decimal TableTheoWin { get; set; }

    }

    public class RatingSlotDetail
    {
        public Int64 PlayerId { get; set; }

        public string PropertyName { get; set; }

        public string RatingType { get; set; }

        public DateTime GameDate { get; set; }

        public string MachineID { get; set; }

        public string GameID { get; set; }

        public decimal DenomId { get; set; }

        public Int32 TimePlayed { get; set; }

        public decimal EftIn { get; set; }

        public decimal WatIn { get; set; }
        public decimal PromoIn { get; set; }
        public decimal TotalBuyIn { get; set; }
        public decimal JackpotsWon { get; set; }
        public decimal CalcTheoPct { get; set; }
        public decimal SlotAvgBet { get; set; }
        public decimal SlotActualwin { get; set; }

        public decimal SlotTheoWin { get; set; }
        public string ThemeID { get; set; }
    }

    public class XRatingDetailTransform
    {
        public string ColName { get; set; }
        public string ColValue { get; set; }
    }
}
