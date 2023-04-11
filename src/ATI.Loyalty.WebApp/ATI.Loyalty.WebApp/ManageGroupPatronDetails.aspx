<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" ValidateRequest="false" AutoEventWireup="true" CodeBehind="ManageGroupPatronDetails.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageGroupPatronDetails" %>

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
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row">
                                                    <div class="col-10 col-md-10">
                                                        <%--   <uc1:uc_ManageGroupTabs runat="server" ID="uc_ManageGroupTabs" />--%>
                                                    </div>
                                                    <div class="col-2 col-md-2" style="margin-top: 10PX; position: relative; text-align: right;">
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:Label ID="lblGroupName" runat="server"  Text='<%$Resources:UNIVERSAL_ID %>'></asp:Label>
                                                        <asp:TextBox ID="txtGroupName" CssClass="form-control form-control-sm disabled" runat="server" />
                                                    </div>
                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:Label ID="lblGroupType" runat="server" Visible="false" Text='Player Name'></asp:Label>
                                                        <asp:TextBox ID="txtGroupType" CssClass="form-control form-control-sm" Visible="false" runat="server" />
                                                    </div>
                                                    <div class="form-group col-3 col-md-3" style="padding-top: 24px;">
                                                        <asp:Label ID="Label1" Visible="false" runat="server"></asp:Label>
                                                        <asp:CheckBox ID="CheckBox1" runat="server" Visible="false" CssClass="form-control-sm" Text="Earner" />

                                                        <asp:Label ID="Label2" runat="server"></asp:Label>
                                                        <asp:CheckBox ID="CheckBox2" runat="server" Visible="false" CssClass="form-control-sm" Text="Redeemer" />

                                                    </div>
                                                    <div class="col-3 col-md-3"  style="padding-top: 23px;">
                                                        <asp:Button ID="Button1" runat="server" Text="<%$Resources:SEARCH %>" Visible="false" CssClass="btn btn-sm btn-info" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col gridview">
                                                        <asp:GridView runat="server" ID="gvPlayers" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" AllowPaging ="true"
                                                            PageSize="10" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5"
                                                            DataKeyNames="Id" SelectedIndex="-1" GridLines="None" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap"
                                                            OnRowDataBound="gvPlayers_RowDataBound" OnPageIndexChanging="gvPlayers_PageIndexChanging">
                                                            <EmptyDataTemplate>
                                                                <div class="row">
                                                                    <div class="col text-center">
                                                                        <label class="text-danger"><%=Localize("NO_RECORD_FOUND")%></label>
                                                                    </div>
                                                                </div>
                                                            </EmptyDataTemplate>
                                                            <Columns>
                                                                <asp:BoundField DataField="Id" Visible="false" HeaderText="<%$Resources:ID %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="20%" ItemStyle-Width="20%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                                                <asp:BoundField DataField="UniversalPlayerId" HeaderText="<%$Resources:UNIVERSAL_ID %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="20%" ItemStyle-Width="20%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                                                <asp:BoundField DataField="PlayerName" HeaderText="<%$Resources:PLAYER_NAME %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="20%" ItemStyle-Width="30%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                                                <asp:BoundField DataField="Earner" HeaderText="<%$Resources:EARNER %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="20%" ItemStyle-Width="20%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                                                <asp:BoundField DataField="Redeemer" HeaderText="<%$Resources:REDEEMER %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="20%" ItemStyle-Width="20%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-12 text-center" style="color:red">
                                                        <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                            </div>

                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnDownloadList" runat="server" Text="<%$Resources:DOWNLOAD_LIST %>" CssClass="btn btn-sm btn-info" OnClick="btnDownloadList_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnDownloadList" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>


    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/Popper.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>
    <link href="CSS/manage-group.css" rel="stylesheet" />

</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="cpScripts" runat="server">

    <link href="CSS/manage-group.css" rel="stylesheet" />


</asp:Content>
