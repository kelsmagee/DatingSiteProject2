using DatingSiteProject;
using System;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DatingSiteProject
{
    public partial class DaterProfile : System.Web.UI.Page
    {
        DBConnect objDB = new DBConnect();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    int profileId = Convert.ToInt32(Request.QueryString["id"]);
                    AddView(profileId);
                    LoadProfile(profileId);
                }
                else
                {
                    Response.Redirect("DatingSite.aspx");
                }
            }
        }

        private void LoadProfile(int profileId)
        {

            string strSQL = "SELECT ProfileID, Name, BirthDate, Gender, City, State, ProfileTitle, ProfileDescription, ProfilePicURL, CommitmentType, " +
                 "Interests, TotalViews, TotalLikes, Height, Ethnicity, Religious, Occupation, Smoker, Drinker, Dislikes " +
                 "FROM Profiles WHERE ProfileID = " + profileId;

            DataSet ds = objDB.GetDataSet(strSQL);
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];

                //// add view
                //string updateViews = $"UPDATE Profiles SET TotalViews = TotalViews + 1 WHERE ProfileID = "  + profileId;
                //objDB.DoUpdate(updateViews);

                // fill labels
                lblName.Text = row["Name"].ToString();
                lblDescription.Text = row["ProfileDescription"].ToString();
                lblLikes.Text = row["TotalLikes"].ToString();
                lblViews.Text = row["TotalViews"].ToString();
                lblTitle.Text = row["ProfileTitle"].ToString();
                lblCity.Text = $"{row["City"]}, {row["State"]}";
                lblSmoker.Text = row["Smoker"].ToString();
                lblDrink.Text = row["Drinker"].ToString();
                Image1.ImageUrl = row["ProfilePicURL"].ToString();
                lblInterests.Text = row["Interests"].ToString();
                lblCommitmentType.Text = row["CommitmentType"].ToString();
                lblGender.Text = row["Gender"].ToString();
                lblEthnicity.Text = row["Ethnicity"].ToString();
                lblReligious.Text = row["Religious"].ToString();
                lblOccupation.Text = row["Occupation"].ToString();
                lblDislikes.Text = row["Dislikes"].ToString();

                // get age from DOB
                DateTime birthDate = Convert.ToDateTime(row["BirthDate"]);
                int age = DateTime.Now.Year - birthDate.Year;
                if (birthDate.Date > DateTime.Now.AddYears(-age)) age--;
                lblAge.Text = age.ToString();

                // convert height inches -> ft
                if (row["Height"] != DBNull.Value)
                {
                    int inches = Convert.ToInt32(row["Height"]);
                    int feet = inches / 12;
                    int exInches = inches % 12;
                    lblheight.Text = $"{feet}'{exInches}\"";
                }
                else
                {
                    lblheight.Text = "N/A";
                }
            }
        }
        // add view
        private void AddView(int profileId)
        {
            string updateViews = "UPDATE Profiles SET TotalViews = TotalViews + 1 WHERE ProfileID = " + profileId;
            objDB.DoUpdate(updateViews);
        }

        // like button
        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
            {
                int profileId = Convert.ToInt32(Request.QueryString["id"]);
                int currentUserID = 1;

                // check if already liked, only allow once
                string checkSQL = "SELECT COUNT(*) FROM Likes WHERE LikerProfileID = " + currentUserID +
                                 " AND LikedProfileID = " + profileId;
                DataSet checkDs = objDB.GetDataSet(checkSQL);
                int alreadyLiked = Convert.ToInt32(checkDs.Tables[0].Rows[0][0]);

                if (alreadyLiked == 0)
                {
                    // add to Likes table
                    string insertLike = "INSERT INTO Likes (LikerProfileID, LikedProfileID) VALUES (" +
                                       currentUserID + ", " + profileId + ")";
                    objDB.DoUpdate(insertLike);

                    // add like
                    string updateLikes = "UPDATE Profiles SET TotalLikes = TotalLikes + 1 WHERE ProfileID = " + profileId;
                    objDB.DoUpdate(updateLikes);

                    // load profile
                    LoadProfile(profileId);
                }
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("DatingSite.aspx");
        }
    }
}