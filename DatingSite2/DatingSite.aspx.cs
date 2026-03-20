using DatingSite2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DatingSite2
{
    public partial class DatingSite : System.Web.UI.Page
    {
        DBConnect objDB = new DBConnect();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ProfileID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            // keeps search results on page
            if (Session["LastSearchResults"] != null)
            {
                MakeProfileDisplay((DataSet)Session["LastSearchResults"]);
            }

            if (!IsPostBack)
            {
                LoadLikedProfiles();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                int currentProfID = Convert.ToInt32(Session["ProfileID"]);

                Profiles profile = new Profiles();
                int? minAge = string.IsNullOrEmpty(txtMinAge.Text) ? (int?)null : Convert.ToInt32(txtMinAge.Text);
                int? maxAge = string.IsNullOrEmpty(txtMaxAge.Text) ? (int?)null : Convert.ToInt32(txtMaxAge.Text);


                DataSet ds = profile.SearchProfiles(
                      ddlCommitmentType.SelectedValue,
                      txtInterests.Text.Trim(),
                      ddlGender.SelectedValue,
                      minAge,
                      maxAge,
                      currentProfID
                  );

                Session["LastSearchResults"] = ds;
                MakeProfileDisplay(ds);
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error searching: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void MakeProfileDisplay(DataSet ds)
        {
            phSearchResults.Controls.Clear();

            if (ds == null || ds.Tables[0].Rows.Count == 0)
            {
                Literal litEmpty = new Literal();
                litEmpty.Text = "<div class='col-12 text-center text-muted'>No results found.</div>";
                phSearchResults.Controls.Add(litEmpty);
                return;
            }

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                string profileID = row["ProfileID"].ToString();
                string name = row["Name"].ToString();
                string city = row["City"].ToString();
                string state = row["State"].ToString();
                string photo = row["ProfilePicURL"].ToString();
                string desc = row["ProfileTitle"].ToString();
                string commit = row["CommitmentType"].ToString();
                string interests = row["Interests"].ToString();

                DateTime dob = Convert.ToDateTime(row["BirthDate"]);
                int age = DateTime.Now.Year - dob.Year;
                if (dob.Date > DateTime.Now.AddYears(-age)) age--;

                // interest tags
                string tagsHtml = "";

                foreach (string tag in interests.Split(','))
                {
                    string t = tag.Trim();
                    if (!string.IsNullOrEmpty(t))
                        tagsHtml += "<span class='badge bg-light text-dark me-1'>" + t + "</span>";
                }

                // profile card - dynamically generated
                Literal litCardStart = new Literal();

                litCardStart.Text = @"
        <div class='col-lg-3 col-md-4 col-sm-6 mb-4'>
        <div class='card shadow-sm h-100 hinge-card'>

        <img class='card-img-top profile-img'
        src='" + photo + @"'
        onerror=""this.src='https://via.placeholder.com/300x300?text=" + name[0] + @"'"" />

        <div class='card-body'>

        <h5 class='card-title'>" + name + ", " + age + @"</h5>

        <p class='text-muted small'>" + city + ", " + state + @"</p>

        <span class='badge bg-secondary mb-2'>" + commit + @"</span>

        <p class='small'>" + desc + @"</p>

        <div class='mb-2'>" + tagsHtml + @"</div>

        <div class='d-flex justify-content-between'>";

                phSearchResults.Controls.Add(litCardStart);

                // VIEW PROFILE
                Button btnView = new Button();
                btnView.Text = "View";
                btnView.CssClass = "btn btn-outline-secondary btn-sm";
                btnView.CommandArgument = profileID;
                btnView.Click += new EventHandler(btnViewProfile_Click);
                phSearchResults.Controls.Add(btnView);

                // LIKE BUTTON
                Button btnLike = new Button();
                btnLike.Text = "❤";
                btnLike.CssClass = "btn btn-purple btn-sm";
                btnLike.CommandArgument = profileID;
                btnLike.Click += new EventHandler(btnLike_Click);
                phSearchResults.Controls.Add(btnLike);

                // CARD END
                Literal litCardEnd = new Literal();

                litCardEnd.Text = @"
        </div>
        </div>
        </div>
        </div>";

                phSearchResults.Controls.Add(litCardEnd);
            }
        }
    
        
//        // Card html
//        Literal litCard = new Literal();
//        litCard.Text = @"
//    <div class='p-card'>
//        <img src='" + photo + @"' alt='profile photo'
//             onerror=""this.src='https://via.placeholder.com/300x400?text=" + name[0] + @"'"" />
//        <div class='p-card-body'>
//            <p class='p-card-name'>" + name + ", " + age + @"</p>
//            <p class='p-card-sub'>" + city + ", " + state + @"</p>
//            <span class='commit-badge'>" + commit + @"</span>
//            <p class='p-card-desc'>" + desc + @"</p>
//            <div class='p-card-tags'>" + tagsHtml + @"</div>
//            <div class='p-card-actions'>";
//        phSearchResults.Controls.Add(litCard);

//        // View Profile button (server control so it can redirect)
//        Button btnView = new Button();
//        btnView.Text = "View profile";
//        btnView.CssClass = "btn-view";
//        btnView.CommandArgument = profileID;
//        btnView.Click += new EventHandler(btnViewProfile_Click);
//        phSearchResults.Controls.Add(btnView);

//        // Like button
//        Button btnLike = new Button();
//        btnLike.Text = "♥";
//        btnLike.CssClass = "btn-like";
//        btnLike.CommandArgument = profileID;
//        btnLike.Click += new EventHandler(btnLike_Click);
//        phSearchResults.Controls.Add(btnLike);

//        // Close card
//        Literal litClose = new Literal();
//        litClose.Text = "</div></div></div>";
//        phSearchResults.Controls.Add(litClose);
//    }
//}

protected void btnLike_Click(object sender, EventArgs e)
        {
            int likerID = Convert.ToInt32(Session["ProfileID"]);
            int likedID = Convert.ToInt32(((Button)sender).CommandArgument);

            try
            {
                Likes likes = new Likes();
                int isMatch = likes.AddLike(likerID, likedID);

                if (isMatch == 1)
                {
                    // make match 
                    Matches matches = new Matches();
                    matches.AddMatch(likerID, likedID);
                    lblMessage.Text = "Match!";
                }
                else
                {
                    lblMessage.Text = "Liked!";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "error liking profile:" + ex.Message;
            }

        }
        //private void LoadUsers()
        //{
        //    strSQL = "SELECT ProfileID, Name, UserName, Password BirthDate, Gender, City, State, ProfileTitle, ProfilePicURL, CommitmentType, " +
        //      "Interests, TotalViews, TotalLikes, Height, Ethnicity, Religious, Occupation, Smoker, Drinker, Dislikes, FavoriteMovie" +
        //      "FROM Profiles ORDER BY ProfileID";

        //    DataSet ds = objDB.GetDataSet(strSQL);

        //    //dgvUsers.DataSource = ds;
        //    //dgvUsers.DataBind();
        //}

        private void LoadLikedProfiles()
        {
            int currentProfileID = Convert.ToInt32(Session["ProfileID"]);

            //Likes likes = new Likes();
            //DataSet ds = likes.GetLikes(currentProfileID);  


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


        private void CreateProfileDisplay(DataSet ds)
        {
            phSearchResults.Controls.Clear();  // clear placeholder

            if (ds == null || ds.Tables[0].Rows.Count == 0)
            {

            }
        }

        protected void btnViewProfile_Click(object sender, EventArgs e)
        {
            string profileID = ((Button)sender).CommandArgument;
            Response.Redirect("DaterProfile.aspx?id=" + profileID);
        }
        protected void dgvUsers_RowCommand(Object sender, GridViewCommandEventArgs e)
        {
            int rowIndex = Convert.ToInt32(e.CommandArgument);


        }
        protected void dgvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void dgvLikedProfiles_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}