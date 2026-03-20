<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DaterProfile.aspx.cs" Inherits="DatingSiteProject.DaterProfile" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Profile</title>

    <!-- Bootstrap 5.3.8 CDN -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">

    <style>
        body {
            background-color: #e9d7bc;
        }
    </style>
</head>
<body>

    <form id="form1" runat="server">

        <div class="container py-5">

            <div class="card shadow-lg mx-auto" style="max-width: 700px;">

                <div class="card-header text-center bg-light">
                    <h4 class="fw-bold mb-2">
                        <br />
                        <asp:Label ID="lblName" runat="server" Text='"Name"'></asp:Label>
                    </h4>
                    <asp:Button ID="btnLike" runat="server" Text="Like Profile" CssClass="btn btn-primary btn-sm" OnClick="Button1_Click" />
                    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-secondary btn-sm" OnClick="btnBack_Click" />
                    <br />
                    <br />
                </div>

                <!-- body -->
                <div class="card-body text-center">

                    <!-- pifile pic -->
                    <asp:Image ID="Image1" runat="server" CssClass="img-fluid rounded mb-3 w-25" />

                    <!-- likes + views -->
                    <p class="mb-1">
                        <p>
                            Total Likes:
                    <asp:Label ID="lblLikes" runat="server" Text="Total Likes: "></asp:Label>
                        </p>
                        <p>
                            <p>
                                Total Views:
                    <asp:Label ID="lblViews" runat="server" Text="Total Views: "></asp:Label>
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

                            </div>
                </div>
            </div>

        </div>

    </form>

</body>
</html>