
using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsLicenseData
    {
        // Add New License
        public static int AddNewLicense(
            int applicationID,
            int driverID,
            int licenseClass,
            DateTime issueDate,
            DateTime expirationDate,
            string notes,
            decimal paidFees,
            bool isActive,
            byte issueReason,
            int? createdByUserID)
        {
            int licenseID = -1;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                INSERT INTO Licenses
                (
                    ApplicationID,
                    DriverID,
                    LicenseClass,
                    IssueDate,
                    ExpirationDate,
                    Notes,
                    PaidFees,
                    IsActive,
                    IssueReason,
                    CreatedByUserID
                )
                VALUES
                (
                    @ApplicationID,
                    @DriverID,
                    @LicenseClass,
                    @IssueDate,
                    @ExpirationDate,
                    @Notes,
                    @PaidFees,
                    @IsActive,
                    @IssueReason,
                    @CreatedByUserID
                );

                SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@DriverID", driverID);
            command.Parameters.AddWithValue("@LicenseClass", licenseClass);
            command.Parameters.AddWithValue("@IssueDate", issueDate);
            command.Parameters.AddWithValue("@ExpirationDate", expirationDate);

            command.Parameters.AddWithValue("@Notes",
                (object)notes ?? DBNull.Value);

            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@IsActive", isActive);
            command.Parameters.AddWithValue("@IssueReason", issueReason);

            command.Parameters.AddWithValue("@CreatedByUserID",
                (object)createdByUserID ?? DBNull.Value);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    licenseID = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return licenseID;
        }


        // Update License
        public static bool UpdateLicense(
            int licenseID,
            int applicationID,
            int driverID,
            int licenseClass,
            DateTime issueDate,
            DateTime expirationDate,
            string notes,
            decimal paidFees,
            bool isActive,
            byte issueReason,
            int? createdByUserID)
        {
            int rowsAffected = 0;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                UPDATE Licenses
                SET
                    ApplicationID = @ApplicationID,
                    DriverID = @DriverID,
                    LicenseClass = @LicenseClass,
                    IssueDate = @IssueDate,
                    ExpirationDate = @ExpirationDate,
                    Notes = @Notes,
                    PaidFees = @PaidFees,
                    IsActive = @IsActive,
                    IssueReason = @IssueReason,
                    CreatedByUserID = @CreatedByUserID
                WHERE LicenseID = @LicenseID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", licenseID);
            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@DriverID", driverID);
            command.Parameters.AddWithValue("@LicenseClass", licenseClass);
            command.Parameters.AddWithValue("@IssueDate", issueDate);
            command.Parameters.AddWithValue("@ExpirationDate", expirationDate);

            command.Parameters.AddWithValue("@Notes",
                (object)notes ?? DBNull.Value);

            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@IsActive", isActive);
            command.Parameters.AddWithValue("@IssueReason", issueReason);

            command.Parameters.AddWithValue("@CreatedByUserID",
                (object)createdByUserID ?? DBNull.Value);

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


        // Get License By ID
        public static bool GetLicenseInfoByID(
            int licenseID,
            ref int applicationID,
            ref int driverID,
            ref int licenseClass,
            ref DateTime issueDate,
            ref DateTime expirationDate,
            ref string notes,
            ref decimal paidFees,
            ref bool isActive,
            ref byte issueReason,
            ref int? createdByUserID)
        {
            bool isFound = false;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                SELECT *
                FROM Licenses
                WHERE LicenseID = @LicenseID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", licenseID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    applicationID =
                        Convert.ToInt32(reader["ApplicationID"]);

                    driverID =
                        Convert.ToInt32(reader["DriverID"]);

                    licenseClass =
                        Convert.ToInt32(reader["LicenseClass"]);

                    issueDate =
                        Convert.ToDateTime(reader["IssueDate"]);

                    expirationDate =
                        Convert.ToDateTime(reader["ExpirationDate"]);

                    notes = reader["Notes"] == DBNull.Value
                        ? null
                        : Convert.ToString(reader["Notes"]);

                    paidFees =
                        Convert.ToDecimal(reader["PaidFees"]);

                    isActive =
                        Convert.ToBoolean(reader["IsActive"]);

                    issueReason =
                        Convert.ToByte(reader["IssueReason"]);

                    createdByUserID =
                        reader["CreatedByUserID"] == DBNull.Value
                        ? (int?)null
                        : Convert.ToInt32(reader["CreatedByUserID"]);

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


        // Get All Licenses
        public static DataTable GetAllLicenses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Licenses;";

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


        // Delete License
        public static bool DeleteLicense(int licenseID)
        {
            int rowsAffected = 0;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
                DELETE FROM Licenses
                WHERE LicenseID = @LicenseID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", licenseID);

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


        // Get License By ApplicationID
        public static bool GetLicenseInfoByApplicationID(
            int applicationID,
            ref int licenseID,
            ref int driverID,
            ref int licenseClass,
            ref DateTime issueDate,
            ref DateTime expirationDate,
            ref string notes,
            ref decimal paidFees,
            ref bool isActive,
            ref byte issueReason,
            ref int? createdByUserID)
        {
            bool isFound = false;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
        SELECT *
        FROM Licenses
        WHERE ApplicationID = @ApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", applicationID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    licenseID = Convert.ToInt32(reader["LicenseID"]);

                    driverID = Convert.ToInt32(reader["DriverID"]);

                    licenseClass = Convert.ToInt32(reader["LicenseClass"]);

                    issueDate = Convert.ToDateTime(reader["IssueDate"]);

                    expirationDate = Convert.ToDateTime(reader["ExpirationDate"]);

                    notes = reader["Notes"] == DBNull.Value
                        ? null
                        : Convert.ToString(reader["Notes"]);

                    paidFees = Convert.ToDecimal(reader["PaidFees"]);

                    isActive = Convert.ToBoolean(reader["IsActive"]);

                    issueReason = Convert.ToByte(reader["IssueReason"]);

                    createdByUserID = reader["CreatedByUserID"] == DBNull.Value
                        ? (int?)null
                        : Convert.ToInt32(reader["CreatedByUserID"]);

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
