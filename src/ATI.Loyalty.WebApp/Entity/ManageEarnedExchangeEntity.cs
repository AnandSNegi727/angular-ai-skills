using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    [Serializable]
   public class ManageEarnedExchangeEntity
    {
       public long ID { get; set; }
       public string Name { get; set; }
       public string Description { get; set; }
       public long? PropertyID { get; set; }
       public short FromBucketViewID { get; set; }
       public short ToBucketViewID { get; set; }
       public decimal Ratio { get; set; }
       public bool Active { get; set; }
       public string CreatedBy { get; set; }
       public DateTime CreatedDate { get; set; }
       public string UpdatedBy { get; set; }
       public DateTime UpdatedDate { get; set; }
       public long UserId { get; set; }
       public long MenueId  { get; set; }
    }
}
