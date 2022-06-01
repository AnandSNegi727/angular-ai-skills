<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TieredCommission.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.TieredCommission" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <%--<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.7.2/jquery.min.js"></script>--%>
    <%-- <script src="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.9/jquery-ui.js" type="text/javascript"></script>--%>
    <style type="text/css">
        .dvLeft-Tier
        {
            background-color: #424342;
            color: white;
            height: 40px;
        }
        .Left-Container
        {
            width: 28%;
            float: left;
        }
        .body
        {
            margin: 0;
        }
        .dvLeft-Tier a
        {
            color: white;
            padding-left: 4px;
            padding-right: 4px;
        }
        .textbox
        {
            margin-left: 13%;
            height: 18px;
            width: 65%;
        }
        .textArea
        {
            margin-left: 3%;
            height: 50px;
            width: 65%;
        }
        .dvCommissionContnt
        {
            padding-top: 2%;
        }
        .select
        {
            width: 20%;
            margin-left: 2%;
            height: 23px;
        }
        .comm-btn
        {
            float: right;
            padding-right: 6%;
            padding-top: 7%;
        }
        .comm-btn > button
        {
            width: 58px;
            height: 22px;
        }
    </style>
    <script type="text/javascript">
        function StopParent() {
            parent.idStopTimer.click();
        }

        function AddTier() {
            var dialogBox = document.getElementById("dialogBox");
            dialogBox.style.display = "block";
        }

        function ClosePopup() {

            document.getElementById("txtMinAverageRange").value = "";
            document.getElementById("txtMaxAverageRange").value = "";
            document.getElementById("txtCommissionPerCutomer").value = "";

            var dialogBox = document.getElementById("dialogBox");
            dialogBox.style.display = "none";
        }




        //        $(function () {
        //            $("#dialogBox").dialog({

        //            }).Show();
        //        });

    </script>
</head>
<body class="body">
    <form id="form1" runat="server">
    <asp:ScriptManager ID="scrMgr" runat="server">
    </asp:ScriptManager>
    <div id="dvLeftContainer" class="Left-Container">
        <div class="dvLeft-Tier">
            <div style="float: left; padding-top: 5%; padding-left: 5%;">
                Tier Commission Type
            </div>
            <div style="float: right; padding-top: 5px; padding-left: 8px;">
                <img src="Images/addNewIcon.png" alt="Add Tier" style="width: 31px; padding-left: 10px;
                    cursor: pointer;" />
            </div>
        </div>
        <div class="dvLeft-Tier">
            <div style="float: left; padding-left: 8px;">
                <asp:TextBox runat="server" ID="txtCommission"></asp:TextBox>
            </div>
            <div style="float: right; padding-right: 4%;">
                <img src="Images/icon-filter.png" />
            </div>
        </div>
        <div style="height: 30%; border-right: 1px solid #808080; padding-top: 20%; padding-bottom: 60%;">
            <asp:ListView ID="ListView1" runat="server">
                <LayoutTemplate>
                    <ul>
                        <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                    </ul>
                </LayoutTemplate>
                <ItemTemplate>
                    <li>
                        <asp:LinkButton ID="lnkList" runat="server" CommandArgument='<%#Eval("Id") %>' Text='<%#Eval("Name") %>'></asp:LinkButton>
                    </li>
                </ItemTemplate>
                <%--<EmptyDataTemplate>
                    <p>
                        Nothing here.</p>
                </EmptyDataTemplate>--%>
            </asp:ListView>
        </div>
        <div class="dvLeft-Tier">
            <div style="padding-top: 5%; padding-left: 10%;">
                <asp:LinkButton ID="LinkButton1" runat="server">Active</asp:LinkButton>
                |
                <asp:LinkButton ID="LinkButton2" runat="server">Inactive</asp:LinkButton>
                |
                <asp:LinkButton ID="LinkButton3" runat="server">All</asp:LinkButton>
            </div>
        </div>
    </div>
    <div id="dvRightContainer" style="float: left; width: 72%;">
        <div class="dvLeft-Tier">
            <div style="padding-top: 10px; padding-left: 3px;">
                Tier Commission Detail
            </div>
        </div>
        <div id="dvCommissionContnt" class="dvCommissionContnt">
            <div style="width: 60%; padding-left: 2%; float: left;">
                <div style="float: left;">
                    <b>Name:</b></div>
                <asp:TextBox runat="server" CssClass="textbox" ID="TextBox1"></asp:TextBox>
            </div>
            <div>
                <div style="float: left;">
                    <b>Property:</b></div>
                <asp:DropDownList CssClass="select" ID="DropDownList1" runat="server">
                </asp:DropDownList>
            </div>
        </div>
        <div class="dvCommissionContnt">
            <div style="width: 60%; padding-left: 2%; float: left;">
                <div style="float: left;">
                    <b>Description:</b></div>
                <asp:TextBox runat="server" CssClass="textArea" ID="TextBox2" TextMode="MultiLine"></asp:TextBox>
            </div>
            <div>
                <div class="comm-btn">
                    <asp:Button ID="Button1" CssClass="btn small" runat="server" Text="Add" OnClientClick="AddTier();"
                        OnClick="Button1_Click" />
                </div>
            </div>
        </div>
        <div id="dvGrid" style="margin-left: 4px; margin-right: 4px;">
            <asp:UpdatePanel ID="upPnlGrid" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:GridView runat="server" ID="grdTieredCommission" AllowSorting="true" ShowHeaderWhenEmpty="true"
                        AllowPaging="True" PageSize="10" CssClass="gridView W200" PagerSettings-Visible="True"
                        AutoGenerateColumns="False" ShowFooter="True" GridLines="None" Width="100%" AlternatingRowStyle-BackColor="LightGray"
                        Border="1" HeaderStyle-CssClass="header">
                        <%--OnRowCommand="grdTieredCommission_RowCommand"--%>
                        <EmptyDataTemplate>
                            No record available
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:BoundField DataField="MinAvgRange" ShowHeader="true" Visible="true" HeaderText="Min Avg Range" />
                            <asp:BoundField DataField="MaxAvgRange" ShowHeader="true" Visible="true" HeaderText="Max Avg Range" />
                            <asp:BoundField DataField="CommissionValue" ShowHeader="true" Visible="true" HeaderText="Commission Value Per Customer" />
                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink1" runat="server"><img src="Images/icon-clear.png" /></asp:HyperLink>
                                    <%-- <asp:ImageButton ID="imgDelete" runat="server" CommandArgument='<%#Eval("MinAvgRange")%>'
                                CommandName="Delete" ImageUrl="Images/icon-clear.png" />--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSave" EventName="Click" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
        <div style="padding-top: 4%">
            <div style="float: left;">
                <asp:CheckBox ID="CheckBox1" runat="server" />
                <span><b>Active</b></span>
            </div>
            <div>
                <asp:Button ID="Button3" runat="server" CssClass="btn small" Text="Save" Style="width: 58px;
                    height: 23px; margin-right: 1%; float: right;" OnClick="Button3_Click" />
                <asp:Button ID="Button2" runat="server" CssClass="btn small" Text="Cancel" Style="width: 58px;
                    height: 23px; float: right;" />
            </div>
        </div>
    </div>
    <div class="dialog" id="dialogBox" style="height: 35%; top: -194.5px; display: none;
        width: 75%">
        <div class="popup-header bg-color" id="dialogHeader">
            <span id="hd">Add Tier</span> <a tabindex="-32768" title="Close" class="close-link"
                onclick="ClosePopup();" id="close">Close</a></div>
        <div>
            <table style="width: 100%">
                <tr>
                    <td>
                        <asp:Label ID="lblMminAverageRange" Text="Min Average Range" runat="server"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblMaxAverageRange" Text="Max Average Range" runat="server"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblCommissionPerCutomer" Text="Commisson Value per Customer" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtMinAverageRange" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="txtMaxAverageRange" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="txtCommissionPerCutomer" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        &nbsp;
                        <div>
                        </div>
                    </td>
                </tr>
            </table>
            <div style="clear: both;">
                <br />
            </div>
            <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine">
                <div class="GoRight">
                    <asp:Button ID="btnSave" runat="server" CssClass="btn small" Text="Save" OnClick="btnSave_Click" />
                    <asp:Button ID="btnCancel" runat="server" CssClass="btn small" OnClientClick="ClosePopup();"
                        Text="Cancel" />
                </div>
            </asp:Panel>
        </div>
        <div class="dialog-content-page" id="dialogFooter">
        </div>
    </div>
    </form>
</body>
</html>
