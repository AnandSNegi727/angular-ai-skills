using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Compilation;
using System.CodeDom;
using System.Web.UI;
using ATI.Loyalty.Common.Shared;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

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

        public static string GetEvalData(string expression)
        {
            string rt = expression;
            rt = rt.Replace("[TierName]", "Tier");
            rt = rt.Replace("[TierPointName]", Global.DisplayName.DisplayNameTierPoints);
            rt = rt.Replace("[CompName]", Global.DisplayName.DisplayNameComps);
            rt = rt.Replace("[CashbackPointName]", Global.DisplayName.DisplayNameCashbackPoints);
            rt = rt.Replace(GlobalConstants.TIER_POINT_FORMAT, Global.DisplayName.NumberFormatTierPoints);
            rt = rt.Replace(GlobalConstants.COMP_FORMAT, Global.DisplayName.NumberFormatComps);
            rt = rt.Replace("[ChoiceCreditFormat]", Global.DisplayName.NumberFormatChoiceCredits);
            rt = rt.Replace(GlobalConstants.CASHBACK_POINT_FORMAT, Global.DisplayName.NumberFormatCashbackPoints);
            rt = rt.Replace("[GiftName]", Global.DisplayName.DisplayNameGift);
            rt = rt.Replace("[OffersName]", "Offers");
            rt = rt.Replace("[BucketName]", "Bucket");
            rt = rt.Replace("[AwardsName]", "Awards");
            rt = rt.Replace("[Bonus]", "Bonus");
            rt = rt.Replace("[Promotional]", "Promotional");
            return rt;
        }
    }
}
