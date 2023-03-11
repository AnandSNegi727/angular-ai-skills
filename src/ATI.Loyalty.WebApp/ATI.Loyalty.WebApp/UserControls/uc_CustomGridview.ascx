<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_CustomGridview.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_CustomGridview" %>
<link href="CSS/font-awesome.min.css" rel="stylesheet" />
<script type="text/javascript" src="../JS/jquery.min.js"></script>
<script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
<!-- jQuery UI 1.11.4 -->
<script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

<div id="dvGrid" class="table-responsive p-0 gridview">
    <asp:GridView ID="uc_GridView" runat="server" AllowSorting="true" ShowHeaderWhenEmpty="true"
        AutoGenerateColumns="true" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric"
        PagerSettings-PageButtonCount="5" Width="100%" Height="100%" AllowPaging="True"
        GridLines="None" CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys"
        ForeColor="Black" OnSelectedIndexChanged="OnSelectedIndexChanged"
        OnPageIndexChanging="cstmgdvw_PageIndexChanging" OnPageIndexChanged="uc_GridView_PageIndexChanged" OnRowDataBound="cstmgdvw_RowDataBound">
        <EmptyDataTemplate>
            <div class="text-center">
                <label class="text-danger font-weight-bold"><%# EmptyDataText %></label>
            </div>
        </EmptyDataTemplate>
        <Columns>
            <asp:TemplateField HeaderText="No." Visible="false" ItemStyle-CssClass="skipDownload">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblIndex"><%# Container.DataItemIndex + 1 %></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField Visible="true" HeaderStyle-Width="5%" ItemStyle-Width="5%" HeaderText="Action">
                <ItemTemplate>
                    <div class="text-right py-0 align-middle">
                        <div class="btn-group btn-group-sm">
                            <asp:LinkButton ID="btnDelete" CssClass="btn btn-danger" runat="server" Text='Delete' OnClick="btnDelete_Click" />
                            <asp:LinkButton ID="btnPositive" CssClass="btn btn-info" runat="server" Text='Redeem' OnClick="btnPositive_Click" />
                            <asp:LinkButton ID="btnNegetive" CssClass="btn btn-danger" runat="server" Text='Void' OnClick="btnNegetive_Click" />
                            <asp:CheckBox ID="chkActive" runat="server" onchange="OnCheckChanged(this)" />
                            <asp:LinkButton ID="lnkActive" runat="server" OnClick="chkActive_CheckedChanged" />
                        </div>
                    </div>
                    <asp:HiddenField ID="hdnRowIndex" runat="server" Value='<%# Container.DataItemIndex + 1 %>' />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField Visible="true" HeaderStyle-Width="5%" ItemStyle-Width="5%">
                <HeaderTemplate>
                    <asp:UpdatePanel ID="upDownload" runat="server" OnUnload="upDownload_Unload" ChildrenAsTriggers="true">
                        <ContentTemplate>
                            <asp:LinkButton ID="lnkDownload" runat="server" OnClick="lnkDownload_Click">
                                <i class="fa fa-solid fa-download"></i>
                            </asp:LinkButton>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="lnkDownload" />
                        </Triggers>
                    </asp:UpdatePanel>

                </HeaderTemplate>
            </asp:TemplateField>
        </Columns>
        <HeaderStyle Font-Bold="True" ForeColor="Black" />
    </asp:GridView>
</div>
