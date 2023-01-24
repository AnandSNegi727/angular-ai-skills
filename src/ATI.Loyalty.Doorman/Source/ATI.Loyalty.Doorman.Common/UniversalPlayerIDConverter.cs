using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Utilities;

namespace ATI.Loyalty.Doorman.Common
{
    public class UniversalPlayerIDConverter
    {
        public static string ConvertToUniversalId(String from)
        {
            string LeftPart = string.Empty;
            string RightPart = string.Empty;
            var cfg = Unity.Resolve<IConfig>();
            SafeData safe = new SafeData();
            String to = safe.SafeString(from);
            if (!string.IsNullOrEmpty(to))
            {

                if (cfg.NineDigitPlayerId)
                {
                    to = from.Trim().PadLeft(9, '0');
                }
                else
                {
                    if (cfg.SingleProperty && from.Trim().Length < 10)
                    {
                        LeftPart = cfg.SinglePropertyCorpProp;
                        RightPart = from.Trim();
                    }
                    else
                    {
                        LeftPart = from.Trim().Substring(0, 2);
                        RightPart = from.Trim().Substring(2);
                    }
                    if (RightPart.Length < 9)
                    {
                        RightPart = RightPart.PadLeft(9, '0');
                    }
                    else if (RightPart.Length > 9)
                    {
                        RightPart = RightPart.Substring(RightPart.Length - 9);
                    }
                    to = LeftPart + RightPart;
                }
            }
            return to;
        }

        public static string ConvertFromUniversalId(String from)
        {
            var cfg = Unity.Resolve<IConfig>();

            SafeData safe = new SafeData();
            String to = safe.SafeString(from);

            if (cfg.NineDigitPlayerId)
            {
                to = from.Trim();
            }
            else
            {
                if(to.Length == 11 && cfg.SingleProperty)
                    to = to.Substring(2, 9);
            }
            //if (to.Length == 11 && cfg.SingleProperty)
            //    to = to.Substring(2,9);

            return to;
        }

        public static string GetPropertyId(string universalPlayerId)
        {
            var cfg = Unity.Resolve<IConfig>();
            String propId = cfg.SinglePropertyCorpProp;

            if (universalPlayerId != null && universalPlayerId.Length == 11 && !cfg.SingleProperty)
                propId =  universalPlayerId.Substring(0,2);

            return propId;
        }
    }
}
