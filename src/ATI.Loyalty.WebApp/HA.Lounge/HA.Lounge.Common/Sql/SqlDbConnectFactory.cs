using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.Lounge.Common.Interfaces;

namespace HA.Lounge.Common.Sql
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
