using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Sql;
using ATI.Loyalty.Doorman.Common.Interfaces;

namespace ATI.Loyalty.Common.Sql
{
    public class SqlDbConnectFactory : IDbConnectFactory
    {
        private String _conn;

        public SqlDbConnectFactory(String conn)
        {
            _conn = conn;
        }

        public IDbConnect Create()
        {
            return new SqlDbConnect(_conn);
        }
    }
}
