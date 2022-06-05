using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Compilation;
using System.CodeDom;
using System.Web.UI;
using DoormanTest;

namespace ATI.Loyalty.WebApp
{
    public class DisplayName : ExpressionBuilder
    {
        public override CodeExpression GetCodeExpression(BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
        {
            CodeTypeReferenceExpression refMe = new CodeTypeReferenceExpression(base.GetType());
            CodePrimitiveExpression expression = new CodePrimitiveExpression(entry.Expression);
            return new CodeMethodInvokeExpression(refMe, "GetEvalData", new CodeExpression[] { expression });
        }

        public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
        {
            return GetEvalData(entry.Expression);
        }

        public override bool SupportsEvaluate
        {
            get
            {
                return true;
            }
        }

        /// <summary>
        /// Gets the eval data.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns></returns>
        public static string GetEvalData(string expression)
        {
            string rt = expression;
            rt = rt.Replace("[TierName]", Global.TierDisplayName);
            rt = rt.Replace("[TierPointName]", Global.DisplayName.DisplayNameTierPoints);
            rt = rt.Replace("[CompName]", Global.DisplayName.DisplayNameComps);
            rt = rt.Replace("[CashbackPointName]", Global.DisplayName.DisplayNameCashbackPoints);
            rt = rt.Replace("[TierPointFormat]", Global.DisplayName.NumberFormatTierPoints);
            rt = rt.Replace("[CompFormat]", Global.DisplayName.NumberFormatComps);
            rt = rt.Replace("[ChoiceCreditFormat]", Global.DisplayName.NumberFormatChoiceCredits);
            rt = rt.Replace("[CashbackPointFormat]", Global.DisplayName.NumberFormatCashbackPoints);
            rt = rt.Replace("[GiftName]", Global.DisplayName.DisplayNameGift);
            return rt;
        }
    }
}