
using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsTestData
    {

        // Add New Test
        public static int AddNewTest(
            int testAppointmentID,
            bool testResult,
            string notes,
            int createdByUserID)
        {
            int testID = -1;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                INSERT INTO Tests
                (
                    TestAppointmentID,
                    TestResult,
                    Notes,
                    CreatedByUserID
                )
                VALUES
                (
                    @TestAppointmentID,
                    @TestResult,
                    @Notes,
                    @CreatedByUserID
                );

                SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
            command.Parameters.AddWithValue("@TestResult", testResult);

            if (string.IsNullOrEmpty(notes.Trim()))
                command.Parameters.AddWithValue("@Notes",DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", notes);

            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    testID = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return testID;
        }


        // Update Test
        public static bool UpdateTest(
            int testID,
            int testAppointmentID,
            bool testResult,
            string notes,
            int createdByUserID)
        {
            int rowsAffected = 0;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                UPDATE Tests
                SET
                    TestAppointmentID = @TestAppointmentID,
                    TestResult = @TestResult,
                    Notes = @Notes,
                    CreatedByUserID = @CreatedByUserID
                WHERE TestID = @TestID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestID", testID);
            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
            command.Parameters.AddWithValue("@TestResult", testResult);
            command.Parameters.AddWithValue("@Notes",
                (object)notes ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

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


        // Get Test By ID
        public static bool GetTestInfoByID(
            int testID,
            ref int testAppointmentID,
            ref bool testResult,
            ref string notes,
            ref int createdByUserID)
        {
            bool isFound = false;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                SELECT *
                FROM Tests
                WHERE TestID = @TestID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestID", testID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    testAppointmentID =
                        Convert.ToInt32(reader["TestAppointmentID"]);

                    testResult = Convert.ToBoolean(reader["TestResult"]);

                    notes = reader["Notes"] == DBNull.Value
                        ? null
                        : Convert.ToString(reader["Notes"]);

                    createdByUserID =
                        Convert.ToInt32(reader["CreatedByUserID"]);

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


        // Get All Tests
        public static DataTable GetAllTests()
        {
            DataTable dt = new DataTable();

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Tests;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    dt.Load(reader);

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


        // Delete Test
        public static bool DeleteTest(int testID)
        {
            int rowsAffected = 0;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                DELETE FROM Tests
                WHERE TestID = @TestID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestID", testID);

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

        // Get Test By Test Appointment ID
        public static bool GetTestInfoByTestAppointmentID(
            int testAppointmentID,
            ref int testID,
            ref bool testResult,
            ref string notes,
            ref int createdByUserID)
        {
            bool isFound = false;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
        SELECT *
        FROM Tests
        WHERE TestAppointmentID = @TestAppointmentID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@TestAppointmentID", testAppointmentID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    testID = Convert.ToInt32(reader["TestID"]);

                    testResult = Convert.ToBoolean(reader["TestResult"]);

                    notes = reader["Notes"] == DBNull.Value
                        ? null
                        : Convert.ToString(reader["Notes"]);

                    createdByUserID =
                        Convert.ToInt32(reader["CreatedByUserID"]);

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
    }
}
