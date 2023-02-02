<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="HostIndicator_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.HostIndicator_Popup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Loyalty Web</title>
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        
        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <asp:UpdatePanel ID="updPanelHosts" runat="server" style="padding:2%; height:445px">
                        <ContentTemplate>
                            <asp:Panel runat="server" ID="pnlHosts">
                                <div id="hostIndicatorDiv" class="card-body scroll-y" style="height: 370px; overflow-x:hidden">
                                    <div class="row" id="divPrimaryHost" runat="server" visible="false">
                                        <div class="col-12 col-md-12">
                                            <span class="text-bold">User's Primary Hosts</span>
                                            <asp:GridView runat="server" ID="grdPrimaryHosts" Width="99%" GridLines="None" CssClass="table table-head-fixed text-wrap"
                                                AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Name">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="lnkBtnHostName" Text='<%#Eval("FirstName") %>'
                                                                CommandArgument='<%#Eval("ID") %>' OnCommand="lnkBtnHostName_OnCommand"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="HostType" HeaderText="Host Type" />
                                                    <asp:BoundField DataField="Location" HeaderText="Host Location" ItemStyle-Width="200px" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            <asp:LinkButton runat="server" ID="lnkBtnPlayerHosts" OnClick="lnkBtnPlayerHosts_Click">View Hosts in User's Location</asp:LinkButton>
                                        </div>
                                        <div class="col-6 col-md-6">
                                            <asp:LinkButton runat="server" ID="lnkBtnPlayerHostsAll" OnClick="lnkBtnPlayerHostsAll_Click">View All Hosts</asp:LinkButton>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12">
                                            <asp:GridView runat="server" ID="grdHosts" Width="99%" GridLines="None" CssClass="table table-head-fixed text-wrap"
                                                AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Name">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="lnkBtnHostName" Text='<%#Eval("FirstName") %>'
                                                                CommandArgument='<%#Eval("ID") %>' OnCommand="lnkBtnHostName_OnCommand"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="HostType" HeaderText="Host Type"/>
                                                    <asp:BoundField DataField="Location" HeaderText="Host Location" ItemStyle-Wrap="true" ItemStyle-Width="200px"  />
                                                    <asp:TemplateField HeaderText="Primary" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnHostId" runat="server" Value='<%#Eval("ID") %>' />
                                                            <asp:HiddenField ID="hdnHostTypeId" runat="server" Value='<%#Eval("HostTypeId") %>' />
                                                            <asp:HiddenField ID="hdnIsPrimary" runat="server" Value='<%#Eval("IsPrimary") %>' />
                                                            <asp:RadioButton ID="rbtnPrimary" runat="server" GroupName='<%#Eval("HostType") %>' Checked='<%#Eval("IsPrimary") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-4 col-md-4">
                                        </div>
                                        <div class="col-4 col-md-4">
                                        </div>
                                        <div class="col-4 col-md-4">
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label runat="server" ID="lblNotFound" Visible="false">No Data Found</asp:Label>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label runat="server" ID="lblSaveMessage"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>

                            <asp:Panel runat="server" ID="pnlHostDetails">
                                <div class="row form-group">
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblFname" runat="server" Text="First Name"></asp:Label>
                                        <asp:TextBox ReadOnly="True" ID="txtFName" runat="server" CssClass="form-control form-control-sm" MaxLength="100"></asp:TextBox>
                                    </div>
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblMName" runat="server" Text="Middle"></asp:Label>
                                        <asp:TextBox ReadOnly="True" ID="txtMName" runat="server" CssClass="form-control form-control-sm" MaxLength="100"></asp:TextBox>
                                    </div>
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblLName" runat="server" Text="Last name"></asp:Label>
                                        <asp:TextBox ReadOnly="True" ID="txtLName" runat="server" CssClass="form-control form-control-sm" MaxLength="100"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblType" runat="server" Text="Type"></asp:Label>
                                        <asp:TextBox ReadOnly="True" ID="txtHostType" runat="server" CssClass="form-control form-control-sm" />
                                    </div>
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
                                        <asp:TextBox ReadOnly="True" ID="txtDescription" runat="server" CssClass="form-control form-control-sm"
                                            TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblURL" runat="server" Text="URL"></asp:Label>
                                        <asp:TextBox ReadOnly="True" ID="txtURL" CssClass="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblPhoto" runat="server" Text="Photo"></asp:Label>
                                        <asp:Image src="Images/Hosts/demo-img.jpg" ID="imgHost" runat="server" Height="128" Width="128" /></span>
                                    </div>

                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblTelephone" runat="server" Text="Office Telephone Number"></asp:Label>
                                        <asp:TextBox ReadOnly="True" ID="txtTelephone" runat="server" CssClass="form-control form-control-sm"
                                            MaxLength="15"></asp:TextBox>
                                    </div>

                                    <div>
                                        <asp:Label ID="lblExt" runat="server" Text="Ext"></asp:Label>
                                        <asp:TextBox ReadOnly="true" ID="txtExt" runat="server" CssClass="form-control form-control-sm" MaxLength="4"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblMobile" runat="server" Text="Mobile Telephone Number"></asp:Label>
                                        <asp:TextBox ReadOnly="True" CssClass="form-control form-control-sm" ID="txtMobile" runat="server" MaxLength="15"></asp:TextBox>
                                    </div>
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblEmailAddress" runat="server" Text="Email Address"></asp:Label>
                                        <asp:TextBox ReadOnly="True" ID="txtEmailAddress" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>

                                    </div>
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="Label1" runat="server"></asp:Label>
                                        <asp:Button ID="btnBack" runat="server" CssClass="btn btn-sm btn-primary" OnClick="btnBack_Click" Text="Back"  AlternateText="Back" style="margin-top:23px" />                                        
                                    </div>
                                </div>
                            </asp:Panel>

                            <div id="divPrimaryHostAction" runat="server" visible="false" class="card-footer text-right">
                                <asp:Button ID="btnSavePrimaryHost" runat="server" Text="Save" OnClick="btnSavePrimaryHost_Click" CssClass="btn btn-sm btn-info" OnClientClick="GetPrimaryHostIds();" />
                                <asp:Button ID="btnResetPrimaryHost" runat="server" Text="Reset" OnClick="btnResetPrimaryHost_Click" CssClass="btn btn-sm btn-secondary" />
                                <asp:HiddenField ID="hdnHostIds" runat="server" />
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <script type="text/javascript">
            function norm_radio_name() {
                $("[type=radio]").each(function (i) {
                    var name = $(this).attr("name");
                    var splitted = name.split("$");
                    $(this).attr("name", splitted[splitted.length - 1]);
                });
            };

            function GetPrimaryHostIds() {
                var HostsIds = "";
                $("[type=radio]").each(function (i) {
                    if ($(this).is(":checked")) {
                        var HostId = $("#" + this.id.replace("rbtnPrimary", "hdnHostId")).val();
                        var HostTypeId = $("#" + this.id.replace("rbtnPrimary", "hdnHostTypeId")).val();
                        var IsPrimary = $("#" + this.id.replace("rbtnPrimary", "hdnIsPrimary")).val();
                        if (IsPrimary == "False") {
                            HostsIds += HostTypeId + "," + HostId + "~";
                        }
                    }
                });
                $('#<%=hdnHostIds.ClientID%>').val(HostsIds);
            };


            $(document).ready(function () {
                norm_radio_name();
            });

            var prm = Sys.WebForms.PageRequestManager.getInstance();

            prm.add_endRequest(function () {
                norm_radio_name();
                $(function () {
                    $('#hostIndicatorDiv').slimScroll({
                        alwaysVisible: true,
                        height: '370px',
                    });
                });
            });
        </script>
    </form>
</body>
</html>
