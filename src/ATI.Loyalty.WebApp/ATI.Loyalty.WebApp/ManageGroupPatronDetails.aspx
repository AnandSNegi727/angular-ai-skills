<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" EnableEventValidation="false" ValidateRequest="false" AutoEventWireup="true" CodeBehind="ManageGroupPatronDetails.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageGroupPatronDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row grp-ptrn">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("VIEW_LIST")%></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updGroupPatronsDfnitn" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlManageGroupPatrons" runat="server">
                            <div class="card-body" id="expandCard">
                                <div class="row">
                                    <div class="col-12 col-md-12s">
                                        <div class="card">
                                            <div class="card-body">
                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:Label ID="lblPlayerSearch" runat="server" Text='<%$Resources:PLAYER_ID %>'></asp:Label>
                                                        <asp:TextBox ID="txtPlayerSearch" CssClass="form-control form-control-sm disabled" runat="server" placeholder="<%$Resources:PLAYER_ID %>" ToolTip='<%$Resources:INFORMATION_FOR_SEARCH %>' autocomplete="off" onkeypress="return allowOnlyAlphaNumericAndComma(this,event)" />
                                                    </div>
                                                    <div class="col-3 col-md-3" style="padding-top: 23px;">
                                                        <button class="btn btn-info w-auto h-auto pull-right" id="authorizing" style="display: none" disabled>
                                                            <span class="spinner-border spinner-border-sm"></span>
                                                            Search
                                                        </button>
                                                        <asp:Button ID="SearchBtn" runat="server" Text="<%$Resources:SEARCH %>" CssClass="btn btn-sm btn-info" OnClientClick="ShowLoadButton();" OnClick="SearchBtn_Click" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col gridview">

                                                        <asp:GridView runat="server" ID="gvPlayers" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" AllowPaging="true"
                                                            PageSize="10" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5"
                                                            DataKeyNames="Id" GridLines="None" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" OnSelectedIndexChanged="OnSelectedIndexChanged"
                                                            OnPageIndexChanging="gvPlayers_PageIndexChanging" OnRowDataBound="gvPlayers_RowDataBound" OnPageIndexChanged="gvPlayers_PageIndexChanged" OnSelectedIndexChanging="gvPlayers_SelectedIndexChanging">
                                                            <EmptyDataTemplate>
                                                                <div class="row">
                                                                    <div class="col text-center">
                                                                        <label class="text-danger"><%=Localize("NO_RECORD_FOUND")%></label>
                                                                    </div>
                                                                </div>
                                                            </EmptyDataTemplate>
                                                            <Columns>
                                                                <asp:BoundField DataField="Id" Visible="false" HeaderText="<%$Resources:ID %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="20%" ItemStyle-Width="20%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                                                <asp:BoundField DataField="UniversalPlayerId" HeaderText="<%$Resources:PLAYER_ID %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="20%" ItemStyle-Width="20%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                                                <asp:BoundField DataField="PlayerName" HeaderText="<%$Resources:PLAYER_NAME %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="20%" ItemStyle-Width="30%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />

                                                                <asp:TemplateField Visible="true" HeaderStyle-Width="5%" ItemStyle-Width="5%" HeaderText="<%$Resources:EARNER %>">
                                                                    <ItemTemplate>
                                                                        <div class="py-0 align-middle">
                                                                            <div class="btn-group btn-group-sm">
                                                                                <asp:CheckBox ID="chkEarner" DataField="IsEarner" runat="server" Checked='<%# Eval("IsEarner") %>' />
                                                                            </div>
                                                                        </div>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField Visible="true" HeaderStyle-Width="5%" ItemStyle-Width="5%" HeaderText="<%$Resources:REDEEMER %>">
                                                                    <ItemTemplate>
                                                                        <div class="py-0 align-middle">
                                                                            <div class="btn-group btn-group-sm">
                                                                                <asp:CheckBox ID="chkRedeemer" DataField="IsRedeemer" runat="server" Checked='<%# Eval("IsRedeemer") %>' />
                                                                            </div>
                                                                        </div>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField Visible="true" HeaderStyle-Width="5%" ItemStyle-Width="5%" HeaderText="Action">
                                                                    <ItemTemplate>
                                                                        <div class="py-0 align-middle">
                                                                            <div class="btn-group btn-group-sm">
                                                                                <asp:LinkButton ID="btnDelete" CssClass="btn btn-danger" runat="server" Text='<%$Resources:DELETE %>' OnClick="btnDelete_Click" />
                                                                            </div>
                                                                        </div>
                                                                        <asp:HiddenField ID="hdnRowIndex" runat="server" Value='<%# Container.DataItemIndex + 1 %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField Visible="true" HeaderStyle-Width="5%" ItemStyle-Width="5%">
                                                                    <HeaderTemplate>
                                                                        <asp:LinkButton ID="lnkDownload" runat="server" CssClass="linkButtonDisabled" ToolTip="<%$Resources:DOWNLOAD %>"  OnClick="lnkDownload_Click">
                                                                        <i class="fa fa-solid fa-download"></i>
                                                                        </asp:LinkButton>
                                                                    </HeaderTemplate>
                                                                </asp:TemplateField>

                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-12 text-center" style="color: red">
                                                        <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="card-footer text-right">
                                                <asp:Button ID="CancelBtn" runat="server" Text="<%$Resources:CANCEL %>" CssClass="btn btn-sm btn-secondary" OnClick="btnBack_Click" />
                                                <asp:Button ID="SaveBtn" runat="server" Text="<%$Resources:SAVE %>" CssClass="btn btn-sm btn-info" OnClick="SaveBtn_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                    </ContentTemplate>
                    <%--<Triggers>
                        <asp:PostBackTrigger ControlID="lnkDownload" />
                    </Triggers>--%>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hdnRowIndex" runat="server" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/Popper.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>
    <link href="CSS/manage-group.css" rel="stylesheet" />
    <script src="JS/utility.js" type="text/javascript"></script>

    <script type="text/javascript">
        function ShowLoadButton() {
        document.getElementById("authorizing").style.display = "block";
        document.getElementById("<%=SearchBtn.ClientID%>").style.display = "none";
    }
    </script>
    <style type="text/css">
    .linkButtonDisabled[disabled="disabled"]:hover
    {
        cursor: default;
    }
</style>

</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="cpScripts" runat="server">

    <link href="CSS/manage-group.css" rel="stylesheet" />


</asp:Content>
