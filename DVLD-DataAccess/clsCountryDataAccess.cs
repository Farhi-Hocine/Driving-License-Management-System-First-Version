using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DVLD_DataAccess;

namespace DVLD_DataAccess
{
    public class clsCountryDataAccess
    {
        public static bool FindCountry(int ID,ref string countryname)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select * from Countries where CountryID = @CountryID;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@CountryID", ID);
            bool isComplete = false;

            try
            {
                connection.Open();
                 SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    countryname = (string)reader["CountryName"];
                    isComplete = true;
                }

            }catch (Exception ex)
            {
                //
            }
            finally
            {
                connection.Close( );
            }

            return isComplete;
        }
    }
}
