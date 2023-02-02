<%@ Page Title="" Language="C#" MasterPageFile="~/Puma.Master" AutoEventWireup="true" CodeBehind="ManageRewardsRuleList1.aspx.cs" Inherits="DoormanTest.ManageRewardsRuleList1" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <%--<asp:ScriptManager ID="ScriptManager1" runat="server" />--%>
<div class="WFull HFull">
     <asp:ImageButton style="float:left; padding-top:0px; margin-left:0px; " 
            ID="btnActive" runat="server" 
            ImageUrl="~/Images/buttonActive.png" onclick="btnActive_Click" />
     <asp:ImageButton style="float:left; padding-top:0px; margin-left:-30px;  " 
            ID="btnPendingApproval" runat="server" 
            ImageUrl="~/Images/buttonAwaitingApproval.png" 
        onclick="btnPendingApproval_Click" />
     <asp:ImageButton style="float:left; padding-top:0px; margin-left:-30px;  " 
            ID="btnInDevelopment" runat="server" 
            ImageUrl="~/Images/buttonInDevelopment.png" 
        onclick="btnInDevelopment_Click" />
     <asp:ImageButton style="float:left; padding-top:0px; margin-left:-28px;  " 
            ID="btnInactive" runat="server" 
            ImageUrl="~/Images/buttonInactive.png" onclick="btnInactive_Click" />
    <div class="NewLine"></div>
<div class="SubHeader RevColor H26">
    <span class="GoLeft">Manage Rewards Rule</span>
     <asp:ImageButton ID="btnAddRewardsRule" runat="server" style="float:right; "
                     ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" onclick="btnAddRewardsRule_Click" 
        />
</div>
    <asp:HiddenField ID="hidSourceID" runat="server" />
    <asp:HiddenField ID="hidTargetID" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div id="dropDestination" class="NewLine">
                <ig:WebDataGrid ID="wdgList" runat="server" Height="410px" Width="100%" 
                    AutoGenerateColumns="False" DataSourceID="odsRule">
                    <Columns>
                        <ig:BoundDataField DataFieldName="RuleID" Key="RuleID" Width="60px">
                            <Header Text="RuleID" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="RuleName" Key="RuleName">
                            <Header Text="RuleName" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="ActivationDate" Key="ActivationDate" 
                            Width="80px">
                            <Header Text="ActivationDate" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="DeactivationDate" Key="DeactivationDate" 
                            Width="80px">
                            <Header Text="DeactivationDate" />
                        </ig:BoundDataField>
        <%--                <ig:BoundDataField DataFieldName="CreatedDate" Key="CreatedDate" Width="60px">
                            <Header Text="CreatedDate" />
                        </ig:BoundDataField>--%>
                        <ig:BoundCheckBoxField DataFieldName="CombinableFlag" Key="CombinableFlag" 
                            Width="40px">
                            <Header Text="Combinable" />
                        </ig:BoundCheckBoxField>
                        <ig:TemplateDataField Key="TemplateField_0" Width="60">
                            <ItemTemplate>
                                <asp:Button ID="btnRewardsRuleEdit" runat="server" Text="" Visible="<%# NotActive() %>"
                                    onclick="btnRewardsRuleEdit_Click" CssClass="btnGridEdit" />
                                <asp:Button ID="btnRewardsRuleDelete" runat="server" Text="" Visible="<%# NotInactive() %>" 
                                    onclick="btnRewardsRuleDelete_Click" CssClass="btnGridDelete" />
                            </ItemTemplate>
                            <Header Text="Command" />
                        </ig:TemplateDataField>
                    </Columns>
                    <Behaviors>
                        <ig:Filtering>
                        </ig:Filtering>
                        <ig:Paging>
                        </ig:Paging>
                    </Behaviors>
                </ig:WebDataGrid>
            </div>
            <asp:ObjectDataSource ID="odsRule" runat="server" SelectMethod="ListRules" 
                TypeName="ATI.Loyalty.Rewards.DAL.RulesDAL">
                <SelectParameters>
                    <asp:SessionParameter DefaultValue="1" Name="ruleStatus" SessionField="RuleStatus" 
                        Type="Int64" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <asp:LinkButton ID="btnDD" runat="server" CssClass="hide" onclick="btnDD_Click" ></asp:LinkButton>
        </ContentTemplate>
    </asp:UpdatePanel>

</div>
<asp:HiddenField ID="hidStatus" runat="server" Value="1" />

<script type="text/javascript">
    var _dd;
    var rowToMove;
    Sys.Application.add_load(app_loaded);

    function app_loaded() {
        _dd = new $IG.DragDropBehavior();


        _dd.get_events().addDragMoveHandler(move);
        _dd.get_events().addDropHandler(drop);


        var datagrid = $find("<%= wdgList.ClientID %>");
        var datagridrows = datagrid.get_rows()
        var count = datagridrows.get_length();

        for (var i = 0; i < count; i++) {
            var row = datagridrows.get_row(i).get_element();
            _dd.addSourceElement(row);
            _dd.addTargetElement(row);
        }


        // _dd.addTargetElement($get("dropDestination"), true);
    }

    function move(sender, eventArgs) {
        var datagrid = $find("dropDestination");

        var manager = eventArgs.get_manager();


        var targetRow = manager.get_target().element;

        //  targetRow.style.color = "red"
    }


    function drop(sender, eventArgs) {
        var source = eventArgs.get_manager().get_source().element;

        var id;

        var manager = eventArgs.get_manager();

        var targetRow = manager.get_target().element;

        //   alert(source.rowIndex);

        // alert(targetRow.rowIndex);

        var hiddenfield3 = document.getElementById("<%= hidTargetID.ClientID %>");
        hiddenfield3.value = targetRow.cells[0].innerHTML;

        $get("<%= hidSourceID.ClientID %>").value = source.cells[0].innerHTML;
        __doPostBack("ctl00$ContentPlaceHolder1$btnDD", "");
    }
    
    </script>
</asp:Content>