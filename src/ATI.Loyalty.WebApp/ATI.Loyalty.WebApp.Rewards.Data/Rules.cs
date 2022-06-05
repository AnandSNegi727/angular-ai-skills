using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.Data.Rules
{
    public enum RuleStatus { Active = 1, PendingApproval = 2, InDevelopment = 3, Inactive = 4 }

    public class Rule
    {
        public long RuleID { get; set; }
        public string RuleName { get; set; }
        public DateTime ActivationDate { get; set; }
        public DateTime DeactivationDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool CombinableFlag { get; set; }
        public string RuleString { get; set; }
        public bool AllowDelete { get; set; }

        public Rule()
        {
            AllowDelete = true;
        }

    }

    public class RuleDetail
    {
        public long RuleID { get; set; }
        public string RuleName { get; set; }
        public string RuleDescription { get; set; }
        public bool ViewableFlag { get; set; }
        public bool EditableFlag { get; set; }
        public bool ActiveFlag { get; set; }
        public string PreAction { get; set; }
        public string RuleFormula { get; set; }
        public string PostAction { get; set; }
        public DateTime ActivationDate { get; set; }
        public DateTime DeactivationDate { get; set; }
        public bool CombinableFlag { get; set; }
        public string RuleString { get; set; }
        public int CopyCount { get; set; }
        public bool BaseRule { get; set; }
    }

    public class Task
    {
        public long TaskID { get; set; }
        public string TaskName { get; set; }
    }

    public class RuleHistory
    {

    }

    public class Variable
    {
        public Variable() { }
        public long VariableID { get; set; }
        public string VariableName { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public long? VariableCategoryID { get; set; }
        public string DataType { get; set; }
        public int DataLength { get; set; }
        public string DataControl { get; set; }
        public string InputType { get; set; }
        public string InputSource { get; set; }
        public string InputAPI { get; set; }
        public bool FunctionFlag { get; set; }
        public string Prepend { get; set; }
        public string ID
        {
            get
            {
                return string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}", this.VariableID, this.VariableName, this.DataType, this.DataControl, this.FunctionFlag, this.InputAPI, this.Prepend);
            }
        }
        public Variable(string ID)
        {
            string[] sID = ID.Split('|');
            this.VariableID = Convert.ToInt64(sID[0]);
            this.VariableName = sID[1];
            this.DataType = sID[2];
            this.DataControl = sID[3];
            this.FunctionFlag = Convert.ToBoolean(sID[4]);
            this.InputAPI = sID[5];
            this.Prepend = sID[6];
        }
    }

    public class EnumeratedOption
    {
        public string OptionID { get; set; }
        public string Name { get; set; }
    }
}
