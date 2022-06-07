<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageADGroup.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageADGroup"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%--  <script language ="javascript" type="text/javascript">

   
    
function checkdefaultsitesetting()
{

var lstselsites=document.getElementById("<%=lstselectedSites.ClientID%>").value;
var _hdnvalue=document.getElementById("<%=hdnDefaultSiteId.ClientID%>").value;

//listbox selection defaultvalue
if(lstselsites==_hdnvalue)
{                                    
    document.getElementById("<%=chkDefaultSite.ClientID%>").checked=true;
     }
 else
 {
    document.getElementById("<%=chkDefaultSite.ClientID%>").checked=false;
  } 
  
}




function setdefaultsitevalue()
{
var lstselsites1=document.getElementById("<%=lstselectedSites.ClientID %>").value;
var _checkstatus=document.getElementById("<%=chkDefaultSite.ClientID %>").checked;

if(_checkstatus==true)
{
 document.getElementById("<%=hdnDefaultSiteId.ClientID %>").value=lstselsites1;
                            
 }
 else
 {
 document.getElementById("<%=hdnDefaultSiteId.ClientID %>").value="0"; 
  }
  document.getElementById('<%=lnkSaveVisible.ClientID%>').click();
}

</script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="main-content">
        <div class="grid">
            <div>
                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr class="alternate-row">
                        <td>
                            <strong>User Group Permissions</strong>
            </div>
            </td> </tr>
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblUserId" Text="User Group:" />&nbsp;
                    <asp:DropDownList ID="ddlUsergrp" runat="server" AutoPostBack="True" CssClass="ddlstyle"
                        Height="26px" Width="130px">
                    </asp:DropDownList>
                    &nbsp;
                    <asp:Button ID="Btneditfns" runat="server" Text="Edit Functions" CssClass="buttontable" />
                    &nbsp;
                    <asp:Button ID="Btneditsites" runat="server" Text="Edit Site Associations" CssClass="buttontable"
                        Width="145px" />
                    &nbsp;
                    <asp:Button ID="BtneditDept" runat="server" Text="Edit Department Associations" CssClass="buttontable"
                        Width="171px" />
                    &nbsp;
                    <asp:Button ID="BtnCancel" runat="server" Text="Cancel" CssClass="buttontable" />
                </td>
            </tr>
            <tr>
                <td id="tdfns" runat="server" visible="false">
                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr class="alternate-row">
                            <td colspan="3">
                                <strong>Add or Remove Functions</strong>
                            </td>
                        </tr>
                        <tr>
                            <td width="45%" valign="top">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td class="alternate-row" align="center">
                                            Functions NOT Granted
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="140px">
                                            <asp:ListBox ID="lstFnsNongranted" runat="server" SelectionMode="Multiple" Width="100%"
                                                Height="100%"></asp:ListBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td width="10%" align="center">
                                <asp:Button ID="BtnAdd" runat="server" Text="&gt;" CssClass="buttontable" Style="width: 50px;
                                    margin-bottom: 5px;" />
                                <br />
                                <asp:Button ID="BtnAddall" runat="server" Text="&gt;&gt;" CssClass="buttontable"
                                    Style="width: 50px; margin-bottom: 5px;" />
                                <br />
                                <asp:Button ID="Btnremove" runat="server" Text="&lt;" CssClass="buttontable" Style="width: 50px;
                                    margin-bottom: 5px;" />
                                <br />
                                <asp:Button ID="BtnRemoveall" runat="server" Text="&lt;&lt;" CssClass="buttontable"
                                    Style="width: 50px; margin-bottom: 5px;" />
                            </td>
                            <td width="45%" valign="top" align="right">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td class="alternate-row" align="center">
                                            Functions Granted
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="140px">
                                            <asp:ListBox ID="LstFnsgranted" runat="server" SelectionMode="Multiple" Width="100%"
                                                Height="100%"></asp:ListBox>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                                <asp:ImageButton ID="btnSave" runat="server" AlternateText="Save" ImageUrl="~/Images/buttonSave.png" />
                                &nbsp;
                                <asp:ImageButton ID="ImageButton1" runat="server" AlternateText="Cancel" ImageUrl="~/Images/buttonCancel.png" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td id="tdsites" runat="server" visible="false">
                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr class="alternate-row">
                            <td colspan="3">
                                <strong>Add or Remove Site Asociations</strong>
                            </td>
                        </tr>
                        <tr>
                            <td width="45%" valign="top">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td class="alternate-row" align="center">
                                            Sites NOT Associated
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="140px">
                                            <asp:ListBox ID="LstNonselectedsites" runat="server" SelectionMode="Multiple" Width="100%"
                                                Height="100%"></asp:ListBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td width="10%" align="center">
                                <asp:Button ID="BtnAddSites" runat="server" Text="&gt;" CssClass="buttontable" Style="width: 50px;
                                    margin-bottom: 5px;" />
                                <br />
                                <asp:Button ID="BtnAddAllSites" runat="server" Text="&gt;&gt;" CssClass="buttontable"
                                    Style="width: 50px; margin-bottom: 5px;" />
                                <br />
                                <asp:Button ID="BtnRemoveSites" runat="server" Text="&lt;" CssClass="buttontable"
                                    Style="width: 50px; margin-bottom: 5px;" />
                                <br />
                                <asp:Button ID="BtnRemoveAllSites" runat="server" Text="&lt;&lt;" CssClass="buttontable"
                                    Style="width: 50px; margin-bottom: 5px;" />
                            </td>
                            <td width="45%" valign="top" align="right">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td class="alternate-row" align="center">
                                            Sites Associated
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="140px">
                                            <asp:ListBox ID="lstselectedSites" runat="server" SelectionMode="Multiple" Width="100%"
                                                Height="100%" AutoPostBack="false"></asp:ListBox>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                                <input type="checkbox" id="chkDefaultSite" runat="server" name="chkDefaultSite" /><label
                                    for="chkDefaultSite">SET AS DEFAULT SITE</label>
                                <asp:LinkButton ID="lnkSaveVisible" Style="display: none;" runat="server"></asp:LinkButton>
                                <br />
                                <br />
                                <asp:ImageButton ID="ImageButton2" runat="server" AlternateText="Save" ImageUrl="~/Images/buttonSave.png" />
                                &nbsp;
                                <asp:ImageButton ID="ImageButton3" runat="server" AlternateText="Cancel" ImageUrl="~/Images/buttonCancel.png" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <asp:HiddenField ID="hdnDefaultSiteId" runat="server" />
            <tr>
                <td id="td1" runat="server" visible="true">
                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="45%" valign="top">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td class="alternate-row" align="center">
                                            NOT Associated
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="140px">
                                            <asp:ListBox ID="ListBox1" runat="server" SelectionMode="Multiple" Width="100%" Height="100%">
                                            </asp:ListBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td width="10%" align="center">
                                <asp:Button ID="Button1" runat="server" Text="&gt;" CssClass="buttontable" Style="width: 50px;
                                    margin-bottom: 5px;" />
                                <br />
                                <asp:Button ID="Button2" runat="server" Text="&gt;&gt;" CssClass="buttontable" Style="width: 50px;
                                    margin-bottom: 5px;" />
                                <br />
                                <asp:Button ID="Button3" runat="server" Text="&lt;" CssClass="buttontable" Style="width: 50px;
                                    margin-bottom: 5px;" />
                                <br />
                                <asp:Button ID="Button4" runat="server" Text="&lt;&lt;" CssClass="buttontable" Style="width: 50px;
                                    margin-bottom: 5px;" />
                            </td>
                            <td width="45%" valign="top" align="right">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td class="alternate-row" align="center">
                                            Associated
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="140px">
                                            <asp:ListBox ID="ListBox2" runat="server" SelectionMode="Multiple" Width="100%" Height="100%"
                                                AutoPostBack="false"></asp:ListBox>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                                <br />
                                <asp:ImageButton ID="ImageButton4" runat="server" AlternateText="Save" ImageUrl="~/Images/buttonSave.png" />
                                &nbsp;
                                <asp:ImageButton ID="ImageButton5" runat="server" AlternateText="Cancel" ImageUrl="~/Images/buttonCancel.png" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <asp:HiddenField ID="HiddenField1" runat="server" />
            </table>
        </div>
    </div>
    <div class="clear">
    </div>
</asp:Content>
