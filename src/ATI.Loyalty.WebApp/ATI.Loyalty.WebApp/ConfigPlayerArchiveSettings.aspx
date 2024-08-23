<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigPlayerArchiveSettings.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigPlayerArchiveSettings" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="JS/jquery-ui.css" rel="stylesheet" type="text/css" />
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <link href="CSS/app.css" rel="stylesheet" type="text/css" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />

             
    <style type="text/css">
        body {
            overflow-x: hidden;   
        }
        .content { 
            text-align:left !important; 
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function () {

            $(".numeric").limitkeypress({ rexp: /^[1-9]\d*$/ });
        });

        function DefaultValue(object, e) {
            if (object.value == "" || object.value < 1) {
                object.value = "0";
                return true;
            }
        }

        function ShowPopup(title, body) {
            
        $("#MyPopup .modal-title").html(title);
        $("#MyPopup").modal("show");
        }

        function ShowPopupArchiveCancel()
        {
            
            var fileUpload = document.getElementById("<%=fileUploadBulk.ClientID %>");
            var files = fileUpload.files;
                        
            if (files.length > 0) {
                var title = document.getElementById('<%=hidFileUploadHeaderTitle.ClientID%>').value;
                document.getElementById('<%=pnlArchiveCancel.ClientID%>').style.display = "block";
                document.getElementById('<%=lblCancelMessage.ClientID%>').innerHTML = document.getElementById('<%=hidFileUploadContent.ClientID%>').value;
                $("#MyPopup .modal-title").html(title);
                $("#MyPopup").modal("show");
            }
            else
            {
                document.getElementById('<%=lblarchiveMessage.ClientID%>').innerHTML = "";
                document.getElementById('<%=lblTotalRecords.ClientID%>').innerHTML = "";
                document.getElementById('<%=lblProcessedRecords.ClientID%>').innerHTML = "";
                document.getElementById('<%=lblErrorRecords.ClientID%>').innerHTML = "";
                document.getElementById('<%=lnkErrorFile.ClientID%>').style.display = "none";
            }
        }

        function ClosePopUp() {
            $("#MyPopup").modal("hide");
            document.getElementById('<%=lblarchiveMessage.ClientID%>').innerHTML = "";

        }
        function ShowProgress() {

            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
            document.getElementById('wait').style.display = "block";
            
 
        }

    </script>
   


</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 ">

            <div class="card card-outline card-info ">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("ConfigurationWarningHeader") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">

                    <div class="row">
                        <div class="col-12">

                            <div class="card-header p-0">
                                <ul class="nav nav-pills ml-auto p-2">
                                    <li class="nav-item">
                                        <a class="nav-link active" href="#tab_1" data-toggle="tab" style="display: none;"><%=Localize("Configuration") %>
                                        </a>
                                        <asp:LinkButton ID="lnkConfiguration" runat="server" OnClick="LnkBtn_OnClick" CssClass="nav-link active" Text="<%$ Resources: Configuration %>" ToolTip="<%$ Resources: ConfigurationToolTip %>" />
                                    </li>
                                    <li class="nav-item">
                                        <a class="nav-link" href="#tab_2" data-toggle="tab" style="display: none;"><%=Localize("Schedule") %></a>
                                        <asp:LinkButton ID="lnkSchedule" runat="server" OnClick="LnkBtn_OnClick" CssClass="nav-link" Text="<%$ Resources: Schedule %>" ToolTip="<%$ Resources: ScheduleToolTip %>" />
                                    </li>
                                    <li class="nav-item">
                                        
                                        <a class="nav-link" href="#tab_3" data-toggle="tab" style="display: none;"><%=Localize("PlayerUpload") %></a>
                                        <asp:LinkButton ID="lnkBulkUpload" runat="server" OnClick="LnkBtn_OnClick" CssClass="nav-link" Text="<%$ Resources: PlayerUpload %>" ToolTip="<%$ Resources: PlayerUpload %>" />
                                    </li>
                                </ul>
                            </div>

                            <div class="card-body">
                                <div class="tab-content">
                                    
                                    <asp:Panel ID="pnlLinkTypeDetail" runat="server" CssClass="tab-pane active">
                                        <asp:Panel runat="server" ID="pnlDefinition">

                                            <div id="dvactivitiest" class="form-group row" >
                                            <div class="col-md-3 text-left">
                                                <span id="spnSelectact" style="text-align: left;" runat="server"><%=Localize("Selectacivities") %></span>
                                              </div>
                                            <div class="col-md-2 text-justify">
                                                
                                            </div>
                                           <div class="col-md-3 text-left">
                                                    <span style="text-align: left;"><%=Localize("IncludedActivities") %> </span>
                                            </div>
                                                
                                            <div class="col-md-5">
                                            </div>


                                            </div>
                                            

                                            <div id="dvShareBuckets" class="form-group row" runat="server">

                                                <div class="col-md-3 text-left">
                                                    <asp:ListBox ID="lstConfigActivityTypeNotShared" runat="server" SelectionMode="Multiple" Style="height: 170px; width: 100%"></asp:ListBox>
                                                </div>

                                                <div class="col-md-2 text-justify">
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="btnAssignBucketType" runat="server" CssClass="btn btn-sm" OnClick="btnAssignBucketType_Click">
                                                                <i class="fa fa-2x fa-step-forward text-info"></i>     
                                                        </asp:LinkButton>
                                                    </div>
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="btnAssignAllBucketType" runat="server" CssClass="btn" OnClick="btnAssignAllBucketType_Click">
                                                                <i class="fa fa-2x fa-fast-forward text-info"></i>     
                                                        </asp:LinkButton>
                                                    </div>
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="btnDeAssignAllBucketType" runat="server" CssClass="btn"
                                                            OnClick="btnDeAssignAllBucketType_Click">
                                                                <i class="fa fa-2x fa-fast-backward text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="btnDeAssignBucketType" runat="server" CssClass="btn"
                                                            OnClick="btnDeAssignBucketType_Click">
                                                                <i class="fa fa-2x fa-step-backward text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>

                                                </div>

                                                
                                                 
                                                <div class="col-md-3 text-left">
                                                    
                                               
                                                    <asp:ListBox ID="lstConfigActivityTypeShared" runat="server" SelectionMode="Multiple" Style="height: 170px; width: 100%"></asp:ListBox>
                                                </div>
                                                <div class="col-md-4 text-left">
                                                </div>

                                            </div>
                                            <div id="dvPlayersInActivity" runat="server" class="form-group row">

                                                <div class="col-md-3 text-left">
                                                    <span><%=Localize("ConfigurationInActivityExceeding") %></span>

                                                </div>

                                                <div class="col-md-1 text-center">

                                                    <asp:TextBox ID="txtArchieveActivity" MaxLength="3" CssClass="numeric" runat="server" Width="50px"></asp:TextBox>
                                                </div>


                                                <div class="col-md-1 text-left">
                                                    <asp:DropDownList ID="ddlDDMM" runat="server" Height="27px"></asp:DropDownList>

                                                </div>

                                                <div class="col-md-8">
                                                </div>

                                            </div>
                                            <div class="form-group row">
                                                <div class="col-12 col-md-5 text-left">
                                                    <asp:CheckBox runat="server" ID="chkPurgeBlnc" />
                                                    <%=Localize("ConfigurationPurgeBalance") %>
                                                </div>

                                            </div>
                                            <div id="dvMessage" runat="server" class="row">
                                                <div class="col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblMessage" runat="server" />

                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </asp:Panel>
                                  <asp:Panel ID="pnlScheduleTab" runat="server" CssClass="bootstrap-iso" Visible="false">
                                        <div class="form-group row">
                                            <div class="col-3 col-md-3 text-left">
                                                <asp:RadioButton ID="rbOneTime" Value="<%$ Resources: rbOneTime %>" GroupName="ExpireScheduleOption" runat="server" Checked="true" onclick="chekrbdclick(0)" />
                                                <span><%=Localize("Onetimeoccurance") %></span>
                                            </div>
                                            <div class="form-group col-3 col-md-4">
                                             <div class="input-group date datePicker" id="startDate" data-target-input="nearest" style="width:200px;">
                                                <asp:TextBox ID="txtScheduleStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input"  MaxLength="10" AutoPostBack="false" data-target="#startDate" onblur="javascript:startDateChanged(this.value); " />
                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                 <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                                </div>
                                             
                                            </div>
                                            <div class="form-group col-3 col-md-3">
                                                <div class="input-group date timePicker" id="startTime" data-target-input="nearest" style="width:200px;">
                                                    <asp:TextBox ID="txtClock1" runat="server" AutoPostBack="false" data-target="#startTime" CssClass="form-control form-control-sm datetimepicker-input" onblur="javascript:startDateChanged(this.value);" ></asp:TextBox>
                                                    <div class="input-group-append" data-target="#startTime" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="form-group row ">
                                            <div class="col-3 col-md-3 text-left">
                                                <asp:RadioButton ID="rbDaily" GroupName="ExpireScheduleOption" runat="server" onclick="chekrbdclick(1)" />
                                                <span><%=Localize("Frequency1") %></span>

                                            </div>
                                            <div class="form-group col-1 col-md-4 text-left">
                                                <asp:TextBox ID="txtRunDays" runat="server" Height="30px" Width="50px" MaxLength="3" CssClass="numeric"></asp:TextBox>
                                                <asp:DropDownList ID="ddlDays" runat="server" style="height: 30px;width: 110px;margin-left: 10px;" CssClass="ddlDrop" onchange="changeDdlDays()">
                                                    <asp:ListItem Text="<%$ Resources: Days %>" Value="2" />
                                                    <asp:ListItem Text="<%$ Resources: Months %>" Value="3" />
                                                    <asp:ListItem Text="<%$ Resources: Weeks %>" Value="4" />
                                                </asp:DropDownList>
                                                <div id="dvWeek" style="display: inline-block;">
                                                    <asp:DropDownList ID="ddlWeek" runat="server" style="height: 30px;width: 110px;margin-left: 10px; display:none;">
                                                        <asp:ListItem Text="<%$ Resources: SelectWeek %>" Value="0" Selected="True" />
                                                        <asp:ListItem Text="<%$ Resources: WeekDay1 %>" Value="1" />
                                                        <asp:ListItem Text="<%$ Resources: WeekDay2 %>" Value="2" />
                                                        <asp:ListItem Text="<%$ Resources: WeekDay3 %>" Value="3" />
                                                        <asp:ListItem Text="<%$ Resources: WeekDay4 %>" Value="4" />
                                                        <asp:ListItem Text="<%$ Resources: WeekDay5 %>" Value="5" />
                                                        <asp:ListItem Text="<%$ Resources: WeekDay6 %>" Value="6" />
                                                        <asp:ListItem Text="<%$ Resources: WeekDay7 %>" Value="7" />
                                                    </asp:DropDownList>
                                                    <div id="dvMonthdays2">
                                                        <asp:TextBox ID="txtMonthDays2" type="number" max="31" min="1" runat="server" class="form-control" CssClass="numeric" MaxLength="2" style="height: 30px;width: 110px;margin-left: 10px; display:none;" autocomplete="off" />
                                                    </div>
                                                </div>
                                            </div>


                                            <div class="form-group col-1 col-md-3" style="margin-left: 25Px; margin-left: 0Px;">
                                                <div class="input-group date timePicker" id="scheduleStartRollingTime" data-target-input="nearest" style="width:200px;">
                                                    <asp:TextBox ID="txtClock2" runat="server" data-target="#scheduleStartRollingTime" AutoPostBack="false" CssClass="form-control form-control-sm datetimepicker-input" onblur="javascript:startDateChanged(this.value);" ></asp:TextBox>
                                                    <div class="input-group-append" data-target="#scheduleStartRollingTime" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>


                                        <div class="form-group row">
                                            <div class="col-3 col-md-3 text-left">
                                                <asp:RadioButton ID="rbYearly" GroupName="ExpireScheduleOption" runat="server" onclick="chekrbdclick(2)"  />

                                                <span><%=Localize("Frequency2") %></span>

                                            </div>
                                            <div class="col-3 col-md-4 text-left">
                                                <asp:DropDownList ID="ddlMonth" runat="server" Height="30px" Width="110px">

                                                    <asp:ListItem Text="<%$ Resources: SelectMonth %>" Value="0" Selected="True" />
                                                    <asp:ListItem Text="<%$ Resources: Month1 %>" Value="1" />
                                                    <asp:ListItem Text="<%$ Resources: Month2 %>" Value="2" />
                                                    <asp:ListItem Text="<%$ Resources: Month3 %>" Value="3" />
                                                    <asp:ListItem Text="<%$ Resources: Month4 %>" Value="4" />
                                                    <asp:ListItem Text="<%$ Resources: Month5 %>" Value="5" />
                                                    <asp:ListItem Text="<%$ Resources: Month6 %>" Value="6" />
                                                    <asp:ListItem Text="<%$ Resources: Month7 %>" Value="7" />
                                                    <asp:ListItem Text="<%$ Resources: Month8 %>" Value="8" />
                                                    <asp:ListItem Text="<%$ Resources: Month9 %>" Value="9" />
                                                    <asp:ListItem Text="<%$ Resources: Month10 %>" Value="10" />
                                                    <asp:ListItem Text="<%$ Resources: Month11 %>" Value="11" />
                                                    <asp:ListItem Text="<%$ Resources: Month12 %>" Value="12" />
                                                </asp:DropDownList>
                                                <span style="margin-left: 10px;"><%=Localize("On") %></span>
                                                <asp:TextBox ID="txtMonthDays" type="number" max="31" min="1" Style="margin-left: 10px;" class="form-control" runat="server" CssClass="numeric" MaxLength="2" Height="30px" Width="110px" autocomplete="off" />
                                                <span style="margin-left: 13px;"><%=Localize("At") %></span>
                                            </div>
                                            <div class="form-group col-2 col-md-3">
                                                <div class="input-group date timePicker" id="scheduleStartMonthTime" data-target-input="nearest" style="width:200px;">
                                                    <asp:TextBox ID="txtClock3" runat="server" data-target="#scheduleStartMonthTime" AutoPostBack="false" CssClass="form-control form-control-sm datetimepicker-input" onblur="javascript:startDateChanged(this.value);" ></asp:TextBox>
                                                    <div class="input-group-append" data-target="#scheduleStartMonthTime" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-12 col-md-12 text-center">
                                                <asp:Label ID="lblUpdateMessage" runat="server" />
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <asp:Panel ID="pnlBulkPlayerUpload" runat="server" CssClass="bootstrap-iso" Visible="false">
                                        <div style="height: 25px">
                                        </div>
                                        <div class="form-group row " style="width:85%;height:25px;margin-left:18px; "  >

                                            <table style="width:80%;font-weight:400;">
                                                <tr>
                                                        <td style="text-align:center;width:15%;border-bottom:none;">
                                                            <asp:Label ID="lblFileupload" runat="server"  ><%=Localize("UploadFile") %></asp:Label>
                                                        </td>
                                                        <td style="text-align:left;width:30%; border:thick;">
                                                             <asp:FileUpload runat="server" ID="fileUploadBulk" />
                                                        </td>
                                                        
                                                        <td style="text-align:center;width:15%;border-bottom:none;">
                                                             <asp:LinkButton ID="lbDownloadSampleXls" runat="server" Font-Underline="true" OnClick="lbDownloadSampleXls_Click" Text="<%$ Resources: DownLoadFile %>"></asp:LinkButton>
                                                        </td>
                                                         
                                                    <td style="text-align:center;width:15%;border-bottom:none;">
                                                        </td>

                                                       
                                                    </tr>
                                            </table>

                                            </div>
                                        
                                         <div style="height:25px;">

                                         </div>  
                                        <div class="form-group row " style="width:85%;height:25px;margin-left:18px;"  >

                                            <table style="width:80%;border:thin;background-color:#6c757d;color:white;font-weight:400 ">
                                                <tr>
                                                        <td style="text-align:center;width:15%;border: 1px solid black;border-bottom:none;">
                                                            <%=Localize("TotalRecords") %>
                                                        </td>
                                                        <td style="text-align:center;width:25%; border: 1px solid black;border-bottom:none;">
                                                             <%=Localize("NoOfProcessedRecords") %>
                                                        </td>
                                                        <td style="text-align:center;width:20%;border: 1px solid black;border-bottom:none;">
                                                            <%=Localize("NoOfErrorRecords") %>
                                                        </td>
                                                        <td style="text-align:center;width:15%;border: 1px solid black;border-bottom:none;">
                                                            <%=Localize("ErrorFile") %>
                                                        </td>
                                                    </tr>
                                            </table>
                                            <table style="width:80%;border: 1px solid black;border-collapse: collapse;">
                                                <tr style="height:25px;background-color:ghostwhite">
                                                <td  style="text-align:center;width:15%;border: 1px solid black" >
                                                    <asp:Label ID="lblTotalRecords" runat="server"></asp:Label>
                                                </td>
                                                <td style="text-align:center;width:25%;border: 1px solid black">
                                                    <asp:Label ID="lblProcessedRecords" runat="server"></asp:Label>
                                                </td>
                                                <td style="text-align:center;width:20%;border: 1px solid black">
                                                    <asp:Label ID="lblErrorRecords" runat="server"></asp:Label>
                                                </td>
                                                <td style="text-align:center;width:15%;border-right-color:antiquewhite">
                                                    <asp:LinkButton ID="lnkErrorFile" runat="server" Visible="false" OnClick="lnkError_Click"><%=Localize("LinkFileError") %></asp:LinkButton>
                                                </td>
                                                   </tr>
                                                </table>
                                            <table style="width:80%;text-align:center">
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblarchiveMessage" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    </table>


                                           </div>

                                        
                                       <div class="form-group row " style="width:85%;height:100px;" >
                                           </div>
                                    </asp:Panel>
                                </div>
                            </div>                            
                        
                         <div class="col col-md">
                         
                          <div class="row form-group">
                           <div class="col-3 col-md-3"></div>
                              <div class="col-9 col-md-9 text-right">
                                <asp:Panel ID="pnlConfiguration" runat="server" Visible="true">
                                    <asp:Button ID="btnSave" runat="server" Text="<%$ Resources: SaveText %>" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                    <asp:Button ID="btnCancel" runat="server" Text="<%$ Resources: CancelText %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                </asp:Panel>
                                <asp:Panel ID="pnlSchedule" runat="server" Visible="true">
                                    <asp:Button ID="btnSaveSchedule" runat="server" Text="<%$ Resources: SaveText %>" CssClass="btn btn-sm btn-info" OnClick="btnSaveSchedule_Click" />
                                    <asp:Button ID="btnCancelSchedule" runat="server" Text="<%$ Resources: CancelText %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancelSchedule_Click" />
                                 </asp:Panel>
                                <asp:Panel ID="pnlBulkUpload" runat="server" Visible="true">                                     
                                   <asp:Button ID="btnRecover" runat="server" Text="<%$ Resources: RecoverArchive %>"  CssClass="btn btn-sm btn-info" OnClick="btnRecover_Click" OnClientClick="ShowProgress();" />
                                    <asp:Button ID="btnAddArchive" runat="server" Text="<%$ Resources: AddArchive %>"  CssClass="btn btn-sm btn-info" OnClick="btnAddArchive_Click" OnClientClick="ShowProgress();" />
                                     <asp:Button ID="btnDonotArchive" runat="server" Text="<%$ Resources: DonotArchive %>"  CssClass="btn btn-sm btn-info" OnClick="btnDonotArchive_Click" OnClientClick="ShowProgress();" />
                                     <input id="btnArchiveCancel" class="btn btn-sm btn-secondary" style="width:100px;" value="Cancel" onclick="ShowPopupArchiveCancel()" />
                                 </asp:Panel>
                            </div>
                            </div>
                          
                          </div>
                        
                        <div id="MyPopup" class="modal fade" role="dialog">
                            <div class="modal-dialog">
                                <!-- Modal content-->
                                <div class="modal-content">
                                    <div class="modal-header btn btn-sm btn-info" style="height:50px;">
                                        
                                        <h4 class="modal-title" style="color:white;">
                                        </h4>
                                        <button type="button" class="close" data-dismiss="modal">
                                         &times;</button>
                                    </div>

                                    <div class="modal-body">
                                        <div>
                                        <asp:Label ID="lblCancelMessage" runat="server" Text="<%$ Resources: ConfigurationWarningMsg %>" CssClass="message"></asp:Label>
                                        </div>
                                       
                                    </div>
                                    <div class="modal-footer">
                                                 
                                        
                                        <asp:Panel ID="pnlConfigurationCancel" runat="server" Visible="false">
                                        <asp:Button ID="btnCancelYes" runat="server" Text="YES" CssClass="btn btn-sm btn-info" OnClick="btnConfigurationCancelYes_Click" />
                                        <asp:Button ID="btnCancelNo" runat="server" Text="NO" CssClass="btn btn-sm btn-secondary"  />
                                        </asp:Panel>

                                        <asp:Panel ID="pnlScheduleCancel" runat="server" Visible="false">
                                        <asp:Button ID="btnDlgCanclYs" runat="server" Text="YES" CssClass="btn btn-sm btn-info" OnClick="btnScheduleDlgCancelYs_Click" />
                                        <asp:Button ID="btnDlgCanclNo" runat="server" Text="NO" CssClass="btn btn-sm btn-secondary"  />

                                         </asp:Panel>
                                        <asp:Panel ID="pnlArchiveCancel" runat="server" >
                                        <asp:Button ID="btnArchiveCanclYs" runat="server" Text="YES" CssClass="btn btn-sm btn-info" OnClick="btnArchiveCanclYs_Click" />
                                       <%-- <asp:Button ID="btnArchiveDlgCanclNo" runat="server" Text="NO" CssClass="btn btn-sm btn-secondary" OnClientClick="btnArchiveDlgCanclNo_Click();"  />--%>
                                            <input id="btnArchiveDlgCanclNo" class="btn btn-sm btn-secondary" style="width:40px;" value="NO" onclick="ClosePopUp()" />
                                         </asp:Panel>


                                    </div>
                                </div>
                            </div>
                        </div>

                        
                         <div class="row justify-content-center">
                                                  
                                                <div class="col-1 align-self-center">
                                                    <div class="spinner-grow text-primary" style="display: none;" id="page-spinner" role="status">
                                                       
                                                    </div>
                                                    <span id="wait" style="display:none;">Please wait...</span>
                                                </div>
                                            </div>

                    </div>
                
                </div>
            </div>
     </div>

       
    </div>


    </div>
    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidScheduleID" runat="server" />
    <asp:HiddenField ID="hidSelectedListName" runat="server" />
    <asp:HiddenField ID="hidMenuID" runat="server" />
    <asp:HiddenField ID="hidFileUploadHeaderTitle" runat="server" />
    <asp:HiddenField ID="hidFileUploadContent" runat="server" />
    
    <asp:HiddenField ID="hidPlayerArchivingRuleID" runat="server" />
      <asp:HiddenField ID="hidRdb" runat="server" />
        <asp:HiddenField ID="hidDdlMonth" runat="server" />
        <asp:HiddenField ID="hidMonthText" runat="server" />
        <asp:HiddenField ID="hidRunDays" runat="server" />
        <asp:HiddenField ID="hidCalendar" runat="server" />
        <asp:HiddenField ID="hidClock" runat="server" />
        <asp:HiddenField ID="hidValue" runat="server" />
    
    <script type="text/javascript">

        $(document).ready(function () {
            document.getElementById('<%=pnlArchiveCancel.ClientID%>').style.display = "none";
            
            


            changeDdlDays();

            $('#scheduleStartDate').datepicker();
            $('#scheduleStartYearlyDate').datepicker();
            $('#scheduleStartMonthDate').datepicker();
        });

        $('#fixedScheduletime .date').datepicker({
            'format': 'm/d/yyyy',
            'autoclose': true
        });

        $('.datepicker').datepicker({
            'startDate': new Date()
        });

        $('#basicScheduletime .date').datepicker({
            'format': 'm/d/yyyy',
            'autoclose': true
        });

        $('#MonthDateScheduletime .date').datepicker({
            'format': 'm/d/yyyy',
            'autoclose': true
        });
        // initialize datepair      

        var datepair = new Datepair('basicScheduletime');

        $(document).on('click', '#startTime', function () {
            $(this).timepicker().on('changeTime', startTimeChanged1);
        })

        function startTimeChanged1(ev) {
            if (ev != undefined) {
                var output = $('#startTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtClock1.ClientID%>").value = output;
            }
        }

        function changeDdlDays() {

            var ddl = document.getElementById("<%=ddlDays.ClientID%>");
            var SelVal = ddl.options[ddl.selectedIndex].text;

            if (SelVal.toLowerCase() == "month on") {

                document.getElementById('<%=ddlWeek.ClientID%>').style.display = "none";
                document.getElementById('<%=txtMonthDays2.ClientID%>').style.display = "block";


            }
            else if (SelVal.toLowerCase() == "week on") {
                document.getElementById('<%=txtMonthDays2.ClientID%>').style.display = "none";
                document.getElementById('<%=ddlWeek.ClientID%>').style.display = "block";
            }
            else {

                document.getElementById('<%=txtMonthDays2.ClientID%>').style.display = "none";
                document.getElementById('<%=ddlWeek.ClientID%>').style.display = "none";
            }

            document.getElementById('<%=txtRunDays.ClientID%>').value = "";
            document.getElementById('<%=txtClock2.ClientID%>').value = "";
        }

        function changeDdlDays() {

            var ddl = document.getElementById("<%=ddlDays.ClientID%>");
            var SelVal = ddl.options[ddl.selectedIndex].text;


            if (SelVal.toLowerCase() == "month on") {
                document.getElementById('<%=ddlWeek.ClientID%>').style.display = "none";
                document.getElementById('<%=txtMonthDays2.ClientID%>').style.display = "block";


            }
            else if (SelVal.toLowerCase() == "week on") {
                document.getElementById('<%=txtMonthDays2.ClientID%>').style.display = "none";
                document.getElementById('<%=ddlWeek.ClientID%>').style.display = "block";
            }
            else {
                document.getElementById('<%=txtMonthDays2.ClientID%>').style.display = "none";
                document.getElementById('<%=ddlWeek.ClientID%>').style.display = "none";
            }

        }


        // radio button event changed

        function chekrbdclick(n) {


            if (n === 0) {
                if(document.getElementById('<%=hidRdb.ClientID%>').value == "1"){
                     document.getElementById('<%=txtScheduleStartDate.ClientID%>').value = document.getElementById('<%=hidCalendar.ClientID%>').value;
                     document.getElementById('<%=txtClock1.ClientID%>').value = document.getElementById('<%=hidClock.ClientID%>').value; 
                    
               
                }

                document.getElementById('<%=txtRunDays.ClientID%>').value = "";

                document.getElementById('<%=txtClock2.ClientID%>').value = "";

                var ddl = document.getElementById("<%=ddlDays.ClientID%>");
                var SelVal = ddl.options[ddl.selectedIndex].text;

                if (SelVal.toLowerCase() == "month on") {

                    document.getElementById('<%=txtMonthDays2.ClientID%>').style.display = "none";
                }
                if (SelVal.toLowerCase() == "week on") {
                    document.getElementById('<%=ddlWeek.ClientID%>').style.display = "none";
                }
                document.getElementById('<%=ddlDays.ClientID%>').value = "2";
                document.getElementById('<%=ddlMonth.ClientID%>').value = "0";
                document.getElementById('<%=txtMonthDays.ClientID%>').value = "";
                document.getElementById('<%=txtClock3.ClientID%>').value = "";
            }
            else if (n == 1) {
                if(document.getElementById('<%=hidRdb.ClientID%>').value == "2"){
                        document.getElementById('<%=ddlDays.ClientID%>').value = "2";
                        document.getElementById('<%=txtRunDays.ClientID%>').value = document.getElementById('<%=hidRunDays.ClientID%>').value ;
                        document.getElementById('<%=txtClock2.ClientID%>').value = document.getElementById('<%=hidClock.ClientID%>').value ;
                     
                  }
                 else if(document.getElementById('<%=hidRdb.ClientID%>').value == "3"){
                            document.getElementById('<%=txtRunDays.ClientID%>').value = document.getElementById('<%=hidRunDays.ClientID%>').value ;
                     
                            document.getElementById('<%=ddlDays.ClientID%>').value = "3";
                            document.getElementById('<%=txtMonthDays2.ClientID%>').value =  document.getElementById('<%=hidValue.ClientID%>').value;
                            document.getElementById('<%=txtClock2.ClientID%>').value = document.getElementById('<%=hidClock.ClientID%>').value ;
                     
                            }
                       else if(document.getElementById('<%=hidRdb.ClientID%>').value == "4"){
                                 document.getElementById('<%=txtRunDays.ClientID%>').value = document.getElementById('<%=hidRunDays.ClientID%>').value ;
                    
                            document.getElementById('<%=ddlDays.ClientID%>').value = "4";
                            document.getElementById('<%=ddlWeek.ClientID%>').value =  document.getElementById('<%=hidValue.ClientID%>').value;
                             document.getElementById('<%=txtClock2.ClientID%>').value = document.getElementById('<%=hidClock.ClientID%>').value ;
                     
                     }


                document.getElementById('<%=txtScheduleStartDate.ClientID%>').value = "";
                document.getElementById('<%=txtClock1.ClientID%>').value = "";
                var ddl = document.getElementById("<%=ddlDays.ClientID%>");
                var SelVal = ddl.options[ddl.selectedIndex].text;
                if (SelVal.toLowerCase() == "month on") {
                    document.getElementById('<%=ddlWeek.ClientID%>').style.display = "none";
                    document.getElementById('<%=txtMonthDays2.ClientID%>').style.display = "block";
                }
                else if (SelVal.toLowerCase() == "week on") {
                    document.getElementById('<%=txtMonthDays2.ClientID%>').style.display = "none";
                    document.getElementById('<%=ddlWeek.ClientID%>').style.display = "block";
                }
                else {
                    document.getElementById('<%=txtMonthDays2.ClientID%>').style.display = "none";
                    document.getElementById('<%=ddlWeek.ClientID%>').style.display = "none";
                }
                document.getElementById('<%=ddlMonth.ClientID%>').value = "0";
                document.getElementById('<%=txtMonthDays.ClientID%>').value = "";
                document.getElementById('<%=txtClock3.ClientID%>').value = "";
            }
            else if (n == 2) {
                if(document.getElementById('<%=hidRdb.ClientID%>').value == "5"){
                     document.getElementById('<%=ddlMonth.ClientID%>').value = document.getElementById('<%=hidDdlMonth.ClientID%>').value;
                     document.getElementById('<%=txtMonthDays.ClientID%>').value = document.getElementById('<%=hidValue.ClientID%>').value;
                     document.getElementById('<%=txtClock3.ClientID%>').value = document.getElementById('<%=hidClock.ClientID%>').value ;
               }

                document.getElementById('<%=txtScheduleStartDate.ClientID%>').value = "";
                document.getElementById('<%=txtClock1.ClientID%>').value = "";
                document.getElementById('<%=txtRunDays.ClientID%>').value = "";
                document.getElementById('<%=txtClock2.ClientID%>').value = "";
                var ddl = document.getElementById("<%=ddlDays.ClientID%>");
                var SelVal = ddl.options[ddl.selectedIndex].text;
                if (SelVal.toLowerCase() == "month on") {
                    document.getElementById('<%=txtMonthDays2.ClientID%>').style.display = "none";
                }
                if (SelVal.toLowerCase() == "week on") {
                    document.getElementById('<%=ddlWeek.ClientID%>').style.display = "none";
                }
                document.getElementById('<%=ddlDays.ClientID%>').value = "2";
            }
        }


        $(document).ready(function () {

            $('#<%=ddlDays.ClientID %>').change(function () {

                if ($(this).val() == '2') {

                    $('#dvMonthdays2').css("display", "none");
                    $('#dvWeek').css("display", "none");

                }
                else if ($(this).val() == '3') {

                    $('#dvWeek').css("display", "none");
                    $('#dvMonthdays2').css("display", "block");
                }
                else if ($(this).val() == '4') {

                    $('#dvMonthdays2').css("display", "none");
                    $('#dvWeek').css("display", "block");
                }
            });
        });

        // initialize datepair      

        $(document).on('click', '#scheduleStartYearlyTime', function () {
            $(this).timepicker().on('changeTime', startTimeChanged2);
        })

        function startTimeChanged2(ev) {
            if (ev != undefined) {
                var output = $('#scheduleStartYearlyTime').timepicker('getFormatTime').toString();

            }
        }

        $(document).on('click', '#scheduleStartWeekTime', function () {
            $(this).timepicker().on('changeTime', startTimeWeekly);
        })
        function startTimeWeekly(ev) {
            if (ev != undefined) {
                var output = $('#scheduleStartWeekTime').timepicker('getFormatTime').toString();

            }
        }

        // initialize datepair      

        $(document).on('click', '#scheduleStartRollingTime', function () {
            $(this).timepicker().on('changeTime', startTimeChanged3);
        })

        function startTimeChanged3(ev) {
            if (ev != undefined) {
                var output = $('#scheduleStartRollingTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtClock2.ClientID%>").value = output;
            }
        }

        // initialize datepair      

        $(document).on('click', '#scheduleStartTime', function () {
            $(this).timepicker().on('changeTime', startTimeChanged4);
        })

        function startTimeChanged4(ev) {
            if (ev != undefined) {
                var output = $('#scheduleStartTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtClock1.ClientID%>").value = output;
            }
        }


        $(document).on('click', '#startDate', function () {
            $(this).datepicker().on('changeDate', startDateChanged);
        })

        function startDateChanged(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtScheduleStartDate.ClientID%>").value = output;
            }
        }

        $(document).on('click', '#scheduleStartDate', function () {
            $(this).datepicker().on('changeDate', startDateChanged1);
        })

        function startDateChanged1(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;

            }
        }

        $(document).on('click', '#scheduleStartMonthTime', function () {
            $(this).timepicker().on('changeTime', startTimeChangedMonthTime);
        })

        function startTimeChangedMonthTime(ev) {
            if (ev != undefined) {
                var output = $('#scheduleStartMonthTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtClock3.ClientID%>").value = output;
            }
        }
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>

