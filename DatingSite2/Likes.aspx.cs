using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DatingSite2
{
    public partial class Likes1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ProfileID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            LoadLikes();
            LoadMatches();

            if (!IsPostBack)
            {
                LoadStats();
            }
        }
        private void LoadStats() // show total likes + views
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
        //protected int DaterAge(object birthDateObj)
        //{
        //    // if null
        //    if (birthDateObj == null || birthDateObj == DBNull.Value)
        //        return 0;

        //    DateTime birthDate = Convert.ToDateTime(birthDateObj);
        //    int age = DateTime.Now.Year - birthDate.Year;

        //    // if bday hasnt happened yet
        //    if (birthDate.Date > DateTime.Now.AddYears(-age))
        //        age--;
        //    return age;
        //}

        // show likes
        private void LoadLikes()
        {
            int profileID = Convert.ToInt32(Session["ProfileID"]);
            Likes likes = new Likes();
            DataSet ds = likes.GetLikesReceived(profileID);

            dgvLikes.DataSource = ds;
            dgvLikes.DataBind();
        }

        protected void dgvLikes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewProfile")
            {
                Response.Redirect("DaterProfile.aspx?id=" + e.CommandArgument);
            }
            else if (e.CommandName == "RemoveLike")
            {
                int likeID = Convert.ToInt32(e.CommandArgument);
                Likes likes = new Likes();
                likes.DeleteLike(likeID);

                lblMessage.Text = "Removed from your likes.";
                LoadLikes();
                LoadMatches();
                LoadStats();
            }
        }

        // show matches
        private void LoadMatches()
        {
            int profileID = Convert.ToInt32(Session["ProfileID"]);
            Matches matches = new Matches();
            DataSet ds = matches.GetMatches(profileID);

            phMatches.Controls.Clear();
            lblNoMatches.Visible = false;
            bool hasNewMatch = false;

            if (ds.Tables[0].Rows.Count == 0)
            {
                lblNoMatches.Visible = true;
                return;
            }

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                string matchID = row["MatchID"].ToString();
                string otherProfID = row["ProfileID"].ToString();
                string name = row["Name"].ToString();
                string city = row["City"].ToString();
                string state = row["State"].ToString();
                string photo = row["ProfilePicURL"].ToString();
                string title = row["ProfileTitle"].ToString();
                bool isViewed = Convert.ToBoolean(row["IsViewed"]);
                string matchDate = Convert.ToDateTime(row["MatchDate"]).ToString("MMM dd, yyyy");
                string reqStatus = row["RequestStatus"] == DBNull.Value ? "" : row["RequestStatus"].ToString();
                int requestedBy = row["RequestedBy"] == DBNull.Value ? 0 : Convert.ToInt32(row["RequestedBy"]);
                bool reqViewed = Convert.ToBoolean(row["RequestViewed"]);
                string plannedDate = row["PlannedDate"] == DBNull.Value ? "" :
                                     Convert.ToDateTime(row["PlannedDate"]).ToString("MMM dd, yyyy h:mm tt");
                string planDesc = row["PlanDescription"] == DBNull.Value ? "" : row["PlanDescription"].ToString();

                if (!isViewed) hasNewMatch = true;

                bool isNewRequest = reqStatus == "Pending" && requestedBy != profileID && !reqViewed;
                string newBadge = !isViewed ? "<span class='badge bg-danger ms-1'>NEW</span>" : "";
                string reqBadge = isNewRequest ? "<span class='badge bg-warning ms-1'>DATE REQUEST</span>" : "";
                string statusColor = reqStatus == "Accepted" ? "text-success" :
                                      reqStatus == "Denied" ? "text-danger" :
                                      reqStatus == "Pending" ? "text-warning" : "";
                string statusHtml = !string.IsNullOrEmpty(reqStatus)
                    ? "<div class='small " + statusColor + "'>Request: " + reqStatus + "</div>" : "";
                string planHtml = reqStatus == "Accepted" && !string.IsNullOrEmpty(plannedDate)
                    ? "<div class='small text-success'> " + plannedDate + " — " + planDesc + "</div>" : "";

                // private info if date accepted - number + email
                //string privateHtml = "";
                //if (reqStatus == "Accepted")
                //{
                //    Profiles profile = new Profiles();
                    //DataSet dsPrivate = profile.GetProfile(Convert.ToInt32(otherID));

                    //if (dsPrivate.Tables[0].Rows.Count > 0)
                    //{
                    //    DataRow p = dsPrivate.Tables[0].Rows[0];
                    //    privateHtml = @"
                    //        <div class='mt-2 p-2 rounded' style='background:#f0eeff;border:1px solid #9E99BF;'>
                    //            <div class='small fw-bold' style='color:#6c63b0;'>🔓 Private Info</div>
                    //            <div class='small'>📧 " + p["Email"].ToString() + @"</div>
                    //            <div class='small'>📞 " + p["Phonenumber"].ToString() + @"</div>
                    //        </div>";
                    //}

                }
            }
        

        protected void btnViewLiker_Click(object sender, EventArgs e)
        {
            Response.Redirect("DaterProfile.aspx?id=" + ((Button)sender).CommandArgument);
        }

        protected void btnViewMatch_Click(object sender, EventArgs e)
        {
            Response.Redirect("DaterProfile.aspx?id=" + ((Button)sender).CommandArgument);
        }

        protected void btnRemoveLike_Click(object sender, EventArgs e)
        {
            int likeID = Convert.ToInt32(((Button)sender).CommandArgument);
            Likes likes = new Likes();
            //likes.DeleteLike(likeID);

            lblMessage.Text = "Removed from your likes.";
            lblMessage.ForeColor = Color.Gray;
            LoadLikes();
            //LoadMatches();
            //LoadStats();
        }


        protected void dgvLikes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}