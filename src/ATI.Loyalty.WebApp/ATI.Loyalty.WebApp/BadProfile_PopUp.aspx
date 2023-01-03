<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BadProfile_PopUp.aspx.cs" Inherits="ATI.Loyalty.WebApp.BadProfile_PopUp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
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

    <style type="text/css">
        .IncompleteBox {
            height: 50px;
            width: 55px;
            padding: 10px;
            background-color: #F7A522;
            font-size: 24px;
            color: White;
            text-align: center;
            margin-left: 20px;
        }

        .DeceasedBox {
            height: 50px;
            width: 55px;
            padding: 10px;
            background-color: black;
            font-size: 24px;
            color: White;
            text-align: center;
            margin-left: 20px;
        }

        .DonotContactBox {
            height: 50px;
            width: 55px;
            padding: 10px;
            background-color: #001F5F;
            font-size: 24px;
            color: White;
            text-align: center;
            margin-left: 20px;
        }

        .gap {
            height: 140px;
        }

        .gapNew {
            height: 150px;
        }
    </style>

    <script language="javascript" type="text/javascript">

        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        function SuccessDeseaced() {
            parent.hideModalPopup('lgCommonModalPopup1');
            RefreshUrl();
        }

        function RefreshUrl() {
            var PlayerDashBoardUrl = parent.document.URL;
            self.parent.location = PlayerDashBoardUrl;
        }

        function showHead() {
            parent.showHead();
        }

        $(document).ready(function () {
            showHead();

            $("body").on("click", ".close", function (e) {
                RefreshUrl();
            });
        });


    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager2" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel runat="server" ID="UpdatePanel2" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="row">
                    <div class="col-12 col-md-12 col-sm-12">
                        <div class="card-body" style="height: 250px;">
                            <div id="IncompleteProfile" visible="false" runat="server">
                                <div class="row form-group">
                                    <div class="col-6 col-md-6">
                                        <div class="IncompleteBox">
                                            Bd
                                        </div>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <span>Incomplete Profile</span>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-6 col-md-6">
                                        <span id="spnTelephone" runat="server" visible="false"><b style="color: #001F5F">Bad Telephone Number Flag</b></span>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <span id="spnEmail" runat="server" visible="false"><b style="color: #001F5F">Bad Email Address Flag</b></span>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-6 col-md-6">
                                        <span id="spnPhysical" runat="server" visible="false"><b style="color: #001F5F">Bad Physical Address Flag</b></span>

                                    </div>
                                    <div class="col-6 col-md-6">
                                        <span id="spnSocial" runat="server" visible="false"><b style="color: #001F5F">Bad Social Network Acount Flag</b></span>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-6 col-md-6">
                                        <span id="spanSms" runat="server" visible="false"><b style="color: #001F5F">Bad SMS Flag</b></span>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-6 col-md-6">
                                        <asp:LinkButton ID="btnOpenContact" runat="server" OnClick="btnOpenContact_Click" Text="Open Contact Information Screen"></asp:LinkButton>
                                    </div>
                                </div>

                                <div class="gap">
                                </div>
                            </div>

                            <div id="Deceased" visible="false" runat="server">
                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <div class="DeceasedBox">
                                            DI
                                        </div>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <asp:CheckBox runat="server" Visible="False" ID="chkDeceased" Text="<%$Resources:DeceasedPlayerText %>" AutoPostBack="True" Checked="True" OnCheckedChanged="OnCheckedChanged" />
                                    </div>
                                </div>
                                <div class="gapNew">
                                </div>
                            </div>

                            <div id="DonotContact" visible="false" runat="server">
                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <div class="DonotContactBox">
                                            Nc
                                        </div>
                                    </div>
                                </div>

                                <div class="col-12 col-md-12">
                                    <span>Do Not Contact</span>
                                </div>
                                <div class="gapNew">
                                </div>
                            </div>
                        </div>

                        <div class="card-footer text-right">
                            <input type="submit" id="btnCancel" class="btn btn-sm btn-secondary" onclick="Cancel();" value="Cancel" />
                            <asp:Button ID="btnSave" runat="server" Visible="False" CssClass="btn btn-sm btn-info" Text="Save" OnClick="btnSave_OnClick" />
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
