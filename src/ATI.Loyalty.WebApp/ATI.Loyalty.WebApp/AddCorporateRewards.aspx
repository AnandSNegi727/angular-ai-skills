<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddCorporateRewards.aspx.cs" Inherits="ATI.Loyalty.WebApp.AddCorporateRewards" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Src="UserControls/uc_AddEditCorporateReward.ascx" TagName="uc_AddEditCorporateReward"
    TagPrefix="uc1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" style="overflow-y: hidden;">
<head runat="server">
    <title>Corporate Rewards - Add New</title>
    <script type="text/javascript">
</script>
    <script type="text/javascript">
        function StopParent() {
            parent.idStopTimer.click();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <uc1:uc_AddEditCorporateReward ID="uc_AddEditCorporateReward1" runat="server" />
        </div>
    </form>
</body>
</html>
