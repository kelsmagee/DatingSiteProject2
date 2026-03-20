using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DatingSite2
{
    public partial class Login : System.Web.UI.Page
    {
        DBConnect objDB = new DBConnect();

        protected void Page_Load(object sender, EventArgs e)
        {
            //if (Session["ProfileID"] != null)
            //{
            //    Response.Redirect("DatingSite.aspx");
            //}
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblMessage.Text = "Enter username and password";
                return;
            }

            Profiles profile = new Profiles();
            DataSet ds = profile.GetProfileByUsername(txtUserName.Text.Trim());

            // make sure valid user
            if (ds.Tables[0].Rows.Count == 0)
            {
                lblMessage.Text = "invalid username or password";
                txtPassword.Text = "";
                return;
            }
            
            DataRow row = ds.Tables[0].Rows[0];

            // check correct password
            if (row["Password"].ToString() != txtPassword.Text.Trim())
            {
                lblMessage.Text = "invalid username or password";
                txtPassword.Text = "";
                return;
            }

            Session["ProfileID"] = row["ProfileID"].ToString();
            Session["Username"] = row["Username"].ToString();
            Session["Name"] = row["Name"].ToString();

            Response.Redirect("DatingSite.aspx");
        }
    }
}