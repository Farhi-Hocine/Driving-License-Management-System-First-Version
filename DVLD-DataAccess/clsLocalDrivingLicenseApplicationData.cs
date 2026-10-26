using System;
using System.Collections.Generic;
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
    }
}
