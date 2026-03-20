using DatingSite2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace DatingSite2
{
    public class Profiles
    {
        private DBConnect objDB = new DBConnect();

        public int ProfileID { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Phonenumber { get; set; }
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string CommitmentType { get; set; }
        public string ProfileTitle { get; set; }
        public string ProfileDescription { get; set; }
        public string ProfilePicURL { get; set; }
        public int TotalViews { get; set; }
        public int TotalLikes { get; set; }
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }
        public string Interests { get; set; }
        public int ?Height { get; set; }
        public string Ethnicity { get; set; }
        public string Religious { get; set; }
        public string Occupation { get; set; }
        public string Smoker { get; set; }
        public string Drinker { get; set; }
        public string Dislikes { get; set; }
        public string FavoriteMovie { get; set; }
        public string FavoriteBand { get; set; }


        // get by profileID
        public DataSet GetProfile(int profileID)
        {
            SqlCommand cmd = new SqlCommand("GetProfile");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProfileID", profileID);
            return objDB.GetDataSetUsingCmdObj(cmd);
        }

        // get by username
        public DataSet GetProfileByUsername(string username)
        {
            SqlCommand cmd = new SqlCommand("GetProfileByUsername");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", username);
            return objDB.GetDataSetUsingCmdObj(cmd);
        }

        // reguster new profile
        public int InsertProfile()
        {
            SqlCommand cmd = new SqlCommand("InsertProfile");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", Name);
            cmd.Parameters.AddWithValue("@Username", Username);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@BirthDate", BirthDate);
            cmd.Parameters.AddWithValue("@City", City);
            cmd.Parameters.AddWithValue("@State", State);

            DataSet ds = objDB.GetDataSetUsingCmdObj(cmd);
            if (ds.Tables[0].Rows.Count > 0)
                return Convert.ToInt32(ds.Tables[0].Rows[0]["NewProfileID"]);
            return -1;
            
        }

        // update profile details
        public int UpdateProfile()
        {
            SqlCommand cmd = new SqlCommand("UpdateProfile");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProfileID", ProfileID);
            cmd.Parameters.AddWithValue("@Phonenumber", (object)Phonenumber ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Gender", (object)Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CommitmentType", (object)CommitmentType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ProfileTitle", (object)ProfileTitle ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ProfileDescription", (object)ProfileDescription ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ProfilePicURL", (object)ProfilePicURL ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MinAge", MinAge.HasValue ? (object)MinAge.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@MaxAge", MaxAge.HasValue ? (object)MaxAge.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Height", Height.HasValue ? (object)Height.Value : DBNull.Value); cmd.Parameters.AddWithValue("@Interests", (object)Interests ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Ethnicity", (object)Ethnicity ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Religious", (object)Religious ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Occupation", (object)Occupation ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Smoker", (object)Smoker ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Drinker", (object)Drinker ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Dislikes", (object)Dislikes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FavoriteMovie", (object)FavoriteMovie ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FavoriteBand", (object)FavoriteBand ?? DBNull.Value);

            //return objDB.DoUpdateUsingCmdObj(cmd);
            try
            {
                cmd.Connection = objDB.GetConnection();
                cmd.Connection.Open();
                int rows = cmd.ExecuteNonQuery();
                cmd.Connection.Close();
                return rows;
            }
            catch (Exception ex)
            {
                throw new Exception("UpdateProfile failed: " + ex.Message);
            }
        }

        // search/filter profiles
        public DataSet SearchProfiles(string commitmentType, string interests,
                                      string gender, int? minAge, int? maxAge,
                                      int? currentProfileID)
        {
            SqlCommand cmd = new SqlCommand("SearchProfiles");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CommitmentType",
                string.IsNullOrEmpty(commitmentType) ? (object)DBNull.Value : commitmentType);
            cmd.Parameters.AddWithValue("@Interests",
                string.IsNullOrEmpty(interests) ? (object)DBNull.Value : interests);
            cmd.Parameters.AddWithValue("@Gender",
                string.IsNullOrEmpty(gender) ? (object)DBNull.Value : gender);
            cmd.Parameters.AddWithValue("@MinAge",
                minAge.HasValue ? (object)minAge.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@MaxAge",
                maxAge.HasValue ? (object)maxAge.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@CurrentProfile",
                currentProfileID.HasValue ? (object)currentProfileID.Value : DBNull.Value);
            return objDB.GetDataSetUsingCmdObj(cmd);
        }

        // increase views
        public int IncrementViews(int profileID)
        {
            SqlCommand cmd = new SqlCommand("IncrementProfileViews");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProfileID", profileID);
            return objDB.DoUpdateUsingCmdObj(cmd);

        }

        // is account active / visible on search
        public int SetVisibility(int profileID, bool isVisible)
        {
            SqlCommand cmd = new SqlCommand(isVisible ? "ActivateProfile" : "DeactivateProfile");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProfileID", profileID);
            return objDB.DoUpdateUsingCmdObj(cmd);
        }
    }

}

// all table fields for Profiles table in SQL Server:

//[ProfileID] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
//    [Name] NVARCHAR(50) NOT NULL,
//    [Username] NVARCHAR(50) NOT NULL UNIQUE,
//    [Password] NVARCHAR(255) NOT NULL,
//    [Email] NVARCHAR(255) NOT NULL UNIQUE,
//    [
//    ] NVARCHAR(20) NULL,
//    [BirthDate] DATE NOT NULL,
//    [Gender] NVARCHAR(50) NULL,
//    [City] NVARCHAR(50) NOT NULL,
//    [State] NCHAR(10) NOT NULL,
//    [CommitmentType] NVARCHAR(50) NULL,
//    [ProfileTitle] NVARCHAR(MAX) NULL,
//    [ProfileDescription] NVARCHAR(MAX) NULL,
//    [ProfilePicURL] NVARCHAR(MAX) NULL,
//    [TotalViews] INT NOT NULL DEFAULT 0,
//    [TotalLikes] INT NOT NULL DEFAULT 0,
//    [MinAge] INT NULL,
//    [MaxAge] INT NULL,
//    [Interests] NVARCHAR(MAX) NULL,
//    [Height] INT NULL,
//    [Ethnicity] NVARCHAR(50) NULL,
//    [Religious] NVARCHAR(50) NULL,
//    [Occupation] NVARCHAR(MAX) NULL,
//    [Smoker] NVARCHAR(50) NULL,
//    [Drinker] VARCHAR(50) NULL,
//    [Dislikes] NVARCHAR(50) NULL,
//    [FavoriteMovie] NVARCHAR(50) NULL,
//    [FavoriteBand] NVARCHAR(50) NULL,

