<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ModifyProfile.aspx.cs" Inherits="DatingSite2.ModifyProfile" %>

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
                    <asp:Button ID="btnEdit" runat="server" Text="Edit Profile" CssClass="btn btn-primary btn-sm" OnClick="btnEdit_Click" />
                    <br />
                    <br />
                </div>

                <!-- body -->
                <div class="card-body text-center">

                    <!-- pifile pic -->
                    <asp:Image ID="Image1" runat="server" CssClass="img-fluid rounded mb-3 w-25" />

                    <!-- likes + views -->
                    <p class="mb-1">
                        <%--          <p>
                            <asp:Label ID="lblLikes" runat="server" Text="Total Likes: "></asp:Label>
                        </p>
                        <p>
                            <p>
                                <asp:Label ID="lblViews" runat="server" Text="Total Views: "></asp:Label>
                            </p>--%>
                        <p>
                            <asp:Label ID="lblStats" runat="server" Test=""></asp:Label>
                        </p>

                        <!-- profile info -->
                        <div class="text-start">

                            <p>
                                <strong>Title:</strong>
                                <asp:Label ID="lblTitle" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Description:</strong>
                                <asp:Label ID="lblDescription" runat="server" Text=""></asp:Label>
                            </p>

                            <p>
                                <strong>Age:</strong>
                                <asp:Label ID="lblAge" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Gender:</strong>
                                <asp:Label ID="lblGender" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Location:</strong>
                                <asp:Label ID="lblCity" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Occupation:</strong>
                                <asp:Label ID="lblOccupation" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Height:</strong>
                                <asp:Label ID="lblheight" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Interests:</strong>
                                <asp:Label ID="lblInterests" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Dislikes:</strong>
                                <asp:Label ID="lblDislikes" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Smokes:</strong>
                                <asp:Label ID="lblSmoker" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Drinks:</strong>
                                <asp:Label ID="lblDrink" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Commitment Type:</strong>
                                <asp:Label ID="lblCommitmentType" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Religious:</strong>
                                <asp:Label ID="lblReligious" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Race/Ethnicity:</strong>
                                <asp:Label ID="lblEthnicity" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Favorite Movie:</strong>
                                <asp:Label ID="lblFavMovie" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Favorite Band:</strong>
                                <asp:Label ID="lblFavBand" runat="server" Text=""></asp:Label>
                            </p>
                            <br />
                            <p style="text-decoration: underline">
                                <strong>Contact Info:</strong>
                            </p>
                            <p>
                                <strong>Phone Number:</strong>
                                <asp:Label ID="lblNumber" runat="server" Text=""></asp:Label>
                            </p>
                            <p>
                                <strong>Email:</strong>
                                <asp:Label ID="lblEmail" runat="server" Text=""></asp:Label>
                            </p>
                        </div>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js"></script>
    </form>
</body>
</html>

