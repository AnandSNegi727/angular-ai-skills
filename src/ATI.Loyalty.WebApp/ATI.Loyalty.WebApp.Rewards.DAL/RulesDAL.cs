using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL.Utilities;
using ATI.Loyalty.Rewards.Data.Rules;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace ATI.Loyalty.Rewards.DAL
{
    public class RulesDAL
    {
        #region private constants
        private const string PROPERTY_AT_RATE = "@property";
        private const string PROPERTY_EQUALS = "property=";
        #endregion
        #region Private Variables
        Database db;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="RulesDAL"/> class.
        /// </summary>
        public RulesDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Gets the rules.
        /// </summary>
        /// <param name="activeFlag">The active flag.</param>
        /// <param name="editableFlag">The editable flag.</param>
        /// <param name="viewableFlag">The viewable flag.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <returns></returns>
        public List<Data.Rules.Rule> GetRules(bool? activeFlag, bool? editableFlag, bool? viewableFlag, int pageSize, int pageIndex)
        {
            List<Data.Rules.Rule> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_SEL_RULES);
                db.AddInParameter(cmd, "@ActiveFlag", DbType.Boolean, activeFlag);
                db.AddInParameter(cmd, "@EditableFlag", DbType.Boolean, editableFlag);
                db.AddInParameter(cmd, "@ViewableFlag", DbType.Boolean, viewableFlag);
                db.AddInParameter(cmd, "@PageSize", DbType.Int32, pageSize);
                db.AddInParameter(cmd, "@PageIndex", DbType.Int32, pageIndex);

                result = new List<Data.Rules.Rule>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        Data.Rules.Rule rule = new Data.Rules.Rule();
                        rule.RuleID = SafeDataUtil.SafeLong(reader["RuleID"]);
                        rule.RuleName = SafeDataUtil.SafeString(reader["RuleName"]);
                        rule.ActivationDate = SafeDataUtil.SafeDateTime(reader["ActivationDate"]);
                        rule.DeactivationDate = SafeDataUtil.SafeDateTime(reader["DeActivationDate"]);
                        rule.CreatedDate = SafeDataUtil.SafeDateTime(reader["CreatedDate"]);
                        rule.CombinableFlag = SafeDataUtil.SafeBool(reader["CombinableFlag"]);
                        rule.RuleString = SafeDataUtil.SafeString(reader["RuleString"]);

                        result.Add(rule);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }        

        /// <summary>
        /// Updates the rule sort order.
        /// </summary>
        /// <param name="moveFrom">The move from.</param>
        /// <param name="moveTo">The move to.</param>
        /// <param name="moveUp">if set to <c>true</c> [move up].</param>
        /// <returns></returns>
        public bool UpdateRuleSortOrder(long moveFrom, long moveTo, bool moveUp)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_UPD_RULESORTORDER);
                db.AddInParameter(cmd, "@MoveFrom", DbType.Int64, moveFrom);
                db.AddInParameter(cmd, "@MoveTo", DbType.Int64, moveTo);
                db.AddInParameter(cmd, "@MoveUp", DbType.Boolean, moveUp);

                db.ExecuteNonQuery(cmd);
            }
            catch (Exception)
            {
                //RSTD: Exception

                return false;
            }

            return true;
        }        

        /// <summary>
        /// Gets the variables for validation.
        /// </summary>
        /// <returns></returns>
        public List<Variable> GetVariablesForValidation()
        {
            List<Variable> result = null;

            try
            {
                //Standard variable category
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_SEL_VARIABLESFORVALIDATION);

                result = new List<Variable>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        Variable data = new Variable();

                        data.VariableName = SafeDataUtil.SafeString(reader["VariableName"]);
                        data.DataType = SafeDataUtil.SafeString(reader["DataType"]);
                        data.DataLength = SafeDataUtil.SafeInt(reader["DataLength"]);
                        data.FunctionFlag = SafeDataUtil.SafeBool(reader["FunctionFlag"]);
                        data.Prepend = SafeDataUtil.SafeString(reader["Prepend"]);

                        result.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }     
        #endregion

        #region Private Methods
        /// <summary>
        /// Gets the properties from rule.
        /// </summary>
        /// <param name="ruleString">The rule string.</param>
        /// <returns></returns>
        private string[] GetPropertiesFromRule(string ruleString)
        {
            string[] ruleProperties = { };
            string allProperties = string.Empty;
            ruleString = ruleString.ToLower();

            if (ruleString.Contains(PROPERTY_AT_RATE))
            {
                ruleString = ruleString.Replace("\n", "").Replace("\t", "").Replace(" ", "").Replace("\r", "");

                ruleProperties = ruleString.Split('@').ToArray();

                var regexProp = new Regex(PROPERTY_EQUALS);
                ruleProperties = ruleProperties.Where(f => regexProp.IsMatch(f)).ToArray();

                foreach (var prop in ruleProperties) allProperties = allProperties + prop;

                ruleProperties = allProperties.Split(new[] { PROPERTY_EQUALS }, StringSplitOptions.None);

                //First Value is always Empty String, Remove it
                ruleProperties = ruleProperties.Where(x => x != ruleProperties[0]).ToArray();

                for (int item = 0; item < ruleProperties.Count(); item++)
                {
                    ruleProperties[item] = Regex.Match(ruleProperties[item], @"\d+").Value;
                }
            }

            return ruleProperties;
        }
        #endregion
    }
}