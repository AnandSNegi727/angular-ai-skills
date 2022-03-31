using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.PlayerArchivalStatusModels
{
    public class PlayerUnArchive
    {
        public long PlayerID { get; set; }
        [Column("FlagTypeID")]
        public long  FlagTypeId { get; set; }
        public int Active { get; set; }
        public string CreatedBy { get; set; }
        public string Source { get; set; }
        public long SourcePropertyID { get; set; }
        public string UserId { get; set; }
        public string AuthorizerID { get; set; }
        public DateTime TransactionDate { get; set; }
        

    }
}
