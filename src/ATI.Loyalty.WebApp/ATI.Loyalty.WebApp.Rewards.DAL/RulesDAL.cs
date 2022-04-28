using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.Lounge.Common.Interfaces;
using HA.Flex.Data.Rules;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.DAL.Utilities;
using System.Text.RegularExpressions;
using ATI.Loyalty.Common.Shared;

namespace HA.Flex.DAL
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
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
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
        public List<HA.Flex.Data.Rules.Rule> GetRules(bool? activeFlag, bool? editableFlag, bool? viewableFlag, int pageSize, int pageIndex)
        {
            List<HA.Flex.Data.Rules.Rule> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_SEL_RULES);
                db.AddInParameter(cmd, "@ActiveFlag", DbType.Boolean, activeFlag);
                db.AddInParameter(cmd, "@EditableFlag", DbType.Boolean, editableFlag);
                db.AddInParameter(cmd, "@ViewableFlag", DbType.Boolean, viewableFlag);
                db.AddInParameter(cmd, "@PageSize", DbType.Int32, pageSize);
                db.AddInParameter(cmd, "@PageIndex", DbType.Int32, pageIndex);

                result = new List<HA.Flex.Data.Rules.Rule>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        HA.Flex.Data.Rules.Rule rule = new HA.Flex.Data.Rules.Rule();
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
        /// Gets the rule count.
        /// </summary>
        /// <returns></returns>
        public long GetRuleCount()
        {
            long count = 0;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_GETRULECOUNT);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        count = SafeDataUtil.SafeLong(reader["RuleCount"]);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return count;
        }

        /// <summary>
        /// Gets the rule details.
        /// </summary>
        /// <param name="ruleId">The rule identifier.</param>
        /// <returns></returns>
        public List<RuleDetail> GetRuleDetails(long ruleId)
        {
            List<RuleDetail> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_SEL_RULEDETAILS);
                db.AddInParameter(cmd, "@RuleID", DbType.Int64, ruleId);

                result = new List<RuleDetail>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        RuleDetail detail = new RuleDetail();
                        detail.RuleID = SafeDataUtil.SafeLong(reader["RuleID"]);
                        detail.RuleName = SafeDataUtil.SafeString(reader["RuleName"]);
                        detail.RuleDescription = SafeDataUtil.SafeString(reader["RuleDescription"]);
                        detail.ViewableFlag = SafeDataUtil.SafeBool(reader["ViewableFlag"]);
                        detail.EditableFlag = SafeDataUtil.SafeBool(reader["EditableFlag"]);
                        detail.ActiveFlag = SafeDataUtil.SafeBool(reader["ActiveFlag"]);
                        detail.PreAction = SafeDataUtil.SafeString(reader["PreAction"]);
                        detail.PostAction = SafeDataUtil.SafeString(reader["PostAction"]);
                        detail.RuleFormula = SafeDataUtil.SafeString(reader["RuleFormula"]);
                        detail.ActivationDate = SafeDataUtil.SafeDateTime(reader["ActivationDate"]);
                        detail.DeactivationDate = SafeDataUtil.SafeDateTime(reader["DeActivationDate"]);
                        detail.CombinableFlag = SafeDataUtil.SafeBool(reader["CombinableFlag"]);
                        detail.RuleString = SafeDataUtil.SafeString(reader["RuleString"]);
                        detail.CopyCount = SafeDataUtil.SafeInt(reader["CopyCount"]);
                        detail.BaseRule = SafeDataUtil.SafeBool(reader["BaseRule"]);

                        result.Add(detail);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }

        //Variable Categories have been flatened into Variables.
        /*public class VariableCategory
        {
            public long VariableCategoryID { get; set; }
            public string CategoryName { get; set; }
        }

        public List<VariableCategory> GetVariableCategories()
        {
            List<VariableCategory> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_SEL_VARIABLECATEGORIES);
                
                result = new List<VariableCategory>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        VariableCategory vcat = new VariableCategory();
                        vcat.VariableCategoryID = SafeDataUtil.SafeLong(reader["VariableCategoryID"]);
                        vcat.CategoryName = SafeDataUtil.SafeString(reader["CategoryName"]);
                        
                        result.Add(vcat);
                    }
                }
            }
            catch (Exception ex)
            {
                //RSTD: Exception
            }

            return result;
        }*/

        /// <summary>
        /// Gets the tasks.
        /// </summary>
        /// <returns></returns>
        public List<Task> GetTasks()
        {
            List<Task> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_SEL_TASKS);

                result = new List<Task>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        Task task = new Task();
                        task.TaskID = SafeDataUtil.SafeLong(reader["TaskID"]);
                        task.TaskName = SafeDataUtil.SafeString(reader["TaskName"]);

                        result.Add(task);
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
        /// Updates the rule.
        /// </summary>
        /// <param name="ruleID">The rule identifier.</param>
        /// <param name="ruleName">Name of the rule.</param>
        /// <param name="ruleDescription">The rule description.</param>
        /// <param name="preAction">The pre action.</param>
        /// <param name="ruleFormula">The rule formula.</param>
        /// <param name="postAction">The post action.</param>
        /// <param name="viewableFlag">if set to <c>true</c> [viewable flag].</param>
        /// <param name="editableFlag">if set to <c>true</c> [editable flag].</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="activationDate">The activation date.</param>
        /// <param name="deactivationDate">The deactivation date.</param>
        /// <param name="combinableFlag">if set to <c>true</c> [combinable flag].</param>
        /// <param name="userName">Name of the user.</param>
        /// <returns></returns>
        public bool UpdateRule(long ruleID, string ruleName, string ruleDescription, string preAction,
            string ruleFormula, string postAction, bool viewableFlag, bool editableFlag, bool activeFlag,
            DateTime? activationDate, DateTime? deactivationDate, bool combinableFlag, string userName, bool isBaseRule)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_UPD_RULE);
                db.AddInParameter(cmd, "@RuleID", DbType.Int64, ruleID);
                db.AddInParameter(cmd, "@RuleName", DbType.String, ruleName);
                db.AddInParameter(cmd, "@RuleDescription", DbType.String, ruleDescription);
                db.AddInParameter(cmd, "@PreAction", DbType.String, preAction);
                db.AddInParameter(cmd, "@RuleFormula", DbType.String, ruleFormula);
                db.AddInParameter(cmd, "@PostAction", DbType.String, postAction);
                db.AddInParameter(cmd, "@ViewableFlag", DbType.Boolean, viewableFlag);
                db.AddInParameter(cmd, "@EditableFlag", DbType.Boolean, editableFlag);
                db.AddInParameter(cmd, "@ActiveFlag", DbType.Boolean, activeFlag);
                db.AddInParameter(cmd, "@DeactivationDate", DbType.DateTime, deactivationDate);
                db.AddInParameter(cmd, "@ActivationDate", DbType.DateTime, activationDate);
                db.AddInParameter(cmd, "@CombinableFlag", DbType.Boolean, combinableFlag);
                db.AddInParameter(cmd, "@userName", DbType.String, userName);
                db.AddInParameter(cmd, "@BaseRule", DbType.Boolean, isBaseRule);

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
        /// Inserts the rule.
        /// </summary>
        /// <param name="ruleName">Name of the rule.</param>
        /// <param name="ruleDescription">The rule description.</param>
        /// <param name="preAction">The pre action.</param>
        /// <param name="ruleFormula">The rule formula.</param>
        /// <param name="postAction">The post action.</param>
        /// <param name="viewableFlag">if set to <c>true</c> [viewable flag].</param>
        /// <param name="editableFlag">if set to <c>true</c> [editable flag].</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="activationDate">The activation date.</param>
        /// <param name="deactivationDate">The deactivation date.</param>
        /// <param name="combinableFlag">if set to <c>true</c> [combinable flag].</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="parentRuleID">The parent rule identifier.</param>
        /// <returns></returns>
        public bool InsertRule(string ruleName, string ruleDescription, string preAction, string ruleFormula,
           string postAction, bool viewableFlag, bool editableFlag, bool activeFlag, DateTime? activationDate,
           DateTime? deactivationDate, bool combinableFlag, string userName, bool isBaseRule, long? parentRuleID = null )
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_INS_RULE);
                db.AddInParameter(cmd, "@RuleName", DbType.String, ruleName);
                db.AddInParameter(cmd, "@RuleDescription", DbType.String, ruleDescription);
                db.AddInParameter(cmd, "@PreAction", DbType.String, preAction);
                db.AddInParameter(cmd, "@RuleFormula", DbType.String, ruleFormula);
                db.AddInParameter(cmd, "@PostAction", DbType.String, postAction);
                db.AddInParameter(cmd, "@ViewableFlag", DbType.Boolean, viewableFlag);
                db.AddInParameter(cmd, "@EditableFlag", DbType.Boolean, editableFlag);
                db.AddInParameter(cmd, "@ActiveFlag", DbType.Boolean, activeFlag);
                db.AddInParameter(cmd, "@DeactivationDate", DbType.DateTime, deactivationDate);
                db.AddInParameter(cmd, "@ActivationDate", DbType.DateTime, activationDate);
                db.AddInParameter(cmd, "@CombinableFlag", DbType.Boolean, combinableFlag);
                db.AddInParameter(cmd, "@userName", DbType.String, userName);
                if (parentRuleID != null)
                    db.AddInParameter(cmd, "@ParentRuleID", DbType.Int64, parentRuleID);
                if(isBaseRule)
                {
                    db.AddInParameter(cmd, "@BaseRule", DbType.Boolean, isBaseRule);
                }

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
        /// Deletes the rule.
        /// </summary>
        /// <param name="ruleID">The rule identifier.</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="isDelete">if set to <c>true</c> [is delete].</param>
        /// <returns></returns>
        public bool DeleteRule(long ruleID, string userName, bool isDelete)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_DEL_RULE);
                db.AddInParameter(cmd, "@RuleID", DbType.Int64, ruleID);
                db.AddInParameter(cmd, "@UserName", DbType.String, userName);
                db.AddInParameter(cmd, "@IsDelete", DbType.String, isDelete);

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
        /// Copies the rule.
        /// </summary>
        /// <param name="ruleID">The rule identifier.</param>
        /// <param name="userName">Name of the user.</param>
        /// <returns></returns>
        public bool CopyRule(long ruleID, string userName)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_COPY_RULE);
                db.AddInParameter(cmd, "@RuleID", DbType.Int64, ruleID);
                db.AddInParameter(cmd, "@UserName", DbType.String, userName);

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
        /// Approves the submit rule.
        /// </summary>
        /// <param name="ruleID">The rule identifier.</param>
        /// <param name="actionType">Type of the action.</param>
        /// <param name="userName">Name of the user.</param>
        /// <returns></returns>
        public bool ApproveSubmitRule(long ruleID, string actionType, string userName)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_APP_SUBMIT_RULE);
                db.AddInParameter(cmd, "@RuleID", DbType.Int64, ruleID);
                db.AddInParameter(cmd, "@ActionType", DbType.String, actionType);
                db.AddInParameter(cmd, "@UserName", DbType.String, userName);

                db.ExecuteNonQuery(cmd);
            }
            catch (Exception)
            {
                //RSTD: Exception

                return false;
            }

            return true;
        }

        //The Auditing Tables used for this call don't exist in HALo
        /*public List<RuleHistory> GetRuleHistory(long ruleID, int pageSize, int pageIndex)
        {
            List<RuleHistory> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_SEL_RULEHISTORY);
                db.AddInParameter(cmd, "@RuleID", DbType.Int64, ruleID);
                db.AddInParameter(cmd, "@PageSize", DbType.Int32, pageSize);
                db.AddInParameter(cmd, "@PageIndex", DbType.Int32, pageIndex);

                result = new List<RuleHistory>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        RuleHistory data = new RuleHistory();
                        data.RuleID = SafeDataUtil.SafeLong(reader["RuleID"]);
                        

                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                //RSTD: Exception
            }

            return result;
        }

        public long GetRuleHistoryRecordCount(long ruleID)
        {
            long count = 0;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_GETRULEHISTORYRECORDCOUNT);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        count = SafeDataUtil.SafeLong(reader["RecordCount"]);
                    }
                }
            }
            catch (Exception ex)
            {
                //RSTD: Exception
            }

            return count;
        }*/

        /// <summary>
        /// Gets the variables.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <returns></returns>
        public List<Variable> GetVariables(long? categoryId)
        {
            List<Variable> result = null;

            try
            {
                //There is a special case where variables in a category can be defined from
                //external data. We must determine if a category is "derived" category.
                string derivedInputAPI = null;
                if (categoryId.HasValue)
                {
                    var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_SEL_DERIVEDVARIABLECATEGORY);
                    db.AddInParameter(cmd, "@VariableCategoryID", DbType.Int64, categoryId);

                    using (var reader = db.ExecuteReader(cmd))
                    {
                        while (reader.Read())
                        {
                            derivedInputAPI = SafeDataUtil.SafeString(reader["InputAPI"]);
                        }
                    }
                }

                if (String.IsNullOrEmpty(derivedInputAPI))
                {
                    //Standard variable category
                    var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_SEL_VARIABLE);
                    db.AddInParameter(cmd, "@VariableCategoryID", DbType.Int64, categoryId);

                    result = new List<Variable>();

                    using (var reader = db.ExecuteReader(cmd))
                    {
                        while (reader.Read())
                        {
                            Variable data = new Variable();

                            data.VariableID = SafeDataUtil.SafeLong(reader["VariableID"]);
                            data.VariableName = SafeDataUtil.SafeString(reader["VariableName"]);
                            data.DisplayName = SafeDataUtil.SafeString(reader["DisplayName"]);
                            data.Description = SafeDataUtil.SafeString(reader["Description"]);
                            data.VariableCategoryID = SafeDataUtil.SafeLong(reader["VariableCategoryID"]);
                            if (data.VariableCategoryID == 0)
                            {
                                data.VariableCategoryID = null; //Set as null if returned 0
                            }

                            data.DataType = SafeDataUtil.SafeString(reader["DataType"]);
                            data.DataLength = SafeDataUtil.SafeInt(reader["DataLength"]);
                            data.DataControl = SafeDataUtil.SafeString(reader["DataControl"]);
                            data.InputType = SafeDataUtil.SafeString(reader["InputType"]);
                            data.InputSource = SafeDataUtil.SafeString(reader["InputSource"]);
                            data.InputAPI = SafeDataUtil.SafeString(reader["InputAPI"]);
                            data.FunctionFlag = SafeDataUtil.SafeBool(reader["FunctionFlag"]);
                            data.Prepend = SafeDataUtil.SafeString(reader["Prepend"]);

                            //By default a prepen will add a space
                            if (!String.IsNullOrEmpty(data.Prepend.Trim()))
                            {
                                data.Prepend = data.Prepend + " ";
                            }

                            result.Add(data);
                        }
                    }
                }
                else
                {
                    //Category is derived, need to call the InputAPI call to derive the elements.
                    var derivedItems = GetEnumeratedOptions(derivedInputAPI);

                    result = new List<Variable>();

                    if (derivedItems != null)
                    {
                        foreach (var item in derivedItems)
                        {
                            Variable data = new Variable();

                            data.VariableID = 0;
                            data.VariableName = item.Name;
                            data.DisplayName = item.Name;
                            data.Description = item.Name;
                            data.VariableCategoryID = 0;
                            data.DataType = "L";
                            data.DataLength = 0;
                            data.DataControl = "C";
                            data.InputType = null;
                            data.InputSource = null;
                            data.InputAPI = String.Format("{0}({1})", derivedInputAPI, item.OptionID);
                            data.FunctionFlag = false;

                            result.Add(data);
                        }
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

        /// <summary>
        /// Gets the enumerated options.
        /// </summary>
        /// <param name="inputApi">The input API.</param>
        /// <returns></returns>
        public List<EnumeratedOption> GetEnumeratedOptions(string inputApi)
        {
            List<EnumeratedOption> result = null;

            try
            {
                long? parameter = null;

                //Determine if a special parameter needs to be passed of the form "input_api_call(param)"
                Regex regex = new Regex(@"([a-zA-Z0-9_.]+)\s*\((['a-zA-Z0-9_]+)\)");
                var match = regex.Match(inputApi);

                if (match.Success)
                {
                    inputApi = match.Groups[1].Value;

                    long val = 0;
                    long.TryParse(match.Groups[2].Value, out val);
                    parameter = val;
                }

                var cmd = db.GetStoredProcCommand(inputApi);

                if (parameter.HasValue)
                {
                    db.AddInParameter(cmd, "@Parameter", DbType.Int64, parameter);
                }

                result = new List<EnumeratedOption>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        EnumeratedOption data = new EnumeratedOption();

                        data.OptionID = SafeDataUtil.SafeString(reader["ID"]);
                        data.Name = SafeDataUtil.SafeString(reader["Name"]);

                        result.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result.OrderBy(x => x.Name).ToList();
        }

        /// <summary>
        /// Gets the rule expression.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns></returns>
        public string GetRuleExpression(string expression)
        {
            string modExpression = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_RE_GETEXPRESSION);
                db.AddInParameter(cmd, "@exp", DbType.String, expression);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        modExpression = SafeDataUtil.SafeString(reader["modexp"]);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception

                return null;
            }

            return modExpression;
        }

        /// <summary>
        /// Lists the rules.
        /// </summary>
        /// <param name="ruleStatus">The rule status.</param>
        /// <param name="assignedProperties">The assigned properties.</param>
        /// <param name="viewPropRuleOnly">if set to <c>true</c> [view property rule only].</param>
        /// <param name="inactivatePropRuleOnly">if set to <c>true</c> [inactivate property rule only].</param>
        /// <param name="inactivateallrule">if set to <c>true</c> [inactivateallrule].</param>
        /// <param name="viewAllRules">if set to <c>true</c> [view all rules].</param>
        /// <returns></returns>
        public List<HA.Flex.Data.Rules.Rule> ListRules(long ruleStatus, string assignedProperties, bool viewPropRuleOnly, bool inactivatePropRuleOnly, bool inactivateallrule, bool viewAllRules = true)
        {
            RuleStatus one = (RuleStatus)ruleStatus;
            bool? activeFlag = false;
            bool? viewableFlag = false;
            bool? editableFlag = false;

            switch (one)
            {
                case RuleStatus.Active:
                    activeFlag = true;
                    viewableFlag = true;
                    break;
                case RuleStatus.PendingApproval:
                    viewableFlag = true;
                    break;
                case RuleStatus.InDevelopment:
                    editableFlag = true;
                    viewableFlag = true;
                    break;
                case RuleStatus.Inactive:
                    break;
            }
            List<HA.Flex.Data.Rules.Rule> rulesAll = GetRules(activeFlag, editableFlag, viewableFlag, 10000, 1);
            List<HA.Flex.Data.Rules.Rule> filteredRule = new List<Data.Rules.Rule>();

            if (viewPropRuleOnly)
            {
                //Filter the Rule for View
                foreach (HA.Flex.Data.Rules.Rule rule in rulesAll)
                {
                    if (ValidatePropertyRule(rule.RuleString, assignedProperties))
                    {
                        filteredRule.Add(rule);
                    }
                }
            }
            else
            {
                if(viewAllRules)
                {
                    filteredRule = rulesAll;
                }
               
            }

                if (inactivatePropRuleOnly)
                {
                    //Set Allow Delete for the Rule to View. Default is true
                    foreach (HA.Flex.Data.Rules.Rule rule in filteredRule)
                    {
                        if (!ValidatePropertyRule(rule.RuleString, assignedProperties, true))
                        {
                            rule.AllowDelete = false;
                        }
                    }
                }
                else
                {
                    if (!inactivateallrule)
                    {
                        filteredRule.ForEach(x => x.AllowDelete = false);
                    }
                }

            if (one == RuleStatus.Inactive) filteredRule.ForEach(x => x.AllowDelete = false);
            return filteredRule;
        }

        /// <summary>
        /// Validates the property rule.
        /// </summary>
        /// <param name="ruleString">The rule string.</param>
        /// <param name="strAuthProperties">The string authentication properties.</param>
        /// <param name="allMatch">if set to <c>true</c> [all match].</param>
        /// <returns></returns>
        public bool ValidatePropertyRule(string ruleString, string strAuthProperties, bool allMatch = false)
        {
            string[] authProperties = strAuthProperties.Split(',');
            string[] ruleProperties = GetPropertiesFromRule(ruleString == null ? "" : ruleString);

            if (allMatch)
            {
                if(ruleProperties.Any())
                {
                    IEnumerable<string> notAllowedPropertiesInRule = ruleProperties.Except(authProperties);
                    if (notAllowedPropertiesInRule.Count() >= 1)
                        return false;
                    else
                        return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                IEnumerable<string> commonProperties = ruleProperties.Intersect(authProperties);
                return (commonProperties.Count() >= 1);
            }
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
