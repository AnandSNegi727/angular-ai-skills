using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
	[Serializable]
	public class OverrideReasonDetail
	{
		public long ID { get; set; }
		public long OverrideTypeId { get; set; }
		public string OverrideReason { get; set; }
		public bool Active { get; set; }
		public int SortOrder { get; set; }
	}
}
