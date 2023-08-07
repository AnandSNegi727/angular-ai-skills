<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ExclusionUserAlerts.aspx.cs" Inherits="ATI.Loyalty.WebApp.ExclusionUserAlerts" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="UCConfig/AuthorizeExt.ascx" TagName="AuthorizeExt" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.DisplayControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="ABC" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <!--javascript-->
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script src="JS/jquery-1.8.3.min.js" type="text/javascript"></script>
    <script src="JS/jquery.maskedinput.js" type="text/javascript"></script>
    <link href="CSS/app.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript">

        function StopParent() {

        }

        function Refresh() {
            parent.idDiscount.click();
        }

        //Set visibility of progress bar to Block
        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }

        //Hide Progress Bar
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }
    </script>
    <style type="text/css">
        .cursor {
            cursor: pointer !important;
            text-align: left;
            font: bold;
        }

        .W120 {
            width: 140px;
        }

        .W200 {
            width: 100%;
        }

        tr td label {
            margin-bottom: 5px;
            font-weight: bold;
        }

        .btnStyle {
            margin-top: 2%;
        }

        .txtStyle {
            margin-left: 10px;
        }

        .lblStyle {
            margin-left: 10px;
        }

        input::-ms-clear {
            display: none;
        }
    </style>

    <%-- <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>--%>
    <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
        <center>
            <table style="height: 53px; width: 36px;">
                <tr>
                    <td>
                        <img src="Images/ajax-loader-black.gif" />
                    </td>
                </tr>
            </table>
        </center>
    </div>
    <asp:Panel ID="Panel1" runat="server" CssClass="GoLeft W200 " Style="width: 30%">
        <div class="RevColor" style="padding: 7px;">
            <div>
                <asp:Label ID="Label2" runat="server" Style="color: White; text-decoration: none;"
                    class="SubHeader GoLeft">Exclusion User Alerts</asp:Label>
            </div>
            <div class="NewLine"></div>
            <div>
                <asp:Label ID="discounts_label" runat="server" Style="color: White; text-decoration: none; height: 20px; width: 142px; vertical-align: middle;"
                    class="SubHeader GoLeft H26">User Alerts</asp:Label>
            </div>
            <asp:ImageButton ID="btnAddExclusionUser" runat="server" AlternateText="Add"
                CssClass="GoRight" ImageUrl="~/Images/AddEvent.png" ToolTip="Add Exclusion User Alerts" OnClick="btnAddExclusionUser_Click" />
        </div>
        <div class="RevColor" style="padding: 7px;">
            <asp:TextBox ID="txtFilter" onkeydown="return (event.keyCode!=13);" runat="server" CssClass="W200" Style="width: 185px; height: 20px"></asp:TextBox>
            <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter"
                ToolTip="Apply Filter" ImageUrl="~/Images/icon-filter.png" Style="margin-left: 5px;" OnClick="btntxtFilter_Click" />
        </div>

        <asp:ListBox ID="lstUserAlerts" runat="server" CssClass="W200" AutoPostBack="true"
            Style="height: 426px; border-top: none;" OnSelectedIndexChanged="lstUserAlerts_OnSelectedIndexChanged"></asp:ListBox>
        <div class="RevColor" style="padding: 5px; margin-top: -9px;">
            <asp:LinkButton ID="btnActive" runat="server" CssClass="LINKON"
                Style="margin-left: 20px; margin-right: 10px;" OnClick="btnActive_Click">Active</asp:LinkButton>|
            <asp:LinkButton ID="btnInactive" runat="server" CssClass="LINKON"
                Style="margin-left: 10px; margin-right: 10px;" OnClick="btnInactive_Click">Inactive</asp:LinkButton>|
            <asp:LinkButton ID="btnAll" runat="server" CssClass="LINKON"
                Style="margin-left: 10px; margin-right: 10px;" OnClick="btnAll_Click">All</asp:LinkButton>
        </div>
        <asp:HiddenField ID="hidActiveFilter" runat="server" />
        <asp:HiddenField ID="hdnUserAlertsID" runat="server" />
    </asp:Panel>
    <asp:Panel ID="Panel2" runat="server" CssClass="GoLeft W200 " Style="width: 70%">
        <div>
            <div style="background-color: white">
                <div class="SubHeader RevColor" style="height: 52px; line-height: 77px;">
                    <asp:Label ID="Label1" runat="server" Style="color: White; text-decoration: none"
                        class="GoLeft">User Alert Details</asp:Label>
                </div>
                <div style="margin-top: 23px; height: 471px; background-color: white;" id="parentDiv">
                    <div style="margin-left: 10px;">
                        <asp:Label Style="margin-top: 10px;" CssClass="lblStyle padding-top0px:10px" ID="lblUserName" Text="User Name:" runat="server"></asp:Label><span class="red">*</span>
                        <br />
                        <asp:TextBox CssClass="txtStyle padding-top0px:10px" ID="txtUserName" runat="server" Width="78%" MaxLength="100" Height="15px"></asp:TextBox>
                        <asp:CheckBox Style="margin-top: 10px; margin-left: 15px" ID="chkNameActive" runat="server" Text="Active" Font-Bold="false" />
                        <br />

                        <asp:Label Style="margin-top: 3px;" CssClass="lblStyle padding-top0px:10px" ID="lblUserEmail" Text="User Email:" runat="server" Height="15px"></asp:Label><span class="red">*</span>
                        <br />
                        <asp:TextBox CssClass="txtStyle padding-top0px:10px" ID="txtUserEmail" runat="server" Width="78%" MaxLength="100"></asp:TextBox>

                        <br />

                        <asp:Label Style="margin-top: 10px;" CssClass="lblStyle padding-top0px:10px" ID="lblExclusionPlan" Text="Exclusion Plans:" runat="server"></asp:Label><span class="red">*</span>
                        <asp:UpdatePanel ID="upd" runat="server">
                            <ContentTemplate>
                                <div style="margin-left: 5px;">
                                    <div style="background-color: White;">
                                        <div class="NewLine H10">
                                        </div>
                                        <div class="GoLeft W140 P4" style="width: 200px; margin-left: 0px">
                                            <div style="text-align: center">
                                                <asp:Label ID="RightListBoxTitle" runat="server" Text="Not Included:"></asp:Label>
                                            </div>
                                            <div class="NewLine H5">
                                            </div>
                                            <div>
                                                <asp:TextBox ID="txtExcludedFilter" onkeydown="return (event.keyCode!=13);" runat="server" Style="width: 195px;"></asp:TextBox>
                                                <asp:ImageButton ID="imgExcludedFilter" runat="server" AlternateText="Apply Filter" ToolTip="Apply Filter"
                                                    ImageUrl="~/Images/Search.png" Style="vertical-align: middle; margin-left: -25px;" OnClick="imgExcludedFilter_Click" />

                                                <asp:ListBox ID="lstExclusionUserAlertsExcluded" runat="server" SelectionMode="Multiple"
                                                    Style="width: 200px; margin-top: -10px; height: 200px; border-top: none;" Visible="false"></asp:ListBox>
                                                <asp:ListBox ID="lstExclusionUserAlertsExcluded1" runat="server" Style="width: 200px; height: 140px;"
                                                    SelectionMode="Multiple"></asp:ListBox>
                                            </div>
                                        </div>

                                        <div class="GoLeft W30" style="margin-left: 20px; margin-top: 62px; width: 50px;">
                                            <asp:ImageButton ID="btnAddOne" runat="server" ImageUrl="~/Images/BucketView/buttonSingleRightOff.png"
                                                OnClick="btnAddOne_Click" Style="margin-top: 15px;" />
                                            <asp:ImageButton ID="btnAddAll" runat="server" ImageUrl="~/Images/BucketView/buttonDoubleRightOff.png"
                                                OnClick="btnAddAll_Click" />
                                            <asp:ImageButton ID="btnRemoveAll" runat="server" ImageUrl="~/Images/BucketView/buttonDoubleLeftOff.png"
                                                OnClick="btnRemoveAll_Click" />
                                            <asp:ImageButton ID="btnRemoveOne" runat="server" ImageUrl="~/Images/BucketView/buttonSingleLeftOff.png"
                                                OnClick="btnRemoveOne_Click" />
                                        </div>
                                        <div class="GoLeft P4" style="width: 200px;">
                                            <div style="text-align: center">
                                                <asp:Label ID="LeftListBoxTitle" Text="Included:" runat="server"></asp:Label>
                                            </div>
                                            <div class="NewLine H5">
                                            </div>
                                            <div>
                                                <asp:TextBox ID="txtIncludedFilter" onkeydown="return (event.keyCode!=13);" runat="server" Style="width: 195px;"></asp:TextBox>
                                                <asp:ImageButton ID="imgIncludedFilter" runat="server" AlternateText="Apply Filter"
                                                    ToolTip="Apply Filter" ImageUrl="~/Images/Search.png" Style="vertical-align: middle; margin-left: -25px;" OnClick="imgIncludedFilter_Click" />

                                                <asp:ListBox ID="lstExclusionUserAlertsIncluded" runat="server" SelectionMode="Multiple"
                                                    Style="width: 200px; margin-top: -10px; height: 200px; border-top: none;" Visible="false"></asp:ListBox>
                                                <asp:ListBox ID="lstExclusionUserAlertsIncluded1" runat="server" Style="width: 200px; height: 140px;"
                                                    SelectionMode="Multiple"></asp:ListBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
                <div class="Goleft" style="width: 100%; margin-top: -94px; margin-right: 39px; height: 10px;">
                    <asp:Label ID="lblMessage" ClientIDMode="Static" runat="server" CssClass="GoLeft" Style="padding-left: 15px; color: Red;"
                        Text="Error Message"></asp:Label>
                </div>
                <div class="GoRight" style="width: 100%; overflow-y: hidden; margin-right: 33px; margin-top: 18px;">
                    <asp:Button ID="btnSave" runat="server" ValidationGroup="Save" Style="margin-left: 1%;" CssClass="CommandButton btnsmall GoRight btnStyle"
                        Text="Save" OnClick="btnSave_OnClick" OnClientClick="return validate();" />
                    <asp:Button ID="btnCancel" runat="server" CssClass="CommandButton btnsmall GoRight  btnStyle" Text="Cancel" OnClick="btnCancel_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>
    <script type="text/javascript" language="javascript">

        function validate() {
            var name = $("#<%= txtUserName.ClientID %>").val().trim();
            var email = $("#<%= txtUserEmail.ClientID %>").val().trim();
            var emailFilter = /^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/;
            var includedPlan = document.getElementById('<%=lstExclusionUserAlertsIncluded1.ClientID %>');
            var length = includedPlan.length;

            if (name == "" && name.length == 0) {
                $('#lblMessage').text('User Name is Required.');
                return false;
            }
            else if (email == "" && email.length == 0) {
                $('#lblMessage').text('User Email is Required.');
                return false;
            }
            else if (!emailFilter.test(email)) {
                $('#lblMessage').text('Invalid email.');
                return false;
            }
            else if (length == 0) {
                $('#lblMessage').text('At least one Exclusion Plan should be selected.');
                return false;
            }
            else {
                return true;
            }
        }

    </script>
</asp:Content>
