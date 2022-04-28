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
					DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
					_connectionstring = db.ConnectionString;
				}
				return _connectionstring;
			}
		}
	}
}