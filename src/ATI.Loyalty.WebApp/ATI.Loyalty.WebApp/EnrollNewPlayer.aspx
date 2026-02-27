<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" MaintainScrollPositionOnPostback="true" AutoEventWireup="true" CodeBehind="EnrollNewPlayer.aspx.cs" Inherits="ATI.Loyalty.WebApp.EnrollNewPlayer" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/Player Enrollment/ucGlobalPreference.ascx" TagPrefix="uc1" TagName="ucGlobalPreference" %>
<%@ Register Src="~/Player Enrollment/ucPlayerAddress.ascx" TagPrefix="uc1" TagName="ucPlayerAddress" %>
<%@ Register Src="~/Player Enrollment/ucPlayerEmail.ascx" TagPrefix="uc1" TagName="ucPlayerEmail" %>
<%@ Register Src="~/Player Enrollment/ucPlayerIdentification.ascx" TagPrefix="uc1"
    TagName="ucPlayerIdentification" %>
<%@ Register Src="~/Player Enrollment/ucPlayerIdentity.ascx" TagPrefix="uc1" TagName="ucPlayerIdentity" %>
<%@ Register Src="~/Player Enrollment/ucPlayerPin.ascx" TagPrefix="uc1" TagName="ucPlayerPin" %>
<%@ Register Src="~/Player Enrollment/ucPlayerSMS.ascx" TagPrefix="uc1" TagName="ucPlayerSMS" %>
<%@ Register Src="~/Player Enrollment/ucPlayerSocial.ascx" TagPrefix="uc1" TagName="ucPlayerSocial" %>
<%@ Register Src="~/Player Enrollment/ucPlayerTelephone.ascx" TagPrefix="uc1" TagName="ucPlayerTelephone" %>
<%@ Register Src="~/Player Enrollment/ucDuplicateAccount_Popup.ascx" TagPrefix="uc1"
    TagName="ucDuplicateAccount_Popup" %>
<%@ Register Src="~/Player Enrollment/ucPatronAccount.ascx" TagPrefix="uc1" TagName="ucPatronAccount" %>

<%@ Register Src="~/UserControls/uc_ContactVerificationPopup.ascx" TagPrefix="uc1" TagName="uc_ContactVerificationPopup" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>

<asp:Content ID="contentHead" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/enroll-new-player.css" rel="stylesheet" />
    
   <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
<!-- jQuery -->
<script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
<script type="text/javascript"  src="Themes/plugins/jquery/jquery.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            var xPos, yPos, needScroll;
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_beginRequest(BeginRequestHandler);
            prm.add_pageLoaded(EndRequestHandler)
            maskSSNNo();
            function BeginRequestHandler(sender, args) {
                xPos = 0;
                yPos = window.pageYOffset || document.documentElement.scrollTop;
                removeTokeWorksCardSwipe();
            }
            function EndRequestHandler(sender, args) {
                window.setTimeout("window.scrollTo(" + xPos + "," + yPos + ")", 100);

                $("script[data-tag='EnrollmentScript']:not([data-run])").each(
                    function () {
                        eval.apply(window, [$(this).text()]);
                        $(this).attr('data-run', '1');
                    });

                if ($('#hdnImagease64').val() != '' && $('#hdnImagease64').val() != '0xFF') {
                    document.getElementById('<%=playerImage.ClientID%>').setAttribute('src', 'data:image/jpeg;base64,' + $('#hdnImagease64').val() + '');
                    document.getElementById('<%=imgCard.ClientID%>').setAttribute('src', 'data:image/jpeg;base64,' + $('#hdnImagease64').val() + '');
                }

            }
        });

        var disableCalendar = '<%=DisableClendar%>';
        function padZero(UID) {
            UID = UID + '';
            return UID.length >= 9 ? UID : new Array(9 - UID.length + 1).join('0') + UID;
        }

        function printcardEnroll(printQty) {
            ATILoyaltyAssistInie("ATI.Loyalty.Assist:PRN[" + document.getElementById('<%= hidkey.ClientID%>').value + "] [" + document.getElementById('<%= hidplayer.ClientID%>').value + "] [] [" + printQty + "] [" + document.getElementById('<%= hdnUserName.ClientID%>').value + "]");
            setTimeout(function () { window.location.replace("PlayerDashBoard.aspx?UPlayerId=" + padZero(document.getElementById('<%= hidplayer.ClientID%>').value) + '&PlayerId=' + document.getElementById('<%= hdnPlayer.ClientID%>').value); }, 5000);
        }

        function maskSSNNo() {
            var element = document.getElementById('<%= txtSSN.ClientID %>');
            if (element != null) {
                element.type = 'password';
                $('#open').click(function () {
                    //Change the attribute to text
                    $('#open').hide();
                    $('#close').show();
                    element.type = 'text';
                });
                $('#close').click(function () {
                    //Change the attribute to password
                    $('#close').hide();
                    $('#open').show();
                    element.type = 'password';
                });
            }
        }

        //We have same method inside Utility.js file, but that was not working for this page so added same code here 
        function ATILoyaltyAssistInie(url) {
            var myWindow, success = false;
            myWindow = window.open('', '', 'width=550,height=200');
            myWindow.document.write("<iframe width=10 height=10 style='visibility:hidden;display:none' src='" + url + "'></iframe>");
            setTimeout(function () {
                try {
                    myWindow.location.href;
                    success = true;
                    myWindow.close();
                } catch (ex) {
                    myWindow.close();
                    alert("Protocol is not defined to launch required application.");
                }
            }, 5000);
        }

        function displayNoneCalendar(controlID) {
            if (controlID == "ucAddress") {
                disNoneCalIdentification();
                disNoneCalIdentity();
            }
            else if (controlID == "ucPlayerIdentification") {
                disNoneCalIdentity();
                disNoneCalAddress();
            }

            else if (controlID == "ucPlayerIdentity") {
                disNoneCalAddress();
                disNoneCalIdentification();
            }
        }

        function DisableEnrollButtons() {
            document.getElementById('<%= btnEnrollOnly.ClientID%>').style.display = 'none';
            document.getElementById('<%= btnEnrollPrint.ClientID%>').style.display = 'none';
        }

        function EnableScanButtons() {
            if (document.getElementById("btnClearRescan") != null) {
                document.getElementById("btnClearRescan").disabled = false;
                $("#btnClearRescan").removeClass('hidePrint');
            }
        }

        function DisableScanButtons() {
            document.getElementById("btnClearRescan").disabled = true;
            document.getElementById("btnCaptureImage").disabled = true;
            document.getElementById("imgCard").disabled = true;
            $("#btnClearRescan").addClass('hidePrint');
        }

        function OnBlur(Ctrl, defaultText) {
            if (document.getElementById(Ctrl).value == "") {
                document.getElementById(Ctrl).value = defaultText;
                document.getElementById(Ctrl).type = "text";
            }
            else {
                if (document.getElementById(Ctrl).value.length == 3 || document.getElementById(Ctrl).value.length == 6) {
                    document.getElementById(Ctrl).value = document.getElementById(Ctrl).value + "-";
                }
            }
        }

        function OnMouseUp(Ctrl, defaultText) {
            if (document.getElementById(Ctrl).value == defaultText) {
                document.getElementById(Ctrl).value = "";
                document.getElementById(Ctrl).type = "password";
            } else {
                if (document.getElementById(Ctrl).value.length == 3 || document.getElementById(Ctrl).value.length == 6) {
                    document.getElementById(Ctrl).value = document.getElementById(Ctrl).value + "-";
                }
            }
        }
        function OnChange(Ctrl, evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if ((!evt.shiftKey && charCode >= 48 && charCode <= 57) || (charCode >= 96 && charCode <= 105) || charCode == 8 || charCode == 9 || charCode == 46 || (!evt.shiftKey && charCode == 189) || charCode == 109
                || (evt.ctrlKey && charCode == 65) || (evt.shiftKey && charCode==36)) {
                if (charCode == 8 || (!evt.shiftKey && charCode == 189) || charCode == 109 || charCode == 46 || charCode == 9) { return true; }
                else if (document.getElementById(Ctrl).value.length == 3 || document.getElementById(Ctrl).value.length == 6) {
                    document.getElementById(Ctrl).value = document.getElementById(Ctrl).value + "-";                    
                }
                else {
                    return true;
                }
            }
            else {
                return false;
            }
        }
        function SetScrollerPosition() {
            if (document.getElementById('<%= XPos.ClientID%>').value != "" && document.getElementById('<%= YPos.ClientID%>').value != "0") {
                var x = document.getElementById('<%= XPos.ClientID%>').value;
                var y = document.getElementById('<%= YPos.ClientID%>').value;
                setTimeout($("html").scrollTop(y), 0);
            }
            document.getElementById('<%= XPos.ClientID%>').value = "0";
            document.getElementById('<%= YPos.ClientID%>').value = "0";
        }

        function GetScollerPosition() {
            var scrollX, scrollY;
            if (document.all) {
                if (!document.documentElement.scrollLeft)
                    scrollX = document.body.scrollLeft;
                else
                    scrollX = document.documentElement.scrollLeft;
                if (!document.documentElement.scrollTop)
                    scrollY = document.body.scrollTop;
                else
                    scrollY = document.documentElement.scrollTop;
            }
            else {
                scrollX = window.pageXOffset;
                scrollY = window.pageYOffset;
            }
            document.getElementById('<%= XPos.ClientID%>').value = scrollX;
            document.getElementById('<%=YPos.ClientID%>').value = scrollY;
        }

        function ShowProgress(id) {
            //var spinner = document.getElementById(id);
            //spinner.style.display = "block";
        }
        function callDuplicateCheck(sender) {
            var currentElement = document.getElementById('<%=hdnCurrentElement.ClientID%>');
            currentElement.value = sender.id;
        }

        var firstname = '';
        var lastname = '';
        var dateOfBirth = '';
        var gender = '-1';
        var city = '';
        var state = '-1';
        function onTextChange(sender) {
            var checkDuplicate = true;
            var isFirstnameEnabled = document.getElementById('<%=duplicateFirstName.ClientID%>') != null ? document.getElementById('<%=duplicateFirstName.ClientID%>').value : 'False';
            var isLastnameEnabled = document.getElementById('<%=duplicateLastName.ClientID%>') != null ? document.getElementById('<%=duplicateLastName.ClientID%>').value : 'False';
            var isDobEnabled = document.getElementById('<%=duplicateDateOfBirth.ClientID%>') != null ? document.getElementById('<%=duplicateDateOfBirth.ClientID%>').value : 'False';
            var isGenderEnabled = document.getElementById('<%=duplicateGender.ClientID%>') != null ? document.getElementById('<%=duplicateGender.ClientID%>').value : 'False';
            var isCityEnabled = document.getElementById('<%=duplicateCity.ClientID%>') != null ? document.getElementById('<%=duplicateCity.ClientID%>').value : 'False';
            var isStateEnabled = document.getElementById('<%=duplicateState.ClientID%>') != null ? document.getElementById('<%=duplicateState.ClientID%>').value : 'False';

            if (sender.id.indexOf('_ucPlayerIdentity_txtFirstName') >= 0) {
                firstname = $.trim($('#' + sender.id).val());
            }



            if (sender.id.indexOf('_ucPlayerIdentity_txtLastName') >= 0) {
                lastname = $.trim($('#' + sender.id).val());
            }



            if (sender.id.indexOf('_ucPlayerIdentity_txtBirthDate') >= 0) {
                dateOfBirth = $.trim($('#' + sender.id).val());
            }



            if (sender.id.indexOf('_ucPlayerIdentity_ddlGender') >= 0) {
                gender = $.trim($('#' + sender.id).val());
            }



            var isperferredChecked = false;
            if (sender.id.indexOf('_txtCity') > 0) {
                isperferredChecked = $('#' + sender.id.replace('_txtCity', '_rbtPerferred'))[0].checked;
                if (isperferredChecked) {
                    city = $.trim($('#' + sender.id).val());
                }
                else {
                    city = '';
                }
            }

<%--if (sender.id != null && sender.id == '') {
if('#' + sender.firstChild.id[0].checked)
{
city = $('#' + sender.firstChild.id.replace('_rbtPerferred','_txtCity'))[0].value;
state = $('#' + sender.firstChild.id.replace('_rbtPerferred','_ddlState'))[0].value;
}
}--%>



            if (sender.id.indexOf('_ddlState') > 0) {
                isperferredChecked = $('#' + sender.id.replace('_ddlState', '_rbtPerferred'))[0].checked;
                if (isperferredChecked) {
                    state = $.trim($('#' + sender.id).val());
                }
                else {
                    state = '-1';
                }
            }



            if (isFirstnameEnabled == 'True' && firstname == ''
                || isLastnameEnabled == 'True' && lastname == ''
                || isDobEnabled == 'True' && dateOfBirth == ''
                || isGenderEnabled == 'True' && gender == '-1'
                || isCityEnabled == 'True' && city == ''
                || isStateEnabled == 'True' && state == '-1') {
                checkDuplicate = false;
            }



            if (checkDuplicate) {
                $('#hdnLinkButton')[0].click();
            }
        }

        function hideCaptureImageBtn() {
            document.getElementById('btnCaptureImage').style.display = "none";
        }


        function validateCardCount() {
            var maxCardValue = document.getElementById("<%= hdnMaxCardCount.ClientID %>").value;
            var printCardValue = document.getElementById("<%= txtNumberOfCard.ClientID %>").value;
            var lblError = document.getElementById("<%= lblMaxCardPrintException.ClientID %>");
            if (printCardValue == "" || parseInt(printCardValue) == 0) {
                lblError.innerHTML = "<%= Localize("BLANKANDZERO_VALIDATION")%>";
                document.getElementById("<%= btnNUmberOfCard.ClientID %>").disabled = true;
            }
            else if (parseInt(maxCardValue) > 0 && printCardValue != "" && parseInt(printCardValue) > parseInt(maxCardValue)) {
                lblError.innerHTML = "<%= Localize("MAXCARDVALIDATION") %> " + maxCardValue;
                lblError.style.color = "red";
                document.getElementById("<%= btnNUmberOfCard.ClientID %>").disabled = true;
            }
            else {
                lblError.innerHTML = "";
                document.getElementById("<%= btnNUmberOfCard.ClientID %>").disabled = false;
            }
        }


        function resetPrefferdId(controlID,prefferedradioButtonId) {
            var prefferedId = document.querySelector('#hdnSelectedPrefferedTypeId').value;
            var elementId = document.querySelector(`[selected='selected'][value='${prefferedId}']`).parentElement.id;
            var radioButtonId = elementId.replace(controlID, prefferedradioButtonId);
            var radioButton = document.getElementById(radioButtonId);
            radioButton.checked = true;
        }

    </script>
</asp:Content>
<asp:Content ID="contentBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="0" runat="server" AssociatedUpdatePanelID="upEnrollPatron">
        <ProgressTemplate>
            <div class="card" style="left: 50%; text-align: center; position: fixed; z-index: 1; top: 50%; box-shadow: 0 4px 8px 0 rgba(0,0,0,0.2); transition: 0.3s; border-radius: 5px;">
                <div class="spinner-border text-info"></div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel runat="server" ID="upEnrollPatron">
        <ContentTemplate>
            <asp:HiddenField ID="XPos" Value="0" runat="server" />
            <asp:HiddenField ID="YPos" Value="0" runat="server" />
            <asp:HiddenField runat="server" ID="hdnCurrentElement" />
            <asp:HiddenField ID="hdnPanelEdit" Value="" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hdnUserName" Value="" runat="server"></asp:HiddenField>            
            

            <asp:HiddenField ID="duplicateFirstName" ClientIDMode="Static" Value="" runat="server" />
            <asp:HiddenField ID="duplicateLastName" ClientIDMode="Static" Value="" runat="server" />
            <asp:HiddenField ID="duplicateDateOfBirth" ClientIDMode="Static" Value="" runat="server" />
            <asp:HiddenField ID="duplicateGender" ClientIDMode="Static" Value="" runat="server" />
            <asp:HiddenField ID="duplicateCity" ClientIDMode="Static" Value="" runat="server" />
            <asp:HiddenField ID="duplicateState" ClientIDMode="Static" Value="" runat="server" />
            <asp:HiddenField ID="rescanButtonClicked" ClientIDMode="Static" Value="" runat="server" />
            <asp:HiddenField ID="hdnIsDuplicateChecked" ClientIDMode="Static" Value="" runat="server" />
            <asp:HiddenField ID="hdnImagease64" ClientIDMode="Static" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="ServiceURL" Value="" runat="server" />
            <asp:HiddenField ID="hdnCardScanRescan" Value="" runat="server" />
            <asp:HiddenField ID="hdnCardImageCapture" Value="" runat="server" />       
            <asp:HiddenField ID="hdnSelectedPrefferedTypeId" ClientIDMode="Static" Value="" runat="server" />
            <asp:LinkButton ID="hdnLinkButton" runat="server" ClientIDMode="Static" OnClick="hdnLinkButton_Click" Style="display: none;"></asp:LinkButton>
            <asp:HiddenField ID="dupidentificationNumber" ClientIDMode="Static" Value="" runat="server" />
            <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

            <div class="row" id="dvScroll">
                <div class="col-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title" id="headerTitle" runat="server">Enroll New Player</h3>
                            <div class="row form-group">
                                <div class="col text-center"><asp:Label ID="lblMsgIdentity" runat="server" Text="" Visible="false" CssClass="CrLtMsg"></asp:Label></div>
                                <div class="card-tools">
                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                        <i class="fas fa-expand"></i>
                                    </button>
                                </div>
                            </div>
                        </div>



                        <div class="card-body">
                            <%--<div class="row p-1 justify-content-center">
                                <div class="col-1 align-self-center">
                                    <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                                        <span class="sr-only"></span>
                                    </div>
                                </div>
                            </div>--%>

                            <div id="section">
                                <%--Enrollment Type Section--%>
                                <asp:Panel runat="server" ID="pnlEnrolType" CssClass="clear">
                                    <div class="form-group row">
                                        <div class="col-4 col-md-4">
                                            <label class="col-form-label">Enrollment Type</label>
                                            <asp:DropDownList runat="server" ID="ddlEnrolType" CssClass="form-control form-control-sm searchable" onchange="EnrollmentChange(this);" />
                                            <asp:Panel ID="pnlIDScan" runat="server" CssClass="GoRight">
                                                <input id="btnClearRescan" type="button" value="Scan / Rescan" onclick="ReScanId()"
                                                    class="btn btn-sm btn-info" />
                                                <input id="btnCaptureImage" type="button" value="Capture ID Image" onclick="ScanImage('CaptureButtonClick')"
                                                    class="btn btn-sm btn-info" />
                                            </asp:Panel>
                                        </div>
                                        <div class="col- col-md-4">
                                            <asp:Panel runat="server" ID="EnrollmentPropertyPanel" CssClass="clear">
                                                <label class="col-form-label">Enrollment Property</label>
                                                <asp:DropDownList ID="ddlEnrollmentProperty" CssClass="form-control form-control-sm searchable" runat="server" AutoPostBack="true" OnSelectedIndexChanged="EnrollmentPropertyDropDown_SelectedIndexChanged" />
                                                <asp:Label ID="reqEnrollmentProperty" Text="Required" runat="server" Visible="false" CssClass="error" />
                                            </asp:Panel>
                                        </div>

                                        <div class="col-4 col-md-4 text-center">
                                            <asp:Panel runat="server" ID="Panel5" CssClass="clear">
                                                <asp:ImageButton ID="imgCard" ToolTip="Please click to preview the image" ImageUrl="~/Images/NoImageFound.png" OnClientClick="PreviewImagePopUp('Preview Image'); return false;" runat="server" Style="height: 80px; width: 150px; border-width: 0px;" />
                                            </asp:Panel>
                                        </div>

                                    </div>
                                </asp:Panel>
                                <asp:Panel runat="server" ID="pnlSubSection">

                                    <%--Player Identity Section--%>
                                    <asp:Panel runat="server" ID="pnlPlayerIdentity" CssClass="clear">
                                        <div class="card">
                                            <div class="card-header">
                                                <h5 class="card-title m-0">Player Identity</h5>
                                            </div>
                                            <div class="card-body">
                                                <div class="clear GoLeft">
                                                    <uc1:ucPlayerIdentity runat="server" ID="ucPlayerIdentity" />
                                                </div>
                                            </div>
                                        </div>

                                    </asp:Panel>

                                    <%--Identification Section--%>
                                    <asp:Panel runat="server" ID="pnlIdentification" CssClass="clear" Style="padding-top: 10px">
                                        <div class="card">
                                            <div class="card-body">
                                                <asp:Panel runat="server" CssClass="clear" ID="pnlSSN">
                                                    <div class="form-group row">
                                                        <asp:Label runat="server" ID="lblSSN" CssClass="col-sm-3 col-form-label" Text="Social Security #" />
                                                        <div class="col-sm-9">
                                                            <div class="row">
                                                                <div class="col-6">
                                                                    <asp:TextBox oncontextmenu="return false;" runat="server" ID="txtSSN" Text="XXX-XX-XXXX" onkeydown="return OnChange(this.id, event);"                                                                          
                                                                    onmouseup="OnMouseUp(this.id,'XXX-XX-XXXX');" onblur="OnBlur(this.id,'XXX-XX-XXXX');" 
                                                                        MaxLength="11" CssClass="W250 form-control form-control-sm"/>
                                                                    <span id ="spanOpenIcon" runat="server">
                                                                        <i id="open" class="fa fa-eye" style="margin-top: -23px;margin-left:-23px;cursor:pointer" title="show" onclick="maskSSNNo()"></i>
                                                                        <i id="close" class="fa fa-eye-slash" style="margin-top: -23px;margin-left:-23px; display:none; cursor:pointer" title="hide" onclick="maskSSNNo()"></i>
                                                                    </span>
                                                                    <br />
                                                                    <asp:CheckBox AutoPostBack="True" runat="server" ID="chkNonUsCitizen" Text="Non-US Citizen" OnCheckedChanged="chkNonUsCitizen_CheckedChanged" onchange="ShowProgress('page-spinner');" />
                                                                </div>
                                                                <div class="col-6">
                                                                    <asp:Label runat="server" ID="lblSSNRequired" Text="Required" CssClass="error"></asp:Label>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>

                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnIdentification" runat="server" CssClass="btn btn-sm btn-info" Text="+ Identification" OnClick="btnAdd_Click" />
                                            </div>
                                        </div>

                                    </asp:Panel>

                                    <%--Address Section--%>
                                    <div class="card" id="pnlAddressCard" runat="server">
                                        <div class="card-body">
                                            <asp:Panel runat="server" ID="pnlAddress" CssClass="clear divAddress">
                                            </asp:Panel>
                                        </div>
                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnAddress" runat="server" Text="+ Address" CssClass="btn btn-sm btn-info"
                                                OnClick="btnAdd_Click" />
                                        </div>
                                    </div>

                                    <%--Telephone Section--%>
                                    <div class="card" id="pnlTelephoneCard" runat="server">
                                        <div class="card-body">
                                            <asp:Panel runat="server" ID="pnlTelephone" CssClass="clear divTelephone">
                                                
                                            </asp:Panel>
                                        </div>
                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnTelephone" runat="server" CssClass="btn btn-sm btn-info" Text="+ Telephone" OnClick="btnAdd_Click" />
                                        </div>
                                    </div>

                                    <%--Email Address Section--%>
                                    <div class="card" id="pnlEmailCard" runat="server">
                                        <div class="card-body">
                                            <asp:Panel runat="server" ID="pnlEmail" CssClass="clear divEmail">
                                            </asp:Panel>
                                        </div>
                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnEmail" runat="server" Text="+ Email" CssClass="btn btn-sm btn-info" OnClick="btnAdd_Click" />
                                        </div>
                                    </div>

                                    <%--Social Network Section--%>
                                    <div class="card" id="pnlSocialCard" runat="server">
                                        <div class="card-body">
                                            <asp:Panel runat="server" ID="pnlSocial" CssClass="clear divSocial">
                                            </asp:Panel>
                                        </div>
                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnSocial" runat="server" CssClass="btn btn-sm btn-info"
                                                Text="+ Social Network" OnClick="btnAdd_Click" />
                                        </div>
                                    </div>

                                    <%--SMS Section--%>
                                    <div class="card" id="pnlSMSCard" runat="server">
                                        <div class="card-body">
                                            <asp:Panel runat="server" ID="pnlSMS" CssClass="clear divSMS">
                                            </asp:Panel>
                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnSMS" runat="server" CssClass="btn btn-sm btn-info" Text="+ SMS" OnClick="btnAdd_Click" />
                                        </div>
                                    </div>

                                    <%--PIN Section--%>
                                    <div class="card" runat="server" id="divPin">
                                        <div class="card-header">
                                            <h3 class="card-title">PIN</h3>
                                        </div>
                                        <div class="card-body">
                                            <asp:Panel runat="server" ID="pnlPIN" CssClass="clear">
                                                <uc1:ucPlayerPin runat="server" ID="ucPlayerPin" />
                                            </asp:Panel>
                                        </div>
                                    </div>

                                    <%--Global Contact Prefrence Section--%>
                                    <div class="card" id="pnlGlobalPreferenceCard" runat="server">
                                        <div class="card-header">
                                            <h3 class="card-title">Global Contact Preference</h3>
                                        </div>
                                        <div class="card-body">
                                            <asp:Panel runat="server" ID="pnlGlobalPreference" CssClass="clear">
                                                <uc1:ucGlobalPreference runat="server" ID="ucGlobalPreference" />
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>
                        </div>

                        <div id="dvPnlSubSection" runat="server" class="card-footer" visible="false">
                            <div class="text-right">                            
                                <asp:Button runat="server" ID="btnCancel" Text="Cancel" CssClass="btn btn-sm btn-secondary"
                                    OnClick="btnCancel_Click" />
                                <asp:Button runat="server" ID="btnEnrollPrint" onFocus="callDuplicateCheck(this);" Text="Enroll and Print" CssClass="btn btn-sm btn-info"
                                    OnClick="btnEnrollPrint_Click" OnClientClick="DisableEnrollButtons();" />
                                <asp:Button runat="server" ID="btnEnrollOnly" onFocus="callDuplicateCheck(this);" Text="Enroll Only" CssClass="btn btn-sm btn-info"
                                    OnClick="btnEnrollOnly_Click" OnClientClick="DisableEnrollButtons();" />
                            </div>
                        </div>

                    </div>
                </div>
            </div>

            <div class="clear" style="padding-top: 10px;">
            </div>

            <div class="ig-dialog openpopup" id="PopUpDiv" runat="server" style="overflow: auto;">
                <ig:WebDialogWindow ID="wdwNotification" runat="server" Modal="True" Width="750px" Moveable="true"
                    WindowState="Hidden" InitialLocation="Centered" CssClass="customHeight" Style="position: fixed !important;">
                    <ContentPane>
                        <Template>
                            <asp:Panel ID="pnlDuplicate" runat="server">
                                <uc1:ucDuplicateAccount_Popup runat="server" ID="ucDuplicateAccount" />
                            </asp:Panel>
                            <asp:Panel ID="pnlViewPatron" runat="server">
                                <uc1:ucPatronAccount runat="server" ID="ucPatronAccount" />
                            </asp:Panel>
                            <asp:Panel ID="pnlCancelNotify" CssClass="row" runat="server">
                                <div class="col-12 col-md-12 form-group mt-3 text-center">
                                    <asp:Label runat="server" ID="lblNotifyMessage" CssClass="clear" Width="350"></asp:Label>
                                </div>
                                <div class="col-12 col-md-12 form-group text-center">
                                    <asp:Label runat="server" ID="lblMissingMessage" CssClass="clear" Width="350"></asp:Label>
                                </div>
                                <div class="form-group" style="height: 180px; overflow: auto;">
                                    <div class="clear" style="text-align: left; margin-left: 50px;">
                                        <asp:DataList runat="server" RepeatColumns="3" RepeatLayout="Table" ID="dlMessingField">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMissingField" CssClass="clear" Width="150" ForeColor="Red"
                                                    Text='<%# string.Format("-{0}", Container.DataItem.ToString()) %>' Style="margin-top: 5px;"></asp:Label>
                                            </ItemTemplate>
                                        </asp:DataList>
                                    </div>
                                </div>
                                <div class="col-12 col-md-12 text-center" style="margin-top: -40px;">
                                    <asp:Button runat="server" ID="btnOk" CssClass="btn btn-sm btn-info"
                                        Text="OK" OnClientClick="return HideDialog();" OnClick="btnOk_Click" />
                                    <asp:Button runat="server" ID="btnYes" CssClass="btn btn-sm btn-info"
                                        Text="Yes" OnClick="btnYes_Click" />
                                    <asp:Button runat="server" ID="btnNo" CssClass="btn btn-sm btn-secondary"
                                        Text="No" OnClick="btnNo_Click" />
                                </div>
                            </asp:Panel>
                        </Template>
                    </ContentPane>
                    <Header CaptionText="Notification" Height="30px">
                    </Header>
                    <AutoPostBackFlags WindowStateChange="On" />
                </ig:WebDialogWindow>
                <asp:HiddenField runat="server" ID="hdnPlayer" />
                <asp:HiddenField runat="server" ID="hdnOpenWindow" />
                <asp:HiddenField runat="server" ID="hdnAction" />
                <asp:HiddenField runat="server" ID="hdnDeleteClick" Value="false" />
                <asp:HiddenField runat="server" ID="hdnSSNId" />
                <asp:HiddenField runat="server" ID="hdnSelectedIndex" />
                <asp:HiddenField runat="server" ID="hdnIdentiyFirstNameId" />
                <asp:HiddenField runat="server" ID="hdnExpiryDateControl" />
                <asp:HiddenField runat="server" ID="hidkey" />
                <asp:HiddenField runat="server" ID="hidplayer" />
                <asp:HiddenField runat="server" ID="hidScanDataKey" />
                <asp:Button runat="server" CssClass="displayNone" ID="btnDelete" OnClick="btnDelete_Click"/>
            </div>

            <div class="ig-dialog openpopup" id="PopUpEnrollDiv" runat="server" style="overflow: auto;">
                <ig:WebDialogWindow ID="wdwNotificationEnroll" runat="server" Modal="True" Width="600px" Moveable="false"
                    WindowState="Hidden" InitialLocation="Centered" CssClass="customHeight" Style="position: fixed !important;">
                    <ContentPane>
                        <Template>
                            <asp:Panel ID="Panel3" runat="server">
                                <div class="clear" style="text-align: center; margin-top: 80px;">
                                    <asp:Label runat="server" ID="Label3" CssClass="clear" Width="450" ForeColor="Red" Style="font-family: Arial"></asp:Label>
                                </div>
                                <div style="height: 185px; padding-left: 78px; padding-top: 50px;">
                                    <div class="clear" style="height: 110px; width: 430px; border: 1px solid black; overflow: auto; background-color: #fff; text-align: justify">
                                        <asp:Label ID="lblEnrollMessage" runat="server" Style="padding: 10px; display: block; font-family: Arial;"></asp:Label>
                                    </div>
                                </div>
                                <asp:Button runat="server" ID="btnOKEnroll" CssClass="GoRight btn large-btn" Style="margin-right: 10px;"
                                    Text="OK" OnClientClick="return HideDialogEnroll();" OnClick="btnOKSypder_Click" />
                            </asp:Panel>
                        </Template>
                    </ContentPane>
                    <Header CaptionText="Notification">
                    </Header>
                    <AutoPostBackFlags WindowStateChange="On" />
                </ig:WebDialogWindow>
            </div>

            <div class="ig-dialog openpopup" id="divScanData" runat="server" style="overflow: auto;">
                <ig:WebDialogWindow ID="dialogScanData" runat="server" ClientIDMode="Static" Modal="True" Width="600px" Moveable="false"
                    WindowState="Hidden" InitialLocation="Centered" CssClass="customHeight scanPopup">
                    <ClientEvents WindowStateChanging="OnScanWindowStateChanging" />
                    <Header CaptionAlignment="Left" CaptionText="NOTIFICATION" Height="30px">
                    </Header>
                    <ContentPane>
                        <Template>
                            <asp:Panel ID="PanelScan" runat="server" ClientIDMode="Static" Style="background-color: #fff;">
                                <div style="margin-top: 100px; height: 230px;">
                                    <div class="clear" style="text-align: center">
                                        <asp:Label ID="Label1" runat="server" CssClass="clear" Style="font-weight: bold"
                                            Text="Please wait while we scan your Identification..."></asp:Label><br />
                                        <br />
                                        <br />
                                    </div>
                                </div>
                                <div style="padding-bottom: 20px; padding-left: 10px;">
                                    <input type="button" id="CancelButton" class="btn btn-sm btn-secondary"
                                        value="Cancel" onclick="HideScanDataPopup();" />
                                </div>
                            </asp:Panel>
                        </Template>
                    </ContentPane>
                </ig:WebDialogWindow>
            </div>

            <div class="ig-dialog openpopup" id="divAuthorization" runat="server" style="overflow: auto;">
                <ig:WebDialogWindow ID="wdwAuthorization" runat="server" Modal="True" Width="480px" Moveable="false"
                    WindowState="Hidden" InitialLocation="Centered" CssClass="customHeight" Style="top: 150px!important; position: fixed !important;">
                    <ContentPane>
                        <Template>
                            <asp:Panel ID="Panel1" runat="server">
                                <div class="popup-content">
                                    <div class="grid">
                                        <div align="center">
                                            <div style="margin-left: 100px; width: 480px;" align="left">
                                                <div>
                                                    <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                                </div>
                                                <asp:Panel ID="pnlLoginName" runat="server" Style="padding-top: 10px; clear: both;">
                                                    <asp:Label ID="lblUserId" Text="UserID:" runat="server" Font-Bold="True"></asp:Label>
                                                    <div style="clear: both;">
                                                    </div>
                                                    <div style="float: left; width: 280px;">
                                                        <asp:TextBox ID="txtUserID" runat="server" Width="230px" Style="float: left"></asp:TextBox>
                                                    </div>
                                                    <asp:Label ID="reqUsername" Text="Required" runat="server" Style="padding-left: 20px;"></asp:Label>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlPass" runat="server" Style="padding-top: 10px; clear: both;">
                                                    <asp:Label ID="Label2" Text="Password:" runat="server" Font-Bold="True"></asp:Label>
                                                    <div style="clear: both;">
                                                    </div>
                                                    <div style="float: left; width: 280px;">
                                                        <asp:TextBox ID="TxtAuthorisationPwd" runat="server" Width="230px" TextMode="Password" Style="float: left"></asp:TextBox>
                                                    </div>
                                                    <asp:Label ID="reqPass" Text="Required" runat="server" Style="padding-left: 20px;"></asp:Label>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlReason" runat="server" Style="padding-top: 10px; clear: both;">
                                                    <asp:Label ID="Label4" Text="Reason:" runat="server" Font-Bold="True"></asp:Label>
                                                    <div style="clear: both;">
                                                    </div>
                                                    <div style="float: left; width: 280px;">
                                                        <asp:DropDownList ID="ddlEditDapAccount" runat="server" Width="230px"></asp:DropDownList>
                                                    </div>
                                                    <asp:Label ID="reqReason" Text="Required" runat="server" Style="padding-left: 20px;"></asp:Label>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlComment" runat="server" Style="padding-top: 10px; clear: both;">
                                                    <asp:Label ID="Label5" Text="Comment:" runat="server" Font-Bold="True"></asp:Label>
                                                    <div style="clear: both;">
                                                    </div>
                                                    <div style="float: left; width: 280px;">
                                                        <asp:TextBox ID="TxtAuthComment" runat="server" Width="230px" TextMode="MultiLine" Height="113px" Style="float: left"></asp:TextBox>
                                                    </div>
                                                    <asp:Label ID="reqComment" Text="Required" runat="server" Style="padding-left: 20px;"></asp:Label>
                                                </asp:Panel>
                                                <div style="width: 80%; padding-top: 10px; clear: both;">
                                                    <asp:Button ID="btnPopupSubmit" OnClick="btnPopupSubmit_Click" Text="Submit" runat="server" CssClass="btn small" />&nbsp;
                                    <asp:Button ID="btnpopupCancel" runat="server" Text="Cancel" CssClass="btn small" OnClick="btnPopupCancel_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                        </Template>
                    </ContentPane>
                    <Header CaptionText="Notification">
                    </Header>
                    <AutoPostBackFlags WindowStateChange="On" />
                </ig:WebDialogWindow>
                <asp:HiddenField ID="hdnOverrideTypeID" Value="0" runat="server" />
            </div>

            <div class="ig-dialog openpopup" id="divConfirmationPopup" runat="server" style="overflow: auto;">
                <ig:WebDialogWindow ID="wdgConfiramationPopup" runat="server" ClientIDMode="Static" Modal="True"
                    Moveable="false" WindowState="Hidden" Width="520px" InitialLocation="Centered" CssClass="scanPopup"
                    Style="top: 150px!important; position: fixed !important;" Height="250px">
                    <Header CaptionAlignment="Left" CaptionText="WARNING" Height="30px">
                    </Header> 
                    <ContentPane>
                        <Template>
                            <asp:Panel ID="Panel2" runat="server" ClientIDMode="Static">
                                <div style="margin-top: 100px; height: 110px;">
                                    <div class="clear" style="text-align: center">
                                        <asp:Label ID="Label6" runat="server" CssClass="clear" Style="font-weight: bold"
                                            Text="Pressing the Scan/Rescan button more than once on the same guest will overwrite all data fields. Do you wish to continue Yes or No?"></asp:Label><br />
                                        <br />
                                        <br />
                                    </div>
                                </div>
                                <asp:Panel ID="Panel4" runat="server" class="clear" Style="text-align: center; margin-top: -40px;">
                                    <input id="btnConfirm" type="button" value="Yes" onclick="ConfirmationPopupYes()"
                                        class="btn btn-sm btn-info" />
                                    <input id="btnCancelConfirmationPopup" type="button" value="No" onclick="ConfirmationPopupNo()"
                                        class="btn btn-sm btn-secondary" />
                                </asp:Panel>
                            </asp:Panel>
                        </Template>
                    </ContentPane>
                </ig:WebDialogWindow>
            </div>

            <div id="captureImageModalPopup" class="modal fade">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header  bg-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <asp:UpdatePanel runat="server" ID="pnlCaptureImageModalPopup" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body p-2">
                                    <div class="row form-group">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="Label7" runat="server" CssClass="clear" Style="font-weight: bold"></asp:Label>
                                        </div>

                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md text-center">
                                            <asp:Image ID="playerImage" runat="server" ImageUrl="~/Images/NoImageFound.png" Style="max-width: 100%; height: 230px;" />
                                        </div>
                                    </div>

                                </div>
                                <div class="modal-footer text-right">

                                    <input id="btnCaptureImage12" type="button" value="Ok" onclick="ClickOk()"
                                        class="btn btn-sm btn-info" />
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

            <div id="divPrintCard" class="modal fade">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header  bg-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="PrintCardCancel();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <asp:UpdatePanel runat="server" ID="updPnlPrintCard" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body p-2">
                                    <div class="row form-group">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="lblNumberOfCard" runat="server" CssClass="clear font-weight-bold" Text="<%$ Resources: NUMBER_CARDS_PRINT_HEADERMESSAGE %>"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md text-center">
                                            <asp:TextBox ID="txtNumberOfCard" runat="server" CssClass="numeric" Width="15%" MaxLength="9" Style="text-align: center" onblur="return validateCardCount();"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="lblMaxNumberOfCard" runat="server" CssClass="clear " Text="" Style="font-weight: 400"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="lblMaxCardPrintException" runat="server" ForeColor="Red"></asp:Label>
                                            <asp:HiddenField ID="hdnMaxCardCount" runat="server" />
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer text-right">
                                    <asp:Button runat="server" ID="btnNUmberOfCard" CssClass="btn btn-sm btn-info"
                                        Text="OK" OnClick="btnNUmberOfCard_Click" />
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

            <div class="col-11 col-md-11">
                <uc1:uc_ContactVerificationPopup runat="server" ID="uc_ContactVerificationPopup" />
            </div>           


            <!-- jQuery -->
            <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
            <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
            <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
            <script type="text/javascript" src="Themes/plugins/inputmask/jquery.inputmask.min.js"></script>
            <script type="text/ecmascript">  
               
                function ShowPrintCardPopup(title) {
                    $("#divPrintCard .modal-title").html(title);
                    $("#divPrintCard").modal({ backdrop: 'static', keyboard: false });
                }

                function PrintCardCancel() {
                    window.location.replace("PlayerDashBoard.aspx?UPlayerId=" + padZero(document.getElementById('<%= hidplayer.ClientID%>').value) + '&PlayerId=' + document.getElementById('<%= hdnPlayer.ClientID%>').value);
                }

                //Hide Progress Bar
                function StopProgressBar() {
                    document.getElementById('dvProgressBar').style.display = "none";
                }
                //Set visibility of progress bar to Block
                function StartProgressBar() {
                    document.getElementById('dvProgressBar').style.display = "block";
                }

                $(document).ready(function () {
                    $('.ig-dialog .ig_Header').addClass('bg-color');
                });

                $(document).ready(function () {
                    var sessionValue1 = '<%=Session["TempPlayer"].ToString() %>';
                    if (sessionValue1 === 'True') {
                        $('#' + document.getElementById('<%= hdnIdentiyFirstNameId.ClientID%>').value).focus();
                '<%=Session["TempPlayer"] = "" %>';
                    }
                });

                $(document).ready(function () {
                    isNumber();
                    var sessionValue = '<%= Session["ExpiredId"].ToString() %>';
                    if (sessionValue != "") {
                        $('#' + document.getElementById('<%= hdnExpiryDateControl.ClientID%>').value).focus();
                '<%=Session["ExpiredId"] = "" %>';

                    }
                });

                function isNumber() {
                    $('.numeric').keydown(function (event) {
                        // Allow special chars + arrows 
                        if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                            || event.keyCode == 27 || event.keyCode == 13
                            || (event.keyCode == 65 && event.ctrlKey === true)
                            || (event.keyCode >= 35 && event.keyCode <= 39)) {
                            return;
                        }
                        else {
                            // If it's not a number stop the keypress
                            if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                                event.preventDefault();
                            }

                        }
                    });
                    $(".numeric").bind("paste", function (e) {
                        return false;
                    });
                    $(".numeric").bind("drop", function (e) {
                        return false;
                    });
                }

                function HideDialog() {
                    var dialogWindow = $find('<%=wdwNotification.ClientID%>');
                    dialogWindow.hide();
                    return false;
                }

                function HideDialogEnroll() {
                    var dialogWindow = $find('<%=wdwNotificationEnroll.ClientID%>');
                    dialogWindow.hide();
                    return false;
                }

                // dialog box 
                $(function () {
                    jQuery.fn.center = function () {
                        this.css("position", "fixed");
                        var tp = 0 - this.outerHeight() / 2;
                        var lft = 0 - this.outerWidth() / 2;
                        this.css("top", "50%");
                        this.css("left", "50%");
                        this.css("margin-left", lft);
                        this.css("margin-top", tp);
                        return this;
                    }

                    $('#<%= wdwNotification.ClientID%>').center();
                    $(window).resize(function () {
                        $('#<%= wdwNotification.ClientID%>').center();
                    });

                    $('#<%= wdwNotificationEnroll.ClientID%>').center();
                    $(window).resize(function () {
                        $('#<%= wdwNotificationEnroll.ClientID%>').center();
                    });
                });

                function DeleteControl(controlName, controlId, id) {
                    document.getElementById('<%=hdnDeleteClick.ClientID%>').value = true;
                    var argument = controlName + ',' + controlId + ',' + id;
                    __doPostBack("<%= btnDelete.ClientID %>", argument);
                  
                }

                function EnrollmentChange(self) {
                    ShowProgress("page-spinner");
                    document.getElementById('<%=ddlEnrolType.ClientID%>').disabled = 'disabled';
                    document.getElementById('<%=hdnSelectedIndex.ClientID%>').value = self.selectedIndex;
                    __doPostBack('<%= ddlEnrolType.ClientID %>', '');
                    return false;
                }

                //Scan ID
                var infomationfound = false;
                function checkfile(scanurl) {
                    var key = $('#<%= hidScanDataKey.ClientID %>').val();
                    var param = "{'key': '" + key + "'}";
                    try {
                        $.ajax({
                            type: "POST",
                            url: scanurl,
                            data: param,
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (data) {
                                if (data.d != '') {
                                    infomationfound = true;
                                    setTimeout(function () {
                                        processfile(data.d);
                                        removeTokeWorksCardSwipe();
                                    }, 500);
                                }
                            }
                        });
                    }
                    catch (e) {
                    }
                }

                function processfile(data) {
                    try {
                        $('#btnClearRescan').removeAttr('disabled');
                        //Hide popup
                        var dialog = $find("dialogScanData");
                        dialog.hide();
                        if (data == 'failed')
                            alert("Identity verification failed.");
                        else if (data == 'notfound')
                            alert("ID Scanner not found.");
                        else if (data == 'canceled') { }
                        else {
                            infomationfound = true;
                            var scanstatus = '';
                            // Display the contents of the file.
                            var lines = data.split(";");
                            for (i in lines) {
                                var keypair = lines[i].split("|");
                                switch (keypair[0]) {
                                    case "STATUS":
                                        status = keypair[1];
                                        break;
                                }
                            }
                            if (status != 'failed') {
                                try {
                                    processAddress(data);
                                }
                                catch (ex) { }
                                try {
                                    processIdentity(data);
                                }
                                catch (ex) { }
                                try {
                                    processIdentification(data);
                                }
                                catch (ex) { }
                            }
                            else
                                alert("ID scan failed");
                        }
                    }
                    catch (e) {
                        if (e.number == -2146827859) {
                            alert("ID scan failed");
                        }
                    }
                }

                function timeout() {
                    if (!infomationfound) {
                        setTimeout(function () {
                            checkfile('EnrollNewPlayer.aspx/GetScanData');
                            if ($('#hdnImagease64').val() == '') { CaptureImageWithoutLoop(); }
                            timeout();
                        }, 5000);
                    }
                }

                function CaptureImageWithoutLoop() {
                    var serviceUrl = document.getElementById("<%= ServiceURL.ClientID %>").value;
                    getCardSwipeCall = true;
                    $.ajax({
                        type: "GET",
                        url: serviceUrl + "/GetCardImageSwipe/CardScanRescan",
                        cache: false,
                        async: true,
                        crossDomain: true,
                        success: function (data) {
                            if (data != undefined && data.childNodes != undefined && data.childNodes.length > 0 && data.childNodes[0].childNodes != undefined && data.childNodes[0].childNodes.length > 0 && data.childNodes[0].childNodes[0].data != undefined) {
                                var result = data.childNodes[0].childNodes[0].data;
                                if (result != '0xFF') {
                                    $('#hdnImagease64').val(result);
                                }
                            }
                        }
                    });
                }

                function startwaiting() {
                    infomationfound = false;
                    //Show popup with message "Please wait while we scan your Identification..." with cancel button
                    //On cancel click set informationfound=true
                    var dialog = $find("dialogScanData");
                    dialog.show();
                    timeout();

                }
                function HideScanDataPopup() {
                    HideScanDataPopupCore();
                    var dialog = $find("dialogScanData");
                    dialog.hide();           
                    return false;
                }
                function HideScanDataPopupCore() {
                    $('#btnClearRescan').removeAttr('disabled');
                    infomationfound = true;
                    stopIdImageScan = true;
                    removeTokeWorksCardSwipe();
                }
                function OnScanWindowStateChanging(sender, args) {
                    HideScanDataPopupCore()
                }
                function settingDupIden() {
                    if (document.getElementById('<%=dupidentificationNumber.ClientID%>') != null && document.getElementById('<%=dupidentificationNumber.ClientID%>').value == '') {     
                         document.getElementById('<%=dupidentificationNumber.ClientID%>').value = 'True';
                     }
                }
                function ScanId() {
                    var myWindow, success = false;
                    stopIdImageScan = false;

                    settingDupIden();//Setting value in dupidentification hidden field                    

                    var url = "ATI.Loyalty.Assist:PRN[" + document.getElementById('<%= hidkey.ClientID%>').value + "] [" + document.getElementById('<%= hidScanDataKey.ClientID%>').value + "] [S]";

                    RemoveATILoyaltyAssistIframeElement();   //Check whether iFrameATILoyaltyAssist already exist or not if yes then remove it.
                    var element = document.createElement("iframe"); //Add the iframe element and set src attribute to ATI.Loyalty.Assist Url.
                    element.setAttribute('id', 'iFrameATILoyaltyAssist');
                    element.setAttribute('src', url);
                    document.body.appendChild(element);
                    element.style.display = "none";

                    $('#btnClearRescan').attr('disabled', 'disabled');
                    setTimeout(function () {
                        try {
                            startwaiting();
                            success = true;
                        } catch (ex) {
                            console.log(ex);
                        }
                        if (success) {
                            //myWindow.setTimeout('window.close()', 5000);
                            setTimeout(RemoveATILoyaltyAssistIframeElement, 5000);
                            //window.location.href = url;                            
                        } else {
                            //myWindow.close();
                            RemoveATILoyaltyAssistIframeElement();
                            alert("Protocol not defined");
                        }
                    }, 5000);

                }
                //End Scan ID  

                //Remove the iFrameATILoyaltyAssist element from the page if exists.
                function RemoveATILoyaltyAssistIframeElement() {
                    try {
                        var element = document.getElementById("iFrameATILoyaltyAssist");
                        if (element != null) {
                            element.remove();
                        }
                    }
                    catch (ex) {
                    }
                }


                //Run Scan & Rescan functionality on single Scan/Rescan button click.
                function ReScanId() {
                    if (document.getElementById('<%=rescanButtonClicked.ClientID%>') != null && document.getElementById('<%=rescanButtonClicked.ClientID%>').value == '') {
                        ScanId();
                        document.getElementById('<%=rescanButtonClicked.ClientID%>').value = 'True';                        
                    }
                    else {
                        var dialog = $find("wdgConfiramationPopup");                       
                        dialog.show();
                    }
                }

                //Run recan function when user clicks yes on confirmation popup.
                function RunRescan() {
                    try {
                        document.getElementById('<%= txtSSN.ClientID %>').value = '';
                    }
                    catch (ex) { }
                    try {
                        ResetIdentityScan();
                    }
                    catch (ex) { }
                    try {
                        ResetIdentificationScan();
                    }
                    catch (ex) { }
                    try {
                        ResetAddressScan();
                    }
                    catch (ex) { }
                    try {
                        ResetIdentityDropdownScan();
                    }
                    catch (ex) { }
                    ScanId();
                }

                function ConfirmationPopupYes() {
                    try {
                        var dialog = $find("wdgConfiramationPopup");
                        dialog.hide();
                        RunRescan();
                    }
                    catch (ex) { }
                }

                function ConfirmationPopupNo() {
                    try {
                        var dialog = $find("wdgConfiramationPopup");
                        dialog.hide();
                    }
                    catch (ex) { }
                }

                //$('#reservationdate').datetimepicker({
                //    format: 'L'
                //});
                var stopIdImageScan = false;
                function ScanImage(data) {

                    var url = "ATI.Loyalty.Assist:PRN[" + document.getElementById('<%= hidkey.ClientID%>').value + "] [" + document.getElementById('<%= hidScanDataKey.ClientID%>').value + "] [SS]";

                    RemoveATILoyaltyAssistIframeElement();   //Check whether iFrameATILoyaltyAssist already exist or not if yes then remove it.
                    var element = document.createElement("iframe"); //Add the iframe element and set src attribute to ATI.Loyalty.Assist Url.
                    element.setAttribute('id', 'iFrameATILoyaltyAssist');
                    element.setAttribute('src', url);
                    document.body.appendChild(element);
                    element.style.display = "none";

                    PreviewImagePopUp('Capture Image');
                    stopIdImageScan = false;
                    var scannerOption = document.getElementById('<%= hdnCardImageCapture.ClientID %>').value;
                    DLCardImageCapture(data, scannerOption);
                }
                function PreviewImagePopUp(title) {
                    var lbl = document.getElementById('<%=Label7.ClientID%>');
                    lbl.innerText = "";
                    stopIdImageScan = true;
                    $("#captureImageModalPopup .modal-title").html(title);
                    $("#captureImageModalPopup").modal({ backdrop: 'static', keyboard: false });

                }
                function ClickOk() {
                    stopIdImageScan = false;
                    removeTokeWorksCardSwipe();
                    parent.hideModalPopup('captureImageModalPopup');
                }

                function DLCardImageCapture(dataBtn, scanner) {
                    var lbl = document.getElementById('<%=Label7.ClientID%>');
                    if (dataBtn === 'CaptureButtonClick' && !stopIdImageScan) {
                        document.getElementById('<%=playerImage.ClientID%>').setAttribute('src', 'Images/NoImageFound.png');
                        document.getElementById('<%=imgCard.ClientID%>').setAttribute('src', 'Images/NoImageFound.png');
                        lbl.innerText = "Please wait while we capture identification image....";
                    }
                    var serviceUrl = document.getElementById("<%= ServiceURL.ClientID %>").value;
                    getCardSwipeCall = true;
                    $.ajax({
                        type: "GET",
                        url: serviceUrl + "/GetCardImageSwipe/" + scanner + "",
                        cache: false,
                        async: true,
                        crossDomain: true,
                        success: function (data) {
                            if (data != undefined && data.childNodes != undefined && data.childNodes.length > 0 && data.childNodes[0].childNodes != undefined && data.childNodes[0].childNodes.length > 0 && data.childNodes[0].childNodes[0].data != undefined) {
                                var result = data.childNodes[0].childNodes[0].data;
                                if (result != '0xFF') {
                                    lbl.innerText = "";
                                    $('#hdnImagease64').val(result);
                                    if (dataBtn === 'CaptureButtonClick') {
                                        document.getElementById('<%=playerImage.ClientID%>').setAttribute('src', 'data:image/jpeg;base64,' + result + '');
                                        document.getElementById('<%=imgCard.ClientID%>').setAttribute('src', 'data:image/jpeg;base64,' + result + '');
                                        removeTokeWorksCardSwipe();
                                        RemoveATILoyaltyAssistIframeElement();
                                    }
                                }
                            }
                            else {
                                setTimeout(function () {
                                    if (getCardSwipeCall && !stopIdImageScan) {
                                        DLCardImageCapture(dataBtn, scanner);
                                    }
                                }, 1000)
                            }
                        },
                        error: function (data) {
                            setTimeout(function () {
                                if (!stopIdImageScan) {
                                    DLCardImageCapture(dataBtn, scanner);
                                }
                            }, 1000)
                        }
                    });
                }

                function removeTokeWorksCardSwipe() {
                    var serviceUrl = document.getElementById("<%= ServiceURL.ClientID %>").value;
                    getCardSwipeCall = false;
                    $.ajax({
                        type: "GET",
                        cache: false,
                        async: true,
                        crossDomain: true,
                        url: serviceUrl + "/RemoveCardSwipe",
                        success: function (data) {
                        },
                        error: function () {
                        }
                    });
                }
                
            </script>
        </ContentTemplate>

    </asp:UpdatePanel>
</asp:Content>
