<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="SystemHealthMonitor.aspx.cs" Inherits="ATI.Loyalty.WebApp.SystemHealthMonitor" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">SYSTEM HEALTH MONITOR</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel class="card-body" ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="row">
                            <div class="col-4 col-md-4">
                                <asp:DropDownList ID="ddlViewType" runat="server" CssClass="form-control form-control-sm searchable" DataSourceID="odsHealthViewLookup" DataTextField="Name"
                                    DataValueField="ID" AutoPostBack="True">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-12 col-md-12 scroll-y" style="height:550px;">
                                <asp:ListView ID="ListView1" runat="server" GroupItemCount="4"
                                    DataSourceID="odsHealthInfo">
                                    <EmptyDataTemplate>
                                        <table id="Table1" runat="server"
                                            style="border-color: #999999; border-style: none; border-width: 1px;">
                                            <tr>
                                                <td>No data was returned.</td>
                                            </tr>
                                        </table>
                                    </EmptyDataTemplate>
                                    <EmptyItemTemplate>
                                        <td id="Td1" runat="server" />
                                    </EmptyItemTemplate>
                                    <GroupTemplate>
                                        <tr id="itemPlaceholderContainer" runat="server">
                                            <td id="itemPlaceholder" runat="server"></td>
                                        </tr>
                                    </GroupTemplate>
                                    <ItemTemplate>
                                        <td id="Td2" runat="server" style="background-color: #E2DFDF;" width="180px" valign="top">
                                            <div class="card bg-light mb-3" style="width: 18rem; border-radius: 10px; border-color: black !important; border-bottom: groove; border-top: groove">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <div>
                                                                <asp:ImageButton ID="btnShowChart" runat="server"
                                                                    CommandArgument='<%# Eval("PropertyID", "{0}|") + Eval("UpStatus", "{0}|") + Eval("PropertyName", "{0}") %>'
                                                                    ImageUrl="~/Images/Monitor/imageSystemUp.png"
                                                                    Visible='<%# ((bool)Eval("UpStatus")) %>'
                                                                    OnCommand="btnShowChart_Command" />
                                                                <asp:ImageButton ID="btnShowChartDown" runat="server"
                                                                    CommandArgument='<%# Eval("PropertyID", "{0}|") + Eval("UpStatus", "{0}|") + Eval("PropertyName", "{0}") %>'
                                                                    ImageUrl="~/Images/Monitor/imageSystemDown.png"
                                                                    Visible='<%# !((bool)Eval("UpStatus")) %>'
                                                                    OnCommand="btnShowChart_Command" />
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <div class="text-center;">
                                                                <asp:Label ID="PropertyNameLabel" runat="server"
                                                                    Text='<%# Eval("PropertyName") %>' />
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                                <div class="card-footer">
                                                    <ul class="list-group list-group-flush" style="border-radius: 10px">
                                                        <li class="list-group-item">
                                                            <span>Last Roundtrip</span>
                                                        </li>
                                                        <li class="list-group-item">
                                                            <asp:Label ID="LastRoundTripLabel" runat="server" Text='<%# Eval("LastRoundTrip") %>' />
                                                            <span>ms</span>
                                                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Monitor/imageBelowBaseline.png" Visible='<%# Eval("LastRoundTripIsLess") %>' />
                                                            <asp:Image ID="Image4" runat="server" ImageUrl="~/Images/Monitor/imageAboveBaseline.png" Visible='<%# !((bool)Eval("LastRoundTripIsLess")) %>' />
                                                        </li>
                                                        <li class="list-group-item">
                                                            <asp:Label ID="LastRoundTripTimeStampLabel" runat="server" Text='<%# Eval("LastRoundTripTimeStamp") %>' />
                                                        </li>
                                                    </ul>
                                                </div>
                                            </div>
                                        </td>
                                    </ItemTemplate>
                                    <LayoutTemplate>
                                        <table id="Table2" runat="server">
                                            <tr id="Tr1" runat="server">
                                                <td id="Td3" runat="server">
                                                    <table id="groupPlaceholderContainer" runat="server" border="0" cellpadding="10" cellspacing="10"
                                                        style="background-color: #FFFFFF; font-family: Verdana, Arial, Helvetica, sans-serif;">
                                                        <tr id="groupPlaceholder" runat="server">
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr id="Tr2" runat="server">
                                                <td id="Td4" runat="server"
                                                    style="text-align: center; background-color: #ffffff; font-family: Verdana, Arial, Helvetica, sans-serif; color: #000000;"></td>
                                            </tr>
                                        </table>
                                    </LayoutTemplate>
                                </asp:ListView>
                            </div>
                        </div>

                        <div class="ig-dialog ig-dialog2 bg-color">
                            <ig:WebDialogWindow ID="wdwChart" runat="server" Height="430px" Width="600px"
                                InitialLocation="Centered">
                                <ContentPane>
                                    <Template>
                                        <div style="padding: 10px; background: #EEEEEE">
                                            <div class="row form-group">
                                                <div class="col-2">
                                                    <asp:Image ID="imgUp" runat="server" ImageUrl="~/Images/Monitor/imageSystemUp.png" Visible="true" />
                                                    <asp:Image ID="imgDown" runat="server" ImageUrl="~/Images/Monitor/imageSystemDown.png" Visible="false" />
                                                </div>
                                                <div class="col-7">
                                                    <asp:Label runat="server" ID="lblBaseline" Text="Roundtrip Baseline"></asp:Label>
                                                    View:
                                                    <asp:DropDownList ID="ddlChartViewType" runat="server"
                                                        DataSourceID="odsHealthViewTrendlineLookup" DataTextField="Name"
                                                        DataValueField="ID" AutoPostBack="True" CssClass="form-control form-control-sm">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-2 mt-2 pt-1">
                                                    <asp:Button ID="btnRefresh" runat="server" CssClass="btn btn-sm btn-info" Text="Refresh" OnClick="btnRefresh_Click" />
                                                </div>
                                            </div>
                                            <asp:Chart ID="chtTrendline" runat="server" DataSourceID="odsTrendLine"
                                                Width="550px" EnableViewState="True">
                                                <Series>
                                                    <asp:Series ChartType="Spline" Name="serTrend" XValueMember="X" YValueMembers="Y">
                                                    </asp:Series>
                                                    <asp:Series ChartArea="ChartArea1" ChartType="Line" Name="serBase" YValueMembers="BaseY" Color="Red" YAxisType="Primary" XAxisType="Secondary">
                                                    </asp:Series>
                                                </Series>
                                                <ChartAreas>
                                                    <asp:ChartArea Name="ChartArea1">
                                                        <AxisX>
                                                            <LabelStyle Format="N2" />
                                                        </AxisX>
                                                        <AxisX2>
                                                            <LabelStyle Enabled="false" />
                                                        </AxisX2>
                                                    </asp:ChartArea>
                                                </ChartAreas>
                                            </asp:Chart>
                                            <asp:ObjectDataSource ID="odsTrendLine" runat="server"
                                                SelectMethod="GetTrendlineInfos" TypeName="ATI.Loyalty.Rewards.DAL.MonitorDAL">
                                                <SelectParameters>
                                                    <asp:ControlParameter ControlID="ddlChartViewType" DefaultValue="1"
                                                        Name="viewtypeid" PropertyName="SelectedValue" Type="Int64" />
                                                    <asp:ControlParameter ControlID="hidPropertyID" DefaultValue="1"
                                                        Name="propertyid" PropertyName="Value" Type="Int64" />
                                                </SelectParameters>
                                            </asp:ObjectDataSource>
                                        </div>
                                    </Template>
                                </ContentPane>
                                <Header CaptionText="System Health Monitor Detail">
                                </Header>
                                <AutoPostBackFlags WindowStateChange="On" />
                            </ig:WebDialogWindow>
                        </div>

                        <asp:ObjectDataSource ID="odsHealthViewLookup" runat="server"
                            SelectMethod="GetHealthViewLookups" TypeName="ATI.Loyalty.Rewards.DAL.MonitorDAL"></asp:ObjectDataSource>

                        <asp:ObjectDataSource ID="odsHealthInfo" runat="server"
                            SelectMethod="GetHealthInfos" TypeName="ATI.Loyalty.Rewards.DAL.MonitorDAL">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="ddlViewType" DefaultValue="1"
                                    Name="viewtypeid" PropertyName="SelectedValue" Type="Int64" />
                                <asp:ControlParameter ControlID="hidAutoRefresh" DefaultValue="" Name="dummy"
                                    PropertyName="Value" Type="String" />
                            </SelectParameters>
                        </asp:ObjectDataSource>

                        <asp:ObjectDataSource ID="odsHealthViewTrendlineLookup" runat="server"
                            SelectMethod="GetHealthViewTrendlineLookups" TypeName="ATI.Loyalty.Rewards.DAL.MonitorDAL"></asp:ObjectDataSource>
                        <asp:HiddenField ID="hidPropertyID" runat="server" />
                        <asp:HiddenField ID="hidAutoRefresh" runat="server" />

                        <asp:UpdatePanel ID="UpTimer" AssociatedUpdatePanelID="UpdatePanel1" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                            <ContentTemplate>
                                <asp:Timer ID="timerReload" runat="server" Interval="5000" OnTick="cmdRefreshTime_Click" Enabled="False"></asp:Timer>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="timerReload" EventName="Tick" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
