<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayerArchivalStatus_Popup.aspx.cs" Inherits="HA.HALo.WebApp.PlayerArchivalStatus_Popup" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit, Version=19.1.0.0, Culture=neutral, PublicKeyToken=28f01b0e84b6d53e" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="JS/jquery-ui.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>    
    <link href="Themes/custom.css" rel="stylesheet" />
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            $('.window #close').click(function () {
                $('#mask').hide();
                $('.window').hide();

            });                   
            $('.window #button').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });            
        });

        function RecoverDisplayStatus()
        {    
            parent.changeModalTitle('lgCommonModalPopup1', '<%=Localize("titleName")%>');
            document.getElementById('tbstatus').style.display = "none";
            document.getElementById('dvPlayerArchival').style.display = "none"; 
            document.getElementById('dvVerification').style.display = "block";                   
        }

        function DisplayStatus(VarMsg) {
           document.getElementById('tbstatus').style.display = "block";
            document.getElementById('dvPlayerArchival').style.display = "none"; 
            document.getElementById('dvVerification').style.display = "none"; 
            var remainderTimer;
            clearTimeout(remainderTimer);           
            var miliExpTime = 5 * 1000;              
            document.getElementById("<%=lblstatusOverlay.ClientID%>").innerText = VarMsg;             
            remainderTimer = setTimeout("Success()", miliExpTime);
            $('#archiveLoder').hide();
        }

        function Success() {
            parent.window.location.replace("PlayerDashBoard.aspx?UPlayerId=" + padZero('<%=Session["str_UniversalPlayerID"].ToString() %>') + '&PlayerId=' + '<%= Session["PlayerID"].ToString()%>' + '&searched=true');
            parent.hideModalPopup('lgCommonModalPopup1');  
            
        }
        function EditSuccess() {
            parent.window.location.replace("EnrollNewPlayer.aspx?Mode=Edit");
            parent.hideModalPopup('lgCommonModalPopup1');
        }
        function ShowProgress() {
            var spinner = document.getElementById("pagespinner");
            spinner.style.display = "block";
        }
        function padZero(UID) {
            UID = UID + '';
            return UID.length >= 9 ? UID : new Array(9 - UID.length + 1).join('0') + UID;
        }
       
    </script>
</head>
<body>
    <form id="frmLogin" runat="server">
        <div class="row" id="tbstatus" style="margin: 14%; display: none;">
            <div class="col text-center">
                <asp:Label ID="lblstatusOverlay" Font-Bold="true" runat="server"></asp:Label>
                <div class="p-1"></div>
                <img alt="archiveLoader" id="archiveLoder" src="Images/ajax-loader-black.gif" />
                <div class="p-1"></div>
                <asp:Button ID="btnStatusOk" OnClientClick="Success();" runat="server" Text="Ok" CssClass="btn btn-sm btn-info align-content-center" />
            </div>
        </div>
        <div id="dvPlayerArchival" style="height: 300px; vertical-align: top;">
            <div class="login-bg">
                <div class="modal-body">
                    <div class="row">
                        <div class="col-4 col-md-4">
                            <asp:Label ID="lblPlayerActivity" runat="server" Text="<%$ Resources: LastPlayerActivity %>"></asp:Label>
                        </div>
                        <div class="col-4 col-md-4">
                            <asp:TextBox ID="txtPlayerActivity" CssClass="form-control form-control-sm" ReadOnly="true" runat="server" Width="88%"></asp:TextBox>
                        </div>

                    </div>

                    <div id="dvAuthorise" class="form-group row text-left" style="margin-top: 4%" runat="server">
                        <div id="dvPass" class="col-4" runat="server">
                            <asp:Label ID="lblPassword" Text="<%$Resources:PASSWORD %>" runat="server"></asp:Label>
                            <asp:TextBox ID="TxtAuthorisationPwd" autocomplete="new-password" runat="server" TextMode="Password" placeholder="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:Label ID="reqPass" Text="<%$Resources:REQUIRED %>" runat="server" CssClass="error"></asp:Label>
                        </div>
                        <div id="dvReason" class="col-4" runat="server">
                            <asp:Label ID="lblReason" runat="server" Text="<%$Resources:REASON %>"></asp:Label>
                            <asp:DropDownList ID="ddlReasons" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                            <asp:Label ID="reqReason" Text="<%$Resources:REQUIRED %>" runat="server" CssClass="error"></asp:Label>
                        </div>
                        <div id="dvComment" class="col-4" runat="server">
                            <asp:Label ID="lblComment" runat="server" Text="<%$Resources:COMMENT %>"></asp:Label>
                            <asp:TextBox ID="TxtAuthComment" runat="server" TextMode="MultiLine" Rows="1" CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:Label ID="reqComment" Text="<%$Resources:REQUIRED %>" runat="server" CssClass="error"></asp:Label>
                        </div>
                    </div>

                    <div id="dvMessage" class="form-group row" runat="server">
                        <div class="col-12 text-center">
                            <asp:Label ID="lbl_Message" runat="server" CssClass="error"></asp:Label>
                            <asp:HiddenField ID="hdUniversalPlayerId" runat="server" />
                            <asp:HiddenField ID="hdPlayerId" runat="server" />
                        </div>
                    </div>

                    <div class="row justify-content-center">
                        <div class="col-1 align-self-center">
                            <div id="pagespinner" style="display: none;">
                                <img src="Images/ajax-loader-black.gif" />
                            </div>
                        </div>
                    </div>

                </div>

                <div class="modal-footer">
                    <asp:Button ID="btnArchive" runat="server" Text="<%$ Resources: ArchivePlayer %>" CssClass="btn btn-sm btn-info" OnClick="btnArchivePlayer_Click" OnClientClick="ShowProgress();" autopostback="false" />
                    <asp:Button ID="btnRecover" runat="server" Text="<%$ Resources: RecoverPlayer %>" CssClass="btn btn-sm btn-info" Visible="false" OnClick="btnUnarchivePlayer_Click" OnClientClick="ShowProgress();"/>
                    <asp:Button ID="btnNotArchive" runat="server" Text="<%$ Resources: DoNotArchivePlayer %>" CssClass="btn btn-sm btn-secondary" OnClick="btnNotArchivePlayer_Click" />
                </div>

                <div id="ViewDetailModalNonComp" class="modal fade" role="dialog">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header bg-info">
                                <h4 class="modal-title"></h4>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
     
       <div class="row" id="dvVerification" style="height: 270px; vertical-align: top;">                              
            <div class="modal-body">
                    <div class="row">
                        <div class="col-8">
                            <asp:Label ID="lbltitle" runat="server" Text="<%$ Resources: AddressID %>"></asp:Label>
                           <span id="spnTitle" style="display:none;"><%=Localize("titleName") %></span>
                        </div>
                    </div>
                     <div id="dvaddress" class="form-group row text-left" style="margin-top: 4%" runat="server">
                        <div class="col-2">
                            <asp:Label ID="lblAddress" Text="<%$ Resources: Address %>"  runat="server"></asp:Label>                                                
                         </div>
                         <div class="col-4">
                          <asp:TextBox ID="txtAddress" TextMode="MultiLine" Rows="1" CssClass="form-control form-control-sm" Width="135%" ReadOnly="true" runat="server"></asp:TextBox>
                        </div>
                    </div>
                    <div id="dvid" class="form-group row text-left" style="margin-top: 4%" runat="server">
                        <div class="col-2">
                            <asp:Label ID="lblID" runat="server" Text="<%$ Resources: ID %>"></asp:Label>
                        </div>
                         <div class="col-4">
                            <asp:TextBox ID="txtID" CssClass="form-control form-control-sm" width="135%" ReadOnly="true" runat="server" ></asp:TextBox>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="btnEdit" runat="server" Text="<%$ Resources: Edit%>" CssClass="btn btn-sm btn-info" OnClientClick="EditSuccess();"/>
                        <asp:Button ID="btnConfirm" runat="server" Text="<%$ Resources: Confirm%>" CssClass="btn btn-sm btn-secondary" OnClientClick="Success();"/>
                        <asp:Button ID="btnSkip" runat="server" Text="<%$ Resources: Skip%>" CssClass="btn btn-sm btn-secondary" OnClientClick="Success();"/>
                   </div>
            </div>
       </div>               
    </form>
</body>
</html>
