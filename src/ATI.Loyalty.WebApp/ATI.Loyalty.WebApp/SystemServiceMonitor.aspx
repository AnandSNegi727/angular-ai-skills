<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="SystemServiceMonitor.aspx.cs" Inherits="ATI.Loyalty.WebApp.SystemServiceMonitor" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">SYSTEM SERVICE MONITOR</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:ListView ID="ListView1" runat="server" GroupItemCount="4"
                                    DataSourceID="odsServiceInfo">
                                    <EmptyDataTemplate>
                                        <table id="Table1" runat="server"
                                            style="background-color: #FFFFFF; border-collapse: collapse; border-color: #999999; border-style: none; border-width: 1px;">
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
                                            <div class="card bg-light mb-3" style="width: 18rem; border-radius: 10px; border-color:black !important;border-bottom:groove;border-top:groove">
                                                <table>
                                                    <tr>
                                                        <td >
                                                            <div style="float: left">
                                                                <asp:ImageButton ID="btnShowChart" runat="server"
                                                                    CommandArgument='<%# Eval("Server", "{0}|") + Eval("UpStatus", "{0}|") + Eval("Service", "{0}") %>'
                                                                    ImageUrl="~/Images/Monitor/imageSystemUp.png"
                                                                    Visible='<%# ((bool)Eval("UpStatus")) %>'
                                                                    OnCommand="btnShowChart_Command" />
                                                                <asp:ImageButton ID="btnShowChartDown" runat="server"
                                                                    CommandArgument='<%# Eval("Server", "{0}|") + Eval("UpStatus", "{0}|") + Eval("Service", "{0}") %>'
                                                                    ImageUrl="~/Images/Monitor/imageSystemDown.png"
                                                                    Visible='<%# !((bool)Eval("UpStatus")) %>'
                                                                    OnCommand="btnShowChart_Command" />
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <div class="text-center">
                                                                <b>ROUND</b><br />
                                                                <b>TRIP(ms)</b><br />
                                                                <asp:Label ID="LastRoundTripLabel" runat="server" Text='<%# Eval("LastRoundTrip") %>' CssClass="TextCenter W50 NormalColor" />
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                                <div class="card-footer">
                                                    <ul class="list-group list-group-flush" style="border-radius: 10px">
                                                        <li class="list-group-item">
                                                            <b>SERVER</b><br />
                                                            <asp:Label ID="PropertyNameLabel" runat="server" Text='<%# Eval("Server") %>' CssClass="TextCenter W120 NormalColor" /><br />
                                                        </li>
                                                        <li class="list-group-item" style="overflow-y:auto;max-height:68px;scroll-behavior: smooth;">
                                                            <b>SERVICE</b><br />
                                                            <div style='word-break:break-word;'>
                                                                <asp:Label ID="Label1" runat="server" Text='<%# Eval("Service")  %>' CssClass="TextCenter W120 NormalColor H40" /><br />
                                                            </div>
                                                        </li>
                                                        <li class="list-group-item">
                                                            <b>THREADS</b><br />
                                                            <asp:Label ID="Label2" runat="server" Text='<%# Eval("MinThread") %>' CssClass="TextCenter W60 NormalColor GoLeft" />
                                                            <asp:Label ID="Label3" runat="server" Text='<%# Eval("MaxThread") %>' CssClass="TextCenter W60 NormalColor GoLeft" Style="margin-left: 20px" /><br />
                                                        </li>
                                                        <li class="list-group-item"><b>Last communication</b><br />
                                                            <div style="background: white; padding: 5px;">
                                                                <asp:Label ID="LastRoundTripTimeStampLabel" runat="server"
                                                                    Text='<%# Eval("LastCommunication","{0:MM/dd/yyyy<br />HH:mm:ss}") %>' />
                                                            </div>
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
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="timerReload" EventName="Tick" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <asp:Timer ID="timerReload" runat="server" Interval="5000" OnTick="cmdRefreshTime_Click"></asp:Timer>

                        <ig:WebDialogWindow ID="wdwChart" runat="server" Height="430px" Width="600px"
                            InitialLocation="Centered">
                            <ContentPane>
                                <Template>
                                    <div style="padding: 10px; background: #EEEEEE">
                                        <div style="float: left;">
                                            <asp:Image ID="imgUp" runat="server"
                                                ImageUrl="~/Images/Monitor/imageSystemUp.png"
                                                Visible="true" />
                                            <asp:Image ID="imgDown" runat="server"
                                                ImageUrl="~/Images/Monitor/imageSystemDown.png"
                                                Visible="false" />
                                        </div>
                                        <div style="float: left; padding: 10px; vertical-align: middle;">
                                            <asp:Label runat="server" ID="lblBaseline" Text="Roundtrip Baseline"></asp:Label><br />
                                            View:
                        <asp:DropDownList ID="ddlChartViewType" runat="server"
                            DataSourceID="odsHealthViewTrendlineLookup" DataTextField="Name"
                            DataValueField="ID" AutoPostBack="True" Height="26" Width="150">
                        </asp:DropDownList>
                                            <asp:Button ID="btnRefresh" runat="server" CssClass="btn btn-sm btn-info" Text="Refresh" OnClick="btnRefresh_Click" />
                                        </div>
                                        <br />
                                        <asp:Chart ID="chtTrendline" runat="server" DataSourceID="odsTrendLine" Width="550px">
                                            <Series>
                                                <asp:Series ChartType="Spline" Name="serTrend" XValueMember="X" YValueMembers="Y">
                                                </asp:Series>
                                                <asp:Series ChartArea="ChartArea1" ChartType="StepLine" Name="serBase" YValueMembers="BaseY">
                                                </asp:Series>
                                            </Series>
                                            <ChartAreas>
                                                <asp:ChartArea Name="ChartArea1">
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
                        </ig:WebDialogWindow>

                        <asp:ObjectDataSource ID="odsServiceInfo" runat="server"
                            SelectMethod="GetServiceInfos" TypeName="ATI.Loyalty.Rewards.DAL.MonitorDAL">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="hidAutoRefresh" DefaultValue="" Name="dummy"
                                    PropertyName="Value" Type="String" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                        <asp:ObjectDataSource ID="odsHealthViewTrendlineLookup" runat="server"
                            SelectMethod="GetHealthViewTrendlineLookups" TypeName="ATI.Loyalty.Rewards.DAL.MonitorDAL"></asp:ObjectDataSource>
                        <asp:HiddenField ID="hidPropertyID" runat="server" />
                        <asp:HiddenField ID="hidAutoRefresh" runat="server" />

                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
