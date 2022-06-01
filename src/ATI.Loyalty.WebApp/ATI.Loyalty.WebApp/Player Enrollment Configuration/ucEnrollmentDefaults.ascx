<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucEnrollmentDefaults.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment_Configuration.ucEnrollmentDefaults" %>

<div class="row">
    <div class="col-12 col-md-12 col-sm-12">
        <div class="card card-outline">
             <div class="card-header">
                 <h3 class="card-title" ><%= Localize("CONFIGURE_ENROLLMENT_DEFAULTS") %></h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                        <i class="fas fa-expand"></i>
                    </button>
                </div>
            </div>

            <div class="card-body">                                                    
                        <div class="card">                           

                            <div class="card-body">
                                <div class="row form-group">                                        
                                    <div class="col-4 col-md-4">
                                       <asp:CheckBox runat="server" ID="chkDefaultEnrollmentType" Text="<%$Resources:ENABLE_DEFAULT_ACCOUNT_TYPE %>" ></asp:checkbox>                                       
                                    </div>
                                    <div class="col-4 col-md-4">                                          
                                        <asp:DropDownList ID="ddlDefaultEnrollmentType" runat="server"  CssClass="form-control form-control-sm searchable">
                                        </asp:DropDownList>                                        
                                    </div>                                     
                                </div>       
                                <div class="row form-group">                                                                      
                                     <div class="col-4 col-md-4">
                                       <asp:CheckBox runat="server" ID="chkDefaultIdentificationType" Text="<%$Resources:ENABLE_DEFAULT_IDENTIFICATION_TYPE %>"  />                                 
                                    </div>
                                    <div class="col-4 col-md-4">                                   
                                        <asp:DropDownList ID="ddlIdentificationType" runat="server"  CssClass="form-control form-control-sm searchable">
                                        </asp:DropDownList>                                        
                                    </div>                                     
                                </div>       
                                <div class="row form-group">                                       
                                     <div class="col-4 col-md-4">
                                       <asp:CheckBox runat="server" ID="chkDefaultCountryType" Text="<%$Resources:ENABLE_DEFAULT_COUNTRY_TYPE %>"  />                                 
                                    </div>
                                    <div class="col-4 col-md-4">                                   
                                        <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-control form-control-sm searchable">
                                        </asp:DropDownList>                                        
                                    </div>                                     
                                </div>       
                                <div class="row form-group">                                        
                                     <div class="col-4 col-md-4">
                                       <asp:CheckBox runat="server" ID="chkDefaultAddressType" Text="<%$Resources:ENABLE_DEFAULT_ADDRESS_TYPE %>" />                                 
                                    </div>
                                    <div class="col-4 col-md-4">                                   
                                        <asp:DropDownList ID="ddlAddressType" runat="server" CssClass="form-control form-control-sm searchable">
                                        </asp:DropDownList>                                        
                                    </div>                                     
                                </div>       
                                <div class="row form-group">                                        
                                    <div class="col-4 col-md-4">
                                       <asp:CheckBox runat="server" ID="chkDefaultTelephoneType" Text="<%$Resources:ENABLE_DEFAULT_TELEPHONE_TYPE %>"  />                                 
                                    </div>
                                    <div class="col-4 col-md-4">                                   
                                        <asp:DropDownList ID="ddlTelephoneType" runat="server"  CssClass="form-control form-control-sm searchable">
                                        </asp:DropDownList>                                        
                                    </div>                                     
                                </div>       
                                <div class="row form-group">                                          
                                     <div class="col-4 col-md-4">
                                       <asp:CheckBox runat="server" ID="chkDefaultEmailType" Text="<%$Resources:ENABLE_DEFAULT_EMAIL_TYPE %>"  />                                 
                                    </div>
                                    <div class="col-4 col-md-4">                                   
                                        <asp:DropDownList ID="ddlEmailType" runat="server"  CssClass="form-control form-control-sm searchable">
                                        </asp:DropDownList>                                        
                                    </div>                                     
                                </div>       
                                <div class="row form-group">                                        
                                     <div class="col-4 col-md-4">
                                       <asp:CheckBox runat="server" ID="chkDefaultSocialNetworkType" Text="<%$Resources:ENABLE_DEFAULT_SOCIAL_NETWORK_TYPE %>" />                                 
                                    </div>
                                    <div class="col-4 col-md-4">                                   
                                        <asp:DropDownList ID="ddlSocialNetworkType" runat="server" CssClass="form-control form-control-sm searchable">
                                        </asp:DropDownList>                                        
                                    </div>                                     
                                </div>       
                                <div class="row form-group">                                        
                                     <div class="col-4 col-md-4">
                                       <asp:CheckBox runat="server" ID="chkDefaultSMSType" Text="<%$Resources:ENABLE_DEFAULT_SMS_TYPE %>"  />                                 
                                    </div>
                                    <div class="col-4 col-md-4">                                   
                                        <asp:DropDownList ID="ddlSMSType" runat="server" CssClass="form-control form-control-sm searchable">
                                        </asp:DropDownList>                                        
                                    </div>                                     
                                </div>      

                                <div class="row">
                                    <div class="form-group col-12 col-md-12 text-center">
                                        <asp:Label ID="lblMsg" runat="server"></asp:Label>
                                    </div>
                                </div>

                            </div>

                            <div class="card-footer text-right">
                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                <asp:Button ID="btnSave" runat="server" Text="Save" Visible="true" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                            </div>
                        </div>
                    </div>                
            </div>
        </div>       
</div>