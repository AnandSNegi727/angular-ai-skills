<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageHosts.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageHosts" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="CSS/UploadPreview.css" rel="stylesheet" type="text/css" />
    <script src="JS/ajaxupload.js" type="text/javascript"></script>
    <script src="JS/jquery.mask.js" type="text/javascript"></script>
    <script src="JS/jquery.mask.min.js" type="text/javascript"></script>

    <script type="text/javascript">
        function FilterLocationSearchList() {

            var selectionEl = document.getElementById('<%= lstHostLocationUnAssigned.ClientID %>');
             var tb = document.getElementById('<%= txtFilterLocationUnAssigned.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function FilterLocationAssignedSearchList() {

            var selectionEl = document.getElementById('<%= lstHostLocationAssigned.ClientID %>');
             var tb = document.getElementById('<%= txtFilterLocationAssigned.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function FilterFlagUnAssignedSearchList() {

            var selectionEl = document.getElementById('<%= lstHostFlagUnAssigned.ClientID %>');
             var tb = document.getElementById('<%= txtFilterFlagUnAssigned.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function FilterFlagAssignedSearchList() {

            var selectionEl = document.getElementById('<%= lstHostFlagAssigned.ClientID %>');
             var tb = document.getElementById('<%= txtFilterFlagAssigned.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Hosts</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <span>Location Filter</span>
                            <asp:DropDownList ID="ddlLocationFilter" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" OnSelectedIndexChanged="ddlLocationFilter_OnSelectedIndexChanged">
                            </asp:DropDownList>
                            <div class="input-group input-group-sm mt-1">
                                <asp:TextBox ID="txtFilter" TextMode="Search" runat="server" placeholder="Search"
                                    CssClass="form-control"></asp:TextBox>
                                <span class="input-group-append">
                                    <asp:LinkButton runat="server" ID="btnApplyFilter" CssClass="btn btn-info btn-flat" OnClick="btnApplyFilter_Click">
				                                 <i class="fa fa-search mt-1" title="Search"></i>
                                    </asp:LinkButton>
                                </span>
                            </div>
                            <asp:GridView runat="server" ID="grdHostDetails" AllowPaging="False"
                                AutoGenerateColumns="False" OnRowCommand="grdHostDetails_OnRowCommand" DataKeyNames="ID"
                                ShowHeader="False" ShowFooter="false" GridLines="None" Width="100%">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <%#Eval("HostFullName")%> (<%#Eval("ID")%>)
                                            <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnID" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle></RowStyle>
                                <AlternatingRowStyle></AlternatingRowStyle>
                                <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                    NextPageText="Next" LastPageText="Last" />
                            </asp:GridView>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnHostDetail" runat="server" CssClass="nav-link" Text="Host Detail" OnClick="imgBtn_OnClick" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnLocationAssociation" runat="server" CssClass="nav-link" Text="Location Association" OnClick="imgBtn_OnClick" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnFlagAssociation" runat="server" CssClass="nav-link" Text="Flag Association" OnClick="imgBtn_OnClick" />
                                        </li>
                                    </ul>

                                    <div class="card-tools">
                                        <asp:LinkButton ID="btnAddHost" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Hosts" OnClick="btnAddHostDetail_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>

                                         <asp:LinkButton ID="btnDeleteHost" runat="server" CssClass="btn btn-tool bg-danger" ToolTip="Delete Host Detail" OnClick="btnDeleteHostDetail_Click">
                                            <i class="fa fa-trash"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <asp:Panel runat="server" ID="pnlHostDetails">
                                        <asp:Panel runat="server" ID="pnlHostSection">
                                            <div class="row">
                                                <div class="col-10 col-md-10">
                                                    <div class="row form-group">
                                                        <div class="col col-md">
                                                            <asp:Label ID="lblFname" runat="server" Text="First Name"></asp:Label>
                                                            <asp:TextBox ID="txtFName" runat="server" CssClass="form-control form-control-sm" MaxLength="100"></asp:TextBox>
                                                        </div>
                                                        <div class="col col-md">
                                                            <asp:Label ID="lblMName" runat="server" Text="Middle"></asp:Label>
                                                            <asp:TextBox ID="txtMName" CssClass="form-control form-control-sm" runat="server" MaxLength="100"></asp:TextBox>
                                                        </div>
                                                        <div class="col col-md">
                                                            <asp:Label ID="lblLName" runat="server" Text="Last name"></asp:Label>
                                                            <asp:TextBox ID="txtLName" runat="server" CssClass="form-control form-control-sm" MaxLength="100"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="row form-group">
                                                        <div class="col col-md">
                                                            <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
                                                            <asp:TextBox ID="txtDescription" runat="server" Rows="4" CssClass="form-control form-control-sm" TextMode="MultiLine"></asp:TextBox>

                                                        </div>
                                                        <div class="col col-md">
                                                            <asp:Label ID="lblURL" runat="server" Text="URL"></asp:Label>
                                                            <asp:TextBox ID="txtURL" runat="server" CssClass="form-control form-control-sm" MaxLength="200"></asp:TextBox>

                                                        </div>
                                                        <div class="col col-md">
                                                            <asp:Label ID="lblType" runat="server" Text="Type"></asp:Label>
                                                            <asp:DropDownList ID="ddlHostType" CssClass="form-control form-control-sm" runat="server">
                                                            </asp:DropDownList>
                                                        </div>
                                                       
                                                    </div>
                                                </div>

                                                <div class="col-2 col-md-2">
                                                    <asp:Label ID="lblPhoto" runat="server" Text="Photo"></asp:Label>
                                                    <asp:Image src="Images/Hosts/demo-img.jpg" ID="imgHost" runat="server" Height="128" CssClass="form-control form-control-sm"
                                                        Width="128" />
                                                    <div class="form-group ml-2">
                                                        <button type="button" id="btnUploadImage" class="btn btn-sm btn-success">Upload</button>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                        <div class="col-3 col-md-3">
                                                            <asp:Label ID="lblExternalID1" runat="server" Text="External ID 1"></asp:Label>
                                                            <asp:TextBox ID="txtExternalID1" runat="server" CssClass="form-control form-control-sm" MaxLength="20"></asp:TextBox>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:Label ID="lblExternalID2" runat="server" Text="External ID 2"></asp:Label>
                                                            <asp:TextBox ID="txtExternalID2" runat="server" CssClass="form-control form-control-sm" MaxLength="20"></asp:TextBox>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:Label ID="lblMobile" runat="server" Text="Mobile Telephone Number"></asp:Label>
                                                            <asp:TextBox ID="txtMobile" runat="server" CssClass="Mobile form-control form-control-sm" MaxLength="15"></asp:TextBox>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:Label ID="lblHostId" runat="server" Text="Host ID"></asp:Label>
                                                            <asp:TextBox ID="lblHostIDValue" runat="server" Text="" Enabled="false" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                                                        </div>
                                                    </div>

                                            <div class="row form-group">
                                                <div class="col-3 col-md-3">
                                                    <asp:Label ID="lblEmailAddress" runat="server" Text="Email Address"></asp:Label>
                                                    <asp:TextBox ID="txtEmailAddress" runat="server" CssClass="Email form-control form-control-sm" MaxLength="100"></asp:TextBox>
                                                </div>
                                                <div class="col-3 col-md-3">
                                                    <asp:Label ID="lblTelephone" runat="server" Text="Office Telephone Number"></asp:Label>
                                                    <asp:TextBox ID="txtTelephone" runat="server" CssClass="form-control form-control-sm Telephone" MaxLength="15"></asp:TextBox>
                                                </div>
                                                <div class="col-2 col-md-2">
                                                    <asp:Label ID="lblExt" runat="server" Text="Ext"></asp:Label>
                                                    <asp:TextBox ID="txtExt" runat="server" CssClass="form-control form-control-sm" MaxLength="4" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </asp:Panel>

                                    <asp:Panel runat="server" ID="pnlHostLocation" Visible="false" CssClass="row">
                                        <div class="col-5 col-md-5">
                                            <span class="text-bold">Exclude</span>
                                            <asp:TextBox ID="txtFilterLocationUnAssigned" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="FilterLocationSearchList()" onsearch="FilterLocationSearchList()"
                                                MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstHostLocationUnAssigned" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                        </div>

                                        <div class="col-2 col-md-2 pt-5">
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAssignLocation" runat="server" CssClass="btn btn-sm" OnClick="btnAssignLocation_OnClick">
		                                                     <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAssignAllLocation" runat="server" CssClass="btn btn-sm" OnClick="btnAssignAllLocation_OnClick">
		                                                    <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnUnAssignAllLocation" runat="server" CssClass="btn btn-sm" OnClick="btnUnAssignAllLocation_OnClick">
		                                                    <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnUnAssignLocation" runat="server" CssClass="btn btn-sm" OnClick="btnUnAssignLocation_OnClick">
		                                                     <i class="fa fa-2x fa-angle-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="col-5 col-md-5">
                                            <span class="text-bold">Include</span>
                                            <asp:TextBox ID="txtFilterLocationAssigned" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="FilterLocationAssignedSearchList()" onsearch="FilterLocationAssignedSearchList()" MaxLength="80"
                                                runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstHostLocationAssigned" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                        </div>
                                    </asp:Panel>

                                    <asp:Panel runat="server" ID="pnlHostFlag" Visible="false" CssClass="row">
                                        <div class="col-5 col-md-5">
                                            <span class="text-bold">Exclude</span>
                                            <asp:TextBox ID="txtFilterFlagUnAssigned" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="FilterFlagUnAssignedSearchList()" onsearch="FilterFlagUnAssignedSearchList()"
                                                MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstHostFlagUnAssigned" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                        </div>

                                        <div class="col-2 col-md-2 pt-5">
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAssignFlag" runat="server" CssClass="btn btn-sm" OnClick="btnAssignFlag_OnClick">
		                                                     <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAssignAllFlag" runat="server" CssClass="btn btn-sm" OnClick="btnAssignAllFlag_OnClick">
		                                                    <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnUnAssignAllFlag" runat="server" CssClass="btn btn-sm" OnClick="btnUnAssignAllFlag_OnClick">
		                                                    <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnUnAssignFlag" runat="server" CssClass="btn btn-sm" OnClick="btnUnAssignFlag_OnClick">
		                                                     <i class="fa fa-2x fa-angle-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="col-5 col-md-5">
                                            <span class="text-bold">Include</span>
                                            <asp:TextBox ID="txtFilterFlagAssigned" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="FilterFlagAssignedSearchList()" onsearch="FilterFlagAssignedSearchList()" MaxLength="80"
                                                runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstHostFlagAssigned" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                        </div>
                                    </asp:Panel>

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Panel ID="pnlCommand" runat="server">
                                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="Save" OnClick="btnSave_Click" />
                                        <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-sm btn-danger" Text="Delete" ToolTip="Delete Host Detail" OnClick="btnDeleteHostDetail_Click" />
                                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                                    </asp:Panel>

                                    <asp:Panel ID="pnlCommand1" runat="server" Visible="False">
                                            <asp:Button ID="btnActivateHost" runat="server" CssClass="btn btn-sm btn-info" Text="Activate" OnClick="btnSave_Click" />
                                            <asp:Button ID="btnCancel1" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                                    </asp:Panel>

                                    <asp:Panel ID="pnlHostLocationCommand" runat="server" Visible="False">
                                        <asp:Button ID="btnSaveHostLocation" runat="server" CssClass="btn btn-sm btn-info" Text="Save"
                                            OnClick="btnSaveHostLocation_OnClick" />
                                        <asp:Button ID="btnCancelHostLocation" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel"
                                            OnClick="btnCancelHostLocation_OnClick" />
                                    </asp:Panel>

                                    <asp:Panel ID="pnlHostFlagCommand" runat="server" Visible="False">
                                            <asp:Button ID="btnSaveHostFlag" runat="server" CssClass="btn btn-sm btn-info" Text="Save"
                                                OnClick="btnSaveHostFlag_OnClick" />
                                            <asp:Button ID="btnCancelHostFlag" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel"
                                                OnClick="btnCancelHostFlag_OnClick" />
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hdnTab" runat="server" />
    <asp:HiddenField runat="server" ID="hdnHostLocationAssociation" />
    <script type="text/javascript">
        function validateEmail(email) {
            var reg = /^\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$/;
            if (reg.test(email)) {
                return true;
            } else {
                return false;
            }
        }

        function isNumberKey(evt) {

            var regex = new RegExp("^[0-9-]+$");
            var str = String.fromCharCode(!evt.charCode ? evt.which : evt.charCode);
            if (!regex.test(str)) {
                return false;
            }
        }
        $(document).ready(function (e) {
            $('#<%=btnSave.ClientID %>').click(function () {
                var email = $('#<%=txtEmailAddress.ClientID %>').val();

                if ($.trim(email).length == 0) {
                    $('#<%=lblMessage.ClientID %>').html('Please Enter Valid Email Address');
                    return false;
                }
                if (!validateEmail(email)) {
                    $('#<%=lblMessage.ClientID %>').html('Invalid Email Address');
                    return false;
                }
            });
        });

        $(document).ready(function () {
            $('.Telephone').mask('(000) 000-0000');
            $('.Mobile').mask('(000) 000-0000');

        });
        $(function () {
            $('#HostDiv').slimScroll({
                alwaysVisible: true,
                height: '455px',
            });
        });
    </script>

    <script type="text/javascript">

        new AjaxUpload('#btnUploadImage', {
            action: 'Handlers/PreviewImage.ashx',
            onComplete: function (file, response) {
                $('#<%=imgHost.ClientID %>').attr('src', 'TempHostImages/' + response);
            },
            onSubmit: function (file, ext) {

                if (!(ext && /^(jpg|png|jpeg|gif)$/.test(ext))) {
                    alert('Invalid File Format.');
                    return false;
                }

            }
        });
    </script>
</asp:Content>
