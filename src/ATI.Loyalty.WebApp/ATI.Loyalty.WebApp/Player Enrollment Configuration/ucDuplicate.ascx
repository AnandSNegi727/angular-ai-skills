<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucDuplicate.ascx.cs" Inherits="HA.HALo.WebApp.Player_Enrollment_Configuration.ucDuplicate" %>

<div class="row">
    <div class="col-12 col-md-12 col-sm-12">
        <div class="card card-outline">
            <div class="row form-group">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body" style="min-height: 500px;">

                            <div class="row form-group">
                                <div class="col-12 col-md-12">
                                    <table class="table table-head-fixed text-nowrap">
                                        <tr>
                                            <th>
                                                <asp:Label ID="lblHeader1" runat="server" Text="Information Available"></asp:Label>
                                                <asp:HiddenField ID="hdnDuplicateCriteriaID" runat="server" />
                                            </th>
                                            <th>Duplicate Criteria</th>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblFirstName" runat="server" Text="First Name"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkFirstName" runat="server" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:Label ID="lblLastName" runat="server" Text="Last Name"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkLastName" runat="server" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:Label ID="lblBirthday" runat="server" Text="Birthday"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkBirthday" runat="server" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:Label ID="lblGender" runat="server" Text="Gender"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkGender" runat="server" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:Label ID="lblCity" runat="server" Text="City"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkCity" runat="server" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:Label ID="lblState" runat="server" Text="State"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkState" runat="server" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:Label ID="lblAddress" runat="server" Text="Address"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkAddress" runat="server" />
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:Label ID="Label1" runat="server" Text="Include Archived Accounts"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkArchived" runat="server" />
                                            </td>
                                        </tr>
                                         <tr>
                                            <td>
                                                <asp:Label ID="lblIdentity" runat="server" Text="Identification"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkIdentification" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>

                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                </div>
                            </div>

                        </div>

                        <div class="card-footer text-right">
                            <asp:Button ID="btnCancel" runat="server" AlternateText="Cancel" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                            <asp:Button ID="btnSave" runat="server" AlternateText="Save" CssClass="btn btn-sm btn-info" Text="Save" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    </div>