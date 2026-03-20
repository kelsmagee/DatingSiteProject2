<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditProfile.aspx.cs" Inherits="DatingSite2.EditProfile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <link href="main.css" type="text/css" rel="stylesheet">

    <title>Profile</title>

    <!-- Bootstrap 5.3.8 CDN -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body>

    <form id="form2" runat="server">

        <!--  nav -->
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark">
            <div class="container-fluid">
                <a class="navbar-brand" href="DatingSite.aspx" style="color: #9E99BF;">Match</a>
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

        <div class="container py-5">

            <div class="card shadow-lg mx-auto" style="max-width: 700px;">

                <div class="card-header text-center bg-light">
                    <h4 class="fw-bold mb-2">
                        <br />
                        <asp:Label ID="lblName" runat="server" Text='"Name"'></asp:Label>
                    </h4>
                    <asp:Button ID="btnSave" runat="server" Text="Save Changes" CssClass="btn btn-primary btn-sm" OnClick="btnSave_Click" />
                    <br />
                    <br />
                </div>

                <!-- body -->
                <div class="card-body text-center">

                    <asp:Image ID="Image1" runat="server" CssClass="img-fluid rounded mb-3 w-25" />

                    <!-- likes + views -->
                    <p class="mb-1">
                        <p>
                            <asp:Label ID="lblStats" runat="server" Test=""></asp:Label>
                        </p>

                        <!-- profile info -->
                        <div class="text-start">
                            <p>
                                <strong>Title:</strong>
                                <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                            </p>
                            <p>
                                <strong>Description:</strong>
                                <asp:TextBox ID="txtDescription" runat="server"></asp:TextBox>

                            </p>

                            <p>
                                <strong>Age:</strong>
                                <asp:TextBox ID="txtAge" runat="server"></asp:TextBox>
                            </p>
                            <p>
                                <strong>Gender:</strong>
                                <asp:TextBox ID="txtGender" runat="server"></asp:TextBox>
                            </p>
                            <p>
                                <strong>Location:</strong>
                                <asp:TextBox ID="txtLocation" runat="server"></asp:TextBox>
                            </p>
                            <p>
                                <strong>Occupation:</strong>
                                <asp:TextBox ID="txtOccupation" runat="server"></asp:TextBox>
                            </p>
                            <p>
                                <strong>Height:</strong>
                                <asp:TextBox ID="txtHeight" runat="server"></asp:TextBox>
                            </p>
                            <p>
                                <strong>Interests:</strong>
                                <asp:TextBox ID="txtInterests" runat="server"></asp:TextBox>
                            </p>
                            <p>
                                <strong>Dislikes:</strong>
                                <asp:TextBox ID="txtDislikes" runat="server"></asp:TextBox>
                            </p>
                            <p>
                                <strong>Smokes:</strong>
                                <asp:DropDownList ID="ddlSmoker" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                    <asp:ListItem Value="No">No</asp:ListItem>
                                    <asp:ListItem Value="Sometimes">Sometimes</asp:ListItem>
                                </asp:DropDownList>
                            </p>
                            <p>
                                <strong>Drinks:</strong>
                                <asp:DropDownList ID="ddlDrinker" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                    <asp:ListItem Value="No">No</asp:ListItem>
                                    <asp:ListItem Value="Sometimes">Sometimes</asp:ListItem>
                                </asp:DropDownList>

                                <p>
                                    <strong>Commitment Type:</strong>
                                    <asp:DropDownList ID="ddlCommitmentType" runat="server" CssClass="form-select">
                                        <asp:ListItem Value="Figuring Out Dating Goals">Figuring Out Dating Goals</asp:ListItem>
                                        <asp:ListItem Value="Short-term relationship">Short-term relationship</asp:ListItem>
                                        <asp:ListItem Value="long-term-relationship">Long-term-relationship</asp:ListItem>
                                        <asp:ListItem Value="Short-Term, open to long">Short-term, open to long</asp:ListItem>
                                        <asp:ListItem Value="Long-term, open to short">Long-term, open to short</asp:ListItem>
                                    </asp:DropDownList>
                                </p>
                                <p>
                                    <strong>Religious:</strong>
                                    <asp:TextBox ID="txtReligious" runat="server"></asp:TextBox>
                                </p>
                                <p>
                                    <strong>Race/Ethnicity:</strong>
                                    <asp:TextBox ID="txtEthnicity" runat="server"></asp:TextBox>
                                </p>
                                <p>
                                    <strong>Favorite Movie:</strong>
                                    <asp:TextBox ID="txtFavMovie" runat="server"></asp:TextBox>
                                </p>
                                <p>
                                    <strong>Favorite Band:</strong>
                                    <asp:TextBox ID="txtFavBand" runat="server"></asp:TextBox>
                                </p>
                                <br />
                                <p style="text-decoration: underline">
                                    <strong>Contact Info:</strong>
                                </p>
                                <p>
                                    <strong>Phone Number:</strong>
                                    <asp:TextBox ID="txtNumber" runat="server"></asp:TextBox>
                                </p>
                                <p>
                                    <strong>Email:</strong>
                                    <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                                </p>
                        </div>

                        <br />
                        <asp:Button ID="btnDeactivateAcct" runat="server" Text="Deactivate Account" CssClass="btn btn-primary btn-sm" OnClick="btnDeactivate_Click" BackColor="#993333" ForeColor="Black" />
                        <br />
                        Deactivating account will make your profile private. You will be able to change this at any time. 

                            <div>
                            </div>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js"></script>
    </form>
</body>
</html>

