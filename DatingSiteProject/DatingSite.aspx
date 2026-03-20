<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DatingSite.aspx.cs" Inherits="DatingSiteProject.DatingSite" %>

<!DOCTYPE html>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dating Site</title>

    <style>
        body {
            margin: 0;
            padding: 0;
            background-color: #e9d7bc;
            font-family: Segoe UI, Arial, sans-serif;
        }

        .page-container {
            width: 90%;
            max-width: 1100px;
            margin: 30px auto;
        }

        .card {
            background-color: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.1);
            margin-bottom: 25px;
        }

        .title-box {
            text-align: center;
            padding: 15px;
            border: 3px double #A55129;
            border-radius: 6px;
            margin-bottom: 20px;
        }

        .filters label {
            font-weight: 600;
            margin-right: 5px;
        }

        .filters input,
        .filters select {
            padding: 6px;
            margin-right: 15px;
            margin-bottom: 10px;
            border-radius: 4px;
            border: 1px solid #ccc;
        }

        .btn-primary {
            background-color: #A55129;
            color: white;
            padding: 7px 15px;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }

            .btn-primary:hover {
                background-color: #7e3e1f;
            }

        .btn-action {
            background-color: #A55129;
            color: white;
            padding: 5px 10px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
        }

            .btn-action:hover {
                background-color: #7e3e1f;
            }

        .grid-wrapper {
            width: 100%;
            overflow-x: auto;
        }

        .responsive-grid {
            width: 100%;
        }

            .responsive-grid th,
            .responsive-grid td {
                padding: 10px;
                text-align: center;
            }

        .profile-img {
            width: 90px;
            height: 90px;
            object-fit: cover;
            border-radius: 6px;
        }

        .section-title {
            font-size: 20px;
            font-weight: bold;
            margin-bottom: 10px;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="page-container">

            <!-- title + filters -->
            <div class="card">
                <div class="title-box">
                    <asp:Label ID="lblTitle" runat="server"
                        Text="Match"
                        Font-Size="XX-Large"
                        ForeColor="#A55129"
                        Font-Bold="true" />
                </div>

                <div class="filters">
                    <asp:Label ID="lblInterestSearch" runat="server" Text="Interests:" />
                    <asp:TextBox ID="txtInterests" runat="server" Width="170px" />

                    <asp:Label ID="lblGender" runat="server" Text="Gender:" />
                    <asp:DropDownList ID="ddlGender" runat="server">
                        <asp:ListItem Value="">All</asp:ListItem>
                        <asp:ListItem Value="Female">Female</asp:ListItem>
                        <asp:ListItem Value="Male">Male</asp:ListItem>
                        <asp:ListItem Value="Other">Other</asp:ListItem>
                    </asp:DropDownList>

                    <asp:Label ID="lblCommitment" runat="server" Text="Commitment:" />
                    <asp:DropDownList ID="ddlCommitmentType" runat="server">
                        <asp:ListItem Value="">All</asp:ListItem>
                        <asp:ListItem Value="Casual-dating">Casual-dating</asp:ListItem>
                        <asp:ListItem Value="long-term-relationship">Long-term-relationship</asp:ListItem>
                        <asp:ListItem Value="Marriage">Marriage</asp:ListItem>
                        <asp:ListItem Value="Monogomy">Monogamy</asp:ListItem>
                        <asp:ListItem Value="Open">Open</asp:ListItem>
                    </asp:DropDownList>

                    <br />

                    <asp:Label runat="server" Text="Min Age:" />
                    <asp:TextBox ID="txtMinAge" runat="server" Width="80px" />

                    <asp:Label runat="server" Text="Max Age:" />
                    <asp:TextBox ID="txtMaxAge" runat="server" Width="80px" />

                    <asp:Button ID="btnSearch" runat="server"
                        Text="Search"
                        CssClass="btn-primary"
                        OnClick="btnSearch_Click" />

                    <asp:Label ID="lblMessage" runat="server" />
                </div>
            </div>

            <!-- search results -->
            <div class="card">
                <div class="section-title">Search Results</div>

                <div class="grid-wrapper">
                    <asp:GridView ID="dgvUsers" runat="server"
                        AutoGenerateColumns="False"
                        DataKeyNames="ProfileID"
                        CssClass="responsive-grid"
                        OnRowCommand="dgvUsers_RowCommand">

                        <Columns>

                            <asp:ButtonField ButtonType="Button"
                                Text="Like"
                                CommandName="LikeDater" />

                            <asp:TemplateField HeaderText="View">
                                <ItemTemplate>
                                    <asp:Button ID="btnViewProfile"
                                        runat="server"
                                        Text="View Profile"
                                        CommandName="ViewProfile"
                                        CommandArgument='<%# Container.DataItemIndex %>'
                                        CssClass="btn-action"></asp:Button>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="Name" HeaderText="Name" />

                            <asp:TemplateField HeaderText="Age">
                                <ItemTemplate>
                                    <%# DaterAge(Eval("BirthDate")) %>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Photo">
                                <ItemTemplate>
                                    <asp:Image ID="imgProfile"
                                        runat="server"
                                        ImageUrl='<%# Eval("ProfilePicURL") %>'
                                        CssClass="profile-img"></asp:Image>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="ProfileTitle" HeaderText="Title" />

                        </Columns>

                        <HeaderStyle BackColor="#A55129"
                            ForeColor="White"
                            Font-Bold="True" />

                        <RowStyle BackColor="#FFF7E7"
                            ForeColor="#8C4510" />

                    </asp:GridView>
                </div>
            </div>

            <!-- likes -->
            <div class="card">
                <div class="section-title">Liked Profiles</div>

                <div class="grid-wrapper">
                    <asp:GridView ID="dgvLikedProfiles" runat="server"
                        AutoGenerateColumns="False"
                        DataKeyNames="ProfileID"
                        CssClass="responsive-grid"
                        OnRowCommand="dgvLikedProfiles_RowCommand">

                        <Columns>

                            <asp:BoundField DataField="Name" HeaderText="Name" />

                            <asp:TemplateField HeaderText="Age">
                                <ItemTemplate>
                                    <%# DaterAge(Eval("BirthDate")) %>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Photo">
                                <ItemTemplate>
                                    <asp:Image ID="imgProfile"
                                        runat="server"
                                        ImageUrl='<%# Eval("ProfilePicURL") %>'
                                        CssClass="profile-img" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="ProfileTitle" HeaderText="Title" />

                        </Columns>

                        <HeaderStyle BackColor="#A55129"
                            ForeColor="White"
                            Font-Bold="True" />

                        <RowStyle BackColor="#FFF7E7"
                            ForeColor="#8C4510" />
                    </asp:GridView>
                </div>
            </div>

        </div>
    </form>
</body>
</html>
