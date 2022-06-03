using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ATI.Loyalty.WebApp.Utility
{
    public class ValidationsHelper
    {
        public bool CheckStringForSpecialCharacters(string InputString)
        {
            bool HasSpecialCharacters = false;
            if (!string.IsNullOrEmpty(InputString))
            {
                if (InputString.All(x => char.IsLetterOrDigit(x) || char.IsWhiteSpace(x) || x == 95 || x == 45))
                {
                    HasSpecialCharacters = false;
                }
                else
                {
                    HasSpecialCharacters = true;
                }
            }
            return HasSpecialCharacters;
        }

    }
}