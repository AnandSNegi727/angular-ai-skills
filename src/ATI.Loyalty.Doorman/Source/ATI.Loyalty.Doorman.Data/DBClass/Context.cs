


using System;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using SubSonic.DataProviders;
using SubSonic.Extensions;
using SubSonic.Linq.Structure;
using SubSonic.Query;
using SubSonic.Schema;
using System.Data.Common;
using System.Collections.Generic;
using HA.HALo.Lounge.Data;
using HA.HALo.Lounge.Common.Constants;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.Lounge.Data
{
    public partial class HALoLoungeDBDB : IQuerySurface
    {

        private IDataProvider _dataProvider;
        private DbQueryProvider provider;
        
        public bool TestMode
		{
            get
			{
                return _dataProvider.ConnectionString.Equals("test", StringComparison.InvariantCultureIgnoreCase);
            }
        }

        public HALoLoungeDBDB() 
        {
            _dataProvider = ProviderFactory.GetProvider(GlobalConstants.OasisLoyaltyDB);
            Init();
        }

        public HALoLoungeDBDB(string connectionStringName)
        {
            _dataProvider = ProviderFactory.GetProvider(connectionStringName);
            Init();
        }

		public HALoLoungeDBDB(string connectionString, string providerName)
        {
            _dataProvider = ProviderFactory.GetProvider(connectionString,providerName);
            Init();
        }

		public ITable FindByPrimaryKey(string pkName)
        {
            return _dataProvider.Schema.Tables.SingleOrDefault(x => x.PrimaryKey.Name.Equals(pkName, StringComparison.InvariantCultureIgnoreCase));
        }

        public Query<T> GetQuery<T>()
        {
            return new Query<T>(provider);
        }
        
        public ITable FindTable(string tableName)
        {
            return _dataProvider.FindTable(tableName);
        }
               
        public IDataProvider Provider
        {
            get { return _dataProvider; }
            set { _dataProvider = value;}
        }
        
        public DbQueryProvider QueryProvider
        {
            get { return provider; }
        }
        
        BatchQuery _batch = null;
        public void Queue<T>(IQueryable<T> qry)
        {
            if (_batch == null)
                _batch = new BatchQuery(Provider, QueryProvider);
            _batch.Queue(qry);
        }

        public void Queue(ISqlQuery qry)
        {
            if (_batch == null)
                _batch = new BatchQuery(Provider, QueryProvider);
            _batch.Queue(qry);
        }

        public void ExecuteTransaction(IList<DbCommand> commands)
		{
            if(!TestMode)
			{
                using(var connection = commands[0].Connection)
				{
                   if (connection.State == ConnectionState.Closed)
                        connection.Open();
                   
                   using (var trans = connection.BeginTransaction()) 
				   {
                        foreach (var cmd in commands) 
						{
                            cmd.Transaction = trans;
                            cmd.Connection = connection;
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();
                    }
                    connection.Close();
                }
            }
        }

        public IDataReader ExecuteBatch()
        {
            if (_batch == null)
                throw new InvalidOperationException("There's nothing in the queue");
            if(!TestMode)
                return _batch.ExecuteReader();
            return null;
        }
			
        public Query<UC_X_Config> UC_X_Config { get; set; }
        public Query<UC_PL_Tier> UC_PL_Tier { get; set; }
        public Query<UC_PL_Player> UC_PL_Player { get; set; }
        public Query<UC_PL_LoungeTierHist> UC_PL_LoungeTierHist { get; set; }
        public Query<UC_PL_LoungeTier> UC_PL_LoungeTier { get; set; }
        public Query<UC_X_LoungeRedemptionType> UC_X_LoungeRedemptionType { get; set; }
        public Query<UC_X_LoungeOverrideScheduleHist> UC_X_LoungeOverrideScheduleHist { get; set; }
        public Query<UC_X_Tier> UC_X_Tier { get; set; }
        public Query<UC_X_ReasonCodeHist> UC_X_ReasonCodeHist { get; set; }
        public Query<UC_X_ReasonCode> UC_X_ReasonCode { get; set; }
        public Query<UC_X_LoungeScheduleHist> UC_X_LoungeScheduleHist { get; set; }
        public Query<UC_X_LoungeSchedule> UC_X_LoungeSchedule { get; set; }
        public Query<UC_X_LoungeOverrideSchedule> UC_X_LoungeOverrideSchedule { get; set; }
        public Query<UC_PL_LoungeRedemption> UC_PL_LoungeRedemption { get; set; }
        public Query<UC_PL_LoungeRedemptionOverride> UC_PL_LoungeRedemptionOverride { get; set; }
        public Query<UC_X_StoredProcReturnType> UC_X_StoredProcReturnType { get; set; }
        public Query<UC_X_LoungeHist> UC_X_LoungeHist { get; set; }
        public Query<UC_X_Lounge> UC_X_Lounge { get; set; }

			

        #region ' Aggregates and SubSonic Queries '
        public Select SelectColumns(params string[] columns)
        {
            return new Select(_dataProvider, columns);
        }

        public Select Select
        {
            get { return new Select(this.Provider); }
        }

        public Insert Insert
		{
            get { return new Insert(this.Provider); }
        }

        public Update<T> Update<T>() where T:new()
		{
            return new Update<T>(this.Provider);
        }

        public SqlQuery Delete<T>(Expression<Func<T,bool>> column) where T:new()
        {
            LambdaExpression lamda = column;
            SqlQuery result = new Delete<T>(this.Provider);
            result = result.From<T>();
            result.Constraints=lamda.ParseConstraints().ToList();
            return result;
        }

        public SqlQuery Max<T>(Expression<Func<T,object>> column)
        {
            LambdaExpression lamda = column;
            string colName = lamda.ParseObjectValue();
            string objectName = typeof(T).Name;
            string tableName = _dataProvider.FindTable(objectName).Name;
            return new Select(_dataProvider, new Aggregate(colName, AggregateFunction.Max)).From(tableName);
        }

        public SqlQuery Min<T>(Expression<Func<T,object>> column)
        {
            LambdaExpression lamda = column;
            string colName = lamda.ParseObjectValue();
            string objectName = typeof(T).Name;
            string tableName = this.Provider.FindTable(objectName).Name;
            return new Select(this.Provider, new Aggregate(colName, AggregateFunction.Min)).From(tableName);
        }

        public SqlQuery Sum<T>(Expression<Func<T,object>> column)
        {
            LambdaExpression lamda = column;
            string colName = lamda.ParseObjectValue();
            string objectName = typeof(T).Name;
            string tableName = this.Provider.FindTable(objectName).Name;
            return new Select(this.Provider, new Aggregate(colName, AggregateFunction.Sum)).From(tableName);
        }

        public SqlQuery Avg<T>(Expression<Func<T,object>> column)
        {
            LambdaExpression lamda = column;
            string colName = lamda.ParseObjectValue();
            string objectName = typeof(T).Name;
            string tableName = this.Provider.FindTable(objectName).Name;
            return new Select(this.Provider, new Aggregate(colName, AggregateFunction.Avg)).From(tableName);
        }

        public SqlQuery Count<T>(Expression<Func<T,object>> column)
        {
            LambdaExpression lamda = column;
            string colName = lamda.ParseObjectValue();
            string objectName = typeof(T).Name;
            string tableName = this.Provider.FindTable(objectName).Name;
            return new Select(this.Provider, new Aggregate(colName, AggregateFunction.Count)).From(tableName);
        }

        public SqlQuery Variance<T>(Expression<Func<T,object>> column)
        {
            LambdaExpression lamda = column;
            string colName = lamda.ParseObjectValue();
            string objectName = typeof(T).Name;
            string tableName = this.Provider.FindTable(objectName).Name;
            return new Select(this.Provider, new Aggregate(colName, AggregateFunction.Var)).From(tableName);
        }

        public SqlQuery StandardDeviation<T>(Expression<Func<T,object>> column)
        {
            LambdaExpression lamda = column;
            string colName = lamda.ParseObjectValue();
            string objectName = typeof(T).Name;
            string tableName = this.Provider.FindTable(objectName).Name;
            return new Select(this.Provider, new Aggregate(colName, AggregateFunction.StDev)).From(tableName);
        }

        #endregion

        void Init()
        {
            provider = new DbQueryProvider(this.Provider);

            #region ' Query Defs '
            UC_X_Config = new Query<UC_X_Config>(provider);
            UC_PL_Tier = new Query<UC_PL_Tier>(provider);
            UC_PL_Player = new Query<UC_PL_Player>(provider);
            UC_PL_LoungeTierHist = new Query<UC_PL_LoungeTierHist>(provider);
            UC_PL_LoungeTier = new Query<UC_PL_LoungeTier>(provider);
            UC_X_LoungeRedemptionType = new Query<UC_X_LoungeRedemptionType>(provider);
            UC_X_LoungeOverrideScheduleHist = new Query<UC_X_LoungeOverrideScheduleHist>(provider);
            UC_X_Tier = new Query<UC_X_Tier>(provider);
            UC_X_ReasonCodeHist = new Query<UC_X_ReasonCodeHist>(provider);
            UC_X_ReasonCode = new Query<UC_X_ReasonCode>(provider);
            UC_X_LoungeScheduleHist = new Query<UC_X_LoungeScheduleHist>(provider);
            UC_X_LoungeSchedule = new Query<UC_X_LoungeSchedule>(provider);
            UC_X_LoungeOverrideSchedule = new Query<UC_X_LoungeOverrideSchedule>(provider);
            UC_PL_LoungeRedemption = new Query<UC_PL_LoungeRedemption>(provider);
            UC_PL_LoungeRedemptionOverride = new Query<UC_PL_LoungeRedemptionOverride>(provider);
            UC_X_StoredProcReturnType = new Query<UC_X_StoredProcReturnType>(provider);
            UC_X_LoungeHist = new Query<UC_X_LoungeHist>(provider);
            UC_X_Lounge = new Query<UC_X_Lounge>(provider);
            #endregion


            #region Schema
        	if(_dataProvider.Schema.Tables.Count == 0)
			{
                _dataProvider.Schema.Tables.Add(new UC_X_ConfigTable(_dataProvider));
                _dataProvider.Schema.Tables.Add(new UC_PL_TierTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_PL_PlayerTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_PL_LoungeTierHistTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_PL_LoungeTierTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_X_LoungeRedemptionTypeTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_X_LoungeOverrideScheduleHistTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_X_TierTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_X_ReasonCodeHistTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_X_ReasonCodeTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_X_LoungeScheduleHistTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_X_LoungeScheduleTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_X_LoungeOverrideScheduleTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_PL_LoungeRedemptionTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_PL_LoungeRedemptionOverrideTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_X_StoredProcReturnTypeTable(_dataProvider));
            	_dataProvider.Schema.Tables.Add(new UC_X_LoungeHistTable(_dataProvider));
                _dataProvider.Schema.Tables.Add(new UC_X_LoungeTable(_dataProvider));
            }
            #endregion
        }
    }
}