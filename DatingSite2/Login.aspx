<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="DatingSite2.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <meta name="viewport" content="width=device-width, initial-scale=1">

    <title>Login</title>

    <link href="main.css" type="text/css" rel="stylesheet">

    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
</head>

<body>

    <form id="form1" runat="server">

        <!-- nav bar -->
        <nav class="navbar navbar-dark bg-dark">
            <div class="container-fluid">
                <span class="navbar-brand mb-0 h1">Match</span>
            </div>
        </nav>

        <div id="content">

            <div class="container">

                <div class="row justify-content-center">

                    <div class="col-md-5">

                        <div class="card shadow p-4">

                            <h3 class="login-title text-center mb-4">Login</h3>

                            <div class="mb-3">
                                <asp:Label ID="lblUserName"
                                    runat="server"
                                    Text="Username"
                                    CssClass="form-label">
                                </asp:Label>

                                <asp:TextBox ID="txtUserName"
                                    runat="server"
                                    CssClass="form-control">
                                </asp:TextBox>
                            </div>

                            <div class="mb-3">

                                <asp:Label ID="lblPassword"
                                    runat="server"
                                    Text="Password"
                                    CssClass="form-label">
                                </asp:Label>

                                <asp:TextBox ID="txtPassword"
                                    runat="server"
                                    TextMode="Password"
                                    CssClass="form-control">
                                </asp:TextBox>

                            </div>

                            <div class="text-center">
                                <asp:Label ID="lblMessage"
                                    runat="server"
                                    ForeColor="#CC0000">
                                </asp:Label>
                            </div>



                            <div class="d-grid">
                                <asp:Button ID="btnLogin" runat="server"
                                    Text="Login"
                                    CssClass="btn btn-primary"
                                    OnClick="btnLogin_Click" />
                            </div>

                            <div class="text-center mt-3">

                                <asp:HyperLink
                                    ID="HyperLink1"
                                    runat="server"
                                    NavigateUrl="~/Register.aspx"
                                    Text="Don't have an account? Sign up"
                                    CssClass="text-decoration-none">
                                </asp:HyperLink>

                            </div>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </form>

</body>
</html>
