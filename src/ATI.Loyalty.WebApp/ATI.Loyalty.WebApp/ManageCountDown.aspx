<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageCountDown.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageCountDown" %>

<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript">

        $(document).ready(function () {
            $(function () {
                $("#ctl00_ContentPlaceHolder1_ucCustomGrid_uc_GridView").sortable({
                    items: 'tr:not(tr:first-child)',
                    cursor: 'pointer',
                    axis: 'y',
                    dropOnEmpty: false,
                    start: function (event, ui) {
                        var oldPos = ui.item.index() - 1;
                        document.getElementById("<%= hidSourceID.ClientID %>").value = oldPos;
                    },
                    update: function (event, ui) {
                        var cellId = ui.item[0].cells[0].innerText;
                        var Newpos = ui.item.index() - 1;
                        document.getElementById("<%= hidTargetID.ClientID %>").value = Newpos;
                        document.getElementById("<%= hidCountDownId.ClientID %>").value = cellId;
                        document.getElementById("<%= OutletBtn.ClientID %>").click();
                    }
                });
            });
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                $(function () {
                    $("#ctl00_ContentPlaceHolder1_ucCustomGrid_uc_GridView").sortable({
                        items: 'tr:not(tr:first-child)',
                        cursor: 'pointer',
                        axis: 'y',
                        dropOnEmpty: false,
                        start: function (event, ui) {
                            var oldPos = ui.item.index() - 1;
                            document.getElementById("<%= hidSourceID.ClientID %>").value = oldPos;
                        },
                        update: function (event, ui) {
                            var cellId = ui.item[0].cells[0].innerText;
                            var Newpos = ui.item.index() - 1;
                            document.getElementById("<%= hidTargetID.ClientID %>").value = Newpos;
                            document.getElementById("<%= hidCountDownId.ClientID %>").value = cellId;
                            document.getElementById("<%= OutletBtn.ClientID %>").click();
                        }
                    });
                });



            })
        });

        //Hide Popup
        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
            window.location.reload();
        }

        function LaunchCountDownPopUp(title) {
            $("#divAddEditCountDonePopup .modal-title").html(title);
            $("#divAddEditCountDonePopup").modal({ backdrop: 'static', keyboard: false });
        }
        function ShowLoadButton() {
            document.getElementById("authorizing").style.display = "block";
            document.getElementById("<%=btnSave.ClientID%>").style.display = "none";
          }


    </script>   
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%=Localize("ManageCountDown") %></h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>

                        <div class="card-body">
                            <div class="row form-group">
                                <div class="col-12">
                                    <div class="card">
                                        <div class="card-header">
                                            <div class="card-tools p-2">
                                                <asp:LinkButton ID="btnAdd" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$Resources:AddCountDown %>" OnClick="btnAdd_Click">
                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="card-body" style="min-height: 500px;">
                                            <div class="row form-group">
                                                <div class="col-12 col-md-4">
                                                    <asp:CheckBox ID="chkAllowCountdown" Text="<%$Resources:AllowCountDown %>" runat="server"
                                                        AutoPostBack="True" OnCheckedChanged="chkAllowCountdown_CheckedChanged" />
                                                </div> 
                                                <div class="col-1 col-md-1 text-right text-bold"> 
                                                    <span style="font-size:medium;"> <%=Globalize("Bucket") %></span>
                                                </div>
                                                <div class="col-3 col-md-3">                                                  
                                                    <asp:DropDownList ID="ddlCountDownBucket" AutoPostBack="true" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList></td>                                                  
                                                </div>
                                                <div class="col-4 col-md-4">
                                                    <asp:DropDownList ID="ddlActive" runat="server" AutoPostBack="True" CssClass="form-control form-control-sm">
                                                        <asp:ListItem Selected="True" Value="1">Display Active CountDown Matrix Records</asp:ListItem>
                                                        <asp:ListItem Value="0">Display Inactive CountDown Matrix Records</asp:ListItem>
                                                        <asp:ListItem Value="2">Display All CountDown Matrix Records</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row form-group">
                                                <div id="dropDestination" class="col-12 col-md-12">
                                                    <div class="col GoLeft">
                                                        <uc1:uc_CustomGridview ID="ucCustomGrid" runat="server"
                                                            OnPageIndexChanged="ucCustomGrid_OnPageIndexChanged"
                                                            OnRowDataBound="ucCustomGrid_OnRowDataBound"
                                                            OnPositiveClicking="ucCustomGrid_EditClicking"
                                                            PositiveActionVisible="true" NegativeActionVisible="true" ActionVisible="false" />
                                                    </div>

                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <div id="divAddEditCountDonePopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"><%=Localize("AddEditCountDown") %></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="updPnlAddEdit" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row form-group">
                                <div class="col-6 col-md-6">
                                    <span><%=Globalize("Property") %></span>
                                    <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList></td>
                                </div>
                                <div class="col-6 col-md-6">
                                    <span><%=Globalize("Tier") %></span>
                                    <asp:DropDownList ID="ddlTier" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-6 col-md-6">
                                    <span><%=Localize("GameType") %></span>
                                    <asp:TextBox ID="txtGameType" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                                <div class="col-6 col-md-6">
                                    <span><%=Localize("MeterDenomination") %></span>
                                    <asp:TextBox ID="txtDenom" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-6 col-md-6">
                                    <span><%=Localize("SubGameType") %></span>
                                    <asp:TextBox ID="txtSubGameType" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                                <div class="col-6 col-md-6">
                                    <span><%=Localize("SubGameDenomination") %></span>
                                    <asp:TextBox ID="txtSubGameDenomination" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-6 col-md-6">
                                    <span><%=Localize("CoinIn") %></span><span style="color: red;"> *</span>
                                    <asp:TextBox ID="txtCoinIn" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>

                                <div class="col-6 col-md-6">
                                    <span><%=Localize("BalanceEarned") %></span><span style="color: red;"> *</span>
                                    <asp:TextBox ID="txtPointsEarned" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-6 col-md-6">
                                    <span><%=Globalize("Bucket") %></span>
                                    <asp:DropDownList ID="ddlBucket" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList></td>
                                </div>
                                <div class="col-6 col-md-6">
                                    <span><%=Localize("Status") %></span>
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-12 col-md-12 text-center">
                                    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnCancel" CssClass="btn btn-sm btn-secondary" runat="server" data-dismiss="modal" Text="<%$Resources:Cancel %>" OnClick="btnCancel_Click" />
                                      <button class="btn btn-sm btn-info w-auto h-auto pull-right"  id="authorizing" style="display: none" disabled>
                                            <span class="spinner-border spinner-border-sm"></span>
                                            <%=Localize("Save") %>
                                        </button>
                                    <asp:Button ID="btnSave" CssClass="btn btn-sm btn-info" OnClientClick="ShowLoadButton();" runat="server" Text="<%$Resources:Save %>" OnClick="btnSave_Click" />
                                    <asp:Button ID="OutletBtn" runat="server" OnClick="OutletBtn_Click" Style="display: none" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidSortOrder" runat="server" />
    <asp:HiddenField ID="hidConfigID" runat="server" />
    <asp:HiddenField ID="hidSourceID" runat="server" />
    <asp:HiddenField ID="hidTargetID" runat="server" />
    <asp:HiddenField ID="hidCountDownId" runat="server" Value="1" />
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
