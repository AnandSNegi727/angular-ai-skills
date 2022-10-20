<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_PlayerChart.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_PlayerChart" %>

<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igch" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.UltraChart.Resources.Appearance" TagPrefix="igchartprop" %>


<style type="text/css">
    .min-height {
        min-height: 350px;
    }

    .card-header .card-tools {
        margin-top: 0.2rem !important;
    }
</style>

<input type="hidden" runat="server" id="hdnTierPointViewId" />
<input type="hidden" runat="server" id="hdnTierPointPrecision" />
<input type="hidden" id="hdnChartType" />
<div class="row">
    <div class="col col-md">
        <div class="card card-widget">
            <div class="card-header">
                <h3 class="card-title">Theo Win By Property</h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                        <i class="fas fa-expand"></i>
                    </button>
                </div>
            </div>
            <!-- /.card-header -->
            <div class="card-body min-height">
                <div id="msgTheoWinGraph" class="row" runat="server" visible="false">
                    <div class="col col-md text-center mt-5">
                        No Activity
                    </div>
                </div>
                <asp:Panel ID="pnlTheoWinGraph" runat="server">
                    <div class="row">
                        <div class="col col-md">
                            <span>Dom Property:</span>
                            <asp:Label ID="lblTheoWinDomProperty" runat="server"></asp:Label>
                        </div>
                        <div class="col col-md">
                            <span>Dom Reason:</span>
                            <asp:Label ID="lblTheoWinDomReasonDesc" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col col-md" onclick="zoomChart('Theo Win By Property', 'theo')">
                            <igch:UltraChart ID="TheoWinUltraPieChart" runat="server"
                                ChartType="PieChart3D" Transform3D-Perspective="100"
                                Transform3D-Scale="95" Transform3D-XRotation="45" Transform3D-YRotation="45"
                                Height="274px" Width="580px" Version="11.2"
                                Transform3D-EdgeSize="0" EnableScrollBar="True" BackgroundImageStyle="StretchedFit">
                                <PieChart3D OthersCategoryPercent="0" PieThickness="11" RadiusFactor="90">
                                    <Labels Font="Arial, 7pt"></Labels>
                                </PieChart3D>
                                <TitleRight Location="Left">
                                </TitleRight>
                                <Data>
                                    <EmptyStyle>
                                        <PointStyle CharacterFont="Arial, 6pt"></PointStyle>
                                        <LineStyle DrawStyle="Dash"></LineStyle>
                                    </EmptyStyle>
                                </Data>
                                <TitleLeft Location="Left">
                                </TitleLeft>
                                <Legend AlphaLevel="189" BorderThickness="0"
                                    SpanPercentage="40" Visible="True" Font="Arial, 10pt"
                                    BackgroundColor="Gainsboro" DataAssociation="DefaultData">
                                    <Margins Bottom="0" Left="0" Right="0" Top="0" />
                                </Legend>
                                <ColorModel AlphaLevel="255" ModelStyle="CustomSkin">
                                    <Skin>
                                        <PEs>
                                            <igchartprop:PaintElement Fill="108, 162, 36"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="7, 108, 176"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="215, 0, 5"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="243, 204, 3"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="252, 122, 10"></igchartprop:PaintElement>

                                            <igchartprop:PaintElement Fill="110, 12, 150"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="70, 18, 170"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="210, 0, 150"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="240, 184, 130"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="150, 120, 110"></igchartprop:PaintElement>
                                        </PEs>
                                    </Skin>
                                </ColorModel>
                                <Axis>
                                    <PE ElementType="None" Fill="Black" />
                                    <X Visible="False" TickmarkInterval="0" Extent="150">
                                        <Margin>
                                            <Far MarginType="RowColumn" />
                                        </Margin>
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center"
                                            Orientation="Horizontal" HorizontalAlign="Near">
                                            <SeriesLabels HorizontalAlign="Near" FormatString="" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </X>
                                    <Y Visible="False" TickmarkInterval="0">
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="&lt;DATA_VALUE:00.##&gt;" VerticalAlign="Center"
                                            Orientation="Horizontal" HorizontalAlign="Far">
                                            <SeriesLabels HorizontalAlign="Far" FormatString="" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </Y>
                                    <Y2 Visible="False" TickmarkInterval="0">
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="&lt;DATA_VALUE:00.##&gt;" VerticalAlign="Center"
                                            Orientation="Horizontal" HorizontalAlign="Near">
                                            <SeriesLabels HorizontalAlign="Near" FormatString="" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </Y2>
                                    <X2 Visible="False" TickmarkInterval="0">
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center"
                                            Orientation="Horizontal" HorizontalAlign="Far">
                                            <SeriesLabels HorizontalAlign="Far" FormatString="" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </X2>
                                    <Z Visible="False" TickmarkInterval="0">
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal"
                                            HorizontalAlign="Far">
                                            <SeriesLabels HorizontalAlign="Far" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </Z>
                                    <Z2 Visible="False" TickmarkInterval="0">
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal"
                                            HorizontalAlign="Near">
                                            <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </Z2>
                                </Axis>
                                <TitleBottom Visible="False" HorizontalAlign="Far" Location="Bottom">
                                </TitleBottom>
                                <Border Color="206, 207, 206" />
                                <TitleTop Visible="False">
                                </TitleTop>

                            </igch:UltraChart>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>

    <div class="col col-md">
        <div class="card card-widget">
            <div class="card-header">
                <h3 class="card-title">Tier Points By Type</h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                        <i class="fas fa-expand"></i>
                    </button>
                </div>
            </div>
            <!-- /.card-header -->
            <div class="card-body min-height">
                <div id="msgTierPointsGraph" class="row" runat="server" visible="false">
                    <div class="col col-md text-center mt-5">
                        No Activity
                    </div>
                </div>

                <asp:Panel ID="pnlTierPointGraph" runat="server">
                    <div class="row">
                        <div class="col col-md">
                            <span>Dom Property:</span>
                            <asp:Label ID="lblTierPointDomPorperty" runat="server"></asp:Label>
                        </div>
                        <div class="col col-md">
                            <span>Dom Reason:</span>
                            <asp:Label ID="lblTierPointDomReasonDesc" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col col-md" onclick="zoomChart('Tier Points By Type', 'tier')">
                            <igch:UltraChart ID="TierPointsUltraChart" runat="server"
                                ChartType="PieChart3D" Transform3D-Perspective="100"
                                Transform3D-Scale="95" Transform3D-XRotation="45" Transform3D-YRotation="45"
                                Height="274px" Width="580px" Version="11.2"
                                Transform3D-EdgeSize="0" EnableScrollBar="True" BackgroundImageStyle="StretchedFit">
                                <PieChart3D OthersCategoryPercent="0" PieThickness="11" RadiusFactor="90">
                                    <Labels Font="Arial, 7pt"></Labels>
                                </PieChart3D>
                                <TitleRight Location="Left">
                                </TitleRight>
                                <Data>
                                    <EmptyStyle>
                                        <PointStyle CharacterFont="Arial, 6pt"></PointStyle>
                                        <LineStyle DrawStyle="Dash"></LineStyle>
                                    </EmptyStyle>
                                </Data>
                                <TitleLeft Location="Left">
                                </TitleLeft>
                                <Legend AlphaLevel="189" BorderThickness="0"
                                    SpanPercentage="40" Visible="True" Font="Arial, 10pt"
                                    BackgroundColor="Gainsboro" DataAssociation="DefaultData">
                                    <Margins Bottom="0" Left="0" Right="0" Top="0" />
                                </Legend>
                                <ColorModel AlphaLevel="255" ModelStyle="CustomSkin">
                                    <Skin>
                                        <PEs>
                                            <igchartprop:PaintElement Fill="108, 162, 36"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="7, 108, 176"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="215, 0, 5"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="243, 204, 3"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="252, 122, 10"></igchartprop:PaintElement>

                                            <igchartprop:PaintElement Fill="110, 12, 150"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="70, 18, 170"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="210, 0, 150"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="240, 184, 130"></igchartprop:PaintElement>
                                            <igchartprop:PaintElement Fill="150, 120, 110"></igchartprop:PaintElement>
                                        </PEs>
                                    </Skin>
                                </ColorModel>
                                <Axis>
                                    <PE ElementType="None" Fill="Black" />
                                    <X Visible="False" TickmarkInterval="0" Extent="150">
                                        <Margin>
                                            <Far MarginType="RowColumn" />
                                        </Margin>
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center"
                                            Orientation="Horizontal" HorizontalAlign="Near">
                                            <SeriesLabels HorizontalAlign="Near" FormatString="" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </X>
                                    <Y Visible="False" TickmarkInterval="0">
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="&lt;DATA_VALUE:00.##&gt;" VerticalAlign="Center"
                                            Orientation="Horizontal" HorizontalAlign="Far">
                                            <SeriesLabels HorizontalAlign="Far" FormatString="" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </Y>
                                    <Y2 Visible="False" TickmarkInterval="0">
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="&lt;DATA_VALUE:00.##&gt;" VerticalAlign="Center"
                                            Orientation="Horizontal" HorizontalAlign="Near">
                                            <SeriesLabels HorizontalAlign="Near" FormatString="" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </Y2>
                                    <X2 Visible="False" TickmarkInterval="0">
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="&lt;ITEM_LABEL&gt;" VerticalAlign="Center"
                                            Orientation="Horizontal" HorizontalAlign="Far">
                                            <SeriesLabels HorizontalAlign="Far" FormatString="" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </X2>
                                    <Z Visible="False" TickmarkInterval="0">
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal"
                                            HorizontalAlign="Far">
                                            <SeriesLabels HorizontalAlign="Far" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </Z>
                                    <Z2 Visible="False" TickmarkInterval="0">
                                        <MajorGridLines AlphaLevel="255" DrawStyle="Dot" Color="Gainsboro" Visible="True"
                                            Thickness="1"></MajorGridLines>
                                        <MinorGridLines AlphaLevel="255" DrawStyle="Dot" Color="LightGray" Visible="False"
                                            Thickness="1"></MinorGridLines>
                                        <Labels ItemFormatString="" VerticalAlign="Center" Orientation="Horizontal"
                                            HorizontalAlign="Near">
                                            <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal"
                                                VerticalAlign="Center">
                                            </SeriesLabels>
                                        </Labels>
                                    </Z2>
                                </Axis>
                                <TitleBottom Visible="False" HorizontalAlign="Far" Location="Bottom">
                                </TitleBottom>
                                <Border Color="206, 207, 206" />
                                <TitleTop Visible="False">
                                </TitleTop>

                            </igch:UltraChart>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>
</div>

<script type="text/javascript">

    function zoomChart(chartTitle, chartType) {
        var url = "PlayerDashboardTheoWinZoomChart.aspx?tpbvid=" + $('#hdnTierPointViewId').val() + " &tpdatap=" + $('#hdnTierPointPrecision').val() + "&cType=" + chartType;
        return parent.showModelPopup(chartTitle, url, '', '', 'lg', '365px');
    }

</script>
