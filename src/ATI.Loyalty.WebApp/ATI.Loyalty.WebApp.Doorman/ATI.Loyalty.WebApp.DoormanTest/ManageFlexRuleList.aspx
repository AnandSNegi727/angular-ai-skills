<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageRewardsRuleList.aspx.cs" Inherits="DoormanTest.ManageRewardsRuleList" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
       <%-- <asp:ScriptManager ID="ScriptManager1" runat="server" />--%>

    <input type="hidden" id="Hidden3" value="0" runat="server" />
    <input type="hidden" id="personId" value="2" runat="server" />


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
    <div class="GoLeft" style="width:220px;">
    <span>Manage Rewards Rule</span>
    </div>
     <asp:ImageButton ID="btnAddRewardsRule" runat="server" style="float:right; "
                     ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" onclick="btnAddRewardsRule_Click" 
        />
</div>

    <asp:ScriptManager ID="sm" EnablePartialRendering="true" runat="server">
        <Scripts>
            <asp:ScriptReference Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Name="Infragistics.Web.UI.SharedScripts.igDragDrop.js" />
		</Scripts>
    </asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <div class="NewLine" id="dropDestination">
        <ig:WebDataGrid ID="wdgList" runat="server" Height="350px" Width="100%" 
            AutoGenerateColumns="False">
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
                        <asp:ImageButton ID="btnRewardsRuleEdit" runat="server" 
                            ImageUrl="~/Images/buttonEdit.png" OnClick="btnRewardsRuleEdit_Click" 
                            Visible="<%# NotActive() %>" />
                        <asp:ImageButton ID="btnRewardsRuleDelete" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png" OnClick="btnRewardsRuleDelete_Click"
                            Visible="<%# NotInactive() %>" />
                    </ItemTemplate>
                    <Header Text="Command" />
                </ig:TemplateDataField>
            </Columns>
            <AutoPostBackFlags HeaderCheckBoxChecked="True" />
            <Behaviors>
                <ig:Filtering>
                </ig:Filtering>
            </Behaviors>
        </ig:WebDataGrid>
    </div>
    <asp:LinkButton ID="person" runat="server" CssClass="HideButton" onclick="person_Drag" />
            </ContentTemplate>
    </asp:UpdatePanel>
    
</div>
<asp:HiddenField ID="hidStatus" runat="server" />

<script type="text/javascript">
    var _dd;
    var rowToMove;
    alert(1);
    Sys.Application.add_load(app_loaded);
    alert(2);

    function app_loaded() {
        _dd = new $IG.DragDropBehavior();

        alert(3);
        _dd.get_events().addDragMoveHandler(move);
        _dd.get_events().addDropHandler(drop);

        alert(4);
        var datagrid = $find("wdgList");
        alert(5);
        var datagridrows = datagrid.get_rows()
        alert(6);
        var count = datagridrows.get_length();

        for (var i = 0; i < count; i++) {
            var row = datagridrows.get_row(i).get_element();
            _dd.addSourceElement(row);
            _dd.addTargetElement(row);
        }


        _dd.addTargetElement($get("dropDestination"), true);
    }

    function move(sender, eventArgs) {
        var datagrid = $find("dropDestination");

        var manager = eventArgs.get_manager();


        var targetRow = manager.get_target().element;

        targetRow.style.color = "red"
    }


    function drop(sender, eventArgs) {
        var source = eventArgs.get_manager().get_source().element;

        var id;

        var manager = eventArgs.get_manager();

        var targetRow = manager.get_target().element;

        alert(source.rowIndex);

        alert(targetRow.rowIndex);

        var hiddenfield3 = document.getElementById("Hidden3");
        hiddenfield3.value = targetRow.rowIndex;

        $get("<%= personId.ClientID %>").value = source.cells[0].innerHTML;
        __doPostBack("person", "");
    }
    
    </script>


</asp:Content>
