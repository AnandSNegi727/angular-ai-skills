<%@ Page Title="" Language="C#" MasterPageFile="~/Puma.Master" AutoEventWireup="true" CodeBehind="DragdropRule.aspx.cs" Inherits="DoormanTest.DragdropRule" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<asp:HiddenField ID="hidSourceID" runat="server" />
<asp:HiddenField ID="hidTargetID" runat="server" />
          
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Button ID="Button2" runat="server" Text="Button" onclick="Button2_Click" />
 <div id="dropDestination">
            <ig:WebDataGrid ID="wdgSource" runat="server" AutoGenerateColumns="False" 
                DataSourceID="odsRule">
                <Columns>
                  <%--  <ig:TemplateDataField Key="Id">
                        <ItemTemplate>
                            <a href="javascript:void(0);" id="source-<%# Eval("Id") %>">drag</a>
                        </ItemTemplate>
                    </ig:TemplateDataField>--%>
                    
                    <ig:BoundDataField Header-Text="Id" DataFieldName="RuleID" Key="RuleID">  
                        <Header Text="RuleID" />
                    </ig:BoundDataField>
                    <ig:BoundDataField Header-Text="First Name" DataFieldName="RuleName" 
                        Key="RuleName">
                        <Header Text="RuleName" />
                    </ig:BoundDataField>
                    <ig:BoundDataField Header-Text="Last Name" DataFieldName="ActivationDate" 
                        Key="ActivationDate">
                        <Header Text="ActivationDate" />
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="DeactivationDate" Key="DeactivationDate">
                        <Header Text="DeactivationDate" />
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="CreatedDate" Key="CreatedDate">
                        <Header Text="CreatedDate" />
                    </ig:BoundDataField>
                    <ig:BoundCheckBoxField DataFieldName="CombinableFlag" Key="CombinableFlag">
                        <Header Text="CombinableFlag" />
                    </ig:BoundCheckBoxField>
                    <ig:TemplateDataField Key="TemplateField_0">
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label><asp:Button ID="Button3"
                                runat="server" Text="Button" /><asp:Image ID="Image1" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png" />
                            <%--<asp:ImageButton ID="ImageButton1" runat="server" />--%>
                        </ItemTemplate>
                        <Header Text="TemplateField_0" />
                    </ig:TemplateDataField>
                </Columns>
            </ig:WebDataGrid>
            
           
           
            <asp:ObjectDataSource ID="odsRule" runat="server" SelectMethod="ListRules" 
                TypeName="ATI.Loyalty.Rewards.DAL.RulesDAL">
                <SelectParameters>
                    <asp:SessionParameter DefaultValue="1" Name="ruleStatus" 
                        SessionField="RuleStatus" Type="Int64" />
                </SelectParameters>
            </asp:ObjectDataSource>
            
           
           
            </div>
            
            <asp:LinkButton ID="btnDragDrop" runat="server" CssClass="hide" 
                onclick="btnDragDrop_Click" />
            
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:Button ID="Button1" runat="server" Text="Button" onclick="Button1_Click" />    
    </form>

</body>
<script type="text/javascript">
    var _dd;
    var rowToMove;
    Sys.Application.add_load(app_loaded);

    function app_loaded() {
        _dd = new $IG.DragDropBehavior();


        _dd.get_events().addDragMoveHandler(move);
        _dd.get_events().addDropHandler(drop);


        var datagrid = $find("<%= wdgSource.ClientID %>");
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
        __doPostBack("ctl00$ContentPlaceHolder1$btnDragDrop", "");
    }
    
    </script>
</asp:Content>
