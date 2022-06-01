<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="SoftMessageTable.aspx.cs" Inherits="ATI.Loyalty.WebApp.SoftMessageTable"%>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<%--<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
--%>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="main-content">
       <asp:UpdatePanel ID="UpdSoftMsg" runat="server">
                <ContentTemplate>
                    <ig:WebDataGrid ID="wdgSoftMessage" runat="server" Width="99.8%" Height="100%"
                        InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                        Border="0" CellPadding="0" DataKeyFields="SystemMessageID" key="SystemMessageID" OnRowUpdating="wdgSoftMessage_RowUpdating"
                        StyleSetName="Default" OnRowAdding="wdgSoftMessage_RowAdding" >
                        <Columns>
                            <ig:BoundDataField DataFieldName="SystemMessageID" Key="SystemMessageID" Width="100px">
                                <Header Text="Message ID" CssClass="grid-header" ></Header>                                
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="MessageTypeName" Key="MessageTypeName" Width="100px" >
                                <Header Text="Message Type" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="MessageDuration" Key="MessageDuration" Width="100px" >
                                <Header Text="Frequency" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="MessageDescription" Key="MessageDescription" Width="175px" >
                                <Header Text="Message Description" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="SystemMessage" Key="SystemMessage" Width="175px" >
                                <Header Text="Message Text" CssClass="grid-header"></Header>
                            </ig:BoundDataField>  
                             <ig:TemplateDataField Key="lnkButton">
                                <ItemTemplate>
                                      <asp:HiddenField runat="server" ID="hdnMessageConfigID" Value='<%# Eval("MessageConfigID") %>' />
                                      <asp:HiddenField runat="server" ID="hdnMessageTypeID" Value='<%# Eval("MessageTypeID") %>' />                   
                                    
                                </ItemTemplate>
                            </ig:TemplateDataField>                          
                            </Columns>
                        <Behaviors>
                            <ig:Activation />
                            <ig:EditingCore>
                                <Behaviors>
                                    <ig:CellEditing  >
                                        <ColumnSettings>
                                            <ig:EditingColumnSetting ColumnKey="SystemMessageID" ReadOnly="true" />
                                            <ig:EditingColumnSetting ColumnKey="MessageTypeName" EditorID="ddlMsgType"/>
                                            <ig:EditingColumnSetting ColumnKey="MessageDuration" />
                                            <ig:EditingColumnSetting ColumnKey="MessageDescription" EditorID="TxtedtrMsgDesc"/>
                                            <ig:EditingColumnSetting ColumnKey="SystemMessage" EditorID="TxtedtpMsgText" />
                                         </ColumnSettings>
                                    </ig:CellEditing>
                           <%-- <ig:RowAdding EnableInheritance="true" Alignment="Top" >
                                <ColumnSettings>
                                     <ig:RowAddingColumnSetting ColumnKey="SystemMessageID" ReadOnly="true" />
                                     <ig:RowAddingColumnSetting ColumnKey="MessageTypeName" EditorID="ddlMsgType" />
                                     <ig:RowAddingColumnSetting ColumnKey="MessageDuration" />
                                     <ig:RowAddingColumnSetting ColumnKey="MessageDescription" EditorID="TxtedtrMsgDesc" />
                                     <ig:RowAddingColumnSetting ColumnKey="SystemMessage" EditorID="TxtedtpMsgText" />
                                </ColumnSettings>
                            </ig:RowAdding>
--%>                               </Behaviors>
                            </ig:EditingCore>                                
                            <ig:Selection CellClickAction="Row" RowSelectType="Single">
                                <SelectionClientEvents RowSelectionChanged="onRowSelectionChanged" />
                            </ig:Selection>                          
                            
                            <ig:Paging PageSize="20">
                            </ig:Paging>
                            <ig:Filtering EnableInheritance="True">
                            </ig:Filtering>
                        </Behaviors>
                        <EditorProviders>
                            <ig:DropDownProvider ID="ddlMsgType" EditorControl-EnableAutoCompleteFirstMatch="False" EditorControl-EnableAutoFiltering="Client">
                                <EditorControl ID="EdtrMsgType" DisplayMode="DropDown" DropDownContainerMaxHeight="200px"
                                    EnableAnimations="False" EnableDropDownAsChild="False" TextField="MessageTypeName" ValueField="MessageTypeID"
                                    Width="100px">
                                    <DropDownItemBinding TextField="MessageTypeName" ValueField="MessageTypeID" />
                                </EditorControl>
                            </ig:DropDownProvider>
                            <ig:TextEditorProvider ID="TxtedtpMsgText">
                                    <EditorControl ID="EdtrMsgtxt" TextMode="MultiLine" Width="175px">                                     
                                    </EditorControl>
                            </ig:TextEditorProvider>
                            <ig:TextEditorProvider ID="TxtedtrMsgDesc">
                                    <EditorControl ID="EdtrMsgDesc" TextMode="MultiLine" Width="175px"> 
                                    </EditorControl>
                            </ig:TextEditorProvider>
                        </EditorProviders>
                    </ig:WebDataGrid>
                </ContentTemplate>
            </asp:UpdatePanel>
            &nbsp;
                <script type="text/javascript" language="javascript">                

                function onRowSelectionChanged(sender, eventArgs) {
                    var rows = eventArgs.getSelectedRows();
                    var selectedRow = rows.getItem(0);
                    if (selectedRow) {
                        selectedDataKey = selectedRow.get_dataKey();
                    }
 
                }
            

            </script>
            
      
    </div>
</asp:Content>
