<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="AwardPrizeDetail.aspx.cs" Inherits="ATI.Loyalty.WebApp.AwardPrizeDetail" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register TagPrefix="asp" Namespace="ATI.Loyalty.WebApp.Controls" Assembly="ATI.Loyalty.WebApp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type ="text/css">
        iframe {
            min-height: 55px !important;
        }

        .legendlabel {
            font-size: 12px;
            font-weight: bold;
        }
        .StartUpload {
            /* for IE */
            filter: alpha(opacity=20); /* CSS3 standard */
            opacity: 0.2;
        }

        /*Progressbar container wrapper*/

        #dvProgressPrcent {
            color: #fff;
            font-weight: bold;
            padding-top: 3px;
        }
    </style>

    <script type="text/javascript">
        function FillActualCostFromRequiredCost() {
            var txtActualCost = document.getElementById('<%= txtActualCost.ClientID %>');
            var txtRequiredCost = document.getElementById('<%= txtRequiredCost.ClientID %>');

            if (txtActualCost.value == "") {
                txtActualCost.value = txtRequiredCost.value;
            }
        }

        function ShowDelAlert(title) {
            $("#alertModalPopup .modal-title").html(title);
            $("#alertModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function HideDelAlert() {
            $('#alertModalPopup').modal('hide');
            closeModalPopup();
        }

        function ShowConfirmDelete(title) {
            $("#alertDeletePopup .modal-title").html(title);
            $("#alertDeletePopup").modal({ backdrop: 'static', keyboard: false });
        }

        function HideConfirmDelete() {
            $('#alertDeletePopup').modal('hide');
            closeModalPopup();
        }

        function closeModalPopup() {
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }
        function SearchList() {
            var selectionEl = document.getElementById('<%= lstOfPrizes.ClientID %>');
            var tb = document.getElementById('<%= txtFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="updManagePrizes" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("MANAGE_PRIZES") %> </h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>
                        <div class="card-body">
                            <div class="row form-group">
                                <div class="col-3">
                                    <div class="input-group" data-widget="sidebar-search">
                                    <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                        CssClass="form-control form-control-sm mt-1">
                                        <i class="fa-refres" onclick=""></i>
                                    </asp:TextBox>
                                     <asp:LinkButton ID="lnkRefresh" runat="server" OnClick="lnkRefresh_Click" CssClass="btn btn-sidebar">
                                            <i class="ion-android-refresh" style="font-size:20px" title="Refresh"></i>
                                            </asp:LinkButton>
                                        </div>
                                    <asp:ListBox ID="lstOfPrizes" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                        Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstOfPrizes_SelectedIndexChanged"></asp:ListBox>
                                </div>

                                <div class="col-9">
                                    <div class="card">
                                        <div class="card-header">

                                            <ul class="card-title nav nav-pills">
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnDefinePrize" runat="server" CssClass="nav-link" Text="<%$Resources:PRIZE_DEFINITION %>" OnClick="imgBtn_OnClick" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnUploadCSV" runat="server" CssClass="nav-link" Text="<%$Resources:IMPORT_PRIZE_INVENTORY %>" OnClick="imgBtn_OnClick" />
                                                </li>
                                            </ul>

                                            <div class="card-tools">
                                                <asp:LinkButton ID="btnAddPrizeDetail" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$Resources:ADD_PRIZE %>" OnClick="btnAddPrizeDetail_Click1">
                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="LinkButton1" runat="server" CssClass="btn btn-tool bg-danger" ToolTip="<%$Resources:DEL_PRIZE_DETAILS %>" OnClick="LinkButton1_Click">
                                            <i class="fa fa-trash"></i>     
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="card-body" style="min-height: 500px;">


                                            <asp:Panel ID="pnlDefinition" runat="server">
                                                <asp:UpdatePanel ID="updPnlPrizes" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="row">
                                                            <div class="col form-group-sm text-right">
                                                                <asp:Button ID="btnPrintPdf" Text="<%$Resources:PRINT_PDF %>" Visible="False" CssClass="GoRight btn small" runat="server"
                                                                    OnClientClick="javascript:window.print();return false;" Style="margin-top: 10px;" />
                                                            </div>
                                                        </div>
                                                        <div class="row form-group">
                                                            <div class="col-3 col-md-3">
                                                                <span class="legendlabel"><%= Localize("PRIZE_NAME") %></span>
                                                                <asp:TextBox ID="txtPrizeName" runat="server" CssClass="form-control form-control-sm" aria-label="Small" aria-describedby="inputGroup-sizing-sm"
                                                                    MaxLength="50"></asp:TextBox>
                                                            </div>
                                                            <div class="col-3 col-md-3">
                                                                <asp:Label ID="lblPrizeDesc" runat="server" Text="<%$Resources:PRIZE_DES %>" CssClass="legendlabel"></asp:Label>
                                                                <asp:TextBox ID="txtPrizeDesc" TextMode="MultiLine" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>

                                                            </div>
                                                            <div class="col-3 col-md-3">
                                                                <asp:Label ID="lblOnHand" runat="server" Text="<%$Resources:ON_HAND %>" Font-Size="Small"></asp:Label>
                                                                <div class="form-check">
                                                                    <asp:CheckBox runat="server" ID="chkNoLimit" CssClass="legendlabel" Text="<%$Resources:NO_LIMIT %>" onclick="javascript:CheckUncheck(this);" />
                                                                </div>
                                                            </div>
                                                            <div class="col-3 col-md-3">

                                                                <span class="legendlabel"><%= Localize("INVENTORY") %></span>
                                                                <asp:TextBox runat="server" ID="txtInventory" CssClass="form-control form-control-sm"></asp:TextBox>

                                                            </div>




                                                        </div>
                                                        <div class="row form-group">
                                                            <div class="col-3 col-md-3">
                                                                <asp:Label ID="lblPrizeType" runat="server" Text="<%$Resources:PRIZE_TYPE %>" CssClass="legendlabel"></asp:Label>
                                                                <asp:DropDownList ID="ddlPrizeType" CssClass="form-control form-control-sm searchable" runat="server" />

                                                            </div>
                                                            <div class="col-3 col-md-3">
                                                                <div class="form-group text-left">
                                                                    <asp:Label Text="<%$Resources:FULFILLMENT_TYPE %>" CssClass="legendlabel" ID="lblFullfilmentType" runat="server"
                                                                        AutoPostBack="true" OnSelectedIndexChanged="ddlFullfilmentType_SelectedIndexChanged" />
                                                                    <asp:DropDownList ID="ddlFullfilmentType" CssClass="form-control form-control-sm searchable" runat="server"
                                                                        AutoPostBack="true" OnSelectedIndexChanged="ddlFullfilmentType_SelectedIndexChanged">
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <div class="col-3 col-md-3">

                                                                <asp:Label ID="lblDropShip" runat="server" Text="<%$Resources:DROP_SHIP %>" CssClass="legendlabel"></asp:Label>
                                                                <div class="form-check">
                                                                    <asp:CheckBox runat="server" ID="chkDropShipNoLimit" CssClass="legendlabel" Text="No Limit" onclick="javascript:CheckUncheck(this);" />
                                                                </div>

                                                            </div>
                                                            <div class="col-3 col-md-3">

                                                                <asp:Label Text="<%$Resources:INVENTORY %>" ID="lblDropShipInventory" runat="server" CssClass="legendlabel" />
                                                                <asp:TextBox runat="server" ID="txtDropShipInventory" CssClass="form-control form-control-sm"></asp:TextBox>

                                                            </div>

                                                        </div>
                                                        <div class="row form-group">

                                                            <div class="col-3 col-md-3">
                                                                <asp:Label ID="lblMaxRedeemPerEvent" runat="server" Text="<%$Resources:MAX_REDEEM_EVENT %>" CssClass="legendlabel"></asp:Label>
                                                                <asp:TextBox runat="server" ID="txtMaxRedeemPerEvent" CssClass="form-control  form-control-sm" MaxLength="10" />
                                                            </div>
                                                            <div class="col-3 col-md-3">
                                                                <asp:Label Text="<%$Resources:PRIZE_VALUE %>" CssClass="legendlabel" ID="lblPrizeValue" runat="server"
                                                                    MaxLength="10" />
                                                                <asp:TextBox runat="server" ID="txtPrizeValue" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);" CssClass="form-control form-control-sm" />
                                                            </div>

                                                            <div class="col-3 col-md-3 mt-3">
                                                                <div class="form-check">
                                                                    <asp:CheckBox runat="server" ID="chkMaySplit" CssClass="legendlabel" Text="<%$Resources:MAY_SPLIT %>" onclick="javascript:CheckUncheck(this);" />
                                                                </div>
                                                            </div>

                                                            <div class="col-3 col-md-3">
                                                                <asp:Label Text="<%$Resources:MAX_SPLIT %>" CssClass="legendlabel" ID="lblMaxSplit" runat="server" />
                                                                <asp:TextBox runat="server" ID="txtMaxSplit" CssClass="form-control form-control-sm" disabled="true"></asp:TextBox>

                                                            </div>
                                                        </div>



                                                        <div class="row form-group">
                                                            <div class="col-3 col-md-3">
                                                                <asp:Label ID="lblExternalItemId" runat="server" Text="<%$Resources:EXTERNAL_ITEM_ID %>" CssClass="legendlabel"></asp:Label>
                                                                <asp:TextBox ID="txtExternalItemId" runat="server" CssClass="form-control  form-control-sm"
                                                                    MaxLength="50"></asp:TextBox>
                                                            </div>
                                                            <div class="col-3 col-md-3">
                                                                <asp:Label ID="lblRequiredCost" runat="server" Text="<%$Resources:REQ_COST %>" CssClass="legendlabel"></asp:Label>
                                                                <asp:TextBox runat="server" ID="txtRequiredCost" CssClass="form-control form-control-sm"
                                                                    MaxLength="10" onfocusout="FillActualCostFromRequiredCost()" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"/>
                                                            </div>
                                                            <div class="col-3 col-md-3">
                                                                <asp:Label Text="<%$Resources:FROM_BUCKET %>" CssClass="legendlabel" ID="lblFrmBucketType" runat="server" />
                                                                <asp:DropDownList ID="ddlBucketType" CssClass="form-control  form-control-sm searchable" runat="server">
                                                                </asp:DropDownList>
                                                            </div>

                                                            <div class="col-3 col-md-3 mt-3">
                                                                <div class="form-check">
                                                                    <asp:CheckBox runat="server" ID="chkMayReturn" Text="<%$Resources:MAY_RETURN %>" />

                                                                </div>
                                                            </div>

                                                        </div>
                                                        <div class="row form-group">

                                                            <div class="col-3 col-md-3">
                                                                <asp:Label ID="lblActualCost" runat="server" Text="<%$Resources:ACTUAL_COST %>" CssClass="legendlabel"></asp:Label>
                                                                <asp:TextBox runat="server" ID="txtActualCost" CssClass="form-control form-control-sm" MaxLength="10" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"/>

                                                            </div>
                                                            <div class="col-3 col-md-3">
                                                                <asp:Label Text="<%$Resources:FROM_BUCKET %>" CssClass="legendlabel" ID="Label2" runat="server" />
                                                                <asp:DropDownList ID="ddlFrmBucketType" CssClass="form-control form-control-sm searchable" runat="server">
                                                                </asp:DropDownList>
                                                            </div>
                                                            <div class="col-3 col-md-3 mt-3">
                                                                <div class="form-check">
                                                                    <asp:CheckBox runat="server" ID="chkPinValidate" Text="<%$Resources:REQUIRE_PIN_VALIDATION %>" />
                                                                </div>
                                                            </div>
                                                            <div class="col">
                                                            </div>

                                                        </div>

                                                        <div class="row form-group">
                                                            <div class="col-8 text-left">
                                                                <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>
                                                            </div>
                                                            <div class="col text-right">
                                                                <asp:Panel ID="pnlCommand" runat="server">
                                                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:CANCEL %>" OnClick="btnCancel_Click" />
                                                                    <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:SAVE %>" OnClick="btnSave_Click" />
                                                                </asp:Panel>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </asp:Panel>
                                            <asp:Panel ID="pnlUpload" runat="server" Visible="false">
                                                <div class="row form-group">
                                                    <div class="col-6 col-md-6">
                                                        <asp:Label runat="server" Text="<%$Resources:BROWSE_PRIZE_INVENTORY %>" Font-Bold="true"></asp:Label></b>                                                           
                                                    </div>
                                                    <div class="col-6 col-md-6 text-right">                                                        
                                                        <a href="SampleDownloads/Prizes/PrizeSample.xlsx" style="cursor: pointer" target="_blank"><i class="fa fa-print"><%= Localize("DOWNLOAD_SAMPLE") %></i></a>
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col">
                                                        <iframe id="uploadFrame" src="AwardsUploadEngine.aspx" style="border:none;" class="form-control"></iframe>
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col text-right">
                                                        <input id="upload" type="button" value='<%= Localize("START_UPLOAD") %>' onclick="onUploadClick()" class="btn btn-sm btn-primary" style="margin-right:10px" />
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col text-left">
                                                        <p id="dvPrMessage"></p>
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col">
                                                        <div id="dvProgress" class="dvProgress" style="display: none">
                                                            <div class="progress">
                                                                <div id="dvProgressPrcent" class="progress-bar" role="progressbar" style="width: 0%;" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100"></div>

                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>


                                                <script type="text/javascript">
                                                    //Attach to the upload click event and grab a reference to the progress bar
                                                    function pageLoad() {
                                                        $addHandler($get('upload'), 'click', onUploadClick);
                                                    }
                                                </script>

                                                <asp:Label ID="lblErrMsg" runat="server" ForeColor="Green"></asp:Label>
                                            </asp:Panel>




                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <%-- Alert model popup --%>

            <div id="alertModalPopup" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="CloseAuthorizationPopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="UpdateAlertModelPopup" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row col text-center">
                                        <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="modal-footer">
                            <div class="row">
                                <div class="col text-right">
                                    <div class="form-group">
                                        <asp:Button ID="btnStatusOk" runat="server" class="btn btn-info btn-sm" Text="<%$Resources:OK %>"
                                            Width="60px" OnClientClick="HideDelAlert();" />
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div id="alertDeletePopup" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="HideConfirmDelete();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel ID="updPrizeDel" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row col text-center">
                                        <asp:Label ID="lblConfirmation" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <div class="row">
                                        <div class="col text-right">
                                            <div class="form-group text-right">
                                                <asp:Button ID="btnDeletePrize" runat="server" CssClass="btn btn-info btn-sm" Text="<%$Resources:OK %>" OnClick="btnDeletePrize_Click" />
                                                <asp:Button ID="btnDeletePrizeCancel" runat="server" CssClass="btn btn-secondary btn-sm" Text="<%$Resources:CANCEL %>" OnClientClick="HideConfirmDelete();" />
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>


            <asp:HiddenField ID="hidID" runat="server" />
            <asp:HiddenField ID="hidUploadReset" runat="server" Value="0" />
            <asp:HiddenField ID="hidTabName" runat="server" />
            <asp:HiddenField ID="hidActiveFilter" runat="server" />
            <script type="text/javascript">
                //Enable Disable Textbox on base of CheckBox
                function CheckUncheck(chkbox) {
                    if (chkbox.id == 'ctl00_ContentPlaceHolder1_chkNoLimit') {
                        if ($("#ctl00_ContentPlaceHolder1_chkNoLimit").prop('checked')) {
                            $("#ctl00_ContentPlaceHolder1_txtInventory").prop("disabled", true);
                        } else {
                            $("#ctl00_ContentPlaceHolder1_txtInventory").prop("disabled", false);
                        }
                    }

                    if (chkbox.id == 'ctl00_ContentPlaceHolder1_chkMaySplit') {
                        if ($("#ctl00_ContentPlaceHolder1_chkMaySplit").prop('checked')) {
                            $("#ctl00_ContentPlaceHolder1_txtMaxSplit").prop("disabled", false);
                        } else {
                            $("#ctl00_ContentPlaceHolder1_txtMaxSplit").prop("disabled", true);
                        }
                    }

                    if (chkbox.id == 'ctl00_ContentPlaceHolder1_chkDropShipNoLimit') {
                        if ($("#ctl00_ContentPlaceHolder1_chkDropShipNoLimit").prop('checked')) {
                            $("#ctl00_ContentPlaceHolder1_txtDropShipInventory").prop("disabled", true);
                        } else {
                            $("#ctl00_ContentPlaceHolder1_txtDropShipInventory").prop("disabled", false);
                        }
                    }
                }

                //Enumeration for messages status
                MessageStatus = {
                    Success: 1,
                    Information: 2,
                    Warning: 3,
                    Error: 4
                };

                //Enumeration for messages status class
                MessageCSS = {
                    Success: "Success",
                    Information: "Information",
                    Warning: "Warning",
                    Error: "Error"
                };

                //Global variables
                var intervalID = 0;
                var subintervalID = 0;
                var fileUpload;
                var form;
                var previousClass = '';

                //Register the form
                function register(form, fileUpload) {
                    this.form = form;
                    this.fileUpload = fileUpload;
                }

                //Start upload process
                function onUploadClick() {
                    if (fileUpload.value.length == 0) {
						SetErrorMsg('<%= Localize("CHOOSE_FILE") %>');
                        document.getElementById('dvProgress').style.display = "none";
                        return false;
                    }

                    if (fileUpload.value.slice(-3).toLowerCase() == "csv" || fileUpload.value.slice(-4).toLowerCase() == "xlsx") {                        
                            if (fileUpload.value.length > 0) {
                                document.getElementById('dvProgress').style.display = "block";
								SetSuccessMsg('<%= Localize("UPLOAD_PROGRESS") %>');
                                $("#upload").prop("disabled", true);
                                //Initialize progressbar
                                setProgress(0);
                                //Start polling to check on the progress ...                                
                                intervalID = window.setInterval(function () {
                                    PageMethods.GetUploadStatus(function (result) {
                                        if (result) {
                                            setProgress(result.percentComplete);
                                            if (result == 100) {
                                                //clear the interval
                                                window.clearInterval(intervalID);
                                                clearTimeout(subintervalID);
                                            }
                                        }
                                    });
                                }, 5000);
                                //Submit the form containing the fileupload control
                                form.submit();
                            } 
                    }
                    else {
						SetErrorMsg('<%= Localize("SEL_VALID_FILE") %>');
                            window.clearInterval(subintervalID);
                            clearTimeout(subintervalID);                            
                            form.reset();
                        }
                }                

                function SetErrorMsg(msg) {
                    document.getElementById('dvProgress').style.display = "none";
                    $("#upload").prop("disabled", false); 
                    document.getElementById('dvPrMessage').style.color = "red";
                    $("#dvPrMessage").html(msg);
                }
                function SetSuccessMsg(msg) {
                    $("#upload").prop("disabled", false); 
                    document.getElementById('dvPrMessage').style.color = "green";
                    $("#dvPrMessage").html(msg);
                }



                //Stop progrss when file was successfully uploaded
                function onComplete(type, msg, filename, downloadBytes) {
                    window.clearInterval(intervalID);
                    clearTimeout(subintervalID);                    
                    if (type == MessageStatus.Success) {
                        setProgress(100);
						$("#upload").attr('value', '<%= Localize("START_UPLOAD") %>');
                        SetSuccessMsg(msg);                        
                        document.getElementById("fileUpload").val('');
                    }
                    else if (type == MessageStatus.Error || type == 4) {
                        
                        window.clearInterval(subintervalID);
                        clearTimeout(subintervalID);
                        SetErrorMsg(msg);                        
                        setProgress(0);
						$("#upload").attr('value', '<%= Localize("START_UPLOAD") %>');
                        form.reset();
                    }
                    else if (type == 5) {
                        SetSuccessMsg(msg);                        
                    }
                }

                function onProgress(msg) {
                    setProgress(0);
                    $("#dvPrMessage").html(msg);
                    startProgress();
                    setTimeout("Completed()", 2000);
                }

                function Completed() {
					SetSuccessMsg('<%= Localize("PRIZE_UPLOAD_SUCCESS") %>');
                    startProgress(2000);
                    setTimeout("Completed()", 2000);
                }

                function Completed() {
					SetSuccessMsg('<%= Localize("PRIZE_UPLOAD_SUCCESS") %>');
                }

                //Set progressbar based on completion value
                function setProgress(completed) {
                    $get('dvProgressPrcent').style.width = completed + '%';
                    $get('dvProgressPrcent').innerHTML = completed + '%';
                }

                //This will call every 200 milisecnd and update the progress based on value
                function startProgress(timeout) {

                    var increase = window.$get('dvProgressPrcent').innerHTML.replace('%', '');
                    increase = Number(increase) + 1;
                    if (increase <= 100) {
                        setProgress(increase);
                        subintervalID = setTimeout("startProgress()", timeout);
                    }
                    else {
                        $("#upload").prop("disabled", false);
                        window.clearInterval(subintervalID);
                        clearTimeout(subintervalID);
                    }
                }
			</script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
