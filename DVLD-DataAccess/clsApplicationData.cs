using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsApplicationData
    {
        public static int AddNewApplication(DateTime applicationDate, int applicantPersonID, int applicationTypeID, int applicationStatus, decimal paidFees, int userID)
        {
            throw new NotImplementedException();
        }

        public static DataTable GetAllApplications()
        {
            throw new NotImplementedException();
        }

        public static bool GetApplicationByID(int applicationID, ref DateTime applicationDate, ref int applicantPersonID, ref int applicationTypeID, ref byte applicationStatus, ref decimal paidFees, ref int userID)
        {
            SqlConnection connection = new SqlConnection(DVLD_DataAccess.clsDataAccessSettings.ConnectionString);

            string query = @"select * from Applications where ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("ApplicationID", applicationID);


            bool isFound = false;

            try
            {

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    applicationDate = (DateTime)reader["LastStatusDate"];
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

        public static bool UpdateApplication(int applicationID, DateTime applicationDate, int applicantPersonID, int applicationTypeID, int applicationStatus, decimal paidFees)
        {
            throw new NotImplementedException();
        }
    }
}
