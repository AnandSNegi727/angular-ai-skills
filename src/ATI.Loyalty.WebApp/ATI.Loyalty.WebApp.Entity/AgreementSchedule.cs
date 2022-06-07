using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class AgreementSchedule
    {
        #region Private Variables
        private bool _isDeleted = false;
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long ID { get; set; }

        /// <summary>
        /// Gets or sets the agreement identifier.
        /// </summary>
        /// <value>
        /// The agreement identifier.
        /// </value>
        public long AgreementID { get; set; }

        /// <summary>
        /// Gets or sets the name of the schedule.
        /// </summary>
        /// <value>
        /// The name of the schedule.
        /// </value>
        public string ScheduleName { get; set; }

        /// <summary>
        /// Gets or sets the type of the schedule.
        /// </summary>
        /// <value>
        /// The type of the schedule.
        /// </value>
        public char ScheduleType { get; set; }

        /// <summary>
        /// Gets the schedule type text.
        /// </summary>
        /// <value>
        /// The schedule type text.
        /// </value>
        public string ScheduleTypeText
        {
            get
            {
                switch (ScheduleType)
                {
                    case 'S': return "Specific";
                    case 'W': return "Weekly";
                    case 'M': return "Monthly";
                    case 'Y': return "Yearly";
                    default: return string.Empty;
                }
            }
        }

        /// <summary>
        /// Gets or sets the specific start.
        /// </summary>
        /// <value>
        /// The specific start.
        /// </value>
        public DateTime SpecificStart { get; set; }

        /// <summary>
        /// Gets the specific start text.
        /// </summary>
        /// <value>
        /// The specific start text.
        /// </value>
        public string SpecificStartText
        {
            get
            {
                if (SpecificStart != DateTime.MinValue)
                {
                    return String.Format("{0:M/d/yyyy}", SpecificStart);
                }

                return string.Empty;
            }
        }

        /// <summary>
        /// Gets or sets the specific end.
        /// </summary>
        /// <value>
        /// The specific end.
        /// </value>
        public DateTime SpecificEnd { get; set; }

        /// <summary>
        /// Gets the specific end text.
        /// </summary>
        /// <value>
        /// The specific end text.
        /// </value>
        public string SpecificEndText
        {
            get
            {
                if (SpecificEnd != DateTime.MinValue)
                {
                    return String.Format("{0:M/d/yyyy}", SpecificEnd);
                }

                return string.Empty;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether [weekly monday].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [weekly monday]; otherwise, <c>false</c>.
        /// </value>
        public Boolean WeeklyMonday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [weekly tuesday].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [weekly tuesday]; otherwise, <c>false</c>.
        /// </value>
        public Boolean WeeklyTuesday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [weekly wednesday].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [weekly wednesday]; otherwise, <c>false</c>.
        /// </value>
        public Boolean WeeklyWednesday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [weekly thursday].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [weekly thursday]; otherwise, <c>false</c>.
        /// </value>
        public Boolean WeeklyThursday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [weekly friday].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [weekly friday]; otherwise, <c>false</c>.
        /// </value>
        public Boolean WeeklyFriday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [weekly saturday].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [weekly saturday]; otherwise, <c>false</c>.
        /// </value>
        public Boolean WeeklySaturday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [weekly sunday].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [weekly sunday]; otherwise, <c>false</c>.
        /// </value>
        public Boolean WeeklySunday { get; set; }

        /// <summary>
        /// Gets the occurance text.
        /// </summary>
        /// <value>
        /// The occurance text.
        /// </value>
        public string OccuranceText
        {
            get
            {
                #region Weekly Text
                if (WeeklyMonday || WeeklyTuesday || WeeklyWednesday || WeeklyThursday || WeeklyFriday || WeeklySaturday || WeeklySunday)
                {
                    return GetWeeklyText();
                }
                #endregion

                #region Monthly Text
                if (MonthlyDay > 0)
                {
                    return String.Format("Every Month on {0}", MonthlyDay);
                }
                #endregion

                #region Yearly Text
                if (YearlyMonth > 0)
                {
                    return String.Format("Every {0} on {1}", GetYearlyText(YearlyMonth), YearlyDay);
                }
                #endregion

                return string.Empty;
            }
        }

        /// <summary>
        /// Gets or sets the monthly day.
        /// </summary>
        /// <value>
        /// The monthly day.
        /// </value>
        public int MonthlyDay { get; set; }

        /// <summary>
        /// Gets or sets the yearly month.
        /// </summary>
        /// <value>
        /// The yearly month.
        /// </value>
        public int YearlyMonth { get; set; }

        /// <summary>
        /// Gets or sets the yearly day.
        /// </summary>
        /// <value>
        /// The yearly day.
        /// </value>
        public int YearlyDay { get; set; }

        /// <summary>
        /// Gets or sets the recurrence start.
        /// </summary>
        /// <value>
        /// The recurrence start.
        /// </value>
        public DateTime RecurrenceStart { get; set; }

        /// <summary>
        /// Gets the recurrence start text.
        /// </summary>
        /// <value>
        /// The recurrence start text.
        /// </value>
        public string RecurrenceStartText
        {
            get
            {
                if (RecurrenceStart != DateTime.MinValue)
                {
                    return String.Format("{0:M/d/yyyy}", RecurrenceStart);
                }

                return string.Empty;
            }
        }

        /// <summary>
        /// Gets or sets the recurrence end.
        /// </summary>
        /// <value>
        /// The recurrence end.
        /// </value>
        public DateTime RecurrenceEnd { get; set; }

        /// <summary>
        /// Gets the recurrence end text.
        /// </summary>
        /// <value>
        /// The recurrence end text.
        /// </value>
        public string RecurrenceEndText
        {
            get
            {
                if (RecurrenceEnd != DateTime.MinValue)
                {
                    return String.Format("{0:M/d/yyyy}", RecurrenceEnd);
                }

                return string.Empty;
            }
        }

        /// <summary>
        /// Gets or sets the recurrence count.
        /// </summary>
        /// <value>
        /// The recurrence count.
        /// </value>
        public int RecurrenceCount { get; set; }

        /// <summary>
        /// Gets or sets the tour arrival.
        /// </summary>
        /// <value>
        /// The tour arrival.
        /// </value>
        public TimeSpan TourArrival { get; set; }

        public string TourArrivalText
        {
            get
            {
                DateTime time = DateTime.Today.Date.Add(TourArrival);
                return time.ToString("hh:mm tt");
            }
        }

        /// <summary>
        /// Gets or sets the tour depart.
        /// </summary>
        /// <value>
        /// The tour depart.
        /// </value>
        public TimeSpan TourDepart { get; set; }

        public string TourDepartText
        {
            get
            {
                DateTime time = DateTime.Today.Date.Add(TourDepart);
                return time.ToString("hh:mm tt");
            }
        }

        /// <summary>
        /// Gets or sets the tour number of nights.
        /// </summary>
        /// <value>
        /// The tour number of nights.
        /// </value>
        public int TourNumberOfNights { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is deleted.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is deleted; otherwise, <c>false</c>.
        /// </value>
        public bool IsDeleted
        {
            get { return _isDeleted; }
            set { _isDeleted = value; }
        }

        public string StartDateText
        {
            get
            {
                return String.IsNullOrWhiteSpace(SpecificStartText) ? RecurrenceStartText : SpecificStartText;
            }
        }


        public string EndDateText
        {
            get
            {
                return String.IsNullOrWhiteSpace(SpecificEndText) ? RecurrenceEndText : SpecificEndText;
            }
        }

        /// <summary>
        /// Gets or sets the letter template identifier.
        /// </summary>
        /// <value>
        /// The letter template identifier.
        /// </value>
        public long LetterTemplateID { get; set; }
        /// <summary>
        /// Gets or sets the ad co op.
        /// </summary>
        /// <value>
        /// The ad co op.
        /// </value>
        public decimal AdCoOp { get; set; }
        /// <summary>
        /// Gets or sets the meals.
        /// </summary>
        /// <value>
        /// The meals.
        /// </value>
        public decimal Meals { get; set; }
        /// <summary>
        /// Gets or sets the other debt.
        /// </summary>
        /// <value>
        /// The other debt.
        /// </value>
        public decimal OtherDebt { get; set; }

        public char CommisionStrategy { get; set; }

        public decimal Amount { get; set; }

        public long? TierStrategyID { get; set; }

        public AgreementOffers Offers { get; set; }

        public bool Active { get; set; } 
        #endregion

        #region Private Methods
        /// <summary>
        /// Gets the yearly text.
        /// </summary>
        /// <param name="monthOfYear">The month of year.</param>
        /// <returns></returns>
        private string GetYearlyText(int monthOfYear)
        {
            switch (monthOfYear)
            {
                case 1: return "January";
                case 2: return "February";
                case 3: return "March";
                case 4: return "April";
                case 5: return "May";
                case 6: return "June";
                case 7: return "July";
                case 8: return "August";
                case 9: return "September";
                case 10: return "October";
                case 11: return "November";
                case 12: return "December";
                default: return string.Empty;
            }
        }

        /// <summary>
        /// Gets the weekly text.
        /// </summary>
        /// <returns></returns>
        private string GetWeeklyText()
        {
            StringBuilder occuranceTextBuilder = new StringBuilder();

            if (WeeklyMonday)
            {
                occuranceTextBuilder.Append("Monday, ");
            }

            if (WeeklyTuesday)
            {
                occuranceTextBuilder.Append("Tuesday, ");
            }

            if (WeeklyWednesday)
            {
                occuranceTextBuilder.Append("Wednesday, ");
            }

            if (WeeklyThursday)
            {
                occuranceTextBuilder.Append("Thursday, ");
            }

            if (WeeklyFriday)
            {
                occuranceTextBuilder.Append("Friday, ");
            }

            if (WeeklySaturday)
            {
                occuranceTextBuilder.Append("Saturday, ");
            }

            if (WeeklySunday)
            {
                occuranceTextBuilder.Append("Sunday, ");
            }

            return occuranceTextBuilder.ToString().Trim().TrimEnd(',');
        }
        #endregion
    }
}
