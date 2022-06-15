using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class ValidatePin
    {
        public bool AscSeqValidation(string pin)
        {
            int first = Convert.ToInt32(pin.Substring(0, 1));
            int sec = Convert.ToInt32(pin.Substring(1, 1));
            int third = Convert.ToInt32(pin.Substring(2, 1));
            int fourth = Convert.ToInt32(pin.Substring(3, 1));
            if (sec == first + 1)
            {
                if (third == sec + 1)
                {
                    if (fourth == third + 1)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return true;
            }
        }

        public bool DescSeqValidation(string pin)
        {
            int first = Convert.ToInt32(pin.Substring(0, 1));
            if (first == 0)
            {
                first = 10;
            }
            int sec = Convert.ToInt32(pin.Substring(1, 1));
            int third = Convert.ToInt32(pin.Substring(2, 1));
            int fourth = Convert.ToInt32(pin.Substring(3, 1));
            if (sec == first - 1)
            {
                if (third == sec - 1)
                {
                    if (fourth == third - 1)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return true;
            }
        }

        public bool SameDigitVallidation(string pin)
        {
            int first = Convert.ToInt32(pin.Substring(0, 1));
            int sec = Convert.ToInt32(pin.Substring(1, 1));
            int third = Convert.ToInt32(pin.Substring(2, 1));
            int fourth = Convert.ToInt32(pin.Substring(3, 1));
            if (first == sec && first == third && first == fourth)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Birthdays the combination validation.
        /// </summary>
        /// <param name="pin">The pin.</param>
        /// <param name="Birthday">The birthday.</param>
        /// <returns></returns>
        public bool BirthdayCombinationValidation(string pin, DateTime Birthday)
        {      
            if (Birthday != null)
            {
                int year = Birthday.Year;
                int month = Birthday.Month;
                int day = Birthday.Day;
                string yearString1 = string.Empty;
                string yearString2 = string.Empty;
                yearString1 = year.ToString().Substring(0, 2);
                yearString2 = year.ToString().Substring(2, 2);
                if (year.ToString() == pin)
                {
                    return false;
                }
                else if ((month.ToString().PadLeft(2, '0') + day.ToString().PadLeft(2, '0')) == pin)
                {
                    return false;
                }
                else if ((day.ToString().PadLeft(2, '0') + month.ToString().PadLeft(2, '0')) == pin)
                {
                    return false;
                }
                else if ((month.ToString().PadLeft(2, '0') + yearString2) == pin)
                {
                    return false;
                }
                else if ((day.ToString().PadLeft(2, '0') + yearString2) == pin)
                {
                    return false;
                }
                else if ((yearString2 + day.ToString().PadLeft(2, '0')) == pin)
                {
                    return false;
                }
                else if ((yearString2 + month.ToString().PadLeft(2, '0')) == pin)
                {
                    return false;
                }
           
            }
            else
            {
                return false;
            }
            return true;
        }

    }
}
