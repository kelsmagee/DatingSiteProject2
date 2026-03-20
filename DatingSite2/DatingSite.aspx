<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DatingSite.aspx.cs" Inherits="DatingSite2.DatingSite" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title>Dating Site</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">

    <style>
        .site-title {
            color: #9E99BF;
            font-weight: bold;
        }

        .btn-purple {
            background-color: #9E99BF;
            color: white;
            border: none;
        }

            .btn-purple:hover {
                background-color: #8882b0;
                color: white;
            }
    </style>
</head>

<body>

    <form id="form1" runat="server">
        <!--  nav -->
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark">
            <div class="container-fluid">
                <a class="navbar-brand" href="DatingSite.aspx" style="color: #9E99BF;">Dating Site</a>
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
                            <a class="nav-link" href="ModifyProfile.aspx">Profile</a>
                        </li>
                    </ul>
                </div>
            </div>
        </nav>
        <div class="container mt-4">


            <h2 class="text-center site-title mb-4">Search to find your match
            </h2>

            <!-- filters -->

            <div class="card shadow-sm mb-4">
                <div class="card-body">

                    <div class="row g-3">

                        <div class="col-md-3">
                            <label class="form-label">Interests</label>
                            <asp:TextBox ID="txtInterests" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-md-2">
                            <label class="form-label">Gender</label>
                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Any</asp:ListItem>
                                <asp:ListItem Value="Female">Female</asp:ListItem>
                                <asp:ListItem Value="Male">Male</asp:ListItem>
                                <asp:ListItem Value="Other">Other</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-2">
                            <label class="form-label">Commitment</label>
                            <asp:DropDownList ID="ddlCommitmentType" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Any</asp:ListItem>
                                <asp:ListItem Value="Figuring Out Dating Goals">Figuring Out Dating Goals</asp:ListItem>
                                <asp:ListItem Value="Short-term relationship">Short-term relationship</asp:ListItem>
                                <asp:ListItem Value="long-term-relationship">Long-term-relationship</asp:ListItem>
                                <asp:ListItem Value="Short-Term, open to long">Short-term, open to long</asp:ListItem>
                                <asp:ListItem Value="Long-term, open to short">Long-term, open to short</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-2">
                            <label class="form-label">Min Age</label>
                            <asp:TextBox ID="txtMinAge" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-md-2">
                            <label class="form-label">Max Age</label>
                            <asp:TextBox ID="txtMaxAge" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-md-1 d-grid">
                            <label class="form-label invisible">Search</label>
                            <asp:Button
                                ID="btnSearch"
                                runat="server"
                                Text="Search"
                                CssClass="btn btn-purple"
                                OnClick="btnSearch_Click" />
                        </div>
                    </div>

                    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger mt-2"></asp:Label>

                </div>
            </div>

            <!-- show results - dynamically  -->

            <div class="row" id="resultsGrid">

                <asp:PlaceHolder ID="phSearchResults" runat="server" />

            </div>

        </div>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js"></script>
    </form>
</body>
</html>
