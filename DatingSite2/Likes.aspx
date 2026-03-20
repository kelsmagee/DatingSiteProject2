<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Likes.aspx.cs" Inherits="DatingSite2.Likes1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Likes & Matches</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body>
    <form id="form1" runat="server">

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
                            <a class="nav-link active" href="Likes.aspx">Likes</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" href="ModifyProfile.aspx">Profile</a>
                        </li>
                    </ul>
                </div>
            </div>
        </nav>
        <div class="container mt-4">

            <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3 fw-semibold" />

            <!-- profile stats -->
            <div class="card shadow-sm mb-4">
                <div class="card-body text-center">
                    <h5 class="mb-1">Profile Stats</h5>
                    <asp:Label ID="lblStats" runat="server" />
                </div>
            </div>

            <!-- likers -->
            <div class="section-header">Who Liked You</div>
            <div class="section-body">
                <asp:GridView ID="dgvLikes" runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="LikeID"
                    CssClass="table table-hover mb-0"
                    OnRowCommand="dgvLikes_RowCommand"
                    EmptyDataText="No likes yet"
                    GridLines="None">
                    <HeaderStyle BackColor="#9E99BF" ForeColor="White" Font-Bold="True" />
                    <RowStyle BackColor="#f5f3ff" ForeColor="#333" />
                    <AlternatingRowStyle BackColor="#ebe8ff" />
                    <Columns>
                        <asp:TemplateField HeaderText="Photo">
                            <ItemTemplate>
                                <img src='<%# Eval("ProfilePicURL") %>'
                                    style='width: 45px; height: 45px; border-radius: 50%; object-fit: cover; border: 2px solid #9E99BF;'
                                    onerror="this.src='https://via.placeholder.com/45'" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Name" HeaderText="Name" />
                        <asp:BoundField DataField="City" HeaderText="City" />
                        <asp:BoundField DataField="State" HeaderText="State" />
                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:Button runat="server" Text="View"
                                    CssClass="btn btn-sm btn-purple"
                                    CommandName="ViewProfile"
                                    CommandArgument='<%# Eval("LikerProfileID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:Button runat="server" Text="Remove"
                                    CssClass="btn btn-sm btn-outline-danger"
                                    CommandName="RemoveLike"
                                    CommandArgument='<%# Eval("LikeID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>


            <!-- matches -->
            <div class="section-header">
                Matches
           
                <asp:Label ID="lblNewMatch" runat="server" Visible="false"
                    CssClass="badge bg-danger ms-2">NEW</asp:Label>
            </div>
            <div class="section-body">
                <asp:Label ID="lblNoMatches" runat="server"
                    Text="No matches yet." CssClass="text-muted" Visible="false" />
                <asp:PlaceHolder ID="phMatches" runat="server" />
            </div>

        </div>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js"></script>
    </form>
</body>
</html>
