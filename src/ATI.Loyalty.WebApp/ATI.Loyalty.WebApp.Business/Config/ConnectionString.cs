using ATI.Loyalty.Common.Shared;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace BUSINESS.Config
{
	internal sealed class ConnectionString
	{
		private ConnectionString()
		{
		}

		private static string _connectionstring;

		public static string HaloConnectionString
		{
			get
			{
				if (_connectionstring == null)
				{
					var db = DatabaseFactory.CreateDatabase(GlobalConstants.HALOCoreCnnString);
					_connectionstring = db.ConnectionString;
				}
				return _connectionstring;
			}
		}
	}
}