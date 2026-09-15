using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess.People
{
    public class clsPersonDataAccess
    {
        public static bool GetPersonById(int ID, ref string NationalNo, ref string FirstName, ref string SecondName,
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

        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(DVLD_DataAccess.clsDataAccessSettings.ConnectionString);

            string query = @"select * from People;";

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
                dt = null;
            }
            finally
            {
                connection.Close();

            }
            return dt;
        }

        public static string[] GetColumnsNameFromPeopleTable()
        {

            string[] columnNames = new string[13];
            SqlConnection connection = new SqlConnection(DVLD_DataAccess.clsDataAccessSettings.ConnectionString);

            string query = @"SELECT COLUMN_NAME
                                    FROM INFORMATION_SCHEMA.COLUMNS
                                    WHERE TABLE_SCHEMA = 'dbo'
                                      AND TABLE_NAME = 'People'
                                      AND COLUMN_NAME NOT IN (
                                          'ImagePath',
                                          'NationalityCountryID',
                                          'DateOfBirth'
                                      )
                                    ORDER BY ORDINAL_POSITION;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                int i = 1;
                columnNames[0] = "None";
                while (reader.Read())
                {
                    columnNames[i] = (string)reader["COLUMN_NAME"];
                    i++;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                columnNames = null;
            }
            finally
            {
                connection.Close();

            }
            return columnNames;
        }

        public static bool IsPersonExists(string nationalNo)
        {
            SqlConnection connection = new SqlConnection(DVLD_DataAccess.clsDataAccessSettings.ConnectionString);

            string qurery = @"
                        IF EXISTS (SELECT 1 FROM People WHERE NationalNo = @nationalNo)
                        BEGIN
                            SELECT 1;
                        END
                        ELSE
                        BEGIN
                            SELECT 0;
                        END";
            SqlCommand command = new SqlCommand(qurery, connection);

            command.Parameters.AddWithValue("@nationalNo", nationalNo);
            bool IsExist = false;

            try
            {
                connection.Open();
                int res = (int)command.ExecuteScalar();
                IsExist = (res == 1) ? true : false;

                
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close( );
            }
            return IsExist;
        }

        public static string[] GetAllCountries()
        {
            string[] Countries = null;
            SqlConnection connection = new SqlConnection(DVLD_DataAccess.clsDataAccessSettings.ConnectionString);

            string query = @"select CountryName from Countries;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                //Get the number of Countries
                int i = 0;
                Countries = new string[194];

                while (reader.Read())
                {
                    Countries[i] = (string)reader["CountryName"];
                    i++;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Countries = null;
            }
            finally
            {
                connection.Close();

            }
            return Countries;
        }
        public static DataTable GetCountries()
        {
            DataTable dt= new DataTable();
            SqlConnection connection = new SqlConnection(DVLD_DataAccess.clsDataAccessSettings.ConnectionString);

            string query = @"select * from Countries;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

               dt.Load(reader);

                reader.Close();
            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                connection.Close();

            }
            return dt;
        }
    }
}
