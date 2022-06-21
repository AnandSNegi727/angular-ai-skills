<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_PlayerDashBoardDetails.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_PlayerDashBoardDetails" %>

<%@ Register Src="~/ucTripHisotryUserSelectGraph.ascx" TagName="ucTripHisotryUserSelectGraph" TagPrefix="ucUserSeletedGraph" %>


<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igch" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.UltraChart.Resources.Appearance" TagPrefix="igchartprop" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.UltraChart.Data" TagPrefix="igchartdata" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="igE" %>
<%@ Register Src="~/ucDashboardAchiever.ascx" TagName="ucDashboardAchiever" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2" Namespace="Infragistics.UltraChart.Resources.Appearance"
    TagPrefix="igchartprop" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2" Namespace="Infragistics.UltraChart.Data"
    TagPrefix="igchartdata" %>

<link href="CSS/webapp-playerDashboardDetails.css" rel="stylesheet" />
<style type="text/css">
        .nv-link {
            color: black;
            font-weight: 600;
        }

        .trp-link {
            border: none;
            background-color: white;
            color: #007bff;
            cursor: pointer;
            text-decoration-line: underline;
        }

        .scroll-hght {
            height: 200px;
        }

        #tbl-buckets tbody {
            line-height: 0.5 !important;
        }


        #tbl-buckets tr:hover td {
            background-color: aliceblue
        }

        #grdVwRatingType tbody {
            line-height: 0.5 !important;
        }

        .multiselect-container {
            width: 404px !important;
        }
    </style>
<asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID=""
    ClientIDMode="Predictable" ViewStateMode="Inherit">
    <ProgressTemplate>
        <div class="row justify-content-center mt-2 mb-2">
            <div class="col-1 align-self-center">
                <div class="spinner-border text-info" id="page-spinner" role="status">
                    <span class="sr-only"></span>
                </div>
            </div>
        </div>
    </ProgressTemplate>
</asp:UpdateProgress>

<div class="row">
    <div class="col-12">

        <div class="card card-info card-outline card-tabs">
            <div class="card-header p-0 pt-1 border-bottom-0">
                <ul class="nav nav-tabs" id="custom-tabs-three-tab" role="tablist">
                    <li class="nav-item">
                        <a class="nav-link active" id="custom-tabs-three-home-tab" data-toggle="pill" href="#custom-tabs-three-home" role="tab" aria-controls="custom-tabs-three-home" aria-selected="true">Player</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" id="custom-tabs-three-profile-tab" data-toggle="pill" href="#custom-tabs-three-profile" role="tab" aria-controls="custom-tabs-three-profile" aria-selected="false">Balances</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" id="custom-tabs-three-messages-tab" data-toggle="pill" href="#custom-tabs-three-messages" role="tab" aria-controls="custom-tabs-three-messages" aria-selected="false">Player Trip History</a>
                    </li>
                </ul>
            </div>
            <div class="card-body">
                <div class="tab-content" id="custom-tabs-three-tabContent">
                    <div class="tab-pane fade show active" id="custom-tabs-three-home" role="tabpanel" aria-labelledby="custom-tabs-three-home-tab">

                        <div class="row">
                            <div class="col-md-6 col-6">
                                <asp:UpdatePanel ID="updPlayerInfo1" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="card card-widget">
                                            <div class="card-header">
                                                <asp:DropDownList ID="ddlPlayerInfo" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlPlayerInfo_SelectedIndexChanged">
                                                    <asp:ListItem Text="Player Info" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Tier Info" Value="2"></asp:ListItem>
                                                    <asp:ListItem Text="Player Images" Value="3"></asp:ListItem>
                                                    <%--<asp:ListItem Text="Achievers" Value="4"></asp:ListItem>--%> <%--Bug 475327: PO's UI Feedback -2--%>
                                                </asp:DropDownList>
                                                <asp:Label ID="LblShowLinks" runat="server" CssClass="ml-5" Text="Show Links" />
                                                <asp:LinkButton ID="lbLinkedPlayer" Text="(0)" runat="server" OnClick="lbLinkedPlayer_OnClick" />

                                                <asp:HiddenField ID="hiPropertyId" runat="server" Value="0" />
                                                <div class="card-tools">
                                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                        <i class="fas fa-expand"></i>
                                                    </button>
                                                </div>
                                            </div>

                                            <div class="card-body">
                                                <asp:Panel ID="pnlPlayerInfo" runat="server" CssClass="row">
                                                    <div class="col-7">
                                                        <h2 class="lead"><b>
                                                            <asp:Label ID="lblPlayerName" runat="server" />
                                                        </b></h2>
                                                        <p class="text-muted text-sm">
                                                            <b>Player ID: </b>
                                                            <asp:Label ID="lblPlayerId" runat="server" />
                                                        </p>
                                                        <div class="row">
                                                            <div class="col-6 col-sm-6">
                                                                <p class="text-muted text-sm">
                                                                    <b>DOB: </b>
                                                                    <asp:Label ID="lblDOB" runat="server" />
                                                                </p>
                                                            </div>
                                                            <div class="col-6 col-sm-6">
                                                                <p class="text-muted text-sm">
                                                                    <b>Member Since: </b>
                                                                    <asp:Label ID="lblDoj" runat="server" />
                                                                </p>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-6 col-sm-6">
                                                                <p class="text-muted text-sm">
                                                                    <b>Enrolled At: </b>
                                                                    <asp:Label ID="lblEnrolledAt" runat="server" />
                                                                </p>
                                                            </div>
                                                            <div class="col-6 col-sm-6">
                                                                <p class="text-muted text-sm">
                                                                    <b>Account Type: </b>
                                                                    <asp:Label ID="lblAccountType" runat="server" />
                                                                </p>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-6 col-sm-6">
                                                                <p class="text-muted text-sm">
                                                                    <b>Current Tier Image: </b>
                                                                </p>
                                                            </div>
                                                            <div class="col-6 col-sm-6">
                                                                <asp:PlaceHolder ID="pnlExpiration" runat="server">
                                                                    <p class="text-muted text-sm">
                                                                        <b>Tier Expiration: </b>
                                                                        <asp:Label ID="lblTierExpiration" runat="server" />
                                                                    </p>
                                                                </asp:PlaceHolder>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-6 col-sm-6">
                                                                <asp:Image ID="imgTierImage" runat="server" Height="75px" Width="145px" />
                                                            </div>
                                                               <div class="col-6 col-sm-6">
                                                                <p class="text-muted text-sm">
                                                                    <b>Occupation: </b>
                                                                    <asp:Label ID="lblOccupation" runat="server" />
                                                                </p>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-5 text-center">
                                                        <asp:Image ID="playerImage" runat="server" ImageUrl="~/Images/NoImageFound.png" Style="max-width: 100%; height: 230px;" CssClass="img-circle" />
                                                    </div>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlClubInfo" runat="server" Visible="false" CssClass="row">
                                                    <div class="col-sm-6 col-md-6">
                                                        <asp:Image ID="ImgCrntTier" Height="80px" Width="150px" runat="server" />

                                                        <p class="text-muted text-sm">
                                                            <b>Current <%=ATI.Loyalty.WebApp.Global.TierDisplayName %>: </b>
                                                            <asp:Label ID="lblcrntTier" runat="server"></asp:Label>
                                                        </p>
                                                        <p class="text-muted text-sm">
                                                            <b>Current <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameTierPoints %>: </b>
                                                            <asp:Label ID="lblcrnttierpoints" runat="server"></asp:Label>
                                                        </p>
                                                        <p class="text-muted text-sm">
                                                            <b>Need to Retain <%=ATI.Loyalty.WebApp.Global.TierDisplayName %>: </b>
                                                            <asp:Label ID="lblretainTier" runat="server"></asp:Label>
                                                            <asp:Label ID="lblretainTierDate" runat="server" CssClass="displayNone"></asp:Label>
                                                        </p>
                                                    </div>
                                                    <div class="col-sm-6 col-md-6">
                                                        <asp:Image ID="ImgNextTier" Height="80px" Width="150px" runat="server" />
                                                        <p class="text-muted text-sm">
                                                            <b>Next <%=ATI.Loyalty.WebApp.Global.TierDisplayName %>: </b>
                                                            <asp:Label ID="lblnextTier" runat="server"></asp:Label>
                                                        </p>
                                                        <p class="text-muted text-sm">
                                                            <b>Points Required: </b>
                                                            <asp:Label ID="lblPointsRequired" runat="server"></asp:Label>
                                                        </p>
                                                        <p class="text-muted text-sm">
                                                            <b>Required to Next <%=ATI.Loyalty.WebApp.Global.TierDisplayName %>: </b>
                                                            <asp:Label ID="lblnextTierPoints" runat="server"></asp:Label>
                                                            <asp:Label ID="lblnextTierPointsDate" runat="server" CssClass="displayNone"></asp:Label>
                                                        </p>
                                                    </div>
                                                </asp:Panel>
                                                <asp:Panel ID="tbPlayerImages" runat="server" Visible="false" CssClass="row">
                                                    <div class="col-6 text-center">
                                                        <span class="text-bold">Profile Image</span>
                                                        <div class="zoomin">
                                                            <asp:Image ID="imgPlyrImage" runat="server" ImageUrl="~/Images/NoImageFound.png" CssClass="img-rounded img-fluid" />
                                                        </div>
                                                    </div>
                                                    <div class="col-6 text-center">
                                                        <span class="text-bold">Identification Image</span>
                                                        <div class="zoomin">
                                                            <asp:Image ID="imgIdentificationImg" runat="server" ImageUrl="~/Images/NoImageFound.png" CssClass="img-rounded img-fluid" />
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>

                                            <div class="card-footer">
                                                <div class="text-right">
                                                    <div class="form-group">
                                                        <asp:Button ID="BtnPrintCard" runat="server" CssClass="btn btn-sm btn-info" OnClick="BtnPrintCard_Click" Text="Reprint Card" />
                                                        <asp:LinkButton Text="Add PIN" CssClass="btn btn-sm btn-info" ID="btnAddPin" runat="server" OnClick="btnAddPin_Click" />
                                                        <asp:LinkButton Text="Reset PIN" CssClass="btn btn-sm btn-info" ID="btnResetPin" runat="server" OnClick="btnResetPin_Click" />
                                                        <asp:LinkButton Text="Edit Contact Info" CssClass="btn btn-sm btn-info" ID="btnEditContactInfo" runat="server" OnClick="BtnEditContactInfo_Click" />
                                                        <asp:LinkButton OnClientClick="javascript:launchcard();" Text="Reprint Card" CssClass="btn btn-sm btn-info displayNone" ID="lnkReprintCard" runat="server" />
                                                        <asp:LinkButton ID="lnkReissueCard" runat="server" OnClick="lnkReissueCard_Click" CssClass="btn btn-sm btn-info" Text="Reissue Card" />
                                                        <asp:Button ID="btnIssueComp" runat="server" CssClass="btn btn-sm btn-info" OnClick="btnIssueComp_Click" Text="Issue Comp" />
                                                    </div>
<div class="clsflag">

                                                    <asp:Button ID="btnIh" Text="Ih" Class="btn btn-sm playerFlagIh" Visible="false" runat="server" />
                                                    <asp:Button ID="btnBucketFrz" runat="server" CssClass="btn btn-sm playerFlagFZ" OnClick="btnBucketFrz_Click" Text="FZ" ToolTip="Frozen Account" />
                                                    <asp:Button ID="btnAR" runat="server" CssClass="btn btn-sm playerFlagAR" OnClick="btnAR_Click" Text="AR" /><%--Done--%>
                                                    <asp:Button ID="btnPC" runat="server" Visible="false" CssClass="btn btn-sm playerFlagPC" Text="PC" ToolTip="PBT Cash Account" /><%--Done--%>
                                                    <asp:Button ID="btnWT" runat="server" Visible="false" CssClass="btn btn-sm playerFlagWT" Text="WT" ToolTip="Wallet" /><%--Done--%>
                                                    <asp:Button ID="btnNA" runat="server" CssClass="btn btn-sm playerFlagNA" OnClick="btnNA_Click" Text="NA" /><%--Done--%>
                                                    <asp:Button ID="btnBalanceExp" runat="server" OnClick="btnBalanceExp_Click" CssClass="btn btn-sm playerFlagBX" Text="BX" />
                                                    <%--Done--%>
                                                    <asp:Button ID="btnDap1" runat="server" CssClass="btn btn-sm playerFlagEx" OnClick="btnDap_Click" Text="EX" />
                                                    <%--Done--%>
                                                    <asp:Button ID="btnFl" runat="server" CssClass="btn btn-sm playerFlagFL" OnClick="btnFl_Click" Text="Fl" />
                                                    <%--Done--%>                                                    
                                                    <asp:Button ID="btnMerge1" runat="server" CssClass="btn btn-sm playerFlagME" OnClick="btnMerge_Click" Text="Me" />
                                                    <asp:Button ID="btnAssociatedHosts" runat="server" OnClick="btnAssociatedHosts_Click" Text="Hs" CssClass="btn btn-sm playerFlagHs" Visible="false" />
                                                    <%--Done--%>
                                                    <asp:Button ID="btnCmntCount" runat="server" OnClick="btnCmntCount_Click" Text="0" CssClass="btn btn-sm playerFlagCmt" Visible="false" />
                                                    <%--Done--%>                                                    
                                                    <asp:Button ID="btnInt" OnClick="btnInt_Click" Text="In" CssClass="btn btn-sm playerFlagIn" Visible="false" runat="server" />
                                                    <%--Done--%>
                                                    <asp:Button ID="btnCr" Text="Cr" OnClick="btnCr_Click" Class="btn btn-sm playerFlagCr" Visible="false" runat="server" />
                                                    <%--Done--%>
                                                    <asp:Button ID="btnLt" Text="LT" OnClick="btnLt_Click" Class="btn btn-sm playerFlagLT" Visible="false" runat="server" />
                                                    <%--Done--%>
                                                    <asp:Button ID="btnHt" OnClick="btnHt_Click" Text="Ht" Class="btn btn-sm playerFlagHt" Visible="false" runat="server" /><%--Done--%>

                                                    <asp:Button ID="btnLd" OnClick="btnLd_Click" Text="Ld" Class="btn btn-sm playerFlagLd" Visible="false" runat="server" />
                                                    <%--Done--%>                                                    
                                                    <asp:Button ID="btnBd" OnClick="btnBd_Click" Text="Bd" Class="btn btn-sm playerFlagBd" Visible="false" runat="server" />
                                                    <%--Done--%>
                                                    <asp:Button ID="btnNc" OnClick="btnNc_Click" Text="NC" Class="btn btn-sm playerFlagNC" Visible="false" runat="server" />
                                                    <%--Done--%>
                                                    <asp:Button ID="btnDe" OnClick="btnDe_Click" Text="DI" Class="btn btn-sm playerFlagDI" Visible="false" runat="server" /><%--Done--%>
                                                    <asp:Button ID="btnTr" OnClick="btnTr_Click" Text="Tr" Class="btn btn-sm playerFlagTr" Visible="false" runat="server" />
                                                    <%--Done--%>

                                                    <asp:Button ID="secondryAddressFlag" OnClick="btnsecondryAddressFlag_Click" Text="Sa" Class="btn btn-sm playerFlagSa" Visible="false" runat="server" />
                                                    <%--Done--%>
                                                    <asp:Button ID="btnExpiredIDflag" Text="ID" OnClick="btnExpiredIDflag_OnClick" Class="btn btn-sm playerFlagID" Visible="false" runat="server" />
                                                    <%--Done--%>
                                                    <asp:Button ID="btnTempAccountFlag" OnClick="btnTempAccountFlag_Click" Text="TM" Class="btn btn-sm playerFlagTm" Visible="false" runat="server" />                                                                                                  
                                                    <%--Done--%>
                                                    <asp:Button ID="btnEp" Text="Ep" OnClick="btnEp_Click" Class="btn btn-sm playerFlagEp" Visible="true" runat="server" />
                                                    <%--UI Design remain for page--%>
                                                    <asp:Button ID="btnEr" Text="Er" OnClick="btnEr_Click" Class="btn btn-sm playerFlagEr" Visible="true" runat="server" />
                                                    <%--UI Design remain for page--%>
                                                    <asp:Button ID="btnPinLock" OnClick="btnPinLock_Click" Text="BP" CssClass="btn btn-sm playerFlagBP" Visible="false" runat="server" ToolTip="Bad PIN" />
                                                    <%--Done--%>
                                                    <asp:Button ID="btnMr" runat="server" CssClass="btn btn-sm playerFlagMR" OnClick="btnMR_Click" Text="MR" ToolTip="Merge Error"/>
                                                </div>
</div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlPlayerInfo" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6 col-6">
                                <div class="card card-widget">
                                    <div class="card-header">
                                        <h3 class="card-title">Balance Summary</h3>
                                        <div class="card-tools">
                                            <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                <i class="fas fa-expand"></i>
                                            </button>
                                        </div>
                                    </div>
                                    <!-- /.card-header -->
                                    <div class="card-body balinfo">
                                        <ul class="nav flex-column">
                                            <li class="nav-item" id="liTierPoints" runat="server">
                                                <a href="DashboardPlayerEarnings.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>&TierPointErn=true" class="nav-link">
                                                    <span class="ml-4">
                                                        <%: TierPointsDisplay %> 
                                                    </span>
                                                    <span id="spnTierPoints" runat="server" class="float-right badge bg-success">0</span>
                                                </a>
                                            </li>
                                            <li class="nav-item" id="liTierPointsEarnedToday" runat="server">
                                                <a href="DashboardPlayerEarnings.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>&TierPointErn=true" class="nav-link">
                                                    <span class="ml-4">
                                                        <%: TierPointsDisplay %> Earned Today 
                                                    </span>
                                                    <span id="spnPointsEarnedToday" runat="server" class="float-right badge bg-success">0</span>
                                                </a>
                                            </li>
                                            <li class="nav-item" id="liUniversalPromo" runat="server">
                                                <a href="javascript:void(0);" onclick="showModelPopup('Bucket Balances Popup', 'ViewBucketBalances_Popup.aspx?Child=148&PlayerId=<%:playerID %>&bvId=<%:PromoBucketViewId %>','','','','460px')" class="nav-link">
                                                    <span class="ml-4">
                                                        <%: UniversalPromoDisplay %>
                                                    </span>
                                                    <span id="spnUniversalPromo" runat="server" class="float-right badge bg-success">0</span>
                                                </a>
                                            </li>

                                            <li class="nav-item" id="liUniversalPromoAwards" runat="server">
                                                <a href="DashboardBucketAwards.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>" class="nav-link">
                                                    <span class="ml-4">
                                                        <%: UniversalPromoDisplay %> Awards
                                                    </span>
                                                    <span id="spnUniversalPromoAwards" runat="server" class="float-right badge bg-success">$0.00</span>
                                                </a>
                                            </li>

                                            <li class="nav-item" id="liPrimaryPoint" runat="server" onclick="return TogglePanel(this, 'liPrimaryPointSubBuckets')">
                                                <span href="javascript:void(0);" class="nav-link">
                                                    <%if (_primaryPointsSubBuckets.Any())
                                                        {%>
                                                    <i id="iPrimaryPoint" class="fa fa-chevron-circle-right text-info"></i>
                                                      <span class="ml-2">
                                                        <%: PrimaryPointBucketName %>
                                                    </span>
                                                    <%}
                                                    else
                                                    { %>
                                                    <span class="ml-4">
                                                        <%: PrimaryPointBucketName %>
                                                    </span>
                                                    <%} %>
                                                    <span id="spnPrimaryPoint" runat="server" class="float-right badge bg-success">0</span>
                                                </span>
                                            </li>

                                            <%if (_primaryPointsSubBuckets.Any())
                                                {%>

                                            <li id="liPrimaryPointSubBuckets" style="display:none;">
                                                <ul class="nav flex-column">
                                                    <% foreach (var pBucket in _primaryPointsSubBuckets)
                                                        { %>
                                                    <li class="nav-item ml-5">
                                                        <span href="javascript:void(0);" class="nav-link"><%: pBucket.BucketName%>  <span class="float-right badge bg-success"><%:pBucket.BucketBalance %></span>
                                                        </span>
                                                    </li>

                                                    <%} %>
                                                </ul>
                                            </li>
                                            <%  } %>

                                            <li class="nav-item" id="liPrimaryPointToday" runat="server" >
                                                <span href="javascript:void(0);" class="nav-link">
                                                    <span class="ml-4">
                                                        <%: PrimaryPointBucketName %> Earned Today 
                                                    </span>
                                                    <span id="spnPrimaryPointToday" runat="server" class="float-right badge bg-success">0</span>
                                                </span>
                                            </li>
                                            <li class="nav-item" id="liPrimaryPointAward" runat="server">
                                                <span href="javascript:void(0);" class="nav-link">
                                                    <span class="ml-4">
                                                        <%: PrimaryPointBucketName %> Awards 
                                                    </span>
                                                    <span id="spnPrimaryPointAward" runat="server" class="float-right badge bg-success">0</span>
                                                </span>
                                            </li>

                                            <li class="nav-item" id="liCompBucket" runat="server" onclick="return TogglePanel(this, 'licompOnOasisSubBuckets')">
                                                <span href="javascript:void(0);" class="nav-link">
                                                    <%if (_compOnOasisSubBuckets.Any())
                                                        {%>
                                                    <i id="iOasisCompBucket" class="fa fa-chevron-circle-right text-info"></i>
                                                    <span class="ml-2">
                                                        <%: OasisCompBucketName %>
                                                    </span>
                                                    <%}
                                                        else
                                                        { %>
                                                    <span class="ml-4">
                                                        <%: OasisCompBucketName %>
                                                    </span>
                                                    <%} %>
                                                    <span id="spnOasisCompBucket" runat="server" class="float-right badge bg-success">0</span>
                                                </span>
                                            </li>

                                            <%if (_compOnOasisSubBuckets.Any())
                                                {%>
                                            <li id="licompOnOasisSubBuckets" style="display:none;">
                                                <ul class="nav flex-column">
                                                    <% foreach (var pBucket in _compOnOasisSubBuckets)
                                                        { %>
                                                    <li class="nav-item ml-5">
                                                        <span href="javascript:void(0);" class="nav-link"><%: pBucket.BucketName%>  <span class="float-right badge bg-success"><%:pBucket.BucketBalance %></span>
                                                        </span>
                                                    </li>
                                                    <%} %>
                                                </ul>
                                            </li>
                                            <%  } %>

                                            <li class="nav-item" id="liCompBucketEarnedToday" runat="server">
                                                <span href="javascript:void(0);" class="nav-link">
                                                    <span class="ml-4">
                                                        <%: OasisCompBucketName %> Earned Today 
                                                    </span>
                                                    <span id="spnOasisCompBucketEarnToday" runat="server" class="float-right badge bg-success">0</span>
                                                </span>
                                            </li>
                                            <li class="nav-item" id="liCompBucketAwards" runat="server">
                                                <span href="javascript:void(0);" class="nav-link">
                                                    <span class="ml-4">
                                                        <%: OasisCompBucketName %> Awards 
                                                    </span>
                                                    <span id="spnOasisCompBucketAwards" runat="server" class="float-right badge bg-success">0</span>
                                                </span>
                                            </li>
                                        </ul>
                                    </div>

                                    <!-- /.card-body -->
                                    <div class="card-footer">
                                        <div class="text-right">
                                            <a class="btn btn-sm bg-info" onclick="showCurrentTab('bal')">View Balance Detail</a>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-12 col-md-12">
                                <div class="card card-widget">
                                    <div class="card-header">
                                           <h3 class="card-title" style="font-size:small;font-weight:bold;">Player Trip Summary</h3>
                                        <div class="card-tools">
                                            <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                <i class="fas fa-expand"></i>
                                            </button>
                                        </div>
                                        </div>
                                    <asp:UpdatePanel ID="updPlayerTripSummary" runat="server">
                                        <ContentTemplate>
                                            <div class="row form-group ml-2" style="font-size:small">
                                                <div class="col-2 col-md-2">
                                                    <asp:Label ID="lblRatingType" runat="server" Text="Rating Type" />
                                                    <asp:DropDownList ID="ddlRatingType" CssClass="form-control form-control-sm" runat="server" ></asp:DropDownList>
                                                </div>
                                                <div class="col-2 col-md-2">
                                                    <asp:Label ID="lblProperty" runat="server" Text="Property" />
                                                    <asp:DropDownList ID="ddlPropertyTrip" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                                </div>
                                                <div class="col-2 col-md-2 p-3">
                                                  <div class="btn-group btn-group-sm ml-5">
                                                        <asp:LinkButton runat="server" ID="btnTripData" Text="Trip Data" Width="100px" CssClass="btn btn-info" OnClick="btnTripData_Click"></asp:LinkButton>
                                                        <button type="button" class="btn btn-secondary">
                                                            <i id="btnSearchIcon" class="fa fa-chevron-circle-right"></i>
                                                        </button>
                                                </div>
                                                </div>
                                                <div class="col-2 col-md-2 p-3">
                                                   <div class="btn-group btn-group-sm">
                                                        <asp:LinkButton runat="server" ID="btnComparisionPeriod" Text="Comparison Period" CssClass="btn btn-info" OnClick="btnComparisionPeriod_Click" ></asp:LinkButton>
                                                        <button type="button" class="btn btn-secondary">
                                                            <i id="btnSearchIcon1" class="fa fa-chevron-circle-right"></i>
                                                        </button>
                                                </div>
                                                </div>
                                                <div class="col-2 col-md-2 ml-5">
                                                    <asp:Label ID="lblPredominantActivity" runat="server" Text="Predominant Activity"></asp:Label>
                                                    <asp:TextBox ID="txtPredominantActivity" runat="server" CssClass="form-control form-control-sm" Text="Table Games" Enabled="false"/>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-12 col-md-12">
                                                    <asp:GridView ID="gvTripList" runat="server" GridLines="None" OnRowDataBound="gvTripList_RowDataBound" AutoGenerateColumns="false" CssClass="table table-head-fixed text-nowrap" ShowFooter="true">
                                                        <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <FooterStyle BackColor="#424342" Font-Bold="True" ForeColor="White" CssClass="MyFooterCSS" />
                                                        <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                                            NextPageText="Next" LastPageText="Last" />
                                                        <EmptyDataTemplate>
                                                            No Criteria Exist.
                                                        </EmptyDataTemplate>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                            <div class="row form-group">
                                                <div class="col-9 col-md-9">

                                                </div>
                                                <div class="col-2 col-md-2">
                                                  <div class="btn-group btn-group-sm ml-5">
                                                        <asp:LinkButton runat="server" ID="lnkSaveSearchSettings" Text="Save Search Settings" Width="150px" CssClass="btn btn-info"></asp:LinkButton>
                                                      
                                                </div>
                                                </div>
                                                <div class="col-1 col-md-1">
                                                   <div class="btn-group btn-group-sm">
                                                        <asp:LinkButton runat="server" ID="lnkExportData" Text="Export Data" CssClass="btn btn-info"></asp:LinkButton>                                                        
                                                </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    </div>
                            </div>
                        </div>
                        <div class="row" style="display:none">
                            <div class="col-md-6 col-6">
                                <div class="card card-widget">
                                    <div class="card-header">
                                        <h3 class="card-title">Tier Info</h3>
                                        <div class="card-tools">
                                            <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                <i class="fas fa-expand"></i>
                                            </button>
                                        </div>
                                    </div>
                                    <asp:UpdatePanel ID="updTierInfo" runat="server">
                                        <ContentTemplate>
                                            <div class="card-body tierinfo">

                                                <dl>
                                                    <dt>PROGRESS</dt>
                                                </dl>
                                                <dl class="row">
                                                    <dt class="col-sm-4">Current Tier 
                                                    </dt>
                                                    <dd class="col-sm-8">
                                                        <asp:Label ID="lblCurrentTier" runat="server" Text="" />
                                                    </dd>
                                                    <dt class="col-sm-4">Tier Points
                                                    </dt>
                                                    <dd class="col-sm-8">
                                                        <asp:Label ID="lblCurrentTierPoints" runat="server" Text="" />
                                                    </dd>
                                                    <dt class="col-sm-4">Points to Retain Tier 
                                                    </dt>
                                                    <dd class="col-sm-8">
                                                        <asp:Label ID="lblPointsToRetainTier" runat="server" Text="" />
                                                    </dd>
                                                </dl>

                                                <dl class="row">
                                                    <dt class="col-sm-4">Next Tier 
                                                    </dt>
                                                    <dd class="col-sm-8">
                                                        <asp:Label ID="lblNextTierName" runat="server" Text="" />
                                                    </dd>
                                                    <dt class="col-sm-4">Points Required 
                                                    </dt>
                                                    <dd class="col-sm-8">
                                                        <asp:Label ID="lblTierPointsRequired" runat="server" Text="" />
                                                    </dd>
                                                    <dt class="col-sm-4">Points to Earn Next Tier
                                                    </dt>
                                                    <dd class="col-sm-8">
                                                        <asp:Label ID="lblPointsToEarnNextTier" runat="server" Text="" />
                                                    </dd>

                                                </dl>
                                                <dl>
                                                    <dt>NEXT SCHEDULED EXPIRATIONS
                                                    </dt>
                                                </dl>
                                                <dl class="row">
                                                    <dt class="col-sm-4">Next Tier Expiration 
                                                    </dt>
                                                    <dd class="col-sm-8">
                                                        <asp:Label ID="lblNextTierExpiration" runat="server" Text="" />
                                                    </dd>
                                                </dl>
                                                <dl class="row">
                                                    <dt class="col-sm-6">Next Tier Points Expiration 
                                                    </dt>
                                                    <dd class="col-sm-6">
                                                        <asp:Label ID="lblNextTierPointsExpiration" runat="server" Text="" />

                                                    </dd>
                                                </dl>
                                            </div>

                                            <div class="card-footer">
                                                <div class="text-right">
                                                    <asp:Button ID="btnViewTierHistory" runat="server" CssClass="btn btn-sm btn-info" OnClick="BtnViewTierHistory_Click" Text="View Tier History" />
                                                </div>
                                            </div>

                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="col-md-6 col-6">
                                <asp:UpdatePanel ID="updTheoWin" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="card card-widget">
                                            <div class="card-header">
                                                <h3 class="card-title"></h3>
                                                <asp:DropDownList CssClass="form-control form-control-sm" ID="ddlTheoWinGraph" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTheoWinGraph_SelectedIndexChanged">
                                                    <asp:ListItem Text="Theo Win By Property" Value="THW"></asp:ListItem>
                                                    <asp:ListItem Text="Tier Points by Type" Value="TPT"></asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:HiddenField ID="hdnPieChartTitle" runat="server" />
                                                <div class="card-tools">
                                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                        <i class="fas fa-expand"></i>
                                                    </button>
                                                </div>
                                            </div>
                                            <!-- /.card-header -->
                                            <div class="card-body" style="display: block; height: 305px;">
                                                <canvas id="donutChart" style="display: none;"></canvas>

                                                <div class="row">
                                                    <div class="col col-md">
                                                        <span>Dom Property:</span>
                                                        <asp:Label ID="lblDomProperty" runat="server"></asp:Label>
                                                    </div>
                                                    <div class="col col-md">
                                                        <span>Dom Reason:</span>
                                                        <asp:Label ID="lblDomReasonDesc" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col col-md">
                                                        <asp:UpdatePanel runat="server" ID="upd2">
                                                            <ContentTemplate>
                                                                <div onclick="return launchTheoWindow();">
                                                                    <iframe id="theiframe" src="PlayerDashboardTheoWinChart.aspx" style="width: 100%; height: 255px;"
                                                                        frameborder="0" scrolling="no" onload="iframeclick()"></iframe>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>

                                                </div>

                                            </div>
                                            <!-- /.card-body -->
                                        </div>
                                    </ContentTemplate>

                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlTheoWinGraph" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                    </div>
                    <div class="tab-pane fade" id="custom-tabs-three-profile" role="tabpanel" aria-labelledby="custom-tabs-three-profile-tab">
                        <div class="row">
                            <div class="col-12 col-sm-12">
                                <div class="">
                                    <div class="card-header">
                                        <h3 class="card-title">Balance Detail</h3>
                                        <div class="card-tools">
                                            <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                <i class="fas fa-expand"></i>
                                            </button>
                                        </div>
                                    </div>
                                    <div class="card-body">



                                        <asp:UpdatePanel ID="updBalanceSummary" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="row">
                                                    <div class="col col-md"></div>
                                                    <div class="col col-md text-right">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chkIncludeZeroBalance" runat="server" Text="Include Buckets with Zero balance" Checked="true" AutoPostBack="true" />
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group mb-1">
                                                            <input type="text" id="txtBalanceSearch" class="form-control form-control-sm" placeholder="Search">
                                                            <div class="input-group-append" id="dv-btn-search">
                                                                <span class="input-group-text"><i class="fas fa-search"></i></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col-6 col-md-6">
                                                        <div class="card card-info">
                                                            <div class="card-header">
                                                                <h3 class="card-title">Pinned Buckets</h3>
                                                                <div class="card-tools">
                                                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                                        <i class="fas fa-expand"></i>
                                                                    </button>
                                                                </div>
                                                            </div>
                                                            <div class="card-body bal-body">
                                                                <div class="row">
                                                                    <div class="col col-md">
                                                                        <table class="table table-head-fixed text-nowrap" id="tbl-pin-bucket">
                                                                            <thead>
                                                                                <tr>
                                                                                    <th></th>
                                                                                    <th>Bucket Name</th>
                                                                                    <th class="w25">Balance</th>
                                                                                </tr>
                                                                            </thead>
                                                                            <tbody>
                                                                                <% if (_pinnedBucketViewBalances != null
                                                                                                   && _pinnedBucketViewBalances.Count > 0)
                                                                                    {
                                                                                        foreach (var bv in _pinnedBucketViewBalances)
                                                                                        {
                                                                                            var childIndex = 0;
                                                                                            var bViewDisplay = bv.Name;
                                                                                            if (bv.Name.Length > 70)
                                                                                            {
                                                                                                bViewDisplay = bv.Name.Substring(0, 70) + "...";
                                                                                            }
                                                                                            var fontcolor = "";
                                                                                            if (bv.Balance.Contains("-"))
                                                                                            {
                                                                                                fontcolor = "error";
                                                                                                bv.Balance = string.Format("({0})", bv.Balance.Replace("-", string.Empty));
                                                                                            }
                                                                                %>
                                                                                <tr id="tr-pin<%:bv.Id %>">
                                                                                    <td class="w20">
                                                                                        <div id="div<%:bv.Id%>" class="btn" title="Unpin Bucket" onclick="return unPinBucket1('<%:bv.Id %>')">
                                                                                            <i id="iunpin<%:bv.Id %>" class="fas fa-times text-danger"></i>
                                                                                        </div>
                                                                                        <% if (bv.BucketBalances.Count >= 1 && bv.IsConsolidatedBucketView)
                                                                                            { %>
                                                                                        <button id="btnExpndCllpse<%:bv.Id %>" class="btn" onclick="return ToggleGridPanel(this, 'tr-pin-child-p<%:bv.Id %>')">
                                                                                            <i id="iExpndCllpse<%:bv.Id %>" class="fa fa-chevron-circle-right text-info"></i>
                                                                                        </button>
                                                                                        <%} %>

                                                                                    </td>
                                                                                    <td title="<%:bv.Name %>" class="bv-name">
                                                                                        <% if (bv.IsPromoBucket)
                                                                                            { %>
                                                                                        <a href="DashBoardPBTAward.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>&bvId=<%: bv.Id %>">
                                                                                            <%: bViewDisplay %>
                                                                                        </a>
                                                                                        <%}
                                                                                            else if (bv.IsTierPointBucket)
                                                                                            { %>
                                                                                        <a href="DashboardPlayerEarnings.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>&bvId=<%: bv.Id %>&TierPointErn=true">
                                                                                            <%: bViewDisplay %>
                                                                                        </a>
                                                                                        <%}
                                                                                            else if (bv.IsDcompBucket)
                                                                                            { %>
                                                                                        <a href="DashBoardDiscretionaryComps.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>&bvId=<%: bv.Id %>">
                                                                                            <%: bViewDisplay %>
                                                                                        </a>
                                                                                        <%}
                                                                                            else
                                                                                            {%>
                                                                                        <a href="DashBoardRunningBalance.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>&bvId=<%: bv.Id %>">
                                                                                            <%: bViewDisplay %>
                                                                                        </a>
                                                                                        <%} %>
                                                                                    </td>
                                                                                    <td class="w25 <%:fontcolor %>">
                                                                                        <%: bv.Balance %>
                                                                                    </td>
                                                                                </tr>

                                                                                <% if (bv.BucketBalances.Count >= 1 && bv.IsConsolidatedBucketView)
                                                                                    { %>

                                                                                <tr id="tr-pin-child-p<%:bv.Id %>" style="display: none;">
                                                                                    <td></td>
                                                                                    <td colspan="2">
                                                                                        <table class="table table-head-fixed text-nowrap mb-0" id="child-tbl-pin-<%:bv.Id %>">
                                                                                            <tbody>
                                                                                                <% foreach (var bucket in bv.BucketBalances)
                                                                                                    {
                                                                                                        childIndex++;
                                                                                                        fontcolor = string.Empty;
                                                                                                        if (bucket.BucketBalance.Contains("-"))
                                                                                                        {
                                                                                                            fontcolor = "error";
                                                                                                            bucket.BucketBalance = string.Format("({0})", bucket.BucketBalance.Replace("-", string.Empty));
                                                                                                        }

                                                                                                        var bucketDisplay = bucket.BucketName;
                                                                                                        if (bucket.BucketName.Length > 70)
                                                                                                        {
                                                                                                            bucketDisplay = bucket.BucketName.Substring(0, 70) + "...";
                                                                                                        }
                                                                                                %>
                                                                                                <tr id="tr-pinChild<%: bv.Id %>-<%:childIndex %>">
                                                                                                    <td title="<%: bucket.BucketName %>" class="bucketname"><%: bucketDisplay %> </td>
                                                                                                    <td class="w25 <%:fontcolor%>"><%: bucket.BucketBalance %></td>
                                                                                                </tr>
                                                                                                <% } %>
                                                                                            </tbody>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>

                                                                                <%} %>

                                                                                <%}
                                                                                    }
                                                                                    else
                                                                                    {%>
                                                                                <tr id="tr-tbl-pin-bucket">
                                                                                    <td colspan="3" class="text-center error">Pinned bucket not available.</td>
                                                                                </tr>
                                                                                <%} %>
                                                                                <tr id="tr-tbl-pin-bucket" style="display:none;">
                                                                                    <td colspan="3" class="text-center error">Pinned bucket not available.</td>
                                                                                </tr>
                                                                            </tbody>
                                                                        </table>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-6 col-md-6">
                                                        <div class="card card-info">
                                                            <div class="card-header">
                                                                <h3 class="card-title">Buckets</h3>
                                                                <div class="card-tools">
                                                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                                        <i class="fas fa-expand"></i>
                                                                    </button>
                                                                </div>
                                                            </div>
                                                            <div class="card-body bal-body">
                                                                <div class="row">
                                                                    <div class="col col-md">
                                                                        <table class="table table-head-fixed text-nowrap" id="tbl-buckets">
                                                                            <thead>
                                                                                <tr>
                                                                                    <th class="w20"></th>
                                                                                    <th>Bucket Name</th>
                                                                                    <th class="w25">Balance</th>
                                                                                </tr>
                                                                            </thead>
                                                                            <tbody>
                                                                                <%
                                                                                    if (_bucketViewBalances != null 
                                                                                        && _bucketViewBalances.Count > 0)
                                                                                    {
                                                                                        foreach (var bucketView in _bucketViewBalances)
                                                                                        {
                                                                                            var childIndex = 0;
                                                                                            if (_pinnedBucketViewBalances != null
                                                                                                && _pinnedBucketViewBalances.Any(b => b.Id.Equals(bucketView.Id)))
                                                                                            {
                                                                                                continue;
                                                                                            }
                                                                                            var bucketViewDisplay = bucketView.Name;
                                                                                            if (bucketView.Name.Length > 70)
                                                                                            {
                                                                                                bucketViewDisplay = bucketView.Name.Substring(0, 70) + "...";
                                                                                            }
                                                                                            var fontcolor = "";
                                                                                            if (bucketView.Balance.Contains("-"))
                                                                                            {
                                                                                                fontcolor = "error";
                                                                                                bucketView.Balance = string.Format("({0})", bucketView.Balance.Replace("-", string.Empty));
                                                                                            }
                                                                                %>
                                                                                <tr id="tr-buc<%:bucketView.Id %>">
                                                                                    <td class="w20">
                                                                                        <div id="btn<%: bucketView.Id %>" class="btn" title="Pin Bucket" onclick="return pinBucket('<%:bucketView.Id %>')">
                                                                                            <i id="ipin<%: bucketView.Id %>" class="fas fa-thumbtack text-info"></i>
                                                                                        </div>
                                                                                        <% if (bucketView.BucketBalances.Count >= 1 && bucketView.IsConsolidatedBucketView)
                                                                                            { %>
                                                                                        <button id="btnExpndCllpse<%:bucketView.Id %>" class="btn" onclick="return ToggleGridPanel(this, 'tr-buc-child-p<%:bucketView.Id %>')">
                                                                                            <i id="iExpndCllpse<%:bucketView.Id %>" class="fa fa-chevron-circle-right text-info"></i>
                                                                                        </button>
                                                                                        <%} %>
                                                                                    </td>
                                                                                    <td class="bv-name" title="<%:bucketView.Name %>">

                                                                                        <% if (bucketView.IsPromoBucket)
                                                                                            { %>
                                                                                        <a href="DashBoardPBTAward.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>&bvId=<%: bucketView.Id %>">
                                                                                            <%: bucketViewDisplay %>
                                                                                        </a>
                                                                                        <%}
                                                                                            else if (bucketView.IsTierPointBucket)
                                                                                            { %>
                                                                                        <a href="DashboardPlayerEarnings.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>&bvId=<%: bucketView.Id %>&TierPointErn=true">
                                                                                            <%: bucketViewDisplay %>
                                                                                        </a>
                                                                                        <%}
                                                                                            else if (bucketView.IsDcompBucket)
                                                                                            { %>
                                                                                        <a href="DashBoardDiscretionaryComps.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>&bvId=<%: bucketView.Id %>">
                                                                                            <%: bucketViewDisplay %>
                                                                                        </a>
                                                                                        <%}
                                                                                            else
                                                                                            {%>
                                                                                        <a href="DashBoardRunningBalance.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>&bvId=<%: bucketView.Id %>">
                                                                                            <%: bucketViewDisplay %>
                                                                                        </a>
                                                                                        <%} %>
                                                                                    </td>
                                                                                    <td class="w25 <%:fontcolor %>">
                                                                                        <%: bucketView.Balance %>
                                                                                    </td>
                                                                                </tr>

                                                                                <% if (bucketView.BucketBalances.Count >= 1 && bucketView.IsConsolidatedBucketView)
                                                                                    {%>
                                                                                <tr id="tr-buc-child-p<%:bucketView.Id %>" style="display: none;">
                                                                                    <td></td>
                                                                                    <td colspan="2">
                                                                                        <table class="table table-head-fixed text-nowrap mb-0" id="child-tbl-buc-<%:bucketView.Id %>">
                                                                                            <tbody>
                                                                                                <% foreach (var bucket in bucketView.BucketBalances)
                                                                                                    {
                                                                                                        childIndex++;
                                                                                                        fontcolor = string.Empty;
                                                                                                        if (bucket.BucketBalance.Contains("-"))
                                                                                                        {
                                                                                                            fontcolor = "error";
                                                                                                            bucket.BucketBalance = string.Format("({0})", bucket.BucketBalance.Replace("-", string.Empty));
                                                                                                        }

                                                                                                        var bucketDisplay = bucket.BucketName;
                                                                                                        if (bucket.BucketName.Length > 70)
                                                                                                        {
                                                                                                            bucketDisplay = bucket.BucketName.Substring(0, 70) + "...";
                                                                                                        }
                                                                                                %>
                                                                                                <tr id="tr-bucChild<%:bucketView.Id%>-<%:childIndex %>">
                                                                                                    <td title="<%: bucket.BucketName %>" class="bucketname"><%: bucketDisplay %></td>
                                                                                                    <td class="w25 <%: fontcolor %> "><%: bucket.BucketBalance %></td>
                                                                                                </tr>
                                                                                                <% } %>
                                                                                            </tbody>
                                                                                        </table>
                                                                                    </td>

                                                                                </tr>
                                                                                <%} %>
                                                                                <%}
                                                                                    }
                                                                                    else
                                                                                    {%>
                                                                                <tr id="tr-tbl-buckets">
                                                                                    <td colspan="3" class="text-center error">Bucket balances not available. </td>
                                                                                </tr>
                                                                                <%} %>

                                                                                <tr id="tr-tbl-buckets" style="display: none;">
                                                                                    <td colspan="3" class="text-center error">Bucket balances not available.</td>
                                                                                </tr>

                                                                            </tbody>
                                                                        </table>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col-6 col-md-6">
                                                        <div class="card card-info">
                                                            <div class="card-header">
                                                                <h3 class="card-title">Bucket Awards</h3>
                                                                <div class="card-tools">
                                                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                                        <i class="fas fa-expand"></i>
                                                                    </button>
                                                                </div>
                                                            </div>
                                                            <div class="card-body bal-body">
                                                                <div class="row">
                                                                    <div class="col col-md">
                                                                        <table class="table table-head-fixed text-nowrap" id="tbl-award-buckets">
                                                                            <thead>
                                                                                <tr>
                                                                                    <th></th>
                                                                                    <th>Bucket Name</th>
                                                                                    <th class="w25">Balance</th>
                                                                                </tr>
                                                                            </thead>
                                                                            <tbody>
                                                                                <% if (_bucketAwardBalances != null && _bucketAwardBalances.Count > 0)
                                                                                    {
                                                                                        foreach (var award in _bucketAwardBalances)
                                                                                        {
                                                                                            var childIndex = 0;
                                                                                            var awardViewDisplay = award.Name;
                                                                                            if (award.Name.Length > 70)
                                                                                            {
                                                                                                awardViewDisplay = award.Name.Substring(0, 70) + "...";
                                                                                            }
                                                                                            var fontcolor = "";
                                                                                            if (award.Balance.Contains("-"))
                                                                                            {
                                                                                                fontcolor = "error";
                                                                                                award.Balance = string.Format("({0})", award.Balance.Replace("-", string.Empty));
                                                                                            }

                                                                                %>
                                                                                <tr id="tr-aw<%:award.Id %>">
                                                                                    <td class="w20">
                                                                                        <%--  <div id="btn<%: award.Id %>" class="btn" title="Pin Bucket" onclick="return pinBucket('<%:award.Id %>')">
                                                                                            <i id="ipin<%: award.Id %>" class="fas fa-thumbtack text-info"></i>
                                                                                        </div>--%>
                                                                                        <% if (award.BucketBalances.Count >= 1 && award.IsConsolidatedBucketView)
                                                                                            { %>
                                                                                        <button id="btnExpndCllpse-aw<%:award.Id %>" class="btn" onclick="return ToggleGridPanel(this, 'tr-aw-child-p<%:award.Id %>')">
                                                                                            <i id="iExpndCllpse-aw-<%:award.Id %>" class="fa fa-chevron-circle-right text-info"></i>
                                                                                        </button>
                                                                                        <%} %>
                                                                                    </td>
                                                                                    <td title="<%:award.Name %>" class="bv-name">
                                                                                        <%: awardViewDisplay %>
                                                                                        <%-- <a href="DashboardPlayerTransaction.aspx?UPlayerId=<%:str_UniversalPlayerID %>&PlayerId=<%:playerID %>&bvId=<%: award.Id %>" title="<%:award.Name %>">
                                                                                            <%: awardViewDisplay %>
                                                                                        </a>--%>
                                                                                    </td>
                                                                                    <td class="w25 <%:fontcolor %>">
                                                                                        <%: award.Balance %>
                                                                                    </td>
                                                                                </tr>
                                                                                <% if (award.BucketBalances.Count >= 1 && award.IsConsolidatedBucketView)
                                                                                    {%>
                                                                                <tr id="tr-aw-child-p<%:award.Id %>" style="display: none;">
                                                                                    <td></td>
                                                                                    <td colspan="2">
                                                                                        <table class="table table-head-fixed text-nowrap mb-0" id="child-tbl-aw-<%:award.Id %>">
                                                                                            <tbody>
                                                                                                <% foreach (var bucket in award.BucketBalances)
                                                                                                    {
                                                                                                        childIndex++;
                                                                                                        fontcolor = string.Empty;
                                                                                                        if (bucket.BucketBalance.Contains("-"))
                                                                                                        {
                                                                                                            fontcolor = "error";
                                                                                                            bucket.BucketBalance = string.Format("({0})", bucket.BucketBalance.Replace("-", string.Empty));
                                                                                                        }

                                                                                                        var bucketDisplay = bucket.BucketName;
                                                                                                        if (bucket.BucketName.Length > 70)
                                                                                                        {
                                                                                                            bucketDisplay = bucket.BucketName.Substring(0, 70) + "...";
                                                                                                        }
                                                                                                %>
                                                                                                <tr id="tr-buc-child<%:award.Id%>-<%:childIndex %>">
                                                                                                    <td title="<%: bucket.BucketName %>" class="bucketname"><%: bucketDisplay %></td>
                                                                                                    <td class="w25 <%: fontcolor %> "><%: bucket.BucketBalance %></td>
                                                                                                </tr>
                                                                                                <% } %>
                                                                                            </tbody>
                                                                                        </table>
                                                                                    </td>

                                                                                </tr>
                                                                                <%} %>

                                                                                <%}
                                                                                    }
                                                                                    else
                                                                                    { %>
                                                                                <tr id="tr-tbl-award-buckets">
                                                                                    <td colspan="3" class="text-center error">No bucket awards available</td>
                                                                                </tr>
                                                                                <%} %>
                                                                                
                                                                                <tr id="tr-tbl-award-buckets" style="display: none;">
                                                                                    <td colspan="3" class="text-center error">No bucket awards available.</td>
                                                                                </tr>

                                                                            </tbody>
                                                                        </table>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="col-6 col-md-6">
                                                        <div class="card card-info">
                                                            <div class="card-header">
                                                                <h3 class="card-title">Earned Today</h3>
                                                                <div class="card-tools">
                                                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                                        <i class="fas fa-expand"></i>
                                                                    </button>
                                                                </div>
                                                            </div>
                                                            <div class="card-body bal-body">
                                                                <div class="row">
                                                                    <div class="col col-md">
                                                                        <table class="table table-head-fixed text-nowrap" id="tbl-earned-today-buckets">
                                                                            <thead>
                                                                                <tr>
                                                                                    <th></th>
                                                                                    <th>Bucket Name</th>
                                                                                    <th class="w25">Balance</th>
                                                                                </tr>
                                                                            </thead>
                                                                            <tbody>
                                                                                <% if (_earnedTodayBucketBalances != null && _earnedTodayBucketBalances.Count > 0)
                                                                                    {
                                                                                        foreach (var earnedBucket in _earnedTodayBucketBalances)
                                                                                        {
                                                                                            var childIndex = 0;
                                                                                            var awardViewDisplay = earnedBucket.Name;
                                                                                            if (earnedBucket.Name.Length > 70)
                                                                                            {
                                                                                                awardViewDisplay = earnedBucket.Name.Substring(0, 70) + "...";
                                                                                            }
                                                                                            var fontcolor = "";
                                                                                            if (earnedBucket.Balance.Contains("-"))
                                                                                            {
                                                                                                fontcolor = "error";
                                                                                                earnedBucket.Balance = string.Format("({0})", earnedBucket.Balance.Replace("-", string.Empty));
                                                                                            }

                                                                                %>
                                                                                <tr id="tr-earn<%:earnedBucket.Id %>">
                                                                                    <td class="w20">

                                                                                        <% if (earnedBucket.BucketBalances.Count >= 1 && earnedBucket.IsConsolidatedBucketView)
                                                                                            { %>
                                                                                        <button id="btnExpndCllpse-earn<%:earnedBucket.Id %>" class="btn" onclick="return ToggleGridPanel(this, 'tr-earn-child-p<%:earnedBucket.Id %>')">
                                                                                            <i id="iExpndCllpse-earn-<%:earnedBucket.Id %>" class="fa fa-chevron-circle-right text-info"></i>
                                                                                        </button>
                                                                                        <%} %>
                                                                                    </td>
                                                                                    <td title="<%:earnedBucket.Name %>" class="bv-name">
                                                                                        <%: awardViewDisplay %>
                                                                                    </td>
                                                                                    <td class="w25 <%:fontcolor %>">
                                                                                        <%: earnedBucket.Balance %>
                                                                                    </td>
                                                                                </tr>
                                                                                <% if (earnedBucket.BucketBalances.Count >= 1 && earnedBucket.IsConsolidatedBucketView)
                                                                                    {%>
                                                                                <tr id="tr-earn-child-p<%:earnedBucket.Id %>" style="display: none;">
                                                                                    <td></td>
                                                                                    <td colspan="2">
                                                                                        <table class="table table-head-fixed text-nowrap mb-0" id="child-tbl-earn-<%:earnedBucket.Id %>">
                                                                                            <tbody>
                                                                                                <% foreach (var bucket in earnedBucket.BucketBalances)
                                                                                                    {
                                                                                                        childIndex++;
                                                                                                        fontcolor = string.Empty;
                                                                                                        if (bucket.BucketBalance.Contains("-"))
                                                                                                        {
                                                                                                            fontcolor = "error";
                                                                                                            bucket.BucketBalance = string.Format("({0})", bucket.BucketBalance.Replace("-", string.Empty));
                                                                                                        }

                                                                                                        var bucketDisplay = bucket.BucketName;
                                                                                                        if (bucket.BucketName.Length > 70)
                                                                                                        {
                                                                                                            bucketDisplay = bucket.BucketName.Substring(0, 70) + "...";
                                                                                                        }
                                                                                                %>
                                                                                                <tr id="tr-buc-child-earn-<%:earnedBucket.Id%>-<%:childIndex %>">
                                                                                                    <td title="<%: bucket.BucketName %>" class="bucketname"><%: bucketDisplay %></td>
                                                                                                    <td class="w25 <%: fontcolor %> "><%: bucket.BucketBalance %></td>
                                                                                                </tr>
                                                                                                <% } %>
                                                                                            </tbody>
                                                                                        </table>
                                                                                    </td>

                                                                                </tr>
                                                                                <%} %>

                                                                                <%}
                                                                                    }
                                                                                    else
                                                                                    { %>
                                                                                <tr id="tr-tbl-earned-today-buckets">
                                                                                    <td colspan="3" class="text-center error">Bucket balances not available</td>
                                                                                </tr>
                                                                                <%} %>

                                                                                   
                                                                                <tr id="tr-tbl-earned-today-buckets" style="display: none;">
                                                                                    <td colspan="3" class="text-center error">Bucket balances not available</td>
                                                                                </tr>

                                                                            </tbody>
                                                                        </table>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <asp:Button ID="btnRefreshBalanceTab" runat="server" CssClass="displayNone" OnClick="btnRefreshBalanceTab_Click" />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="tab-pane fade" id="custom-tabs-three-messages" role="tabpanel" aria-labelledby="custom-tabs-three-messages-tab">

                    <%--    <asp:UpdatePanel runat="server" ID="updTripsChart" UpdateMode="Always">
                            <ContentTemplate>--%>
                                <div class="row" id="dvTripHistoryGraphHeader" runat="server">
                                    <div class="col-12 col-sm-12">
                                        <div class="card card-widget">
                                            <div class="card-header">
                                                <h3 class="card-title">PLAYER TRIP HISTORY - Lifetime Trips for Slot Ratings at &nbsp;<asp:Label ID="lblDefaultProperty" runat="server"></asp:Label></h3>
                                                <div class="card-tools">
                                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                        <i class="fas fa-expand"></i>
                                                    </button>
                                                </div>
                                            </div>

                                            <div class="card-body" id="dvTripHistoryGraph" runat="server">
                                               <%-- <div class="row" style="min-height: 245px;">--%>
                                                    <asp:UpdatePanel ID="updTripHistoryGraph" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                             <div class="row" style="min-height: 327px;">
                                                            <div class="col-3 col-md-3 border-right">
                                                                <div class="form-group">
                                                                    Choose a Property
                                                                    <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                                                                    </asp:DropDownList>
                                                                </div>

                                                                <div class="form-group">
                                                                    Choose a Pre-Set View
                                                                     <asp:DropDownList ID="ddlPreSetView" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm"
                                                                         OnSelectedIndexChanged="ddlPreSetView_SelectedIndexChanged1">
                                                                     </asp:DropDownList>
                                                                </div>

                                                                <div class="form-group">
                                                                    Buckets
                                                                    <asp:UpdatePanel ID="updBucket" runat="server" UpdateMode="Always">
                                                                        <ContentTemplate>
                                                                            <asp:DropDownList ID="ddlBuckets" runat="server" CssClass="form-control form-control-sm searchable">
                                                                                <%--OnSelectedIndexChanged="ddlPreSetView_SelectedIndexChanged1">--%>
                                                                            </asp:DropDownList>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </div>

                                                                <div class="form-group">
                                                                    <%-- <label style="font-weight: bold;">Create a custom View</label>--%>
                                                                    <div class="row">
                                                                        <div class="col col-md" id="dvCustomStrtDateChart" runat="server" visible="false">
                                                                            From
                                                                     <div class="input-group date datePicker" id="fromDate" data-target-input="nearest">
                                                                         <asp:TextBox ID="txtfrom" placeholder="From" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#fromDate" onchange="DisplayRefresh"></asp:TextBox>
                                                                         <div class="input-group-append" data-target="#fromDate" data-toggle="datetimepicker">
                                                                             <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                         </div>
                                                                     </div>
                                                                        </div>
                                                                        <div class="col col-md" id="dvCustomEndDateChart" runat="server" visible="false">
                                                                            To
                                                                     <div class="input-group date datePicker" id="toDate" data-target-input="nearest">
                                                                         <asp:TextBox ID="txtTo" placeholder="To" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#toDate" onchange="DisplayRefresh"></asp:TextBox>
                                                                         <div class="input-group-append" data-target="#toDate" data-toggle="datetimepicker">
                                                                             <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                         </div>
                                                                     </div>

                                                                        </div>

                                                                    </div>
                                                                </div>

                                                                <div class="form-group float-right">
                                                                    <asp:Button CssClass="btn btn-sm btn-info" ID="btnLineGraph" runat="server" OnClientClick="return ValidateInputs();"
                                                                        BorderStyle="None" OnClick="btnLineGraph_Click" Text="Refresh Chart" />
                                                                </div>

                                                            </div>
                                                            <div class="col-9 col-md-9">

                                                                <asp:UpdatePanel runat="server" ID="upd3" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <%--<div class="row" style="z-index: 1; overflow-y: scroll; overflow-x: hidden; height: 345px;">--%>

                                                                        <div id="dvMsg" style="position: absolute; width: 669px; height: 197px; background-color: white; display: none;">
                                                                            <table>
                                                                                <tr>
                                                                                    <td align="center" valign="middle" style="height: 197px; width: 570px;">
                                                                                        <h4>No Activity
                                                                                        </h4>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </div>
                                                                        <%-- <div class="table-responsive-xl">--%>
                                                                        <%--<table class="table">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td>--%>

                                                                        <div class="row" style="max-width:1100px; overflow:auto;height:325px">
                                                                           <%-- <div class="col-8 col-md-8">--%>
                                                                                <igch:UltraChart ID="UltraChart1" runat="server" ChartType="LineChart" Version="10.3"
                                                                                    CandleChart-HighLowVisible="True" Height="300px" Width="806px">
                                                                                    <Legend Visible="True" BorderThickness="0">
                                                                                        <Margins Left="50" Bottom="0" Right="0" Top="0" />
                                                                                    </Legend>
                                                                                    <ColorModel AlphaLevel="150">
                                                                                    </ColorModel>
                                                                                    <LineChart StartStyle="Square">
                                                                                        <LineAppearances>
                                                                                            <igchartprop:LineAppearance>
                                                                                                <LineStyle MidPointAnchors="True" />
                                                                                                <IconAppearance>
                                                                                                    <PE ElementType="None" />
                                                                                                </IconAppearance>
                                                                                            </igchartprop:LineAppearance>
                                                                                        </LineAppearances>
                                                                                    </LineChart>
                                                                                    <Axis>
                                                                                        <PE ElementType="None" Fill="Cornsilk" StrokeOpacity="225" />
                                                                                        <X LineThickness="1" TickmarkInterval="0" Visible="True" Extent="20">
                                                                                            <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="True" />
                                                                                            <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="False" />
                                                                                            <Labels Font="Verdana, 7pt" HorizontalAlign="Near" ItemFormatString="&lt;ITEM_LABEL&gt;"
                                                                                                Orientation="Horizontal" VerticalAlign="Center">
                                                                                                <SeriesLabels Font="Verdana, 7pt" HorizontalAlign="Center" Orientation="Horizontal"
                                                                                                    VerticalAlign="Center">
                                                                                                </SeriesLabels>
                                                                                            </Labels>
                                                                                        </X>
                                                                                        <Y Extent="10" LineThickness="1" TickmarkInterval="20" TickmarkStyle="Smart" Visible="True">
                                                                                            <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="True" />
                                                                                            <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="False" />
                                                                                            <Labels Font="Verdana, 7pt" HorizontalAlign="Far" ItemFormatString="&lt;DATA_VALUE:00.##&gt;"
                                                                                                Orientation="Horizontal" VerticalAlign="Center">
                                                                                                <SeriesLabels HorizontalAlign="Center" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                                                                </SeriesLabels>
                                                                                            </Labels>
                                                                                        </Y>
                                                                                        <Y2 TickmarkInterval="0" Visible="False">
                                                                                            <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="True" />
                                                                                            <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="False" />
                                                                                            <Labels HorizontalAlign="Near" ItemFormatString="&lt;DATA_VALUE:00.##&gt;" Orientation="Horizontal"
                                                                                                VerticalAlign="Center">
                                                                                                <SeriesLabels HorizontalAlign="Near" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                                                                </SeriesLabels>
                                                                                            </Labels>
                                                                                        </Y2>
                                                                                        <X2 TickmarkInterval="0" Visible="False">
                                                                                            <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="True" />
                                                                                            <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="False" />
                                                                                            <Labels HorizontalAlign="Near" ItemFormatString="&lt;ITEM_LABEL&gt;" Orientation="VerticalLeftFacing"
                                                                                                VerticalAlign="Center">
                                                                                                <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
                                                                                                </SeriesLabels>
                                                                                            </Labels>
                                                                                        </X2>
                                                                                        <Z TickmarkInterval="0" Visible="True">
                                                                                            <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="True" />
                                                                                            <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="False" />
                                                                                            <Labels HorizontalAlign="Near" ItemFormatString="" Orientation="Horizontal" VerticalAlign="Center">
                                                                                                <SeriesLabels HorizontalAlign="Center" Orientation="Horizontal" VerticalAlign="Center">
                                                                                                </SeriesLabels>
                                                                                            </Labels>
                                                                                        </Z>
                                                                                        <Z2 TickmarkInterval="0" Visible="True">
                                                                                            <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="True" />
                                                                                            <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                                                Visible="False" />
                                                                                            <Labels HorizontalAlign="Near" ItemFormatString="" Orientation="Horizontal" VerticalAlign="Center">
                                                                                                <SeriesLabels HorizontalAlign="Center" Orientation="Horizontal" VerticalAlign="Center">
                                                                                                </SeriesLabels>
                                                                                            </Labels>
                                                                                        </Z2>
                                                                                    </Axis>
                                                                                    <TitleBottom ClipText="False" HorizontalAlign="Far" Location="Bottom">
                                                                                    </TitleBottom>
                                                                                    <Border Color="206, 207, 206" />
                                                                                    <Tooltips EnableFadingEffect="True" />
                                                                                </igch:UltraChart>
                                                                           <%-- </div>--%>
                                                                            <%-- </td>
                                                                            <td>--%>
                                                                           <%-- <div class="col col-md">--%>
                                                                                <asp:CheckBoxList ID="chkBoxListParameters" runat="server" AutoPostBack="True" OnSelectedIndexChanged="chkBoxListParameters_SelectedIndexChanged"
                                                                                    RepeatColumns="1" RepeatDirection="Horizontal" CellPadding="1" CellSpacing="5" />
                                                                           <%-- </div>--%>
                                                                            <%-- </td>--%>
                                                                            <%--                                                                        </tr>
                                                                    </tbody>
                                                                </table>--%>
                                                                        </div>
                                                                        </div>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </div>
                                                             </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>

                                                <%--</div>--%>
                                                <table style="width: 100%">
                                                    <tr id="trtrip1" runat="server">
                                                        <td valign="top" colspan="4">
                                                            <table cellspacing="0" cellpadding="0" style="height: 100%; width: 100%; border-width: 0; background-color: #D6D5D4;">
                                                                <tr valign="top" id="trTripHistoryGraph1" runat="server">
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                           <%-- </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnLineGraph" />
                            </Triggers>
                        </asp:UpdatePanel>--%>
                        <div id="dvUserSelectedData" runat="server">
                            <ucUserSeletedGraph:ucTripHisotryUserSelectGraph ID="ucUserSeletedGraph" runat="server" />
                        </div>

                        <div class="row">
                            <div class="col col-md text-center">
                                <asp:Label ID="lblPlayerMessage" runat="server" Text="" ForeColor="Red"></asp:Label>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

<%-- Alert Frozen buckets model popup --%>
<div id="divModalPopup" class="modal fade">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header bg-info">
                <h4 class="modal-title"></h4>
                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <asp:UpdatePanel runat="server" ID="UpdateModelPopup" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-body">
                        <div class="row">
                            <div class="form-group col-12 col-md-12">
                                <asp:GridView runat="server" ID="gvFrozenBuckets" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                                    DataKeyNames="BucketViewId" SelectedIndex="-1" Height="100%" Width="100%" GridLines="None"
                                    HeaderStyle-Height="5%" CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys">
                                    <Columns>
                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="true" OnCheckedChanged="ChkSelectAll_OnCheckedChanged" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="true" OnCheckedChanged="ChkSelect_OnCheckedChanged" />
                                                <asp:HiddenField runat="server" ID="hdnBucketViewId"
                                                    Value='<%# DataBinder.Eval(Container.DataItem, "BucketViewId") != null ? DataBinder.Eval(Container.DataItem, "BucketViewId").ToString(): string.Empty %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="FrozenDateTime" HeaderText="Frozen Date/Time" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="BucketViewName" HeaderText="Bucket" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="Property" HeaderText="Property" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="row">
                                            <div class="col">
                                                <label class="font-weight-bold">No records found.</label>
                                            </div>
                                        </div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-3 col-md-3 text-center">
                                <asp:Label ID="MessageLabel" runat="server" ForeColor="Red"></asp:Label>
                            </div>
                        </div>


                    </div>

                    <div class="modal-footer">
                        <div class="row pt-2">
                            <div class="col-12">
                                <asp:Button ID="btnUnfreeze" Text="Unfreeze" CssClass="btn btn-sm btn-info" Enabled="false" runat="server" OnClick="BtnUnfreeze_OnClick" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
</div>

<%-- Alert model popup --%>
<div id="divAlertModalPopup" class="modal fade">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header bg-info">
                <h4 class="modal-title"></h4>
                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <asp:UpdatePanel runat="server" ID="UpdateAlertPopup" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-body" id="div1" runat="server">
                        <div class="row">
                            <div class="col-12 text-center">
                                <asp:Label ID="lblAlertMessage" runat="server" ForeColor="Green" Text="Bucket unfrozen."></asp:Label>
                            </div>
                        </div>
                        <div class="row pt-2">
                            <div class="col-12">
                                <asp:Button ID="btnPopupAlertOK" runat="server" Text="OK" CssClass="btn btn-sm btn-info" OnClientClick="LoadPlayerDashBoard();" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
</div>

<%--player verification pop up--%>
<div id="dvVerificationPopUp" class="modal fade">
     <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header bg-info">
                <h4 class="modal-title"></h4>
            </div>
            <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional" RenderMode="Block">
                <ContentTemplate>
                    <div class="modal-body" id="div3" runat="server">
                        <div class="form-group row text-left">
                            <div class="col-8">
                                <asp:Label ID="lbltitle" runat="server" Text="Verify the Player Address and ID for account recovery:"></asp:Label>
                            </div>
                        </div>
                        <div id="dvaddress" class="form-group row text-left" style="margin-top: 4%" runat="server">
                            <div class="col-3">
                                <asp:Label ID="lblAddress" Text="Address:"  runat="server"></asp:Label>                                                
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="txtAddress" TextMode="MultiLine" Rows="1" CssClass="form-control form-control-sm" Width="135%" ReadOnly="true" runat="server" style="resize: both !important; max-width: 371.92px;"></asp:TextBox>
                            </div>
                        </div>
                        <div id="dvid" class="form-group row text-left" style="margin-top: 4%" runat="server">
                            <div class="col-3">
                                <asp:Label ID="lblID" runat="server" Text="ID:"></asp:Label>
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="txtID" CssClass="form-control form-control-sm" width="135%" ReadOnly="true" runat="server" ></asp:TextBox>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-info" OnClick="btnEditSuccess_Click"/>
                            <asp:Button ID="btnConfirm" runat="server" Text="Confirm" CssClass="btn btn-sm btn-secondary" OnClick="btnConfirmSuccess_Click"/>
                            <asp:Button ID="btnSkip" runat="server" Text="Skip" CssClass="btn btn-sm btn-secondary" OnClick="btnConfirmSuccess_Click"/>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
     </div>
</div>    

<%-- Balance expiration model --%>
<div id="divbalanceExpModalPopup" class="modal fade">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header bg-info">
                <h4 class="modal-title">Balance Expiration Exception</h4>
                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <asp:UpdatePanel runat="server" ID="UpdatebalanceExpModalPopup" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-body">
                        <div class="row">
                            <asp:Label ID="lblbucktesException" runat="server" Text="Buckets with Exception"></asp:Label>
                        </div>
                        <div class="row">
                            <asp:ListBox ID="lstBuckets" runat="server" Enabled="false" Visible="true" Style="height: 200px;" CssClass="form-control form-control-sm"
                                DataTextField="Name" DataValueField="ID"></asp:ListBox>
                        </div>
                        <div class="row">
                            <div class="col col-md text-center">
                                <asp:Label ID="lblMessageBalanceExp" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer ">
                        <div class="row pt-2">
                            <asp:Button ID="btnRemoveExp" Text="Remove Exception" CssClass="btn btn-sm btn-info" Enabled="true" runat="server"
                                OnClick="btnRemoveExp_OnClick" />
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
</div>

<%-- Alert Balance expiration model--%>
<div id="divRemoveException" class="modal fade">
    <div class="modal-dialog  modal-dialog-centered">
        <div class="col-8 col-md-8">
            <div class="modal-content">
                <div class="modal-header bg-info" style="height:29px;">
                    <h4 class="modal-title"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upRemoveException" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body" id="div2" runat="server">
                            <div class="row pt-2">
                                <div class="col-2 col-md-2"></div>
                                <div class="col-9 col-md-9">
                                    <asp:Label ID="lblAlertMsg" runat="server" Text="Are you sure you want to Remove Exception."></asp:Label>
                                </div>
                            </div>
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnRemoveExpOk" Text="Ok" CssClass="btn btn-sm btn-info" Enabled="true" runat="server"
                                        OnClick="btnRemoveExpOk_OnClick" />
                                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
</div>

<%-- Alert Shows links model popup --%>
<div id="divShowLinksModelPopup" class="modal fade">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header bg-info">
                <h4 class="modal-title"></h4>
                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <asp:UpdatePanel runat="server" ID="updtePnlShowLinks" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-body">
                        <div class="row">
                            <div class="form-group col-12 col-md-12">
                                <asp:Repeater ID="RPShowLink" runat="server">
                                    <HeaderTemplate>
                                        <table style="width: 100%; table-layout: fixed;">
                                            <tr>
                                                <th class="igg_HeaderCaption grid-header">Player ID
                                                </th>
                                                <th class="igg_HeaderCaption grid-header">
                                                Player Name</td>
                                            </tr>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr class="ig_Alt igg_Alt alternate-row  igg_ActiveRow">
                                            <td>
                                                <asp:LinkButton ID="lbShowDetails" runat="server" Text='<%#Eval("UniversalPlayerID")%>'
                                                    CausesValidation="False" ToolTip="Edit" CommandArgument='<%#Eval("LinkedPlayerID")%>'
                                                    CommandName="ShowDetails" OnCommand="IB_Click" OnClientClick="return true;"></asp:LinkButton>
                                            </td>
                                            <td>
                                                <%#Eval("DisplayName")%>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-3 col-md-3 text-center">
                                <asp:Label ID="Label4" runat="server" ForeColor="Red"></asp:Label>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
</div>

<asp:HiddenField ID="msg1" runat="server" />
<asp:HiddenField ID="title1" runat="server" />

<div id="mask">
</div>
<table border="1" style="background-color: White; border: 0px; display: none;" cellspacing="0" cellpadding="0">
    <tr style="vertical-align: top;">
        <td valign="top" style="padding-top: 5px; height: 304px; width: 280px; border: 0px;">
            <asp:UpdatePanel runat="server" ID="upd1" UpdateMode="Conditional">
                <ContentTemplate>
                    <div style="width: 315px; border: 0px;">
                        <asp:UpdatePanel runat="server" ID="updPlayerInfo">
                            <ContentTemplate>
                                <div style="font: 12px Arial, Helvetica, sans-serif; height: 304px; width: 100%; background-color: #D6D5D4; font-weight: bold; border: 0px; overflow-x: hidden; overflow-y: auto; margin-bottom: 10px;">
                                    <table cellpadding="0" cellspacing="0" style="border: 0px;">
                                        <tr>
                                            <td style="padding-top: 5px; padding-left: 5px;">
                                                <table cellpadding="0" cellspacing="0" style="border: 0px;">
                                                    <tr>
                                                        <td></td>
                                                        <td style="padding-left: 10px; padding-bottom: 6px;"></td>
                                                    </tr>
                                                </table>
                                                <asp:Panel ID="pnlAchieverInfo" runat="server" CssClass="GoLeft" Visible="false">
                                                    <asp:Label ID="lblAchieverInfo" runat="server"></asp:Label>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlVoidAchiever" runat="server" CssClass="GoLeft" Visible="false">
                                                    <asp:Button ID="btnVoidAchiever1" CssClass="btn small" runat="server" Text="Void Achiever"
                                                        OnClick="btnVoidAchiever1_Click" />
                                                </asp:Panel>
                                    </table>
                                    <table id="tbPlayerInfo" runat="server" cellspacing="0" cellpadding="0" style="border-collapse: separate; height: 193px; width: 100%; border-width: 0;"
                                        class="grid1">
                                        <tr>
                                            <td width="220" valign="top">
                                                <table cellspacing="0" cellpadding="0" style="width: 100%; border-width: 0; border-collapse: separate; background-color: #D6D5D4;">
                                                    <tr>
                                                        <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                            <asp:Label ID="lblPlayerName1" runat="server" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top" align="left" style="border-width: 0; height: 15px;">Player ID:&nbsp;<asp:Label ID="lblPlayerId1" runat="server" />
                                                        </td>
                                                    </tr>
                                                    <tr id="trEncore" runat="server" visible="false">
                                                        <td valign="top" align="left" style="border-width: 0; height: 15px;">Encore ID:&nbsp;<asp:Button ID="btnLinkAccount" Visible="false" BorderStyle="None" CssClass="btn small" Text="Link Account" OnClick="btnLinkAccount_Click" runat="server" /><asp:Label ID="lblenrollCoreId" Visible="false" runat="server" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                            <label>
                                                                DOB:&nbsp;</label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                            <asp:Panel ID="pnlMembersince" runat="server">
                                                                <label>
                                                                    Member Since:&nbsp;</label><asp:Label ID="lblDoj1" runat="server" />
                                                            </asp:Panel>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                            
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                            <div id="pnlEnrolledProperty" runat="server" visible="true">
                                                                <label>
                                                                    Enrolled At:&nbsp;</label>

                                                            </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                            <div id="divAccountType" runat="server" visible="false">
                                                                <label>
                                                                    Account Type:&nbsp;</label>

                                                            </div>
                                                        </td>
                                                    </tr>
                                        </tr>
                                        <%--<tr>
                                                <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                    <label>
                                                        Account Type:&nbsp;</label>
                                                    <asp:Label ID="lblAccountType" runat="server" />
                                                </td>
                                            </tr>--%>
                                    </table>
                                    </td>
                                        <td valign="top" rowspan="2">
                                            <table cellspacing="0" cellpadding="0" style="height: 100%; width: 100%; border-width: 0; border-collapse: separate; background-color: #D6D5D4;">
                                                <tr>
                                                    <td valign="top" align="center" style="border-width: 0; height: 85px;">
                                                        <asp:ImageButton ID="imgTier" runat="server" Height="55px" Width="90px" AlternateText="Next" /><br />
                                                        <asp:Label ID="imgTierLabel" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                             <tr>
                                                 <td valign="top" align="left" style="border-width: 0; height: 15px;" colspan="2">
                                                     <div id="divOccupation" runat="server" style="margin-left: 5px; margin-top: 5px;">
                                                         <asp:Label ID="lblOccupationOld" Width="300px" Style="word-wrap: normal; word-break: break-word" runat="server">
                                                                            Occupation:&nbsp;</asp:Label>
                                                     </div>
                                                 </td>
                                             </tr>
                                    <tr>

                                        <td style="display: none">
                                            <asp:Button ID="btnPrintCardInactive" CssClass="btn small" Visible="false" runat="server"
                                                Width="90px" Height="27px" Enabled="false" BorderStyle="None" Text="Print Card" />
                                        </td>
                                    </tr>
                                    </table>
                                        
                                    <table cellspacing="0" cellpadding="0" runat="server" id="tbPlayerImages1" style="border-collapse: separate; height: 155px; width: 100%; border-width: 0;">
                                        <tr>
                                            <td style="width: 120px; padding-left: 13px;">
                                                <table cellspacing="0" cellpadding="0" style="height: 100%; width: 100%; border-width: 0; border-collapse: separate;">
                                                    <tr>
                                                        <td style="padding: 0;">
                                                            <%--<asp:Image id="imgPlyrImage" runat="server"  alt="user-avatar" CssClass="img-circle img-fluid" />--%>
                                                        </td>
                                                        <td style="padding: 0;">
                                                            <asp:ImageButton ID="ImgPhoto" CssClass="dg-picture-zoom" ImageUrl="~/Images/placeholderPicture.png"
                                                                OnClientClick="return launchWindow('dialog1','PHOTO','25','dvPlayer');" Height="95"
                                                                Width="85" runat="server" AlternateText="Next" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td style="padding-left: 15px;">
                                                <table>
                                                    <tr>
                                                        <td style="padding: 0;" valign="bottom">
                                                            <%--<asp:Image id="imgIdentificationImg" runat="server"  alt="user-avatar" CssClass="img-circle img-fluid" />--%>
                                                        </td>
                                                        <td style="padding: 0;">
                                                            <asp:ImageButton Width="160" CssClass="dg-picture-zoom" ID="ImgIdentification" ImageUrl="~/Images/placeholderID.png"
                                                                OnClientClick="return launchWindow('dialog1','PHOTO','25','dvCard');" Height="150"
                                                                runat="server" AlternateText="Next" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>

                                    <table id="tbAchieverInfo" runat="server" cellspacing="0" cellpadding="0" style="border-collapse: separate; height: 155px; width: 100%; border-width: 0;"
                                        class="grid1">
                                        <tr>
                                            <td>
                                                <%--<uc1:ucdashboardachiever id="ucDashboardAchiever1" runat="server" />--%>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="ddlPlayerInfo" EventName="SelectedIndexChanged" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td style="width: 6px; border: 0px;"></td>
        <td style="width: 207px; border: 0px; height: 265px; padding-top: 5px;" valign="top">
            <table style="width: 207px; height: 25px; background-color: #424343;">
                <tr style="color: White; padding: 0px; margin: 0px;">
                    <td align="left" style="padding-left: 6px; font-weight: bold">Balances
                    </td>
                </tr>
            </table>
            <div style="background-color: #D6D5D4; line-height: 12px; padding-bottom: 5px;" class="tblscroll">
                <table id="tblBucketbalance" cellpadding="0" cellspacing="0" style="border: 0px; font-size: 10px; background-color: #D6D5D4; width: 207px;"
                    class="grid1">

                    <asp:PlaceHolder ID="pnlTodayEarnedComps" runat="server">
                        <tr>
                            <td valign="bottom" style="font-size: 10px;">
                                <label style="font-weight: bold;">
                                    Comp Earned Today :</label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                <asp:Label runat="server" ID="lblTodayEarnedComps"></asp:Label>
                            </td>
                        </tr>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder ID="pnlComps" runat="server">
                        <tr id="trComps" runat="server" style="cursor: pointer;">
                            <td valign="bottom" style="font-size: 10px;">
                                <label style="font-weight: bold;">
                                    <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameComps %>
                                        :</label>
                                <img title="Collapse Row" runat="server" style="margin-top: 2px;" class="ighg_ExpandButton" id="compPlus" alt="Collapse Row" src="/ig_res/Default/images/ighg_Expand.gif" mkr="expColBtn" un="0" />
                            </td>
                            <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                <asp:Label runat="server" ID="lblComps"></asp:Label>
                            </td>
                        </tr>
                        <tr class="toBeOpen">
                            <td valign="bottom" style="font-size: 10px;">
                                <asp:Label runat="server" ID="Label1" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                         Base Dollars :</asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                <asp:Label runat="server" ID="lblBaseDollar"></asp:Label>
                            </td>
                        </tr>
                        <tr class="toBeOpen">
                            <td valign="bottom" style="font-size: 10px;">
                                <asp:Label runat="server" ID="lblBonusDollarCaption" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                         Bonus Dollars :</asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                <asp:Label runat="server" ID="lblBonusDollar"></asp:Label>
                            </td>
                        </tr>
                        <tr class="toBeOpen">
                            <td valign="bottom" style="font-size: 10px;">
                                <asp:Label runat="server" ID="lblPromotionalDollarsCaption" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                        Promotional Dollars  :</asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                <asp:Label runat="server" ID="lblPromotionalDollars"></asp:Label>
                            </td>
                        </tr>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder ID="pnlBucket" runat="server">
                        <tr>
                            <td valign="bottom" style="font-size: 10px;">
                                <asp:LinkButton ID="displayBucket" runat="server" OnClientClick="javascript:displayBucket_OnClick();"><label style="font-weight: bold;"><%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameBucket%> :</label></asp:LinkButton>
                            </td>
                            <td style="font-weight: bold; font-size: 10px; text-align: right" valign="bottom">
                                <asp:Label runat="server" ID="lblBucket"></asp:Label>
                            </td>
                        </tr>
                    </asp:PlaceHolder>
                    <tr>
                        <td colspan="2" style="font-size: 5px">&nbsp;
                        </td>
                    </tr>
                    <asp:PlaceHolder ID="pnlDeferred" runat="server">
                        <tr>
                            <td valign="bottom" style="font-size: 10px;">
                                <label style="font-weight: bold;">
                                    Discretionary Comps :</label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                <asp:Label runat="server" ID="lblDiscretionary"></asp:Label>
                            </td>
                        </tr>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder ID="pnlGift" runat="server">
                        <tr>
                            <td valign="bottom" style="font-size: 10px;">
                                <asp:Label runat="server" ID="lblGiftCaption" Style="font-weight: bold;">
                                        <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameGiftPoints%> :</asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                <asp:Label runat="server" ID="lblGift"></asp:Label>
                            </td>
                        </tr>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder ID="PnlCashbackPointEaredToday" runat="server">
                        <tr>
                            <td valign="bottom" style="font-size: 10px;">
                                <label style="font-weight: bold;">
                                    Cashback Earned Today :</label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                <asp:Label runat="server" ID="lblTodayEarnedCashback"></asp:Label>
                            </td>
                        </tr>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder ID="pnlCashBackPoint" runat="server">
                        <tr id="trCashBackPoint" runat="server" style="cursor: pointer;">
                            <td valign="bottom" style="font-size: 10px;">
                                <asp:Label runat="server" ID="lblCashbackPointsCaption" Style="font-weight: bold;">
                                        <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameCashbackPoints%> :</asp:Label>
                                <img title="Collapse Row" style="margin-top: 2px;" class="ighg_ExpandButton" runat="server" id="pointPlus" alt="Collapse Row" src="/ig_res/Default/images/ighg_Expand.gif" mkr="expColBtn" un="0" />
                            </td>
                            <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                <asp:Label runat="server" ID="lblCashbackPoint"></asp:Label>
                            </td>
                        </tr>
                        <tr class="toBeOpenPoint">
                            <td valign="bottom" style="font-size: 10px;">
                                <asp:Label runat="server" ID="Label3" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                        Base Points :</asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                <asp:Label runat="server" ID="lblBasePoints"></asp:Label>
                            </td>
                        </tr>
                        <tr class="toBeOpenPoint">
                            <td valign="bottom" style="font-size: 10px;">
                                <asp:Label runat="server" ID="lblBonusPointsCaption" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                        Bonus Points :</asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                <asp:Label runat="server" ID="lblBonusPoints"></asp:Label>
                            </td>
                        </tr>
                        <tr class="toBeOpenPoint">
                            <td valign="bottom" style="font-size: 10px;">
                                <asp:Label runat="server" ID="lblPromotionalPointsCaption" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                      Promotional Points :</asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                <asp:Label runat="server" ID="lblPromotionalPoints"></asp:Label>
                            </td>
                        </tr>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder ID="pnlCompBucketAwardBalance" runat="server" Visible="false">
                        <tr>
                            <td valign="bottom" style="font-size: 10px;">
                                <label style="font-weight: bold;">
                                    <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameComps %>
                                        Awards :</label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                <asp:Label runat="server" ID="lblCompBucketAwardBalance"></asp:Label>
                            </td>
                        </tr>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder ID="pnlTierPointBucketAwardBalance" runat="server" Visible="false">
                        <tr>
                            <td valign="bottom" style="font-size: 10px;">
                                <asp:Label runat="server" ID="Label2" Style="font-weight: bold;">
                                        <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameCashbackPoints%> Awards:</asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                <asp:Label runat="server" ID="lblTierPointBucketAwardBalance"></asp:Label>
                            </td>
                        </tr>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder ID="pnlBucketAwards" runat="server">
                        <tr>
                            <td valign="bottom" style="font-size: 10px;">
                                <asp:Label runat="server" ID="lblBucketAwards" Style="font-weight: bold;">
                                        <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameBucket%> Awards:</asp:Label>
                            </td>
                            <td style="font-weight: bold; font-size: 10px; text-align: right" valign="bottom">
                                <asp:Label runat="server" ID="lblBucketAwardsBalance"></asp:Label>
                            </td>
                        </tr>
                    </asp:PlaceHolder>
                </table>
            </div>
            <div valign="bottom" style="background-color: #D6D5D4; margin-bottom: 10px;" align="center">

                <asp:Button ID="btnIssueCompInactive" runat="server" BorderStyle="None" Visible="false"
                    Width="170px" Height="27px" CssClass="btn small" Text="Issue Comp" OnClick="btnIssueCompInactive_Click" />
                <asp:LinkButton ID="lnkTabPage" Style="display: none;" OnClick="lnkTabPage_Click"
                    runat="server"></asp:LinkButton>
            </div>
        </td>
        <td style="width: 205px; border: 0px; height: 279px; padding-top: 5px; padding-left: 7px;"
            valign="top" align="left">
            <table cellspacing="0" cellpadding="0" style="width: 207px; height: 25px; background-color: #424343;">
                <tr style="color: White; padding: 0px; margin: 0px;">
                    <td align="left" style="padding-left: 6px;">
                        <strong>
                            <asp:Label ID="lblTheoWinTitle" runat="server"></asp:Label></strong>
                    </td>
                </tr>
            </table>

        </td>
    </tr>

    <tr id="trCompSummary" runat="server" visible="false">
        <td colspan="4" valign="top" style="height: 319px">
            <iframe id="ifrCompContent" scrolling="no" runat="server" frameborder="0" style="height: 100%; width: 100%; border: 0"></iframe>
        </td>
    </tr>
</table>

<script type="text/javascript">

    $(document).ready(function () {
        var isTrue = $('#hdnIsCommentEnabled').val();
        if (isTrue == "true") {
            $("#hdnIsCommentEnabled").val("false");
            $('#btnCmntCount').click();
        }
    });

    function ShowVerificationPopup() {
        $("#dvVerificationPopUp .modal-title").html('ID Address Verification');
        $("#dvVerificationPopUp").modal({ backdrop: 'static', keyboard: false });
        document.getElementById('dvVerificationPopUp').style.display = "block";
    }

    function LoadPlayerDashBoard() {
        var PlayerDashBoardUrl = parent.document.URL;
        self.parent.location = PlayerDashBoardUrl;
    }

    function ShowModalPopup(type, title) {
        if (type === 'frozen') {
            $("#divModalPopup .modal-title").html(title);
            $("#divModalPopup").modal({ backdrop: 'static', keyboard: false });
        }
        else {
            $("#divModalPopup").hide();
            $("#divAlertModalPopup .modal-title").html(title);
            $("#divAlertModalPopup").modal({ backdrop: 'static', keyboard: false });
        }
    }

    function ShowLinksModalPopup() {
        $("#divShowLinksModelPopup .modal-title").html('Player Links');
        $("#divShowLinksModelPopup").modal({ backdrop: 'static', keyboard: false });
    }

    function showWarnModelPopup(title) {
        $("#warn-modal-default .modal-body").html(title);
        $("#warn-modal-default").modal({ backdrop: 'static', keyboard: false });
    }

    function showCurrentTab(type) {
        $('#custom-tabs-three-home-tab').removeClass('active');
        $('#custom-tabs-three-messages-tab').removeClass('active');
        $('#custom-tabs-three-profile-tab').removeClass('active');

        $('#custom-tabs-three-home').removeClass('show active');
        $('#custom-tabs-three-profile').removeClass('show active');
        $('#custom-tabs-three-messages').removeClass('show active');

        if (type = 'bal') {
            $('#custom-tabs-three-profile-tab').addClass('active');
            $('#custom-tabs-three-profile').addClass('active show');
        }
    }

    function ToggleGridPanel(btn, rowId) {
        var current = $('#' + rowId).css('display');
        if (current == 'none') {
            $('#' + rowId).show();
            $('#' + btn.childNodes[1].id).removeClass('fa fa-chevron-circle-right text-info')
            $('#' + btn.childNodes[1].id).addClass('fa fa-chevron-circle-down text-info')
        } else {
            $('#' + rowId).hide();
            $('#' + btn.childNodes[1].id).removeClass('fa fa-chevron-circle-down text-info')
            $('#' + btn.childNodes[1].id).addClass('fa fa-chevron-circle-right text-info')
        }
        return false;
    }

    function TogglePanel(btn, rowId) {
        var current = $('#' + rowId).css('display');
        if (current == 'none') {
            $('#' + rowId).show();
            $('#' + btn.childNodes[1].childNodes[1].id).removeClass('fa fa-chevron-circle-right text-info')
            $('#' + btn.childNodes[1].childNodes[1].id).addClass('fa fa-chevron-circle-down text-info')
        } else {
            $('#' + rowId).hide();
            $('#' + btn.childNodes[1].childNodes[1].id).removeClass('fa fa-chevron-circle-down text-info')
            $('#' + btn.childNodes[1].childNodes[1].id).addClass('fa fa-chevron-circle-right text-info')
        }
        return false;
    }

    function ToggleGridView(sender) {
        if ($('#' + sender.id).hasClass("fa-caret-down")) {
            $($('#' + sender.id).closest('tr').next()).hide();
            $($('#' + sender.id).closest('tr').next().next()).hide();
            $($('#' + sender.id).closest('tr').next().next().next()).hide();
            $('#' + sender.id).attr("class", "fa fa-caret-right");
        }
        else {
            $($('#' + sender.id).closest('tr').next()).show();
            $($('#' + sender.id).closest('tr').next().next()).show();
            $($('#' + sender.id).closest('tr').next().next().next()).show();
            $('#' + sender.id).attr("class", "fa fa-caret-down");
        }
    }

    function pinBucket(bucketId) {
        setBucketToCookie(bucketId, false, '');
        $('#btnRefreshBalanceTab').click();
    }

    function unPinBucket1(bucketId) {
        setBucketToCookie(bucketId, true, '');
        $('#btnRefreshBalanceTab').click();
    }

    function iframeclick() { }

</script>
<asp:HiddenField ID="hdnPlayerID" runat="server" />
<asp:HiddenField ID="hdnIsCommentEnabled" runat="server" />
<asp:HiddenField ID="hdnDAPPlayer" runat="server" />
<asp:HiddenField ID="hdnArchivedPlayer" runat="server" />
<asp:HiddenField ID="hdnExclusionMessage" runat="server" />
<asp:HiddenField ID="hidMessage" runat="server" />
<asp:HiddenField ID="hdnTheoId" Value="0" runat="server" />
<asp:HiddenField ID="hdnTheoPlayerId" Value="0" runat="server" />
<asp:HiddenField ID="hdnTheoDvId" Value="0" runat="server" />
<asp:HiddenField ID="hdnDefaultPropId" runat="server" />
<asp:HiddenField ID="hdnDefaultPropName" runat="server" />

<asp:LinkButton ID="lnkTheoWindow" Style="display: none;" OnClick="lnkTheoWindow_Click"
    runat="server"></asp:LinkButton>
<script src="Scripts/webapp-playerDashboardDetails.js"></script>
