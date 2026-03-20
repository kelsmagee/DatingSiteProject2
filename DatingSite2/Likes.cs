using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DatingSite2
{
    public class Likes
    {
        private DBConnect objDB = new DBConnect();

        public int LikeID { get; set; }
        public int LikerProfileID { get; set; }
        public int LikedProfileID { get; set; }

        //add like, match if both like profiles
        public int AddLike(int likerProfileID, int likedProfileID)
        {
            SqlCommand cmd = new SqlCommand("AddLike");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LikerProfileID", likerProfileID);
            cmd.Parameters.AddWithValue("@LikedProfileID", likedProfileID);

            DataSet ds = objDB.GetDataSetUsingCmdObj(cmd);
            if (ds.Tables[0].Rows.Count > 0)
                return Convert.ToInt32(ds.Tables[0].Rows[0]["IsMutual"]);
            return 0;
        }


        // get all users who liked ... profile
        public DataSet GetLikesReceived(int profileID)
        {
            SqlCommand cmd = new SqlCommand("GetLikesReceived");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProfileID", profileID);
            return objDB.GetDataSetUsingCmdObj(cmd);
        }

        // getprofiles liked
        public DataSet GetLikesSent(int profileID)
        {
            SqlCommand cmd = new SqlCommand("GetLikesSent");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProfileID", profileID);
            return objDB.GetDataSetUsingCmdObj(cmd);
        }

        // make sure not already liked
        public bool AlreadyLiked(int likerProfileID, int likedProfileID)
        {
            SqlCommand cmd = new SqlCommand("CheckLikeExists");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LikerProfileID", likerProfileID);
            cmd.Parameters.AddWithValue("@LikedProfileID", likedProfileID);

            DataSet ds = objDB.GetDataSetUsingCmdObj(cmd);
            if (ds.Tables[0].Rows.Count > 0)
                return Convert.ToInt32(ds.Tables[0].Rows[0]["LikeCount"]) > 0;
            return false;
        }
        public int DeleteLike(int likeID)
        {
            SqlCommand cmd = new SqlCommand("DeleteLike");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LikeID", likeID);
            return objDB.DoUpdateUsingCmdObj(cmd);
        }
    }
}