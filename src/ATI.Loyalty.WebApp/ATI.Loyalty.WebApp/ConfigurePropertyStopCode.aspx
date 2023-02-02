<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigurePropertyStopCode.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigurePropertyStopCode" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <style>
        .StartUpload {
            /* for IE */
            filter: alpha(opacity=20); /* CSS3 standard */
            opacity: 0.2;
        }


        /*Progressbar container wrapper*/
        #dvProgressContainer {
            border-left: solid 1px #CFCFCF;
            border-right: solid 1px #CFCFCF;
            width: 300px;
            height: 21px;
            background-image: url(Images/Progressbar_Wrapper.png);
            margin: 0px auto;
        }
        /*Progressbar container*/
        #dvProgress {
            background-image: url(Images/Progressbar_Content.gif);
            height: 100%;
            width: 0px;
            text-align: center;
            vertical-align: middle;
        }

        #dvProgressPrcent {
            color: #fff;
            font-weight: bold;
            padding-top: 3px;
        }

        .paginationNew {
            background: #333333;
            color: #fff;
            border: solid 1px #333333;
            height: 15px;
            right: 5px;
        }

            .paginationNew td {
                padding: 0 6px;
            }

                .paginationNew td a {
                    color: #fff !important;
                }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:Panel ID="pnlPropertyDAPPlanDetail" runat="server" CssClass="WFull100">
        <asp:Panel ID="pnlPropertyDAPPlanDetailList" runat="server" CssClass="GoLeft W250 ">
            <div class="SubHeader RevColor H26">
                <span class="GoLeft">Property DAP Plan</span>
                <asp:ImageButton ID="btnAddPropertyDAPPlanCategories" runat="server" AlternateText="Add"
                    CssClass="GoRight" ImageUrl="~/Images/AddEvent.png" ToolTip="Add Property DAP Plan"
                    OnClick="btnAddPropertyDAPPlanCategories_Click" />
            </div>
            <div class="RevColor" style="padding: 4px 5px 2px;">
                <asp:TextBox ID="txtFilter" runat="server" CssClass="W250" Style="width: 210px; height: 23px;"></asp:TextBox>
                <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter"
                    ToolTip="Apply Filter" ImageUrl="~/Images/icon-filter.png" Style="margin-left: 5px;"
                    OnClick="btnApplyFilter_Click" />
                <span class="GoLeft" style="padding-bottom: 5px;">Property </span>
                <asp:DropDownList ID="ddlPropertyFilter" runat="server" Height="25" Width="233" AutoPostBack="true" OnSelectedIndexChanged="ddlPropertyFilter_SelectedIndexChanged">
                </asp:DropDownList>
            </div>
            <div style="border-top: none; min-height: 455px; background-color: #fff;" class="W250">
                <asp:ListBox ID="lstPropertyDAPPlan" runat="server" CssClass="W250" AutoPostBack="True" Style="height: 418px; border-top: none;"
                    OnSelectedIndexChanged="lstPropertyDAPPlan_SelectedIndexChanged"></asp:ListBox>
                <div class="RevColor" style="padding: 5px;">
                    <asp:LinkButton ID="btnActive" runat="server" CssClass="LINKON" Style="margin-left: 20px; margin-right: 10px;"
                        OnClick="btnActive_Click">Active</asp:LinkButton>|
                <asp:LinkButton ID="btnInactive" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;"
                    OnClick="btnInactive_Click">Inactive</asp:LinkButton>|
                <asp:LinkButton ID="btnAll" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;"
                    OnClick="btnAll_Click">All</asp:LinkButton>
                </div>

            </div>
        </asp:Panel>
        <div class="SubHeader RevColor H26">
            <span style="margin-left: 10px" class="GoLeft">Property DAP Plan Details</span> <span
                class="GoRight"></span>
        </div>
        <asp:Panel runat="server" ID="pnlDefinition" CssClass="GoLeft">
            <div class="NewLine" style="margin: 5px 0; padding: 5px; width: 480px; height: 485px;">
                <div class="GoLeft" style="width: 100%;">
                    <asp:Panel runat="server" ID="pnlRight" CssClass="P4 M2">
                        <asp:Label ID="lblPropertyDAPPlan" runat="server" Text="Property DAP Plan Name:"
                            CssClass="GoLeft" Style="width: 340px; padding-bottom: 5px;"></asp:Label>
                        <asp:TextBox ID="txtPropertyDAPPlan" runat="server" CssClass="GoLeft H22 W150" Style="width: 398px;"></asp:TextBox>
                        <asp:CheckBox ID="chkActive" runat="server" CssClass="GoRight" Checked="true" Style="padding-top: 5px;" Text="Active" />
                    </asp:Panel>
                </div>
                <div class="GoLeft" style="width: 100%;">
                    <asp:Panel runat="server" ID="Panel2" CssClass="P4 M2">
                        <asp:Label ID="lblStatusCode" runat="server" Text="Status Code:"
                            CssClass="GoLeft" Style="width: 340px; padding-bottom: 5px;"></asp:Label>
                        <asp:TextBox ID="txtStatusCode" runat="server" MaxLength="30" CssClass="GoLeft H22 W150" Style="width: 398px;"></asp:TextBox>
                    </asp:Panel>
                </div>
                <div class="GoLeft" style="width: 78%;">
                    <asp:Panel runat="server" ID="Panel1" CssClass="P4 M2">
                        <asp:Label ID="lblProperty" runat="server" Text="Property :"
                            CssClass="GoLeft" Style="width: 340px; padding-bottom: 5px;"></asp:Label>
                        <asp:DropDownList ID="ddlProperty" runat="server" Height="28" Width="310" CssClass="H22">
                        </asp:DropDownList>
                    </asp:Panel>
                </div>

            </div>
            <asp:Label ID="lblMessage" runat="server" CssClass="NewLine GoLeft" Style="margin-left: 10px; margin-top: 10px; color: Red;"></asp:Label>
            <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine">
                <div class="GoRight">
                    <asp:Button ID="btnCancel" runat="server" CssClass="btn small" Text="Cancel"
                        OnClick="btnCancel_Click" />
                    <asp:Button ID="btnSave" runat="server" CssClass="btn small" Text="Save"
                        OnClick="btnSave_Click" />

                </div>
            </asp:Panel>
        </asp:Panel>
    </asp:Panel>
    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
</asp:Content>

