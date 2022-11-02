<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucIdentification.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment_Configuration.ucIdentification" %>

<script type="text/javascript">
    //Search Filter TextBox
    function SearchList() {

        var selectionEl = document.getElementById('<%= lstIdentificationType.ClientID %>');
        var tb = document.getElementById('<%= txtFilter.ClientID %>');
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


<div class="row">
    <div class="col-12 col-md-12 col-sm-12">
        <div class="card card-outline">
            <div class="card-header">
                 <h3 class="card-title">Identification Type</h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                        <i class="fas fa-expand"></i>
                    </button>
                </div>
            </div>

            <div class="card-body">
                <div class="row form-group">
                    <div class="col-3">
                        <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                            CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                        <asp:ListBox ID="lstIdentificationType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                            Style="height: 89%; border-top: none;" OnSelectedIndexChanged="lstIdentificationType_SelectedIndexChanged"></asp:ListBox>
                    </div>

                    <div class="col-9">
                        <div class="card">
                            <div class="card-body" style="min-height: 500px;">

                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <asp:Label ID="lblIdentificationTypeName" runat="server" Text="Identification Name"></asp:Label>
                                        <asp:TextBox ID="txtIdentificationTypeName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <table class="table table-head-fixed text-nowrap">
                                            <tr>
                                                <th>Information Available</th>
                                                <th>Required</th>
                                                <th>Optional</th>
                                                <th>Not Visible</th>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblIdNumber" runat="server" Text="ID Number"></asp:Label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblRequiredIDNumber" name="IDNumber" runat="server" />
                                                    <label for="rblRequiredIDNumber">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblOptionalIdNumber" name="IDNumber" runat="server" />
                                                    <label for="rblOptionalIdNumber">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblVisibleIdNumber" name="IDNumber" runat="server" />
                                                    <label for="rblVisibleIdNumber">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblDateOfBirth" runat="server" Text="Date Of Birth"></asp:Label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblRequiredDOB" name="DOB" runat="server" />
                                                    <label for="rblRequiredDOB">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblOptionalDOB" name="DOB" runat="server" />
                                                    <label for="rblOptionalDOB">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblVisibleDOB" name="DOB" runat="server" />
                                                    <label for="rblVisibleDOB">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblExpirationDate" runat="server" Text="Expiration Date"></asp:Label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblRequiredExpirationDate" name="ExpirationDate" runat="server" />
                                                    <label for="rblRequiredExpirationDate">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblOptionalExpirationDate" name="ExpirationDate" runat="server" />
                                                    <label for="rblOptionalExpirationDate">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblVisibleExpirationDate" name="ExpirationDate" runat="server" />
                                                    <label for="rblVisibleExpirationDate">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblCounty" runat="server" Text="Country"></asp:Label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblRequiredCountry" name="Country" runat="server" />
                                                    <label for="rblRequiredCountry">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblOptionalCountry" name="Country" runat="server" />
                                                    <label for="rblOptionalCountry">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblVisibleCountry" name="Country" runat="server" />
                                                    <label for="rblVisibleIdNumber">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblState" runat="server" Text="State"></asp:Label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblRequiredState" name="State" runat="server" />
                                                    <label for="rblRequiredState">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblOptionalState" name="State" runat="server" />
                                                    <label for="rblOptionalState">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblVisibleState" name="State" runat="server" />
                                                    <label for="rblVisibleState">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblNationality" runat="server" Text="Nationality"></asp:Label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblRequiredNationality" name="Nationality" runat="server" />
                                                    <label for="rblRequiredNationality">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblOptionalNationality" name="Nationality" runat="server" />
                                                    <label for="rblOptionalNationality">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblVisibleNationality" name="Nationality" runat="server" />
                                                    <label for="rblVisibleNationality">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblGender" runat="server" Text="Gender"></asp:Label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblRequiredGender" name="Gender" runat="server" />
                                                    <label for="rblRequiredGender">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblOptionalGender" name="Gender" runat="server" />
                                                    <label for="rblOptionalGender">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rblVisibleGender" name="Gender" runat="server" />
                                                    <label for="rblVisibleGender">
                                                        <span><span></span></span>
                                                    </label>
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

                            <div class="card-footer">
                                <div class="row">
                                    <div class="col-8 text-left">
                                        <asp:Label ID="lblStateWarning" CssClass="text-danger" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-4 text-right">
                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSaveIdent" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSaveIdent_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

 
