<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EVTEventType.aspx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.EVTEventType" MasterPageFile="ATI.Loyalty.WebApp.Master" %>

<%@ Register TagPrefix="uc1" TagName="ucManageEventTabs" Src="~/Event Management/ucManageEventTabs.ascx" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="DashBoardContent" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript">


        function SearchList() {

            var selectionEl = document.getElementById('<%= lstType.ClientID %>');
            var tb = document.getElementById('<%= txtEventFilter.ClientID %>');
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


        $(document).on("submit", function () {
            $.each(Page_Validators, function (i, v) {
                var strControlToValidateID = v.controltovalidate;
                var $controlToValidate = $("#" + strControlToValidateID);
                var arrInvalidControls = new Array(); //collection of all invalid field ids for later
                if (!v.isvalid) {
                    $controlToValidate.css("border-color", "#D00"); //manually set border-color per OP's question
                    $controlToValidate.focus(); /*set focus to top-most invalid field on error, or you can use the v.focusOnError property to check if validator has this set (string "t" if true), but I don't want to have to set this every time*/
                    arrInvalidControls.push(strControlToValidateID);  //collect all invalid field ids for later                    
                    //hideProgressBar();
                } else {
                    $controlToValidate.css("border-color", "");
                }
            });
        });
    </script>

    <style type="text/css">
        .openpopup.ig-dialog .igdw_BodyContent, .ig-dialog .igdw_Control {
            height: 420px !important;
        }

        .CommandButton {
            height: 30px;
        }


        .ig-dialog.openpopup .igdw_BodyContent, .ig-dialog .igdw_Control {
            height: 420px !important;
        }

        .txtBarcodeCss {
            height: 30px;
        }

        .W500 {
            width: 400px;
        }

        .WFull {
            width: 620px;
        }

        .WhiteText {
            color: White;
        }

        .ig_dialog2 {
            left: 55%;
            top: 38%;
        }

        .required:after {
            color: red;
            content: ' *';
        }
    </style>

</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" ClientIDMode="Static">


    <div>
        <uc1:ucManageEventTabs runat="server" ID="ucManageEventTabs" />
    </div>
        
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
               

                <div class="card-header">
                    <h3 class="card-title">Event Type</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="All" Value="All" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtEventFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 82%; border-top: none;" OnSelectedIndexChanged="lstType_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools p-3">
                                        <asp:LinkButton ID="btnAddType" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Event Type" OnClick="btnAddType_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 350px;">

                                    <asp:Panel ID="pnlInnerTypeDetail" runat="server">
                                        <div class="row">
                                            <div class="form-group col-4 col-md-4">
                                                <asp:Label ID="lblName" runat="server" Text="Name"></asp:Label>
                                                <asp:RequiredFieldValidator ID="reqCarrierName" ControlToValidate="txtName"
                                                    Display="Dynamic" Text="" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control form-control-sm" MaxLength="50"></asp:TextBox>
                                            </div>
                                            <div class="form-group col-4 col-md-4">
                                                <asp:Label ID="lblDesc" runat="server" Text="Description"></asp:Label>
                                                <asp:TextBox ID="txtDesc" runat="server" CssClass="form-control form-control-sm" MaxLength="100" TextMode="MultiLine"></asp:TextBox>
                                            </div>
                                            <div class="form-group col-4 col-md-4 form-check mt-3">
                                                <asp:CheckBox ID="chkActive" runat="server" Text="Active" Checked="true" />
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-12 col-md-12 text-bold">
                                                <asp:Label ID="lblEventBlockFields" runat="server" Text="Event Block Fields"></asp:Label>
                                            </div>
                                            
                                        </div>
                                        <div class="row">
                                            <div class="form-group col-5 col-md-5">
                                                <div class="form-check">
                                                    <asp:CheckBox ID="chkReservationStart" runat="server" Text="Reservation Start Date & Time" />
                                                </div>
                                                <div class="form-check">
                                                    <asp:CheckBox ID="chkReservationEnd" runat="server" Text="Reservation End Date & Time" />
                                                </div>
                                                <div class="form-check">
                                                    <asp:CheckBox ID="chkHotelRoomType" runat="server" Text="Hotel Room Type" />
                                                </div>
                                                <div class="form-check">
                                                    <asp:CheckBox ID="chkTier" runat="server" Text="Tier" />
                                                </div>
                                                <div class="form-check">
                                                    <asp:CheckBox ID="chkInterval" runat="server" Text="Interval" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-12 col-md-12 text-center">
                                                <asp:Label ID="lblSucessNotification" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" CssClass="btn btn-sm btn-info" OnClick="btnSaveEvent_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hdnID" runat="server" />
    <asp:HiddenField ID="hdnRedirectionEnabled" Value="1" runat="server" />
    <script type="text/javascript">
       
        function AutoClose() {
            setInterval(function () { Close(); }, 5000);
        }
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
