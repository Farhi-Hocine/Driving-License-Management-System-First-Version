using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsTestAppointmentData
    {
        public static DataTable GetAllAppointmentWithApplicationIDAndTestType(int lDApplicationID, int testType)
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                            SELECT * from TestAppointments as TA
                            where TA.LocalDrivingLicenseApplicationID = @lDApplicationID and TA.TestTypeID=@testType;";




            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@lDApplicationID", lDApplicationID);
            command.Parameters.AddWithValue("@testType", testType);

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
