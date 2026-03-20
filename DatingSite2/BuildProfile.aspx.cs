using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Web;
using System.Web.Profile;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DatingSite2
{
    public partial class BuildProfile : System.Web.UI.Page
    {
        DBConnect objDB = new DBConnect();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ProfileID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }

        }

        private void LoadProfile()
        {
            int profileID = Convert.ToInt32(Session["ProfileID"]);
            Profiles profile = new Profiles();
            DataSet ds = profile.GetProfile(profileID);

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];
                txtPhoneNumber.Text = row["PhoneNumber"].ToString();
                txtProfilePic.Text = row["ProfilePicURL"].ToString();
                txtOccupation.Text = row["Occupation"].ToString();
                txtDislikes.Text = row["Dislikes"].ToString();
                txtGender.Text = row["Gender"].ToString();
                txtReligious.Text = row["Religious"].ToString();
                txtEthnicity.Text = row["Ethnicity"].ToString();

                if (row["CommitmentType"] != DBNull.Value)
                    ddlCommitmentType.SelectedValue = row["CommitmentType"].ToString();
                if (row["Smoker"] != DBNull.Value)
                    ddlSmokes.SelectedValue = row["Smoker"].ToString();
                if (row["Drinker"] != DBNull.Value)
                    ddlDrinker.SelectedValue = row["Drinker"].ToString();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // make sure all filled out 
            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                lblMessage.Text = "Phone number required!";
                return;
            }

            int profileID = Convert.ToInt32(Session["ProfileID"]);

            Profiles profile = new Profiles();
            profile.ProfileID = profileID;
            profile.Phonenumber = txtPhoneNumber.Text.Trim();
            profile.Gender = txtGender.Text.Trim();
            profile.CommitmentType = ddlCommitmentType.SelectedValue;
            profile.ProfileTitle = txtProfTitle.Text.Trim();
            profile.ProfileDescription = txtProfDesc.Text.Trim();
            profile.ProfilePicURL = txtProfilePic.Text.Trim();
            profile.Interests = txtLikes.Text.Trim();
            profile.Dislikes = txtDislikes.Text.Trim();
            profile.Occupation = txtOccupation.Text.Trim();
            profile.FavoriteMovie = txtFavMovie.Text.Trim();
            profile.FavoriteBand = txtFavBand.Text.Trim();
            profile.Smoker = ddlSmokes.SelectedValue;
            profile.Drinker = ddlDrinker.SelectedValue;
            profile.Ethnicity = txtEthnicity.Text.Trim();
            profile.Religious = txtReligious.Text.Trim();


            //profile.MinAge = string.IsNullOrEmpty(txtMinAge.Text) ? (int?)null : Convert.ToInt32(txtMinAge.Text);
            //profile.MaxAge = string.IsNullOrEmpty(txtMaxAge.Text) ? (int?)null : Convert.ToInt32(txtMaxAge.Text);
            int height;
            if (int.TryParse(txtHeight.Text, out height))
                profile.Height = height;
            else
                profile.Height = null;

            //int result = profile.UpdateProfile();

            //if (result != -1)
            //{
            //    lblMessage.Text = "Profile saved successfully!";
            //    lblMessage.ForeColor = Color.Green;
            //}
            //else
            //{
            //    lblMessage.Text = "Error saving profile.";
            //    lblMessage.ForeColor = Color.Red;
            //}
            try
            {
                int result = profile.UpdateProfile();
                //lblMessage.Text = "Profile saved successfully!";
                //lblMessage.ForeColor = Color.Green;
                Response.Redirect("DatingSite.aspx");                
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;  // show error in red
                lblMessage.ForeColor = Color.Red;
            }
        }
              
    }
}