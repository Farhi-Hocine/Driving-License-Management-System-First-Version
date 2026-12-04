using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_DataAccess
{
    public class clsApplicationData
    {
        public static bool UpdateApplication(int applicationID,
       int applicantPersonID, int applicationTypeID, int applicationStatus, decimal paidFees)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Applications
                         Set ApplicantPersonID = @ApplicantPersonID,
                         ApplicationTypeID = @ApplicationTypeID,
                         ApplicationStatus = @ApplicationStatus,
                         LastStatusDate = @LastStatusDate,
                         PaidFees = @PaidFees
                     WHERE ApplicationID = @ApplicationID";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
            cmd.Parameters.AddWithValue("@ApplicantPersonID", applicantPersonID);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", applicationTypeID);
            cmd.Parameters.AddWithValue("@ApplicationStatus", applicationStatus);
            cmd.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@PaidFees", paidFees);

            try
            {
                connection.Open();

                rowsAffected = cmd.ExecuteNonQuery();

                connection.Close();
            }
            catch (Exception ex)
            {
                connection.Close();
            }

            return rowsAffected > 0;
        }
        public static int AddNewApplication(DateTime applicationDate, int applicantPersonID,
            int applicationTypeID, int applicationStatus, decimal paidFees, int userID)
        {
            int ID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Applications
                     ([ApplicantPersonID], [ApplicationDate], [ApplicationTypeID],
                      [ApplicationStatus],[LastStatusDate] ,[PaidFees], [CreatedByUserID])
                     VALUES
                     (@ApplicantPersonID, @ApplicationDate, @ApplicationTypeID,
                      @ApplicationStatus,@LastStatusDate ,@PaidFees, @CreatedByUserID);

                     SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ApplicantPersonID", applicantPersonID);
            cmd.Parameters.AddWithValue("@ApplicationDate", applicationDate);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", applicationTypeID);
            cmd.Parameters.AddWithValue("@ApplicationStatus", applicationStatus);
            cmd.Parameters.AddWithValue("@LastStatusDate", applicationDate);
            cmd.Parameters.AddWithValue("@PaidFees", paidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserID", userID);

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
        public static bool DeleteApplication(int applicationID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"DELETE FROM Applications
                     WHERE ApplicationID = @ApplicationID";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ApplicationID", applicationID);

            try
            {
                connection.Open();

                rowsAffected = cmd.ExecuteNonQuery();

                connection.Close();
            }
            catch (Exception ex)
            {
                connection.Close();
            }

            return rowsAffected > 0;
        }

        public static DataTable GetAllApplications()
        {
            throw new NotImplementedException();
        }

        public static bool GetApplicationByID(int applicationID, ref DateTime applicationDate, ref DateTime lastStatusDate, ref int applicantPersonID, ref int applicationTypeID, ref byte applicationStatus, ref decimal paidFees, ref int userID)
        {
            SqlConnection connection = new SqlConnection(DVLD_DataAccess.clsDataAccessSettings.ConnectionString);

            string query = @"select * from Applications where ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", applicationID);


            bool isFound = false;

            try
            {

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    applicationDate = (DateTime)reader["ApplicationDate"];
                    lastStatusDate = (DateTime)reader["LastStatusDate"];
                    applicantPersonID = (int)reader["ApplicantPersonID"];
                    applicationTypeID = (int)reader["ApplicationTypeID"];
                    applicationStatus = (byte)reader["ApplicationStatus"];
                    paidFees = (decimal)reader["PaidFees"];
                    userID = (int)reader["CreatedByUserID"];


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

        public static int DoesApplicantHaveActiveApplOfSameClass(int personID, int applicationClassID)
        {
            int ApplicationID = -1;


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select LD.LocalDrivingLicenseApplicationID from Applications as A INNER JOIN LocalDrivingLicenseApplications AS LD On 
                    A.ApplicationID = LD.ApplicationID and
                    A.ApplicantPersonID = @PersonID and A.ApplicationStatus = 1 
                    and LD.LicenseClassID = @ApplicationClassID;";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@PersonID", personID);
            cmd.Parameters.AddWithValue("@ApplicationClassID", applicationClassID);

            try
            {
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                connection.Close();
            }

            return ApplicationID;
        }

        public static byte GetNumberOfPassedTest(int localLicenseApplicationID)
        {

            byte Num = 0;


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT count(LDA.LocalDrivingLicenseApplicationID)
             FROM   LocalDrivingLicenseApplications as LDA INNER JOIN
             TestAppointments as TA ON LDA.LocalDrivingLicenseApplicationID=@ID and LDA.LocalDrivingLicenseApplicationID = TA.LocalDrivingLicenseApplicationID INNER JOIN
             Tests as T ON TA.TestAppointmentID = T.TestAppointmentID and T.TestResult =1;";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ID", localLicenseApplicationID);

            try
            {
                connection.Open();

                Num = Convert.ToByte(cmd.ExecuteScalar());

                connection.Close();
            }
            catch (Exception ex)
            {
                connection.Close();
            }

            return Num;
        }
    }
}
