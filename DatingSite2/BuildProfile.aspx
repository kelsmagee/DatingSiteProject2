<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BuildProfile.aspx.cs" Inherits="DatingSite2.BuildProfile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title>Build Profile</title>

    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">

    <!-- Your CSS -->
    <link href="main.css" rel="stylesheet">
</head>

<body>

    <form id="form1" runat="server">

        <!--  nav -->
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark">
            <div class="container-fluid">
                <a class="navbar-brand" href="DatingSite.aspx" style="color: #c8a2ff;">Dating Site</a>
                <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#mainNavbar">
                    <span class="navbar-toggler-icon"></span>
                </button>
                <!-- links -->
                <div class="collapse navbar-collapse" id="mainNavbar">
                    <ul class="navbar-nav ms-auto">
                        <li class="nav-item">
                            <a class="nav-link" href="DatingSite.aspx">Home</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" href="Likes.aspx">Likes</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link active" href="ModifyProfile.aspx">Profile</a>
                        </li>
                    </ul>
                </div>
            </div>
        </nav>
        <div id="content">

            <div class="container">

                <div class="row justify-content-center">

                    <div class="col-md-8">

                        <div class="card shadow">

                            <div class="card-body">

                                <h4 class="mb-4">Build Your Profile</h4>

                                <!-- contact -->
                                <br />
                                <br />
                                <h5 class="mb-3" style="font-size: 17px; text-decoration: underline;"><strong>Contact Information</strong></h5>

                                <div class="mb-3">
                                    <asp:Label ID="lblAddress" runat="server" Text="Address:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>

                                <div class="mb-3">
                                    <asp:Label ID="lblPhoneNumber" runat="server" Text="Phone Number:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>

                                <hr class="my-4" />

                                <!-- personal info -->

                                <h5 class="mb-3" style="font-size: 17px; text-decoration: underline;"></h5>
                                <h5 class="mb-3" style="font-size: 17px; text-decoration: underline;"><strong>Personal Information </strong></h5>

                                <div class="mb-3">
                                    <asp:Label ID="lblProfDesc" runat="server" Text="Profile Description:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtProfDesc" runat="server" CssClass="form-control"></asp:TextBox>
                                    <asp:Label ID="lblProfTitle" runat="server" Text=" Profile Title:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtProfTitle" runat="server" CssClass="form-control"></asp:TextBox>
                                    <asp:Label ID="lblOccupation" runat="server" Text="Occupation:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtOccupation" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>

                                <div class="mb-3">
                                    <asp:Label ID="lblHeight" runat="server" Text="Height (inches):" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtHeight" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="mb-3">
                                    <asp:Label ID="lblGender" runat="server" Text="Gender:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtGender" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="mb-3">
                                    <asp:Label ID="lblProfilePic" runat="server" Text="Profile Picture URL:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtProfilePic" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>

                                <div class="mb-3">
                                    <asp:Label ID="lblLikes" runat="server" Text="Likes:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtLikes" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>

                                <div class="mb-3">
                                    <asp:Label ID="lblDislikes" runat="server" Text="Dislikes:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtDislikes" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>

                                <div class="mb-3">
                                    <asp:Label ID="lblCommitment" runat="server" Text="Commitment:" CssClass="form-label"></asp:Label>
                                    <asp:DropDownList ID="ddlCommitmentType" runat="server" CssClass="form-select">
                                        <asp:ListItem Value="Figuring Out Dating Goals">Figuring Out Dating Goals</asp:ListItem>
                                        <asp:ListItem Value="Short-term relationship">Short-term relationship</asp:ListItem>
                                        <asp:ListItem Value="long-term-relationship">Long-term-relationship</asp:ListItem>
                                        <asp:ListItem Value="Short-Term, open to long">Short-term, open to long</asp:ListItem>
                                        <asp:ListItem Value="Long-term, open to short">Long-term, open to short</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="mb-3">
                                    <asp:Label ID="lblFavMovie" runat="server" Text="Favorite Movie:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtFavMovie" runat="server" CssClass="form-control"></asp:TextBox>

                                    <asp:Label ID="lblFavBand" runat="server" Text="Favorite Musician:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtFavBand" runat="server" CssClass="form-control"></asp:TextBox>

                                    <asp:Label ID="lblEthnicity" runat="server" Text="Ethnicity:" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtEthnicity" runat="server" CssClass="form-control"></asp:TextBox>

                                    <asp:Label ID="lblReligious" runat="server" Text="Religious? (Y/N):" CssClass="form-label"></asp:Label>
                                    <asp:TextBox ID="txtReligious" runat="server" CssClass="form-control"></asp:TextBox>

                                    <asp:Label ID="lblSmoker" runat="server" Text="Smokes:" CssClass="form-label"></asp:Label>
                                    <asp:DropDownList ID="ddlSmokes" runat="server" CssClass="form-select">
                                        <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                        <asp:ListItem Value="No">No</asp:ListItem>
                                        <asp:ListItem Value="Sometimes">Sometimes</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <asp:Label ID="lblDrinker" runat="server" Text="Drinker:" CssClass="form-label"></asp:Label>
                                <asp:DropDownList ID="ddlDrinker" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                    <asp:ListItem Value="No">No</asp:ListItem>
                                    <asp:ListItem Value="Sometimes">Sometimes</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="mb-3">
                            </div>


                            <div class="text-danger mb-3">
                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </div>

                            <div class="d-grid">
                                <asp:Button ID="btnSave" runat="server"
                                    Text="Save Profile"
                                    CssClass="btn btn-primary"
                                    OnClick="btnSave_Click" />
                            </div>

                        </div>
                    </div>

                </div>
            </div>
        </div>

        </div>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js"></script>

    </form>

</body>
</html>
