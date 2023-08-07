using ATI.Loyalty.WebApp.PBServerControl.LoyaltyPBControlBase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.PBServerControl
{
    public class LoyaltyProgressBar : LoyaltyPBControlBaseClass
    {
        private string DefaultUrl = "~/ProgressBar.UploadHandler.ashx";
        private string imgUrl = "";
        private string className = "w-progress-wrap";
        private bool hideProgressBar = true;
        private string dtFormat = "yyyyMMddHHmmss";
        private LoyaltyProgressBar.LoyaltyProgressBarControlState controlState;
        private double _progressBarWidth;
        private DateTime processStartTime;
        private DateTime processEndTime;
        private int totalCount;
        private int processedCount;
        private ITemplate customizableTemplate;

        public string ProgressBarGuid { get; set; }

        [Browsable(true)]
        private bool CompleteEvent { get; set; }

        [DefaultValue("")]
        [Browsable(true)]
        public string ClassName
        {
            get
            {
                return this.className;
            }
            set
            {
                this.className = value;
            }
        }

        [DefaultValue("")]
        [Browsable(true)]
        public string DefaultEmptyText { get; set; }

        [Browsable(true)]
        public new int Width { get; set; }

        [Browsable(true)]
        public new int Height { get; set; }

        [DefaultValue(0)]
        [Browsable(true)]
        public double PercentRate { get; set; }

        [DefaultValue(1000)]
        [Browsable(true)]
        public int Interval { get; set; }

        [DefaultValue(HorizontalAlign.Left)]
        [TypeConverter(typeof(HorizontalAlign))]
        public string LabelLayout { get; set; }

        public double ProgressBarWidth
        {
            get
            {
                return this._progressBarWidth;
            }
            set
            {
                this._progressBarWidth = value;
            }
        }

        public string RequestUrl
        {
            get
            {
                return this.DefaultUrl;
            }
            set
            {
                this.DefaultUrl = value;
            }
        }

        [Browsable(true)]
        public bool HideProgressBar
        {
            get
            {
                return this.hideProgressBar;
            }
            set
            {
                this.hideProgressBar = value;
            }
        }

        public DateTime ProcessStartTime
        {
            get
            {
                string strValFromHidden = this.getStrValFromHidden("ProcessStartTime");
                if (!string.IsNullOrWhiteSpace(strValFromHidden))
                    this.processStartTime = LoyaltyProgressBarStatus.StringToDateTime(strValFromHidden, this.DatetimeFormat);
                return this.processStartTime;
            }
            set
            {
                this.processStartTime = value;
            }
        }

        public DateTime ProcessEndTime
        {
            get
            {
                string strValFromHidden = this.getStrValFromHidden("ProcessEndTime");
                if (!string.IsNullOrWhiteSpace(strValFromHidden))
                    this.processEndTime = LoyaltyProgressBarStatus.StringToDateTime(strValFromHidden, this.DatetimeFormat);
                return this.processEndTime;
            }
            set
            {
                this.processEndTime = value;
            }
        }

        public int TotalCount
        {
            get
            {
                string strValFromHidden = this.getStrValFromHidden("TotalCount");
                if (!string.IsNullOrWhiteSpace(strValFromHidden))
                    this.totalCount = Convert.ToInt32(strValFromHidden);
                return this.totalCount;
            }
            private set
            {
                this.totalCount = value;
            }
        }

        public int ProcessedCount
        {
            get
            {
                string strValFromHidden = this.getStrValFromHidden("ProcessedCount");
                if (!string.IsNullOrWhiteSpace(strValFromHidden))
                    this.processedCount = Convert.ToInt32(strValFromHidden);
                return this.processedCount;
            }
            private set
            {
                this.processedCount = value;
            }
        }

        private string DatetimeFormat
        {
            get
            {
                return this.dtFormat;
            }
            set
            {
                this.dtFormat = value;
            }
        }

        public string BgImageUrl
        {
            get
            {
                return this.Page.ClientScript.GetWebResourceUrl(this.GetType(), "ATI.Loyalty.WebApp.PBServerControl.Images.LoyaltyProgressBar.progress-green-bg.gif");
            }
            set
            {
                this.imgUrl = value;
            }
        }

        private string CompleteBtnUrl { get; set; }

        private string HiddenFieldId { get; set; }

        [TemplateContainer(typeof(TemplateControl))]
        [PersistenceMode(PersistenceMode.InnerProperty)]
        public ITemplate CustomizableTemplate
        {
            get
            {
                return this.customizableTemplate;
            }
            set
            {
                this.customizableTemplate = value;
            }
        }

        private HtmlGenericControl customizableDiv { get; set; }

        private string CustomTemplateHtml { get; set; }

        protected override HtmlTextWriterTag TagKey
        {
            get
            {
                return HtmlTextWriterTag.Span;
            }
        }

        public event LoyaltyProgressBar.Completed OnCompleted;

        protected override void AddScriptDescriptors(ScriptControlDescriptor descriptor)
        {
            descriptor.AddProperty("Width", (object)this.Width);
            descriptor.AddProperty("Height", (object)this.Height);
            descriptor.AddProperty("ProgressBarGuid", (object)this.ProgressBarGuid);
            descriptor.AddProperty("ClassName", (object)this.ClassName);
            descriptor.AddProperty("DefaultEmptyText", (object)this.DefaultEmptyText);
            descriptor.AddProperty("PercentRate", (object)this.PercentRate);
            descriptor.AddProperty("Interval", (object)this.Interval);
            descriptor.AddProperty("LabelLayout", (object)this.LabelLayout);
            descriptor.AddProperty("ProgressBarWidth", (object)this.ProgressBarWidth);
            descriptor.AddProperty("RequestUrl", (object)this.RequestUrl);
            descriptor.AddProperty("BgImageUrl", (object)this.BgImageUrl);
            descriptor.AddProperty("CompleteEvent", (object)(int)(this.CompleteEvent ? 1 : 0));
            descriptor.AddProperty("CompleteBtnUrl", (object)this.CompleteBtnUrl);
            descriptor.AddProperty("HideProgressBar", (object)(int)(this.HideProgressBar ? 1 : 0));
            descriptor.AddProperty("HiddenFieldId", (object)this.HiddenFieldId);
            descriptor.AddProperty("CustomTemplateHtml", (object)this.CustomTemplateHtml);
            descriptor.AddProperty("ProcessStartTime", (object)this.ProcessStartTime);
            descriptor.AddProperty("ProcessEndTime", (object)this.ProcessEndTime);
            descriptor.AddProperty("TotalCount", (object)this.TotalCount);
            descriptor.AddProperty("ProcessedCount", (object)this.ProcessedCount);
            descriptor.AddProperty("DatetimeFormat", (object)this.DatetimeFormat);
        }

        protected override void AddScriptReferences(IList<ScriptReference> scriptReferenceList)
        {
            ScriptReference scriptReference = new ScriptReference("ATI.Loyalty.WebApp.PBServerControl.LoyaltyProgressBar.LoyaltyProgressBar.js", this.GetType().Assembly.FullName);
            scriptReferenceList.Add(scriptReference);
        }

        protected override void AddCssReferences(IList<string> cssReferenceList)
        {
            cssReferenceList.Add("ATI.Loyalty.WebApp.PBServerControl.Css.LoyaltyProgressBar.LoyaltyProgressBar.css");
        }

        private string getStrValFromHidden(string valueType)
        {
            string str = "";
            if (this.Controls[0] != null && this.Controls[0].GetType() == typeof(HiddenField))
            {
                string[] strArray = ((HiddenField)this.Controls[0]).Value.Split(new string[1]
        {
          "|"
        }, StringSplitOptions.RemoveEmptyEntries);
                if (strArray.Length == 5)
                {
                    switch (valueType)
                    {
                        case "ProgressBarGuid":
                            str = strArray[0];
                            break;
                        case "ProcessStartTime":
                            str = strArray[1];
                            break;
                        case "ProcessEndTime":
                            str = strArray[2];
                            break;
                        case "TotalCount":
                            str = strArray[3];
                            break;
                        case "ProcessedCount":
                            str = strArray[4];
                            break;
                    }
                }
            }
            return str;
        }

        protected override void OnPreRender(EventArgs e)
        {
            this.RegisterCssReferences();
            base.OnPreRender(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!this.ChildControlsCreated)
            {
                Button button = new Button();
                button.ID = this.ID + "CompleteBtn";
                button.Text = "Complete Button";
                button.Style.Add(HtmlTextWriterStyle.Display, "none");
                HiddenField hiddenField = new HiddenField();
                hiddenField.ID = this.ID + "Hidden";
                this.Controls.Add((Control)hiddenField);
                this.Controls.Add((Control)button);
                this.HiddenFieldId = hiddenField.ClientID;
                if (this.customizableTemplate != null)
                {
                    this.customizableDiv = new HtmlGenericControl();
                    this.customizableDiv.TagName = "div";
                    this.customizableDiv.ID = this.ID + "Div";
                    this.customizableDiv.Style[HtmlTextWriterStyle.Display] = "none";
                    this.Controls.Add((Control)this.customizableDiv);
                    this.customizableTemplate.InstantiateIn((Control)this.customizableDiv);
                    this.CustomTemplateHtml = this.customizableDiv.InnerHtml;
                }
                this.CompleteEvent = true;
                button.Click += new EventHandler(this.btn_Click);
                this.CompleteBtnUrl = this.Page.ClientScript.GetPostBackEventReference((Control)button, "");
                this.EnsureChildControls();
            }
            base.OnLoad(e);
        }

        private void btn_Click(object sender, EventArgs e)
        {
            this.ProgressBarGuid = this.getStrValFromHidden("ProgressBarGuid");
            if (this.OnCompleted == null)
                return;
            this.OnCompleted(this, this.controlState.ProgressBarGUID);
        }

        protected override void OnInit(EventArgs e)
        {
            this.Page.RegisterRequiresControlState((Control)this);
            base.OnInit(e);
        }

        protected override object SaveControlState()
        {
            this.controlState = new LoyaltyProgressBar.LoyaltyProgressBarControlState();
            if (!string.IsNullOrEmpty(this.ProgressBarGuid))
                this.controlState.ProgressBarGUID = Guid.Parse(this.ProgressBarGuid);
            return (object)this.controlState;
        }

        protected override void LoadControlState(object savedState)
        {
            if (savedState == null)
                return;
            this.controlState = (LoyaltyProgressBar.LoyaltyProgressBarControlState)savedState;
            this.ProgressBarGuid = this.controlState.ProgressBarGUID.ToString();
        }

        public void StartProgressBar()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("(function(){var fn=function(){");
            stringBuilder.Append(string.Format("$get(\"{0}\").control.OnProgressBarStart();", (object)this.ClientID));
            stringBuilder.Append("Sys.Application.remove_load(fn);};Sys.Application.add_load(fn);})();");
            ScriptManager.RegisterStartupScript((Control)this, this.GetType(), "ProgressBarStart", ((object)stringBuilder).ToString(), true);
        }

        public delegate void Completed(LoyaltyProgressBar LoyaltyProgressBar, Guid progressBarGuid);

        [Serializable]
        private class LoyaltyProgressBarControlState
        {
            public Guid ProgressBarGUID;
        }
    }
}
