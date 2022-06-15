using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PlayerOfferInfo
    {

        #region "Constuctor"
        public PlayerOfferInfo()
        {
        }
        #endregion

        #region "Public Properties"

        public string PlayerID { get; set; }

        private bool AllowPartialRedemptionField;

        private decimal AmountField;

        private bool AutoRedeemField;

        private bool CashableField;

        private decimal CostField;

        private string DescriptionField;

        private System.DateTime EndDateField;

        private OfferExclusionInfo[] ExclusionsField;


        private System.DateTime ExpirationField;

        private string FormField;

        private decimal GrossAmountField;

        private long IDField;

        private string MemoField;

        private string NameField;

        private string OfferAmountLabelField;

        private long OfferIDField;

        private long OfferImageIdField;

        private string OfferSubTypeField;

        private string OfferTypeField;

        private string OutletField;

        private decimal PlayAmountField;

        private bool PrintableField;

        private long QuantityField;

        private string RevenueCenterField;

        private string ShortDescriptionField;

        private bool ShowOfferField;

        private System.DateTime StartDateField;

        private string TagField;

        private string ValidationNumberField;

        [DataMember]
        public bool AllowPartialRedemption
        {
            get
            {
                return this.AllowPartialRedemptionField;
            }
            set
            {
                this.AllowPartialRedemptionField = value;
            }
        }

        [DataMember]
        public decimal Amount
        {
            get
            {
                return this.AmountField;
            }
            set
            {
                this.AmountField = value;
            }
        }

        [DataMember]
        public bool AutoRedeem
        {
            get
            {
                return this.AutoRedeemField;
            }
            set
            {
                this.AutoRedeemField = value;
            }
        }

        [DataMember]
        public bool Cashable
        {
            get
            {
                return this.CashableField;
            }
            set
            {
                this.CashableField = value;
            }
        }

        [DataMember]
        public decimal Cost
        {
            get
            {
                return this.CostField;
            }
            set
            {
                this.CostField = value;
            }
        }

        [DataMember]
        public string Description
        {
            get
            {
                return this.DescriptionField;
            }
            set
            {
                this.DescriptionField = value;
            }
        }

        [DataMember]
        public System.DateTime EndDate
        {
            get
            {
                return this.EndDateField;
            }
            set
            {
                this.EndDateField = value;
            }
        }

        [DataMember]
        public OfferExclusionInfo[] Exclusions
        {
            get
            {
                return this.ExclusionsField;
            }
            set
            {
                this.ExclusionsField = value;
            }
        }

        [DataMember]
        public System.DateTime Expiration
        {
            get
            {
                return this.ExpirationField;
            }
            set
            {
                this.ExpirationField = value;
            }
        }

        [DataMember]
        public string Form
        {
            get
            {
                return this.FormField;
            }
            set
            {
                this.FormField = value;
            }
        }

        [DataMember]
        public decimal GrossAmount
        {
            get
            {
                return this.GrossAmountField;
            }
            set
            {
                this.GrossAmountField = value;
            }
        }

        [DataMember]
        public long ID
        {
            get
            {
                return this.IDField;
            }
            set
            {
                this.IDField = value;
            }
        }

        [DataMember]
        public string Memo
        {
            get
            {
                return this.MemoField;
            }
            set
            {
                this.MemoField = value;
            }
        }

        [DataMember]
        public string Name
        {
            get
            {
                return this.NameField;
            }
            set
            {
                this.NameField = value;
            }
        }

        [DataMember]
        public string OfferAmountLabel
        {
            get
            {
                return this.OfferAmountLabelField;
            }
            set
            {
                this.OfferAmountLabelField = value;
            }
        }

        [DataMember]
        public long OfferID
        {
            get
            {
                return this.OfferIDField;
            }
            set
            {
                this.OfferIDField = value;
            }
        }

        [DataMember]
        public long OfferImageId
        {
            get
            {
                return this.OfferImageIdField;
            }
            set
            {
                this.OfferImageIdField = value;
            }
        }

        [DataMember]
        public string OfferSubType
        {
            get
            {
                return this.OfferSubTypeField;
            }
            set
            {
                this.OfferSubTypeField = value;
            }
        }

        [DataMember]
        public string OfferType
        {
            get
            {
                return this.OfferTypeField;
            }
            set
            {
                this.OfferTypeField = value;
            }
        }

        [DataMember]
        public string Outlet
        {
            get
            {
                return this.OutletField;
            }
            set
            {
                this.OutletField = value;
            }
        }

        [DataMember]
        public decimal PlayAmount
        {
            get
            {
                return this.PlayAmountField;
            }
            set
            {
                this.PlayAmountField = value;
            }
        }

        [DataMember]
        public bool Printable
        {
            get
            {
                return this.PrintableField;
            }
            set
            {
                this.PrintableField = value;
            }
        }

        [DataMember]
        public long Quantity
        {
            get
            {
                return this.QuantityField;
            }
            set
            {
                this.QuantityField = value;
            }
        }

        [DataMember]
        public string RevenueCenter
        {
            get
            {
                return this.RevenueCenterField;
            }
            set
            {
                this.RevenueCenterField = value;
            }
        }

        [DataMember]
        public string ShortDescription
        {
            get
            {
                return this.ShortDescriptionField;
            }
            set
            {
                this.ShortDescriptionField = value;
            }
        }

        [DataMember]
        public bool ShowOffer
        {
            get
            {
                return this.ShowOfferField;
            }
            set
            {
                this.ShowOfferField = value;
            }
        }

        [DataMember]
        public System.DateTime StartDate
        {
            get
            {
                return this.StartDateField;
            }
            set
            {
                this.StartDateField = value;
            }
        }

        [DataMember]
        public string Tag
        {
            get
            {
                return this.TagField;
            }
            set
            {
                this.TagField = value;
            }
        }

        [DataMember]
        public string ValidationNumber
        {
            get
            {
                return this.ValidationNumberField;
            }
            set
            {
                this.ValidationNumberField = value;
            }
        }


        #endregion
    }

    public class PlayerOfferData : PlayerOfferInfo { }

    [DataContract]
    public class OfferExclusionInfo
    {
        #region "Constuctor"
        public OfferExclusionInfo()
        {

        }
        #endregion

        #region "public properties"
        private System.Runtime.Serialization.ExtensionDataObject extensionDataField;

        private string DayOfWeekField;

        private string DescriptionField;

        private string EndField;

        private string StartField;

        private string TypeField;

        public System.Runtime.Serialization.ExtensionDataObject ExtensionData
        {
            get
            {
                return this.extensionDataField;
            }
            set
            {
                this.extensionDataField = value;
            }
        }

        [DataMember]
        public string DayOfWeek
        {
            get
            {
                return this.DayOfWeekField;
            }
            set
            {
                this.DayOfWeekField = value;
            }
        }

        [DataMember]
        public string Description
        {
            get
            {
                return this.DescriptionField;
            }
            set
            {
                this.DescriptionField = value;
            }
        }

        [DataMember]
        public string End
        {
            get
            {
                return this.EndField;
            }
            set
            {
                this.EndField = value;
            }
        }

        [DataMember]
        public string Start
        {
            get
            {
                return this.StartField;
            }
            set
            {
                this.StartField = value;
            }
        }

        [DataMember]
        public string Type
        {
            get
            {
                return this.TypeField;
            }
            set
            {
                this.TypeField = value;
            }
        }
        #endregion

    }
}
