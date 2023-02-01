namespace ATI.Loyalty.WebApp.PBServerControl
{
    using System;
    using System.Globalization;
    using System.Xml;

    public class LoyaltyProgressBarStatus
    {
        public LoyaltyProgressBarStatus()
        {
        }

        public LoyaltyProgressBarStatus(DateTime startTime, int processedCount, int totalCount)
        {
            this.setProperties(startTime, processedCount, totalCount, this.ProcessedPercentage + "%", "");
        }

        public LoyaltyProgressBarStatus(DateTime startTime, int processedCount, int totalCount, string text)
        {
            this.setProperties(startTime, processedCount, totalCount, text, "");
        }

        public LoyaltyProgressBarStatus(string startTimeStr, string datetimeFormat, int processedCount, int totalCount)
        {
            DateTime startTime = StringToDateTime(startTimeStr, datetimeFormat);
            this.setProperties(startTime, processedCount, totalCount, this.ProcessedPercentage + "%", "");
        }

        public LoyaltyProgressBarStatus(string startTimeStr, string datetimeFormat, int processedCount, int totalCount, string text)
        {
            DateTime startTime = StringToDateTime(startTimeStr, datetimeFormat);
            this.setProperties(startTime, processedCount, totalCount, text, "");
        }

        private void AddAttribute(XmlDocument doc, XmlNode node, string name, string value)
        {
            XmlAttribute attribute = doc.CreateAttribute(name);
            attribute.Value = value;
            node.Attributes.Append(attribute);
        }

        public XmlDocument Serialize()
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml("<status></status>");
            this.AddAttribute(doc, doc.DocumentElement, "percent", this.ProcessedPercentage.ToString());
            this.AddAttribute(doc, doc.DocumentElement, "totalCount", this.TotalCount.ToString());
            this.AddAttribute(doc, doc.DocumentElement, "processedCount", this.ProcessedCount.ToString());
            if (!string.IsNullOrEmpty(this.MsgText))
            {
                this.AddAttribute(doc, doc.DocumentElement, "text", this.MsgText.ToString());
            }
            this.AddAttribute(doc, doc.DocumentElement, "starttime", this.StartTime.ToShortTimeString());
            this.AddAttribute(doc, doc.DocumentElement, "elapsedtime", this.ElapsedTimeStr.ToString());
            this.AddAttribute(doc, doc.DocumentElement, "msgInJson", this.MsgInJson.ToString());
            return doc;
        }

        private void setProperties(DateTime startTime, int processedCount, int totalCount, string text, string jsonMsg)
        {
            this.StartTime = startTime;
            this.ProcessedCount = processedCount;
            this.TotalCount = totalCount;
            this.MsgText = text;
            this.MsgInJson = jsonMsg;
        }

        public static DateTime StringToDateTime(string value, string format)
        {
            DateTime now;
            if (!DateTime.TryParseExact(value, format, null, DateTimeStyles.None, out now))
            {
                now = DateTime.Now;
            }
            return now;
        }

        public TimeSpan ElapsedTime
        {
            get
            {
                DateTime startTime = this.StartTime;
                return DateTime.Now.Subtract(this.StartTime);
            }
            set
            {
            }
        }

        public string ElapsedTimeStr
        {
            get
            {
                return (((this.ElapsedTime.Hours < 10) ? ("0" + this.ElapsedTime.Hours) : (this.ElapsedTime.Hours.ToString())) + ":" + ((this.ElapsedTime.Hours < 10) ? ("0" + this.ElapsedTime.Minutes) : (this.ElapsedTime.Minutes.ToString())) + ":" + ((this.ElapsedTime.Seconds < 10) ? ("0" + this.ElapsedTime.Seconds) : (this.ElapsedTime.Seconds.ToString())));
            }
        }

        public string MsgInJson { get; set; }

        public string MsgText { get; set; }

        public int ProcessedCount { get; set; }

        public double ProcessedPercentage
        {
            get
            {
                var value = Math.Round((double)((Convert.ToDouble(this.ProcessedCount) / ((double)this.TotalCount)) * 100.0), 2, MidpointRounding.AwayFromZero);
                return Double.IsNaN(value) ? 0 : value;
            }
        }

        public DateTime StartTime { get; set; }

        public int TotalCount { get; set; }
    }
}
