
using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsTestAppointmentData
    {

        // Add New Test Appointment
        public static int AddNewTestAppointment(
            int testTypeID,
            int localDrivingLicenseApplicationID,
            DateTime appointmentDate,
            decimal paidFees,
            int createdByUserID,
            bool isLocked,
            int? retakeTestApplicationID)
        {
            int testAppointmentID = -1;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                INSERT INTO TestAppointments
                (
                    TestTypeID,
                    LocalDrivingLicenseApplicationID,
                    AppointmentDate,
                    PaidFees,
                    CreatedByUserID,
                    IsLocked,
                    RetakeTestApplicationID
                )
                VALUES
                (
                    @TestTypeID,
                    @LocalDrivingLicenseApplicationID,
                    @AppointmentDate,
                    @PaidFees,
                    @CreatedByUserID,
                    @IsLocked,
                    @RetakeTestApplicationID
                );

                SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestTypeID", testTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", appointmentDate);
            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);
            command.Parameters.AddWithValue("@IsLocked", isLocked);

            command.Parameters.AddWithValue("@RetakeTestApplicationID",
                (object)retakeTestApplicationID ?? DBNull.Value);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    testAppointmentID = Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return testAppointmentID;
        }


        // Update Test Appointment
        public static bool UpdateTestAppointment(
            int testAppointmentID,
            int testTypeID,
            int localDrivingLicenseApplicationID,
            DateTime appointmentDate,
            decimal paidFees,
            int createdByUserID,
            bool isLocked,
            int? retakeTestApplicationID)
        {
            int rowsAffected = 0;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                UPDATE TestAppointments
                SET
                    TestTypeID = @TestTypeID,
                    LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID,
                    AppointmentDate = @AppointmentDate,
                    PaidFees = @PaidFees,
                    CreatedByUserID = @CreatedByUserID,
                    IsLocked = @IsLocked,
                    RetakeTestApplicationID = @RetakeTestApplicationID
                WHERE TestAppointmentID = @TestAppointmentID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
            command.Parameters.AddWithValue("@TestTypeID", testTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID",
                localDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", appointmentDate);
            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);
            command.Parameters.AddWithValue("@IsLocked", isLocked);

            command.Parameters.AddWithValue("@RetakeTestApplicationID",
                (object)retakeTestApplicationID ?? DBNull.Value);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return rowsAffected > 0;
        }


        // Get Test Appointment By ID
        public static bool GetTestAppointmentInfoByID(
            int testAppointmentID,
            ref int testTypeID,
            ref int localDrivingLicenseApplicationID,
            ref DateTime appointmentDate,
            ref decimal paidFees,
            ref int createdByUserID,
            ref bool isLocked,
            ref int? retakeTestApplicationID)
        {
            bool isFound = false;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                SELECT *
                FROM TestAppointments
                WHERE TestAppointmentID = @TestAppointmentID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    testTypeID = Convert.ToInt32(reader["TestTypeID"]);

                    localDrivingLicenseApplicationID =
                        Convert.ToInt32(reader["LocalDrivingLicenseApplicationID"]);

                    appointmentDate =
                        Convert.ToDateTime(reader["AppointmentDate"]);

                    paidFees = Convert.ToDecimal(reader["PaidFees"]);

                    createdByUserID =
                        Convert.ToInt32(reader["CreatedByUserID"]);

                    isLocked = Convert.ToBoolean(reader["IsLocked"]);

                    retakeTestApplicationID =
                        reader["RetakeTestApplicationID"] == DBNull.Value
                        ? (int?)null
                        : Convert.ToInt32(reader["RetakeTestApplicationID"]);

                    isFound = true;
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

            return isFound;
        }


        // Get All Test Appointments
        public static DataTable GetAllTestAppointments()
        {
            DataTable dt = new DataTable();

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM TestAppointments;";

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


        // Get All Appointments With Application ID And Test Type
        public static DataTable GetAllAppointmentWithApplicationIDAndTestType(
            int lDApplicationID, int testType)
        {
            DataTable dt = new DataTable();

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                SELECT *
                FROM TestAppointments AS TA
                WHERE TA.LocalDrivingLicenseApplicationID = @lDApplicationID
                AND TA.TestTypeID = @testType;";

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


        // Delete Test Appointment
        public static bool DeleteTestAppointment(int testAppointmentID)
        {
            int rowsAffected = 0;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                DELETE FROM TestAppointments
                WHERE TestAppointmentID = @TestAppointmentID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return rowsAffected > 0;
        }

        public static bool DoesApplicantTookATest(int lDApplicationID, int testType)
        {

            int NumOfTests = 0;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select count(*) from TestAppointments as TA 
                            where TA.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID and TestTypeID = @TestTypeID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", lDApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", testType);

            try
            {
                connection.Open();

                NumOfTests = (int)command.ExecuteScalar();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return NumOfTests > 0;

        }

        public static bool GetLastScheduledTestAppointment(int lDApplicationID, int testTypeID,ref int testAppointmentID,ref DateTime appointmentDate,
            ref decimal paidFees,ref int createdByUserID,ref bool isLocked,ref int? retakeTestApplicationID)
        {

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select Top 1 * from TestAppointments as TA 
                                where TA.LocalDrivingLicenseApplicationID =@lDApplicationID and TA.TestTypeID= @testTypeID
                                order by TA.TestAppointmentID desc;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@lDApplicationID", lDApplicationID);
            command.Parameters.AddWithValue("@testTypeID", testTypeID);
            bool isExist = false;
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    testAppointmentID = Convert.ToInt32(reader["TestAppointmentID"]);
                    appointmentDate = (DateTime)reader["AppointmentDate"];
                    paidFees = (decimal)reader["PaidFees"];
                    createdByUserID = (int)reader["CreatedByUserID"];
                    isLocked = (bool)reader["IsLocked"];
                    retakeTestApplicationID = reader["RetakeTestApplicationID"]==DBNull.Value?null: (int?)reader["RetakeTestApplicationID"];

                    isExist = true;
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

            return isExist;


        }

        public static bool Lock(int testAppointmentID)
        {
            int rowsAffected = 0;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                UPDATE TestAppointments
                SET
                    IsLocked = 1
                WHERE TestAppointmentID = @TestAppointmentID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);


            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return rowsAffected > 0;
        }
    }
}
