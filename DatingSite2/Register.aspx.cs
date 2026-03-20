using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DatingSite2
{
    public partial class Register : System.Web.UI.Page
    {
        DBConnect objDB = new DBConnect();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ProfileID"] != null)
            {
                Response.Redirect("DatingSite.aspx");
            }
        }
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // make sure all fields filled out
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPw.Text))
            {
                lblMessage.Text = "Please fill in all fields.";
                return;
            }
            // make sure passwords match
            if (txtPassword.Text != txtConfirmPw.Text)
            {
                lblMessage.Text = "Passwords do not match.";
                return;
            }
            // make sure user 18+
            DateTime birthdate;
            if (!DateTime.TryParse(txtDOB.Text, out birthdate))
            {
                return;
            }
            int age = DateTime.Today.Year - birthdate.Year;

            if (birthdate > DateTime.Today.AddYears(-age))
            {
                age--;
            }
            // if younger than 18, cant sign up
            if (age < 18)
            {
                lblMessage.Text = "You must be at least 18 years old to register.";
                return;
            }

            Profiles profile = new Profiles();
            profile.Name = txtName.Text.Trim();
            profile.Email = txtEmail.Text.Trim();
            profile.Username = txtUserName.Text.Trim();
            profile.Password = txtPassword.Text.Trim();
            profile.City = txtCity.Text.Trim(); ;
            profile.State = ddlState.SelectedValue.Trim();
            profile.BirthDate = birthdate;


            int newID = profile.InsertProfile();
                if (newID > 0)
                {
                    Session["ProfileID"] = newID;
                    Session["Username"] = txtUserName.Text.Trim();
                    Session["Name"] = txtName.Text.Trim();
                
                    // open BuildProfile
                    Response.Redirect("BuildProfile.aspx");
                }
                else
                {
                    lblMessage.Text = "Error creating account.";
                }

        }
    }
}