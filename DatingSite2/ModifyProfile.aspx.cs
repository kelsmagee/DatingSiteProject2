using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DatingSite2
{
    public partial class ModifyProfile : System.Web.UI.Page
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
                LoadStats();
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
                lblOccupation.Text = row["Occupation"].ToString();
                lblGender.Text = row["Gender"].ToString();
                lblCity.Text = row["City"].ToString();
                lblDislikes.Text = row["Dislikes"].ToString();
                lblCommitmentType.Text = row["CommitmentType"].ToString();
                lblAge.Text = row["BirthDate"].ToString();
                lblSmoker.Text = row["Smoker"].ToString();
                lblDrink.Text = row["Drinker"].ToString();
                lblReligious.Text = row["Religious"].ToString();
                lblInterests.Text = row["Interests"].ToString();
                lblEthnicity.Text = row["Ethnicity"].ToString();
                lblTitle.Text = row["ProfileTitle"].ToString();
                lblDescription.Text = row["ProfileDescription"].ToString();
                Image1.ImageUrl = row["ProfilePicURL"].ToString();
                lblTitle.Text = row["ProfileTitle"].ToString();
                lblFavMovie.Text = row["FavoriteMovie"].ToString();
                lblFavBand.Text = row["FavoriteBand"].ToString();
                lblEmail.Text = row["Email"].ToString();
                lblNumber.Text = row["Phonenumber"].ToString();

                // convert height inches - ft in format
                if (row["Height"] != DBNull.Value)
                {
                    int inches = Convert.ToInt32(row["Height"]);
                    int feet = inches / 12;
                    int remaining = inches % 12;
                    lblheight.Text = feet + "'" + remaining + "\"";
                }
                else
                {
                    lblheight.Text = "Not specified";
                }

                // get age
                if (row["BirthDate"] != DBNull.Value)
                {
                    DateTime dob = Convert.ToDateTime(row["BirthDate"]);
                    int age = DateTime.Now.Year - dob.Year;
                    if (dob.Date > DateTime.Now.AddYears(-age)) age--;
                    lblAge.Text = age.ToString();
                }
            }


        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {

            Response.Redirect("EditProfile.aspx");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int profileID = Convert.ToInt32(Session["ProfileID"]);

            Profiles profile = new Profiles();
            profile.ProfileID = profileID;
            //profile.ProfileTitle = txtTitle.Text.Trim();

            DataSet ds = profile.GetProfile(profileID);
            DataRow row = ds.Tables[0].Rows[0];
            profile.ProfileTitle = row["ProfileTitle"].ToString();
            profile.Phonenumber = row["Phonenumber"].ToString();
            profile.Gender = row["Gender"].ToString();
            profile.CommitmentType = row["CommitmentType"].ToString();
            profile.ProfileDescription = row["ProfileDescription"].ToString();
            profile.ProfilePicURL = row["ProfilePicURL"].ToString();
            profile.Interests = row["Interests"].ToString();
            profile.Dislikes = row["Dislikes"].ToString();
            profile.Occupation = row["Occupation"].ToString();
            profile.FavoriteMovie = row["FavoriteMovie"].ToString();
            profile.FavoriteBand = row["FavoriteBand"].ToString();
            profile.Smoker = row["Smoker"].ToString();
            profile.Drinker = row["Drinker"].ToString();
            profile.Ethnicity = row["Ethnicity"].ToString();
            profile.Religious = row["Religious"].ToString();
            profile.Phonenumber = row["Phonenumber"].ToString();
            profile.Email = row["Email"].ToString();

            profile.Height = row["Height"] != DBNull.Value
                                         ? (int?)Convert.ToInt32(row["Height"]) : null;

            try
            {
                profile.UpdateProfile();

                // hide 
                LoadProfile();
                //btnSave.Visible = false;
                //btnEdit.Visible = true;
                Response.Redirect("ModifyProfile.asox");
            }
            catch (Exception ex)
            {
                lblName.Text = "Error: " + ex.Message;
            }
        }
        private void LoadStats()
        {
            int profileID = Convert.ToInt32(Session["ProfileID"]);
            Profiles profile = new Profiles();
            DataSet ds = profile.GetProfile(profileID);

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];
                lblStats.Text = "Total Likes: <strong>" + row["TotalLikes"] +
                                "</strong> &nbsp;|&nbsp; Total Views: <strong>" +
                                row["TotalViews"] + "</strong>";
            }
        }
    }
}