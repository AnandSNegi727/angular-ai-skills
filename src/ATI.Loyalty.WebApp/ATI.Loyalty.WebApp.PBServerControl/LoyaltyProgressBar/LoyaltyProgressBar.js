/* <reference name="MicrosoftAjax.js"/> */
/* <reference path="~/Js_Intellisense/jquery-1.9.1-vsdoc.js" /> */


Type.registerNamespace("ATI.Loyalty.WebApp.PBServerControl");

ATI.Loyalty.WebApp.PBServerControl.LoyaltyProgressBar = function(element) {
    ATI.Loyalty.WebApp.PBServerControl.LoyaltyProgressBar.initializeBase(this, [element]);
    this._ProgressBarGuid = null;
    this._ClassName = null;
    this._DefaultEmptyText = "";
    this._Width = 0;
    this._Height = 0;
    this._PercentRate = 0;
    this._Interval = 1000;
    this._LabelLayout = null;
    this._ProgressBarWidth = 0;
    this._RequestUrl = null;
    this._BgImageUrl = null;
    this._CompleteEvent = false;
    this._CompleteBtnUrl = null;
    this._HideProgressBar = true;
    this._HiddenFieldId = null;
    this._CustomTemplateHtml = null;

    this._ProcessStartTime = null;
    this._ProcessEndTime = null;
    this._TotalCount = 0;
    this._ProcessedCount = 0;
    this._DatetimeFormat = null;

    this.intervalID = 0;
    this._waitingForResponse = false;

    this._JsCompleteEvent = null;
};

ATI.Loyalty.WebApp.PBServerControl.LoyaltyProgressBar.prototype = {
    initialize: function () {
        ATI.Loyalty.WebApp.PBServerControl.LoyaltyProgressBar.callBaseMethod(this, 'initialize');
        // Add custom initialization here
        var target = this.get_element();
        this.initProgressBar(target);
    },
    dispose: function () {
        var target = this.get_element();
        $clearHandlers(target);
        //Add custom dispose actions here
        ATI.Loyalty.WebApp.PBServerControl.LoyaltyProgressBar.callBaseMethod(this, 'dispose');
    },
    /*Methods*/
    initProgressBar: function (target) {
        var controlId = this.get_id();
        var innerHtml = new Array();
        innerHtml.push("<div id=\"" + controlId + "UpdatePanelDiv\" class=\"" + this.get_ClassName() + "\" style=\"width:" + (this.get_Width() - 2) + "px;\">");
        innerHtml.push("    <div  id=\"OutDiv\">");
        innerHtml.push("        <div id=\"" + controlId + "ProgressBar\" class=\"w-progress-bar\" style=\"background-image:url(" + this.get_BgImageUrl() + "); margin-bottom:0px; height:" + this.get_Height() + "px;\">");
        innerHtml.push("            <div id=\"" + controlId + "ProgressBarInner\" style=\"z-index: 99;\" class=\"w-progress-text w-hidden\">");
        innerHtml.push("                <div id=\"" + controlId + "ProgressBarText\" style=\"margin-bottom:0px; vertical-align:middle;height:" + this.get_Height() + "px;line-height:" + this.get_Height() + "px;width:" + (this.get_Width() - 2) + "px;\">");
        innerHtml.push("                </div>");
        innerHtml.push("            </div>");
        innerHtml.push("        </div>");
        if (navigator.userAgent.match(/mozilla/i)) {
            innerHtml.push("<br/>        <div id=\"" + controlId + "ProgressText\" class=\"w-progress-text w-progress-text-back\" style=\"position:static!important; text-align: center!important;z-index: 10;\">");
        }
        else {
            innerHtml.push("<br/>        <div id=\"" + controlId + "ProgressText\" class=\"w-progress-text w-progress-text-back\" style=\"position:static!important; text-align: center!important;z-index: 10;\">");
        }
        innerHtml.push("            <div id=\"" + controlId + "ProgressTextInner\" style=\"margin-bottom:0px; vertical-align:middle;height:" + this.get_Height() + "px;line-height:" + this.get_Height() + "px;width:" + (this.get_Width() - 2) + "px;z-index: 100;\">");
        innerHtml.push("            </div>");
        innerHtml.push("        </div>");
        innerHtml.push("    </div>");
        innerHtml.push("</div>");
        $(target).append(innerHtml.join(""));
        if (this.get_CustomTemplateHtml() != undefined && this.get_CustomTemplateHtml() != null) {
            var customTemplateDivHtml = new Array();
            customTemplateDivHtml.push("<div id=\"" + controlId + "CustomTemplateDiv\" style=\"display:none;\">");
            customTemplateDivHtml.push(this.get_CustomTemplateHtml());
            customTemplateDivHtml.push("</div>");
            $(target).append(customTemplateDivHtml.join(""));
            $("#" + controlId + "Div").empty();
        }
        $(target).attr("style", "Position:relative");
        this.Hidden_ProgressBar();
        $("#" + controlId + "ProgressBarText").css("text-align", this.get_LabelLayout());
        $("#" + controlId + "ProgressTextInner").css("text-align", this.get_LabelLayout());
        if (this.get_DefaultEmptyText() != null && this.get_DefaultEmptyText() != "") {
            $("#" + controlId + "ProgressBarText").text(this.get_DefaultEmptyText());
            $("#" + controlId + "ProgressTextInner").text(this.get_DefaultEmptyText());
        }
    },

    _createReadyStateChangeDelegate: function () {
        return Function.createDelegate(this, this._handleCallback);
    },

    replaceAllFun: function (Source, stringToFind, stringToReplace) {
        var temp = Source;

        var index = temp.indexOf(stringToFind);

        while (index != -1) {

            temp = temp.replace(stringToFind, stringToReplace);

            index = temp.indexOf(stringToFind);

        }
        return temp;
    },

    _handleCallback: function (executor) {
        var e = executor.get_xml().documentElement;
        var percent = e.getAttribute('percent');
        var totalCount = e.getAttribute('totalCount');
        var processedCount = e.getAttribute('processedCount');
        var text = e.getAttribute('text');
        var msgInJson = e.getAttribute('msgInJson');
        if (msgInJson != null && msgInJson != undefined && msgInJson != "") {
            var msg_Json = $.parseJSON(msgInJson);
            if (msg_Json != null && msg_Json != undefined && msg_Json != "") {
                var html_temp = this.get_CustomTemplateHtml();
                for (i in msg_Json) {
                    var key = i;
                    var val = msg_Json[i];
                    html_temp = this.replaceAllFun(html_temp, "@" + key, val);
                }
                $("#" + this.get_id() + "CustomTemplateDiv").css("display", "block");
                $("#" + this.get_id() + "CustomTemplateDiv").empty().append(html_temp);
            }
        }
        this.set_TotalCount(totalCount);
        this.set_ProcessedCount(processedCount);
        this.Set_Percentage(percent, text);
        this.set_PercentRate(percent);
        this._waitingForResponse = false;
        if (percent < 100) {
            $("#" + this.get_HiddenFieldId()).val(this._setHiddenFieldValue(this.get_ProgressBarGuid(), this.get_ProcessStartTime(), null, totalCount, processedCount));
            var makeCallbackDelegate = Function.createDelegate(this, this._makeCallback);
            window.setTimeout(makeCallbackDelegate, this.get_Interval());
        }
        else {
            this.set_ProcessEndTime(Date.now());
            $("#" + this.get_HiddenFieldId()).val(this._setHiddenFieldValue(this.get_ProgressBarGuid(), this.get_ProcessStartTime(), this.get_ProcessEndTime(), totalCount, processedCount));
            if (this.get_CompleteEvent()) {
                eval(this.get_CompleteBtnUrl());
            }
            if (this.get_JsCompleteEvent() != null || this.get_JsCompleteEvent() != undefined) {
                eval(this.get_JsCompleteEvent());
            }
        }
    },
    _setHiddenFieldValue: function (guid, startDt, endDt, totalCount, processedCount) {
        var reStr = guid;
        reStr += "|";
        if (startDt != null && startDt != undefined) {
            reStr += startDt.toString(this.get_DatetimeFormat());
        }
        reStr += "|";
        if (endDt != null && endDt != undefined) {
            reStr += endDt.toString(this.get_DatetimeFormat());
        }
        reStr += "|";
        if (totalCount != null && totalCount != undefined) {
            reStr += totalCount;
        }
        reStr += "|";
        if (processedCount != null && processedCount != undefined) {
            reStr += processedCount;
        }
        return reStr;
    },
    _makeCallback: function () {
        if (!this._waitingForResponse) {
            this._waitingForResponse = true;
            var controlInstance = this;
            var handlerMethod = Function.createDelegate(this, this._handleCallback);
            var request = new Sys.Net.WebRequest();
            request.set_url(this.get_RequestUrl() + '?ProcessDateTime=' + this.get_ProcessStartTime().toString(this.get_DatetimeFormat()) + '&DatetimeFormat=' + this.get_DatetimeFormat() + '&ProgressBarGuid=' + this.get_ProgressBarGuid() + '&Percentage=' + this.get_PercentRate() + '&RandomKey=' + Math.floor((Math.random() * 1000000000000000) + 1) + '&ProcessedCount=' + this.get_ProcessedCount() + '&TotalCount=' + this.get_TotalCount());
            request.set_httpVerb('Get');
            request.add_completed(handlerMethod);
            request.invoke();
        }
    },
    OnProgressBarStart: function () {
        this.set_ProcessStartTime(Date.now());
        $("#" + this.get_HiddenFieldId()).val("");
        var controlInstance = this;
        this._waitingForResponse = false;
        this.Show_ProgressBar();
        var makeCallbackDelegate = Function.createDelegate(this, this._makeCallback);
        window.setTimeout(makeCallbackDelegate, this.get_Interval());
    },
    Show_ProgressBar: function () {
        if (this.get_HideProgressBar()) {
            this.set_visible(true);
        }
    },
    Hidden_ProgressBar: function () {
        if (this.get_HideProgressBar()) {
            this.set_visible(false);
        }
    },
    Set_Percentage: function (PercentRate, Text) {
        $("#" + this.get_id() + "ProgressBarText").text(Text);
        $("#" + this.get_id() + "ProgressTextInner").text(Text);
        var tempWidth = (this.get_Width() - 2) * (PercentRate / 100);
        $("#" + this.get_id() + "ProgressBar").width(tempWidth);
        $("#" + this.get_id() + "ProgressBarInner").width(tempWidth > 8 ? tempWidth - 8 : tempWidth);
        if (tempWidth > 0 && $("#" + this.get_id() + "ProgressBarInner").hasClass("w-hidden")) {
            $("#" + this.get_id() + "ProgressBarInner").removeClass("w-hidden");
        }
    },
    /*Fields*/
    get_intervalID: function () {
        return this.intervalID;
    },
    get_waitingForResponse: function () {
        return this._waitingForResponse;
    },
    set_waitingForResponse: function (value) {
        this._waitingForResponse = value;
    },
    /*ProgressBarGuid Property Accessors*/
    get_ProgressBarGuid: function () {
        return this._ProgressBarGuid;
    },
    set_ProgressBarGuid: function (value) {
        if (this._ProgressBarGuid != value) {
            this._ProgressBarGuid = value;
            this.raisePropertyChanged("ProgressBarGuid");
        }
    },
    /*ClassName Property Accessors*/
    get_ClassName: function () {
        return this._ClassName;
    },
    set_ClassName: function (value) {
        if (this._ClassName != value) {
            this._ClassName = value;
            this.raisePropertyChanged("ClassName");
        }
    },
    /*Text Property Accessors*/
    get_DefaultEmptyText: function () {
        return this._DefaultEmptyText;
    },
    set_DefaultEmptyText: function (value) {
        if (this._DefaultEmptyText != value) {
            this._DefaultEmptyText = value;
            this.raisePropertyChanged("DefaultEmptyText");
        }
    },
    /*Width Property Accessors*/
    get_Width: function () {
        return this._Width;
    },
    set_Width: function (value) {
        if (this._Width != value) {
            this._Width = value;
            this.raisePropertyChanged("Width");
        }
    },
    /*Height Property Accessors*/
    get_Height: function () {
        return this._Height;
    },
    set_Height: function (value) {
        if (this._Height != value) {
            this._Height = value;
            this.raisePropertyChanged("Height");
        }
    },
    /*PercentRate Property Accessors*/
    get_PercentRate: function () {
        return this._PercentRate;
    },
    set_PercentRate: function (value) {
        if (this._PercentRate != value) {
            this._PercentRate = value;
            this.raisePropertyChanged("PercentRate");
        }
    },
    /*Interval Property Accessors*/
    get_Interval: function () {
        return this._Interval;
    },
    set_Interval: function (value) {
        if (this._Interval != value) {
            this._Interval = value;
            this.raisePropertyChanged("Interval");
        }
    },
    /*LabelLayout Property Accessors*/
    get_LabelLayout: function () {
        return this._LabelLayout;
    },
    set_LabelLayout: function (value) {
        if (this._LabelLayout != value) {
            this._LabelLayout = value;
            this.raisePropertyChanged("LabelLayout");
        }
    },
    /*ProgressBarWidth*/
    get_ProgressBarWidth: function () {
        return this._ProgressBarWidth;
    },
    set_ProgressBarWidth: function (value) {
        if (this._ProgressBarWidth != value) {
            this._ProgressBarWidth = value;
            this.raisePropertyChanged("ProgressBarWidth");
        }
    },
    /*BgImageUrl*/
    get_BgImageUrl: function () {
        return this._BgImageUrl;
    },
    set_BgImageUrl: function (value) {
        if (this._BgImageUrl != value) {
            this._BgImageUrl = value;
            this.raisePropertyChanged("BgImageUrl");
        }
    },
    /*CompleteEvent*/
    get_CompleteEvent: function () {
        return this._CompleteEvent;
    },
    set_CompleteEvent: function (value) {
        if (this._CompleteEvent != value) {
            this._CompleteEvent = value;
            this.raisePropertyChanged("CompleteEvent");
        }
    },
    /*RequestUrl*/
    get_RequestUrl: function () {
        return this._RequestUrl;
    },
    set_RequestUrl: function (value) {
        if (this._RequestUrl != value) {
            this._RequestUrl = value;
            this.raisePropertyChanged("RequestUrl");
        }
    },
    /*HideProgressBar*/
    get_HideProgressBar: function () {
        return this._HideProgressBar;
    },
    set_HideProgressBar: function (value) {
        if (this._HideProgressBar != value) {
            this._HideProgressBar = value;
            this.raisePropertyChanged("HideProgressBar");
        }
    },
    /*ProcessStartTime*/
    get_ProcessStartTime: function () {
        return this._ProcessStartTime;
    },
    set_ProcessStartTime: function (value) {
        if (this._ProcessStartTime != value) {
            this._ProcessStartTime = value;
            this.raisePropertyChanged("ProcessStartTime");
        }
    },
    /*ProcessEndTime*/
    get_ProcessEndTime: function () {
        return this._ProcessEndTime;
    },
    set_ProcessEndTime: function (value) {
        if (this._ProcessEndTime != value) {
            this._ProcessEndTime = value;
            this.raisePropertyChanged("ProcessEndTime");
        }
    },
    /*TotalCount*/
    get_TotalCount: function () {
        return this._TotalCount;
    },
    set_TotalCount: function (value) {
        if (this._TotalCount != value) {
            this._TotalCount = value;
            this.raisePropertyChanged("TotalCount");
        }
    },
    /*ProcessedCount*/
    get_ProcessedCount: function () {
        return this._ProcessedCount;
    },
    set_ProcessedCount: function (value) {
        if (this._ProcessedCount != value) {
            this._ProcessedCount = value;
            this.raisePropertyChanged("ProcessedCount");
        }
    },
    /*DatetimeFormat*/
    get_DatetimeFormat: function () {
        return this._DatetimeFormat;
    },
    set_DatetimeFormat: function (value) {
        if (this._DatetimeFormat != value) {
            this._DatetimeFormat = value;
            this.raisePropertyChanged("DatetimeFormat");
        }
    },
    /*CompleteBtnUrl*/
    get_CompleteBtnUrl: function () {
        return this._CompleteBtnUrl;
    },
    set_CompleteBtnUrl: function (value) {
        if (this._CompleteBtnUrl != value) {
            this._CompleteBtnUrl = value;
            this.raisePropertyChanged("CompleteBtnUrl");
        }
    },
    /*HiddenFieldId*/
    get_HiddenFieldId: function () {
        return this._HiddenFieldId;
    },
    set_HiddenFieldId: function (value) {
        if (this._HiddenFieldId != value) {
            this._HiddenFieldId = value;
            this.raisePropertyChanged("HiddenFieldId");
        }
    },
    /*CustomTemplateHtml*/
    get_CustomTemplateHtml: function () {
        return this._CustomTemplateHtml;
    },
    set_CustomTemplateHtml: function (value) {
        if (this._CustomTemplateHtml != value) {
            this._CustomTemplateHtml = value;
            this.raisePropertyChanged("CustomTemplateHtml");
        }
    },
    /*JsCompleteEvent*/
    get_JsCompleteEvent: function () {
        return this._JsCompleteEvent;
    },
    set_JsCompleteEvent: function (value) {
        if (this._JsCompleteEvent != value) {
            this._JsCompleteEvent = value;
        }
    }
}
ATI.Loyalty.WebApp.PBServerControl.LoyaltyProgressBar.registerClass('ATI.Loyalty.WebApp.PBServerControl.LoyaltyProgressBar', Sys.UI.Control);

if (typeof (Sys) !== 'undefined') Sys.Application.notifyScriptLoaded();