using DatingSiteProject;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DatingSiteProject
{
    public partial class DatingSite : System.Web.UI.Page
    {
        DBConnect objDB = new DBConnect();
        string strSQL;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //LoadUsers();
                LoadLikedProfiles();
            }
        }

        private void LoadUsers()
        {
            strSQL = "SELECT ProfileID, Name, BirthDate, Gender, City, State, ProfileTitle, ProfilePicURL, CommitmentType, " +
              "Interests, TotalViews, TotalLikes, Height, Ethnicity, Religious, Occupation, Smoker, Drinker, Dislikes " +
              "FROM Profiles ORDER BY ProfileID";

            DataSet ds = objDB.GetDataSet(strSQL);

            dgvUsers.DataSource = ds;
            dgvUsers.DataBind();
        }

        private void LoadLikedProfiles()
        {
            int currentUser = 1;

            string strSQL = @"SELECT P.ProfileID, P.Name, P.BirthDate, 
                                    P.Gender, P.City, P.State, P.ProfileTitle, P.ProfilePicURL, 
                                    P.CommitmentType, P.Interests
                             FROM Likes L
                             INNER JOIN Profiles P ON L.LikedProfileID = P.ProfileID
                             WHERE L.LikerProfileID = " + currentUser + @"
                             ORDER BY P.Name";

            DataSet ds = objDB.GetDataSet(strSQL);
            dgvLikedProfiles.DataSource = ds;
            dgvLikedProfiles.DataBind();
            
        }

        // calculate age from DOB
        protected int DaterAge(object birthDateObj)
        {
            // if null
            if (birthDateObj == null || birthDateObj == DBNull.Value)
                return 0;

            DateTime birthDate = Convert.ToDateTime(birthDateObj);
            int age = DateTime.Now.Year - birthDate.Year;

            // if bday hasnt happened yet
            if (birthDate.Date > DateTime.Now.AddYears(-age))
                age--;
            return age;
        }

        //height format
        protected string DaterHeight(object heightObj)
        {
            int inches = Convert.ToInt32(heightObj);
            int feet = inches / 12;
            int exInches = inches % 12;

            return $"{feet}'{exInches}\"";
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DBConnect objDB = new DBConnect();
                string query = @"SELECT ProfileID, Name, BirthDate, Gender, City, State, 
                                       ProfileTitle, ProfilePicURL, CommitmentType, 
                                       Interests, TotalViews, TotalLikes, Height,
                                       Ethnicity, Religious, Occupation, Smoker, Drinker, Dislikes
                                FROM Profiles 
                                WHERE 1=1";

                List<string> filters = new List<string>();

                // filter comittment type
                if (ddlCommitmentType.SelectedValue != "")
                {
                    filters.Add($"CommitmentType = '{ddlCommitmentType.SelectedValue}'");
                }
                // filter intersts
                if (!string.IsNullOrEmpty(txtInterests.Text.Trim()))
                {
                    filters.Add($"Interests LIKE '%{txtInterests.Text.Trim()}%'");
                }

                // filter by age
                if (!string.IsNullOrEmpty(txtMinAge.Text.Trim()))
                {
                    int minAge = Convert.ToInt32(txtMinAge.Text.Trim());
                    filters.Add("BirthDate <= '" + DateTime.Now.AddYears(-minAge).ToString("yyyy-MM-dd") + "'");
                }
                if (!string.IsNullOrEmpty(txtMaxAge.Text.Trim()))
                {
                    int maxAge = Convert.ToInt32(txtMaxAge.Text.Trim());
                    filters.Add("BirthDate >= '" + DateTime.Now.AddYears(-maxAge - 1).ToString("yyyy-MM-dd") + "'");
                }

                // filter gender
                if (ddlGender.SelectedValue != "")
                {
                    filters.Add($"Gender = '{ddlGender.SelectedValue}'");
                }
                // filter
                if (filters.Count > 0)
                {
                    query += " AND " + string.Join(" AND ", filters);
                }

                DataSet ds = objDB.GetDataSet(query);
                dgvUsers.DataSource = ds;
                dgvUsers.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error searching: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnViewProfile_Click(object sender, EventArgs e)
        {

        }
        protected void dgvUsers_RowCommand(Object sender, GridViewCommandEventArgs e)
        {
            int rowIndex = Convert.ToInt32(e.CommandArgument);

            string profileId = dgvUsers.DataKeys[rowIndex].Value.ToString();

            if (e.CommandName == "ViewProfile")
            {
                //lblMessage.Text = "The product (ProductNumber: " + userId + ") was added to the cart.";
                Response.Redirect("DaterProfile.aspx?id=" + profileId);
            }
            else if (e.CommandName == "LikeDater")
            {
                int currentUserID = 1;

                string checkSQL = "SELECT COUNT(*) FROM Likes WHERE LikerProfileID = " + currentUserID +
                 " AND LikedProfileID = " + profileId;

                DataSet checkDs = objDB.GetDataSet(checkSQL);
                int alreadyLiked = Convert.ToInt32(checkDs.Tables[0].Rows[0][0]);

                if (alreadyLiked > 0)
                {

                }
                else
                {
                    // like profile
                    string insertLike = "INSERT INTO Likes (LikerProfileID, LikedProfileID) VALUES (" +
                                       currentUserID + ", " + profileId + ")";
                    objDB.DoUpdate(insertLike);

                    // add like
                    string updateSQL = "UPDATE Profiles SET TotalLikes = TotalLikes + 1 WHERE ProfileID = " + profileId;
                    objDB.DoUpdate(updateSQL);

                    LoadLikedProfiles();
                }
                ;
            }
        }
        protected void dgvLikedProfiles_RowCommand(Object sender, GridViewCommandEventArgs e)
        {
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            string profileId = dgvLikedProfiles.DataKeys[rowIndex].Value.ToString();

            if (e.CommandName == "ViewProfile")
            {
                Response.Redirect("DaterProfile.aspx?id=" + profileId);
            }
        }

        protected void dgvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void dgvLikedProfiles_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}