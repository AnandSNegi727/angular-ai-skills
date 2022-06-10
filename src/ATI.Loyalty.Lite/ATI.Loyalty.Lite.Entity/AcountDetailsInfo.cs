using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
using System.ComponentModel;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class AcountDetailsInfo
    {

    }


    [DataContract]
    public class AchievementHorizonInfo
    {

        public long AchieverId { get; set; }
        public string Achievername { get; set; }
        public string Achieverdesc { get; set; }

        public long Distance { get; set; }

        public string ExpireDate { get; set; }


    }

    [DataContract]
    public class RetrieveReservationDetails
    {
        [DataMember]
        public string RequestID { get; set; }
        [DataMember]
        public string UniqueID { get; set; }
        [DataMember]
        public string AccountNumber { get; set; }
        [DataMember]
        public string PropertyID { get; set; }
        [DataMember]
        public bool IncludeChoiceCredits { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public long PlayerID { get; set; }

    }
    [DataContract]
    public class RedeemRoomRates : INotifyPropertyChanged
    {        
        [DataMember]
        public DateTime EffectiveDate { get; set; }
        [DataMember]
        public decimal  CurrentChoiceCredit { get; set; }
        [DataMember]
        public string RatePlanCode { get; set; }
        [DataMember]
        public string InvBlockCode { get; set; }
        [DataMember]
        public string RoomTypeCode { get; set; }


        [DataMember]
        public bool Redeemed { get; set; }
        [DataMember]
        public bool Redeem
        {
            get;
            set;
        }
        [DataMember]
        public string UniqueID { get; set; }
        [DataMember]
        public decimal ChoiceCreditNeeded
        {
            get;
            set;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

    }






}
