using System;
using System.Data;

namespace ATI.Loyalty.Doorman.Common.Interfaces
{
    public interface IDbConnect
    {
        bool Connect();
        IDbConnection Connection { get; }
        bool IsConnected { get; }

        IDbCommand CreateProcedure(String name);
        IDbCommand CreateQuery(String name);

        IDbDataParameter NewParameter(string name, DbType dbType, object val);
    }

    public interface IDbConnectFactory
    {
        IDbConnect Create();
    }
}
