using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class ChoiceCompTransactions
    {
        /// <summary>
        /// Gets or sets the comp detail identifier.
        /// </summary>
        /// <value>
        /// The comp detail identifier.
        /// </value>
        [DataMember]
        public long CompDetailId { get; set; }

        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        /// <value>
        /// The transaction date.
        /// </value>
        [DataMember]
        public DateTime TransactionDate { get; set; }

        /// <summary>
        /// Gets or sets the property description.
        /// </summary>
        /// <value>
        /// The property description.
        /// </value>
        [DataMember]
        public string PropertyDescription { get; set; }

        /// <summary>
        /// Gets or sets the outlet description.
        /// </summary>
        /// <value>
        /// The outlet description.
        /// </value>
        [DataMember]
        public string OutletDescription { get; set; }

        /// <summary>
        /// Gets or sets the comp description.
        /// </summary>
        /// <value>
        /// The comp description.
        /// </value>
        [DataMember]
        public string CompDescription { get; set; }

        /// <summary>
        /// Gets or sets the comp status.
        /// </summary>
        /// <value>
        /// The comp status.
        /// </value>
        [DataMember]
        public string CompStatus { get; set; }

        /// <summary>
        /// Gets or sets the comp amount.
        /// </summary>
        /// <value>
        /// The comp amount.
        /// </value>
        [DataMember]
        public decimal CompAmount { get; set; }
        /// <summary>
        /// Gets or sets the comp cost display.
        /// </summary>
        /// <value>
        /// The comp cost display.
        /// </value>
        [DataMember]
        public string CompCostDisplay { get; set; }

        /// <summary>
        /// Gets or sets the comp cost.
        /// </summary>
        /// <value>
        /// The comp cost.
        /// </value>
        [DataMember]
        public decimal CompCost { get; set; }

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        [DataMember]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="ChoiceCompTransactions"/> is voidable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if voidable; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool Voidable { get; set; }

        /// <summary>
        /// Gets or sets the voidable visible.
        /// </summary>
        /// <value>
        /// The voidable visible.
        /// </value>
        [DataMember]
        public string VoidableVisible { get; set; }

        /// <summary>
        /// Gets or sets the comp reason code.
        /// </summary>
        /// <value>
        /// The comp reason code.
        /// </value>
        [DataMember]
        public string CompReasonCode { get; set; }

        /// <summary>
        /// Gets or sets the cost to player.
        /// </summary>
        /// <value>
        /// The cost to player.
        /// </value>
        [DataMember]
        public decimal CostToPlayer { get; set; }
        /// <summary>
        /// Gets or sets the cost to player display.
        /// </summary>
        /// <value>
        /// The cost to player display.
        /// </value>
        [DataMember]
        public string CostToPlayerDisplay { get; set; }
        /// <summary>
        /// Gets or sets the trans date.
        /// </summary>
        /// <value>The trans date.</value>
        [DataMember]
        public DateTime TransDate { get; set; }
    }
}
