using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Card_Perso_Data_Processing_Tool
{
    public partial class Data_deletor : Form
    {
        public static int firstId = 0, endId = 0, data_hdid = 0;
        public Data_deletor()
        {
            InitializeComponent();
        }

        private void Delete_Click(object sender, EventArgs e)
        {

            firstId = Convert.ToInt32(HDID1_text.Text);
            endId = !string.IsNullOrEmpty(HDID2_text.Text) ? Convert.ToInt32(HDID2_text.Text) : firstId;
            List<int> ids = new List<int>();
            try
            {


                // Check if Delete button clicked
                for (int id = firstId; id <= endId; id++)
                {
                    try
                    {

                        data_hdid = id;
                        //var confirmResult = MessageBox.Show(
                        //    "Do you want to delete this file from the database?",
                        //    "Confirm Deletion",
                        //    MessageBoxButtons.YesNo,
                        //    MessageBoxIcon.Warning);


                        List<string> files = database.FetchFilespathbyhdid(data_hdid);
                        string nonexistfiles = "";
                        string labelfolder = "";
                        foreach (string file in files)
                        {
                            if (!File.Exists(file) && !file.Contains("mca"))
                            {
                                nonexistfiles += file + "\n";
                            }
                        }

                        if (nonexistfiles != "")
                        {
                            var result = MessageBox.Show(
                                nonexistfiles + " doesn't exist.\nDo you want to continue deleting the remaining files?",
                                "File Not Found",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                            if (result == DialogResult.No)
                            {
                                return;
                            }
                        }

                        foreach (string file in files)
                        {
                            if (file.Contains("mca"))
                            {
                                labelfolder = file.Replace("\\Productions\\", "\\Data_Gen\\Label\\");
                            }

                            if (File.Exists(file))
                            {
                                File.Delete(file);
                            }
                        }

                        var folders = files.Select(f => Path.GetDirectoryName(f)).Distinct().ToList();
                        // Add labelfolder if it's not already in the list

                        if (folders.Count > 0)
                        {
                            if (!folders.Contains(labelfolder))
                            {
                                folders.Add(Path.GetDirectoryName(labelfolder));
                            }
                            foreach (string folder in folders)
                            {
                                try
                                {
                                    if (Directory.Exists(folder))
                                    {
                                        Directory.Delete(folder, true); // deletes folder and all files/subfolders
                                    }
                                    ////if (Directory.Exists(folder) && !Directory.EnumerateFileSystemEntries(folder).Any())
                                    ////{
                                    ////	Directory.Delete(folder);
                                    ////}
                                }
                                catch (Exception ex)
                                {
                                    // Optional: log error or show message if a folder couldn't be deleted
                                    MessageBox.Show($"Failed to delete folder '{folder}': {ex.Message}");
                                }
                            }
                        }

                        try
                        {
                            database.DeleteDBFile(data_hdid);
                            richTextBox1.Text += "File deleted successfully. for id " + data_hdid + "\n";


                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Failed to delete the file : " + ex.Message);
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to delete the file for id " + data_hdid + " : " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                MessageBox.Show("All files deleted successfully");
            }
        }
    }
    internal class database
    {
        public static string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        //public class LoginMaster
        //{
        //    public int Id { get; set; }
        //    public string Username { get; set; }
        //    public string Password { get; set; }
        //    public int RoleID { get; set; }
        //    public int IsActive { get; set; }
        //    public int IsFirstTimeLogin { get; set; }
        //    public DateTime? LastPasswordChangeDate { get; set; }
        //}



        public static void InsertDeletionLog(string filename, string deletedBy, string filepath, string logMsg, string status)
        {
            if (!filename.Contains("~$"))
            {
                string query = @"INSERT INTO DeletionTool_Log (Filename, Deleted_By,FilePath, LogMsg, Status, CreatedOn) 
                     VALUES (@Filename, @DeletedBy,@FilePath, @LogMsg, @Status, @CreatedOn)";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Filename", filename);
                        cmd.Parameters.AddWithValue("@DeletedBy", deletedBy);
                        cmd.Parameters.AddWithValue("@FilePath", filepath);
                        cmd.Parameters.AddWithValue("@LogMsg", logMsg);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting log: {ex.Message}");
                }
            }
        }

        public static DataTable FetchDBFiles(string customerName = "", string fileName = "")
        {
            string query = @"
            SELECT 
                ROW_NUMBER() OVER (ORDER BY [dbo].[DataGenProcessHD].[OutFileProcessDate] DESC) AS Sr_No,
                dbo.DataGenProcessHD.DataGenProcessHDID AS ProcessHDID,
                dbo.Vw_Circle.CustomerName,
                dbo.Vw_Circle.CircleName AS Circle,
                dbo.Vw_GetCustomerProfile.ProfileName AS Profile,
                datafilename as DataFileName,
                FilePath as DataFilepath,
                cast(dbo.DataGenProcessHD.FileReceivedDate as Date) as FileReceivedDate,
                cast(dbo.DataGenProcessHD.OutFileProcessDate as Date) AS FileProcessDate
            FROM dbo.DataGenProcessHD
            LEFT JOIN dbo.Vw_Circle 
                ON dbo.DataGenProcessHD.CircleID = dbo.Vw_Circle.CircleID
            LEFT JOIN Vw_DataGenProcessHDFile 
                ON Vw_DataGenProcessHDFile.DataGenProcessHDID = DataGenProcessHD.DataGenProcessHDID
                AND Vw_DataGenProcessHDFile.filename IN ('INP',  '')

            LEFT JOIN Vw_GetCustomerProfile 
                ON Vw_GetCustomerProfile.ProfileID = DataGenProcessHD.CustProfileID
            LEFT JOIN Status 
                ON Status.Id = DataGenProcessHD.StatusID
            WHERE 1=1";

            if (!string.IsNullOrEmpty(customerName))
            {
                query += " AND dbo.Vw_Circle.CustomerName = @CustomerName";
            }

            if (!string.IsNullOrEmpty(fileName))
            {
                query += " AND datafilename LIKE @FileName";
            }

            query += " ORDER BY dbo.DataGenProcessHD.OutFileProcessDate DESC";
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (!string.IsNullOrEmpty(customerName))
                    cmd.Parameters.AddWithValue("@CustomerName", customerName);

                if (!string.IsNullOrEmpty(fileName))
                    cmd.Parameters.AddWithValue("@FileName", "%" + fileName + "%");

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public static List<string> FetchFilespathbyhdid(int hdid)
        {
            string query = @"
        SELECT FilePath 
        FROM DataGenProcessHDFile 
        WHERE DataGenProcessHDID = @HDID 
          AND OutFlileStatus != 2 
        ORDER BY DataGenProcessHDID DESC";

            List<string> filePaths = new List<string>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@HDID", hdid);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (reader["FilePath"] != DBNull.Value)
                            filePaths.Add(reader["FilePath"].ToString());
                    }
                }
            }

            return filePaths;
        }

        public static void DeleteDBFile(int hdid)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("usp_del_hdid", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HDID", hdid);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


      

        public static bool UpdateIsActiveFlag(int userId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Deletion_Login SET IsActive = 0 WHERE ID = @UserId";
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected == 1;
                }
            }
        }
    }
}
