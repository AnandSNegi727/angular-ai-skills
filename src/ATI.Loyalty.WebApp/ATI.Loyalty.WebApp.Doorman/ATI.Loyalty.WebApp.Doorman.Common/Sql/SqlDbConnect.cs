using ATI.Loyalty.Doorman.Common.Interfaces;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ATI.Loyalty.Doorman.Common.Sql
{
    public class SqlDbConnect : IDbConnect, IDisposable
    {
        private SqlConnection _conn;
        private String _connString;
        public bool IsConnected { get; private set; }
        public IDbConnection Connection { get { return _conn; } }

        public SqlDbConnect(String connString)
        {
            _connString = connString;
        }

        public bool Connect()
        {
            if (_conn == null)
                _conn = new SqlConnection(_connString);

            if (_conn.State != ConnectionState.Open)
                _conn.Open();

            return IsConnected = _conn.State == ConnectionState.Open;
        }

        public IDbCommand CreateProcedure(string name)
        {
            SqlCommand proc = new SqlCommand(name, _conn);
            proc.CommandType = CommandType.StoredProcedure;
            return proc;
        }

        public IDbCommand CreateQuery(string name)
        {
            SqlCommand proc = new SqlCommand(name, _conn);
            return proc;
        }


        public IDbDataParameter NewParameter(string name, DbType dbType, object val)
        {
            var param = new SqlParameter(name, dbType);
            param.Value = val;

            return param;
        }

        public void Dispose()
        {
	        if (_conn != null)
	        {
                _conn.Dispose();
                _conn = null;
                GC.SuppressFinalize(this);
	        }
        }
    }

}
