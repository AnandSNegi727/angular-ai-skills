<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigurationProperty.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigurationProperty" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("ManageProperties") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <asp:Panel ID="pnlProperty" runat="server" CssClass="row">
                        <div class="col-3 col-md-3">
                            <asp:Panel ID="pnlPropertyList" runat="server" DefaultButton="btnApplyFilter">
                                <asp:TextBox ID="txtFilter" runat="server" CssClass="form-control form-control-sm" placeholder="<%$Resources:Global, Search%>"></asp:TextBox>
                                <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="<%$Resources:Global, ApplyFilter%>" ToolTip="<%$Resources:Global, ApplyFilter%>" OnClick="btnApplyFilter_Click" ImageUrl="~/Images/icon-filter.png" Style="margin-left: 5px; display: none;" />
                                <asp:ListBox ID="lstProperty" runat="server" CssClass="form-control form-control-sm border-top-0" AutoPostBack="True" Style="height: 400px;" OnSelectedIndexChanged="lstProperty_SelectedIndexChanged"></asp:ListBox>
                            </asp:Panel>
                        </div>
                        <div class="col-9 col-md-9">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title"><%=Localize("PropertyDetail") %></h3>
                                    <div class="card-tools">
                                        <asp:LinkButton ID="lnkAddProperty" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$Resources: AddProperty%>" OnClick="btnAddProperty_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="lnkDeleteProperty" runat="server" CssClass="btn btn-tool bg-danger" ToolTip="<%$Resources: DeleteProperty%>" Visible="false" OnClick="btnDeleteProperty_Click">
                                            <i class="fas fa-trash"></i>
                                        </asp:LinkButton>
                                    </div>

                                </div>
                                <div class="card-body">
                                    <asp:Panel ID="pnlInnerProperty" runat="server">
                                        <div class="row">
                                            <div class="col-8 col-md-8">
                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        <asp:Label ID="lblID" runat="server" Text="<%$Resources:Global, ID%>"></asp:Label>
                                                        <asp:TextBox ID="txtID" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>
                                                    <div class="col col-md">
                                                        <asp:Label ID="lblPropertyName" runat="server" Text="<%$Resources:Global, Name%>"></asp:Label>
                                                        <asp:TextBox ID="txtPropertyName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        <asp:Label ID="lblPropertyDescription" runat="server" Text="<%$Resources:Global, Description%>"></asp:Label>
                                                        <asp:TextBox ID="txtPropertyDescription" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>
                                                    <div class="col col-md">
                                                        <asp:Label ID="lblRegion" runat="server" Text="<%$Resources: Region%>"></asp:Label>
                                                        <asp:DropDownList ID="ddlRegion" runat="server" AutoPostBack="True" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        <asp:Label ID="lblZIP" runat="server" Text="<%$Resources: ZipCode%>"></asp:Label>
                                                        <asp:TextBox ID="txtZip" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>
                                                    <div class="col col-md">
                                                        <asp:Label ID="lblPropertyCode" runat="server" Text="<%$Resources: PropCode%>"></asp:Label>
                                                        <asp:TextBox ID="txtPropCode" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        <asp:Label ID="Label1" runat="server" Text="<%$Resources: CorpPropID%>"></asp:Label>
                                                        <asp:TextBox ID="txtCorpProp" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>
                                                    <div class="col col-md">
                                                        <asp:Label ID="Label2" runat="server" Text="<%$Resources: CorpPropMessage%>"></asp:Label>
                                                        <asp:TextBox ID="txtCorpPropMsg" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        <asp:Label ID="Label3" runat="server" Text="<%$Resources:Global, TimeZone%>"></asp:Label>
                                                        <asp:DropDownList ID="ddlTimeZone" runat="server" AutoPostBack="False" CssClass="form-control form-control-sm searchable">
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col col-md">
                                                        <asp:Label ID="lblOffset" runat="server" Text="<%$Resources:Global, Offset%>"></asp:Label>
                                                        <asp:TextBox ID="txtTimeZoneDiff" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        <asp:Label ID="Label4" runat="server"><%= String.Format(Localize("CompExchangeLevelPlaceholder"), ATI.Loyalty.WebApp.DisplayName.GetEvalData("[CompName]")) %></asp:Label>
                                                        <asp:TextBox ID="txtCompXchLevel" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>
                                                    <div class="col col-md">
                                                        <asp:Label ID="lblOasisCasinoCode" runat="server" Text="<%$Resources: OasisCasinoCode%>"></asp:Label>
                                                        <asp:TextBox ID="txtboxOasisCasinoCode" runat="server" CssClass="form-control form-control-sm" MaxLength="2"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        <asp:Label ID="Label6" runat="server" Text="<%$ DisplayName:[BucketName] Method %>"><%= String.Format(Localize("Method"), ATI.Loyalty.WebApp.DisplayName.GetEvalData("[BucketName]")) %></asp:Label>
                                                        <asp:DropDownList ID="ddPromoMethod" runat="server" AutoPostBack="True" CssClass="form-control form-control-sm searchable">
                                                            <asp:ListItem Text="<%$Resources:PromoLocalControlled %>"></asp:ListItem>
                                                            <asp:ListItem Text="<%$Resources:UniversalPromoControlledUniverse %>"></asp:ListItem>
                                                            <asp:ListItem Text="<%$Resources:UniversalPromoControlledLocal %>"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-6 col-md-6">
                                                        <asp:Label ID="lblParentProperty" runat="server" Text="<%$Resources: ParentProperty%>" ToolTip="<%$Resources: CasinoCodefromWinOasis%>"></asp:Label>
                                                        <asp:DropDownList ID="dropDownListParentProperty" runat="server" AutoPostBack="True" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="row form-group ">
                                                </div>
                                            </div>

                                            <div class="col-4 col-md-4">
                                                <div class="mt-3 mb-2 pl-1 border rounded">
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkActive" runat="server" Text="<%$Resources:Global, Active%>" />
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkChildProperty" runat="server" Text="<%$Resources: ChildProperty%>" OnCheckedChanged="chkChildProperty_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkCalcComps" runat="server"/>
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkCalcPoints" runat="server" Text="<%$Resources: CalcPoints%>" />
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkCalcTierPoints" runat="server"/>
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox CssClass="NewLine TextLeft" ID="chkNonCasino" runat="server" Text="<%$Resources: NonCasino%>" />
                                                    </div>
                                                </div>

                                                <div class="mb-2 pl-1 border rounded">
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkIncludeFreePlay" runat="server" Text="<%$Resources: IncludeFreePlay%>" />
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkCompOnDAP" runat="server"/>
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkCompXchContributeForeign" runat="server" Text="<%$Resources: CompExchangeForeignContribution%>" />
                                                    </div>
                                                </div>
                                                <div class="pl-1 border rounded">
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkDaylightSavingEnabled" runat="server" Text="<%$Resources: EnableDaylightSavings%>" />
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkCompXchEnabled" runat="server" Width="200px" />
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkDiscComp" runat="server" />
                                                    </div>
                                                    <div>
                                                        <asp:CheckBox ID="IncludePromoPlayedCheckBox" runat="server" Text="<%$Resources: IncludePromoPlayed%>" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col col-md text-center">
                                                <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Text="<%$Resources:Global, ErrorMessage%>"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel%>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, Save%>" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

    <asp:HiddenField ID="hidPropertyID" runat="server" />
</asp:Content>
