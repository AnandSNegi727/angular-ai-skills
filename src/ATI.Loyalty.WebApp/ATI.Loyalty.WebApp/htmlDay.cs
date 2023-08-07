using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using ATI.Loyalty.Doorman.Data;

namespace ATI.Loyalty.WebApp
{
    public class OverRide
    {
        public string Name { set; get; }
        public DateTime FromDate { set; get; }
        public DateTime ToDate { set; get; }
        public int Cost { set; get; }
    }

    public class htmlDay
    {
        private DateTime _day;
        private string _cssclass;
        private string _tooltip;
        private string _content;

        public DateTime day { set { _day = value; } get { return _day; } }
        public string cssclass { set { _cssclass = value; } get { return _cssclass; } }
        public string tooltip { set { _tooltip = value; } get { return _tooltip; } }
        public string content { set { _content = value; } get { return _content; } }

        public htmlDay() { }
        public htmlDay(DateTime day, string content, string tooltip, string cssclass)
        {
            _tooltip = tooltip;
            _content = content;
            _cssclass = cssclass;
            _day = day;
        }

        public string innerHtml()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("<td class=\"{0} calday\" title=\"{1}\" valign=top>", _cssclass, _tooltip);
            sb.AppendFormat("<div class=\"day\">{0:%d}</div>", _day);
            sb.AppendFormat("<div class=\"content\">{0}</div>", _content);
            sb.AppendFormat("</td>");
            return sb.ToString();
        }
    }



    public class htmlMonth
    {
        private DateTime _month;
        private List<DayOfWeek> peaktime;
        public List<OverrideScheduleObject> overridelist { get; set; }
        public List<UC_X_DoormanOverrideTierRule> highvolumelist { get; set; }
        public DateTime month { set { _month = value; } get { return _month; } }
        public void SetSchedule(ScheduleObject one)
        {
            peaktime = new List<DayOfWeek>();
            if (one.Monday) peaktime.Add(DayOfWeek.Monday);
            if (one.Tuesday) peaktime.Add(DayOfWeek.Tuesday);
            if (one.Wednesday) peaktime.Add(DayOfWeek.Wednesday);
            if (one.Thursday) peaktime.Add(DayOfWeek.Thursday);
            if (one.Friday) peaktime.Add(DayOfWeek.Friday);
            if (one.Saturday) peaktime.Add(DayOfWeek.Saturday);
            if (one.Sunday) peaktime.Add(DayOfWeek.Sunday);
        }

        private string htmlCalHeader(string head)
        {
            return string.Format("<td class=\"calheader\">{0}</td>", head);
        }

        public string innerHtml()
        {
            StringBuilder sb = new StringBuilder();
            //peaktime = new List<DayOfWeek>();
            //peaktime.Add(DayOfWeek.Friday);
            //peaktime.Add(DayOfWeek.Sunday);

            //overridelist = new List<OverRide>();
            //OverRide one = new OverRide();
            //one.Name = "Winner's Club";
            //one.FromDate = new DateTime(2013, 4, 2);
            //one.ToDate = new DateTime(2013, 4, 8);
            //one.Cost = 200;
            //overridelist.Add(one);
            //OverRide one1 = new OverRide();
            //one1.Name = "Testing";
            //one1.FromDate = new DateTime(2013, 4, 21);
            //one1.ToDate = new DateTime(2013, 4, 28);
            //one1.Cost = 100;
            //overridelist.Add(one1);

            bool startDisplay = false;
            int offset = 0;
            DateTime firstDay = new DateTime(_month.Year, _month.Month, 1);
            int currentMonth = firstDay.Month;
            for (int i = -6; i < (firstDay.AddMonths(1).AddDays(7) - firstDay).TotalDays; i++)
            {
                if (!startDisplay)
                {
                    if (firstDay.AddDays(i).DayOfWeek == DayOfWeek.Monday)
                    {
                        startDisplay = true;
                        sb.AppendLine("<table style=\"border-collapse:collapse;\" cellspacing=0;width:100%;> ");
                        sb.AppendLine("<tr class=\"calheader\">");
                        sb.AppendLine(htmlCalHeader("Mon"));
                        sb.AppendLine(htmlCalHeader("Tue"));
                        sb.AppendLine(htmlCalHeader("Wed"));
                        sb.AppendLine(htmlCalHeader("Thu"));
                        sb.AppendLine(htmlCalHeader("Fri"));
                        sb.AppendLine(htmlCalHeader("Sat"));
                        sb.AppendLine(htmlCalHeader("Sun"));
                        sb.AppendLine("</tr>");
                        sb.AppendLine("<tr>");
                        offset = i;
                    }
                }
                else
                {
                    if (firstDay.AddDays(i).Month != currentMonth && firstDay.AddDays(i).DayOfWeek == DayOfWeek.Monday)
                    {
                        startDisplay = false;
                        sb.AppendLine("</tr>");
                        sb.AppendLine("</table>");
                    }
                }
                if (startDisplay)
                {
                    if (i != offset && (i - offset) % 7 == 0)
                    {
                        sb.AppendLine("</tr>");
                        sb.AppendLine("<tr>");
                    }
                    htmlDay ucdayview = new htmlDay();
                    ucdayview.day = firstDay.AddDays(i);
                    OverrideScheduleObject overrideday = overridelist == null ? null : overridelist.FirstOrDefault(x => (x.StartTime.Date <= ucdayview.day && x.EndTime.Date >= ucdayview.day));
                    if (overrideday != null)
                    {
                        ucdayview.cssclass = "override";
                        ucdayview.content = string.Format("<font color=white>{0:F0}</font>", overrideday.Price);
                        ucdayview.tooltip = string.Format("{0}\nFrom:\t{1:MM/dd/yyyy mm:ss tt}\nTo:  \t{2:MM/dd/yyyy mm:ss tt}\nCost:\t{3}", overrideday.Name, overrideday.StartTime, overrideday.EndTime, overrideday.Price);
                    }
                    else
                        if (peaktime.Exists(x => x == ucdayview.day.DayOfWeek))
                        {
                            ucdayview.cssclass = "peak";
                            ucdayview.content = "";
                            ucdayview.tooltip = "";
                        }
                        else
                        {
                            ucdayview.cssclass = "offpeak";
                            ucdayview.content = "";
                            ucdayview.tooltip = "";
                        }
                    UC_X_DoormanOverrideTierRule highvolumnday = highvolumelist == null ? null : highvolumelist.FirstOrDefault(x => (x.StartTime.Date <= ucdayview.day && x.EndTime.Date >= ucdayview.day));
                    if (highvolumnday != null)
                    {
                        ucdayview.cssclass = "override";
                        ucdayview.content = string.Format("<font color=white>{0,4}</font>", "");
                        ucdayview.tooltip = string.Format("{0}\nFrom:\t{1:MM/dd/yyyy mm:ss tt}\nTo:  \t{2:MM/dd/yyyy mm:ss tt}", highvolumnday.Name, highvolumnday.StartTime, highvolumnday.EndTime);
                    }
                    //if (i < 0) ucdayview.rectBox.Fill = System.Windows.Media.Brushes.LightGray;
                    //if (firstDay.AddDays(i).Month != currentMonth) ucdayview.rectBox.Fill = System.Windows.Media.Brushes.LightGray;
                    ////ucdayview.Width = 150;
                    ////ucdayview.Height = 150;
                    //ucdayview.lblDate.Content = string.Format("{0:ddd d}", firstDay.AddDays(i));
                    //if (firstDay.AddDays(i) == initialDate && firstDay.Month == initialDate.Month && firstDay.Year == initialDate.Year)
                    //{
                    //    ucdayview.rectBox.Fill = System.Windows.Media.Brushes.WhiteSmoke;
                    //    ucdayview.lblDate.Content = string.Format("{0:ddd, MMMM d}", firstDay.AddDays(i));
                    //    ucdayview.lblDate.FontWeight = FontWeights.Bold;
                    //    ucdayview.rectBox.Stroke = System.Windows.Media.Brushes.Black;
                    //    ucdayview.rectBox.StrokeThickness = 3;
                    //    currentucdayview = ucdayview;
                    //}
                    //ucdayview.Click += new RoutedEventHandler(ucdayview_Click);
                    sb.Append(ucdayview.innerHtml());
                }
            }
            return sb.ToString();
        }

    }
}