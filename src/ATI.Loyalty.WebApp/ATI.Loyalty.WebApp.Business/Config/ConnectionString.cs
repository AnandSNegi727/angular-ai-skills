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

		public static string LoyaltyConnectionString
		{
			get
			{
				if (_connectionstring == null)
				{
     DatabaseProviderFactory factory = new DatabaseProviderFactory();
					var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
					_connectionstring = db.ConnectionString;
				}
				return _connectionstring;
			}
		}
	}
}