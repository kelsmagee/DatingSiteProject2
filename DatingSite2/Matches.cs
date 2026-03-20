using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DatingSite2
{
    public class Matches
    {
        private DBConnect objDB = new DBConnect();

        public int MatchID { get; set; }
        public int UserID1 { get; set; }
        public int UserID2 { get; set; }

        // add a match
        public int AddMatch(int userID1, int userID2)
        {
            SqlCommand cmd = new SqlCommand("AddMatch");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID1", userID1);
            cmd.Parameters.AddWithValue("@UserID2", userID2);
            return objDB.DoUpdateUsingCmdObj(cmd);
        }

        // get all matches
        public DataSet GetMatches(int profileID)
        {
            SqlCommand cmd = new SqlCommand("GetMatches");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProfileID", profileID);
            return objDB.GetDataSetUsingCmdObj(cmd);
        }

        // unmatch
        public int DeleteMatch(int matchID)
        {
            SqlCommand cmd = new SqlCommand("DeleteMatch");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MatchID", matchID);
            return objDB.DoUpdateUsingCmdObj(cmd);
        }

        // make sure match hasn't already been made
        public bool MatchExists(int userID1, int userID2)
        {
            SqlCommand cmd = new SqlCommand("CheckMatchExists");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID1", userID1);
            cmd.Parameters.AddWithValue("@UserID2", userID2);

            DataSet ds = objDB.GetDataSetUsingCmdObj(cmd);
            if (ds.Tables[0].Rows.Count > 0)
                return Convert.ToInt32(ds.Tables[0].Rows[0]["MatchCount"]) > 0;
            return false;
        }

        // viewed match 
        public int AddMatchView(int matchID)
        {
            SqlCommand cmd = new SqlCommand("MarkMatchViewed");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MatchID", matchID);
            return objDB.DoUpdateUsingCmdObj(cmd);
        }

        // send request fro date
        public int SendDateRequest(int matchID, DateTime date, string location)
        {
            SqlCommand cmd = new SqlCommand("SendDateRequest");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MatchID", matchID);
            //cmd.Parameters.AddWithValue("@SenderID", senderID);
            return objDB.DoUpdateUsingCmdObj(cmd);
        }

        // answer date request
        public int RespondToDateRequest(int matchID, bool accepted)
        {
            SqlCommand cmd = new SqlCommand("RespondToDateRequest");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MatchID", matchID);
            cmd.Parameters.AddWithValue("@Accepted", accepted);
            return objDB.DoUpdateUsingCmdObj(cmd);
        }

        // save date plan
        public int SaveDatePlan(int matchID, DateTime plannedDate, string description)
        {
            SqlCommand cmd = new SqlCommand("SaveDatePlan");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MatchID", matchID);
            cmd.Parameters.AddWithValue("@PlannedDate", plannedDate);
            cmd.Parameters.AddWithValue("@Description", description);
            return objDB.DoUpdateUsingCmdObj(cmd);
        }


    }
}