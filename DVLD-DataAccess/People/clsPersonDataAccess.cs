using System;
using System.Data.SqlClient;
using System.Net;
using System.Security.Policy;

namespace DVLD_DataAccess.People
{
    public class clsPersonDataAccess
    {
        public static bool GetPersonById(int ID,ref string NationalNo,ref string FirstName,ref string SecondName,
            ref string ThirdName,
            ref string LastName,
            ref string Email,
            ref string Phone,
            ref string Address,
            ref DateTime DateOfBirth,
            ref int CountryID,
            ref string ImagePath)
        {

            SqlConnection connection = new SqlConnection(DVLD_DataAccess.clsDataAccessSettings.ConnectionString);

            string query = @"select * from People Where PersonID = @PersonID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("PersonID", ID);


            bool isFound = false;

            try
            {

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    NationalNo = (string)reader["NationalNo"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    Email = (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    Address = (string)reader["Address"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    ImagePath = (reader["ImagePath"] != DBNull.Value) ? (string)reader["ImagePath"] : "";
                    CountryID = (int)reader["NationalityCountryID"];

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
    }
}
