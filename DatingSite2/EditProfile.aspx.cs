using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DatingSite2
{
    public partial class EditProfile : System.Web.UI.Page
    {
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
                //btnSave.Visible = false;
                //btn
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

                lblName.Text = row["Name"].ToString();
                txtOccupation.Text = row["Occupation"].ToString();
                txtGender.Text = row["Gender"].ToString();
                txtLocation.Text = row["City"].ToString();
                txtDislikes.Text = row["Dislikes"].ToString();
                ddlCommitmentType.Text = row["CommitmentType"].ToString();
                txtAge.Text = row["BirthDate"].ToString();
                ddlSmoker.Text = row["Smoker"].ToString();
                ddlDrinker.Text = row["Drinker"].ToString();
                txtReligious.Text = row["Religious"].ToString();
                txtInterests.Text = row["Interests"].ToString();
                txtEthnicity.Text = row["Ethnicity"].ToString();
                txtTitle.Text = row["ProfileTitle"].ToString();
                txtDescription.Text = row["ProfileDescription"].ToString();
                Image1.ImageUrl = row["ProfilePicURL"].ToString();
                txtFavBand.Text = row["FavoriteBand"].ToString();
                txtFavMovie.Text = row["FavoriteMovie"].ToString();
                txtEmail.Text = row["Email"].ToString();
                txtNumber.Text = row["Phonenumber"].ToString();

                // convert height inches - ft in format
                if (row["Height"] != DBNull.Value)
                {
                    int inches = Convert.ToInt32(row["Height"]);
                    int feet = inches / 12;
                    int remaining = inches % 12;
                    txtHeight.Text = feet + "'" + remaining + "\"";
                }
                else
                {
                    txtHeight.Text = "Not specified";
                }

                // get age
                if (row["BirthDate"] != DBNull.Value)
                {
                    DateTime dob = Convert.ToDateTime(row["BirthDate"]);
                    int age = DateTime.Now.Year - dob.Year;
                    if (dob.Date > DateTime.Now.AddYears(-age)) age--;
                    txtAge.Text = age.ToString();
                }
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            //btnSave.Visible = true;
            //btnEdit.Visible = false;
            // make lbls hidden, show txt boxes
            //lblTitle.Visible = false;

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int profileID = Convert.ToInt32(Session["ProfileID"]);

            Profiles exProfile = new Profiles();
            DataSet ds = exProfile.GetProfile(profileID);
            DataRow row = ds.Tables[0].Rows[0];
           
            Profiles profile = new Profiles();
            profile.ProfileID = profileID;
            
            profile.ProfileTitle = txtTitle.Text.Trim();
            profile.ProfileDescription = txtDescription.Text.Trim();
            profile.Phonenumber = txtNumber.Text.Trim();
            profile.Email = txtEmail.Text.Trim();
            //profile.ProfilePicURL = txtProf.Text.Trim();
            profile.Gender = txtGender.Text.Trim();
            profile.Interests = txtInterests.Text.Trim();
            profile.Dislikes = txtDislikes.Text.Trim();
            profile.Occupation = txtOccupation.Text.Trim();
            profile.Smoker = ddlSmoker.SelectedValue;
            profile.FavoriteBand = txtFavBand.Text.Trim();
            profile.FavoriteMovie = txtFavMovie.Text.Trim();
            profile.Drinker = ddlDrinker.SelectedValue;
            profile.Religious = txtReligious.Text.Trim();
            profile.Ethnicity = txtEthnicity.Text.Trim();
            //profile.Height = txtHeight.Text.Trim();
            profile.CommitmentType = ddlCommitmentType.SelectedValue;

            try
            {
                profile.UpdateProfile();

                // hide 
                LoadProfile();
                Response.Redirect("ModifyProfile.aspx");
            }
            catch (Exception ex)
            {
                lblName.Text = "Error: " + ex.Message;
            }
        }
        // hide account if user deactivates 
        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            int profileID = Convert.ToInt32(Session["ProfileID"]);
            Profiles profiles = new Profiles();
            DataSet ds = profiles.GetProfile(profileID);

            if (ds.Tables[0].Rows.Count > 0)
            {
                bool currentlyVisible = ds.Tables[0].Rows[0]["IsActive"] != DBNull.Value
                                        && Convert.ToBoolean(ds.Tables[0].Rows[0]["IsActive"]);

                profiles.SetVisibility(profileID, !currentlyVisible);

                if (currentlyVisible)
                {
                    //lblMessage.Text = "Your profile is now hidden from other members.";
                    //lblMessage.ForeColor = System.Drawing.Color.OrangeRed;
                    //btnDeactivate.Text = "Reactivate Profile";
                    //btnDeactivate.CssClass = "btn btn-success";
                }
                else
                {
                    //lblMessage.Text = "Your profile is now visible to other members.";
                    //lblMessage.ForeColor = System.Drawing.Color.Green;
                    //btnDeactivate.Text = "Deactivate Profile";
                    //btnDeactivate.CssClass = "btn btn-warning";
                }
            }
        }
        }
}