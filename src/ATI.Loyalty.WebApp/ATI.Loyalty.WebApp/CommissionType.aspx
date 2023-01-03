<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CommissionType.aspx.cs" Inherits="ATI.Loyalty.WebApp.Type" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Commission Type</title>
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <style type="text/css">
        .dvLeft-Tier { background-color: #424342; color: white; height: 40px; }
        .Left-Container { width: 28%; float: left; }
        .body { margin: 0; }
        .dvLeft-Tier a { color: white; padding-left: 4px; padding-right: 4px; }
        .textbox { margin-left: 13%; height: 18px; width: 65%; }
        .textArea { margin-left: 2px; height: 50px; width: 82%; float: left; }
        .dvCommissionContnt { padding-top: 2%; }
        .select { width: 20%; margin-left: 2%; height: 23px; }
        .comm-btn { float: right; padding-right: 6%; padding-top: 7%; }
            .comm-btn > button { width: 58px; height: 22px; }
    </style>
    <script type="text/javascript">
        function StopParent() {
            parent.idStopTimer.click();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div id="dvLeftContainer" class="Left-Container">
            <div class="dvLeft-Tier">
                <div style="float: left; padding-top: 5%; padding-left: 5%;">
                    Type
                </div>
                <div style="padding-top: 5px; padding-left: 8px;">
                    <img src="Images/addNewIcon.png" alt="Add Tier" style="width: 31px; padding-left: 10px; float: right;" />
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
                Bus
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
                    Type Detail
                </div>
            </div>

            <div id="dvCommissionContnt" class="dvCommissionContnt">
                <div style="width: 60%; padding-left: 2%; float: left;">
                    <div style="float: left;"><b>Name:</b></div>
                    <asp:TextBox runat="server" CssClass="textbox" ID="TextBox1"></asp:TextBox>
                </div>
                <div>
                    <div style="float: left;">
                        <asp:CheckBox ID="CheckBox1" runat="server" />
                        <span><b>Active</b></span>
                    </div>
                </div>
            </div>

            <div class="dvCommissionContnt">
                <div style="padding-left: 2%; float: left; width: 100%; padding-top: 3%;">
                    <div style="float: left;"><b>Description:</b></div>
                    <asp:TextBox runat="server" CssClass="textArea" ID="TextBox2" TextMode="MultiLine"></asp:TextBox>
                </div>

            </div>
            <div style="padding-top: 4%">
                <div>
                    <asp:Button ID="Button3" runat="server" CssClass="btn small" Text="Save" Style="width: 58px; height: 23px; margin-right: 1%; float: right;" />
                    <asp:Button ID="Button2" runat="server" CssClass="btn small" Text="Cancel" Style="width: 58px; height: 23px; float: right;" />
                </div>
            </div>
        </div>
    </form>
</body>
</html>
