using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_DataAccess
{
    public class clsLocalDrivingLicenseApplicationData
    {
        public static int AddNewLocalLicenseApplication(int applicationID, int licenseClassID)
        {

            int ID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO LocalDrivingLicenseApplications
                             ([ApplicationID], [LicenseClassID]) 
                             Values (@ApplicationID,@LicenseClassID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
            cmd.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int value))
                {
                    ID = value;
                }
                connection.Close();

            }
            catch (Exception ex)
            {
                connection.Close();
            }
            return ID;

        }

        public static bool GetLocalDrivingLicenseApplicationInfoByApplicationID(int applicationID, ref int localDrivingLicenseApplicationID, ref int licenseClassID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM LocalDrivingLicenseApplications WHERE ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", applicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    // The record was found
                    isFound = true;

                    localDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                    licenseClassID = (int)reader["LicenseClassID"];

                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetLocalLicenseApplicationByID(int localDrivingLicenseApplicationID, ref int applicationID, ref DateTime applicationDate,
            ref DateTime lastStatusDate, ref int applicantPersonID, ref int applicationTypeID, ref byte applicationStatus, ref decimal paidFees, ref int userID, ref int licenseClassID)
        {
            SqlConnection connection = new SqlConnection(DVLD_DataAccess.clsDataAccessSettings.ConnectionString);

            string query = @"select LD.LocalDrivingLicenseApplicationID,LD.LicenseClassID,A.* from LocalDrivingLicenseApplications as LD inner join Applications as A on LD.ApplicationID = A.ApplicationID 
                            and LD.LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);


            bool isFound = false;

            try
            {

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    applicationID = (int)reader["ApplicationID"];
                    applicationDate = (DateTime)reader["ApplicationDate"];
                    lastStatusDate = (DateTime)reader["LastStatusDate"];
                    applicantPersonID = (int)reader["ApplicantPersonID"];
                    applicationTypeID = (int)reader["ApplicationTypeID"];
                    applicationStatus = (byte)reader["ApplicationStatus"];
                    paidFees = (decimal)reader["PaidFees"];
                    userID = (int)reader["CreatedByUserID"];
                    licenseClassID = (int)reader["LicenseClassID"];


                }
                reader.Close();


            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;


        }

        public static bool UpdateLocalLicenseApplication(int localLicenseApplicationID, int licenseClassID)
        {

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update LocalDrivingLicenseApplications
                                set LicenseClassID = @licenseClassID
                                where LocalDrivingLicenseApplicationID = @localLicenseApplicationID;";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@localLicenseApplicationID", localLicenseApplicationID);
            cmd.Parameters.AddWithValue("@LicenseClassID", licenseClassID);
            int NumOfAffctedRows = 0;

            try
            {
                connection.Open();
                NumOfAffctedRows = cmd.ExecuteNonQuery();
                connection.Close();

            }
            catch (Exception ex)
            {
                connection.Close();
            }
            return NumOfAffctedRows>0;
        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT *
                              FROM LocalDrivingLicenseApplications_View
                              order by ApplicationDate Desc";




            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)

                {
                    dt.Load(reader);
                }

                reader.Close();


            }

            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

    }
}
