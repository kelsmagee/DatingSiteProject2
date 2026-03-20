using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DatingSite2
{
    public partial class ViewProfile : System.Web.UI.Page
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
                
            }
        }

        private void LoadProfile()
        {
            if (string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                Response.Redirect("DatingSite.aspx"); // redirect to home
                return;
            }

            //int profileID = Convert.ToInt32(Session["ProfileID"]);
            int profileID = Convert.ToInt32(Request.QueryString["id"]);
            ViewState["ViewedProfileID"] = profileID;

            Profiles profile = new Profiles();
            DataSet ds = profile.GetProfile(profileID);

            profile.IncrementViews(profileID); // add view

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
                    lblheight.Text = "";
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

        protected void btnLike_Click(object sender, EventArgs e)
        {
            int likerID = Convert.ToInt32(Session["ProfileID"]);
            int likedID = Convert.ToInt32(ViewState["ViewedProfileID"]);

            try
            {
                Likes likes = new Likes();
                int isMutual = likes.AddLike(likerID, likedID);

                if (isMutual == 1)
                {
                    Matches matches = new Matches();
                    matches.AddMatch(likerID, likedID);
                    lblMessage.Text = "It's a match!";
                    lblMessage.ForeColor = System.Drawing.Color.HotPink;
                }
                else
                {
                    lblMessage.Text = "Liked!";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }

                btnLike.Enabled = false;  // only let user like once
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

       

    }
}