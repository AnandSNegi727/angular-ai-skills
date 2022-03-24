using HA.HALo.Common.Shared.BusinessObjects.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.Shared.Entities
{
    /// <summary>
    /// 
    /// </summary>
    public class PinCreateAndUpdateTransaction
    {
        /// <summary>
        /// Gets or sets the univ player identifier.
        /// </summary>
        /// <value>
        /// The univ player identifier.
        /// </value>
        public virtual string UnivPlayerID { get; set; }
        /// <summary>
        /// Gets or sets the property identifier code.
        /// </summary>
        /// <value>
        /// The property identifier code.
        /// </value>
        public virtual string PropertyIDCode { get; set; }
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public virtual long PlayerID { get; set; }
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public virtual long PropertyID { get; set; }
        /// <summary>
        /// Gets or sets the type of the transaction.
        /// </summary>
        /// <value>
        /// The type of the transaction.
        /// </value>
        public virtual TransactionType TransactionType { get; set; }
        /// <summary>
        /// Gets or sets the transaction identifier.
        /// </summary>
        /// <value>
        /// The transaction identifier.
        /// </value>
        public virtual long TransactionID { get; set; }
        /// <summary>
        /// Gets or sets the trans date time.
        /// </summary>
        /// <value>
        /// The trans date time.
        /// </value>
        public virtual DateTime TransDateTime { get; set; }
        /// <summary>
        /// Gets or sets the trans station.
        /// </summary>
        /// <value>
        /// The trans station.
        /// </value>
        public virtual string TransStation { get; set; }
        /// <summary>
        /// Gets or sets the tr trans employee.
        /// </summary>
        /// <value>
        /// The tr trans employee.
        /// </value>
        public virtual string TrTransEmployee { get; set; }
        /// <summary>
        /// Gets or sets the gaming date time.
        /// </summary>
        /// <value>
        /// The gaming date time.
        /// </value>
        public virtual DateTime GamingDateTime { get; set; }
        /// <summary>
        /// Gets or sets the transaction version.
        /// </summary>
        /// <value>
        /// The transaction version.
        /// </value>
        public virtual HA.HALo.Common.Shared.BusinessObjects.S2S.S2SVersion TransactionVersion { get; set; }
        /// <summary>
        /// Gets or sets the s2 s message.
        /// </summary>
        /// <value>
        /// The s2 s message.
        /// </value>
        public virtual object S2SMessage { get; set; }
        /// <summary>
        /// Gets or sets the player mod.
        /// </summary>
        /// <value>
        /// The player mod.
        /// </value>
        public virtual int PlayerMod { get; set; }
        /// <summary>
        /// Gets or sets the pin.
        /// </summary>
        /// <value>
        /// The pin.
        /// </value>
        public virtual string Pin { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [pin active].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [pin active]; otherwise, <c>false</c>.
        /// </value>
        public virtual bool PinActive { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is pin create.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is pin create; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IsPinCreate { get; set; }
    }
}
