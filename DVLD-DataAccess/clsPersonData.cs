using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Security.Policy;


namespace DVLD_DataAccess.People
{
    public class clsPersonData
    {
        public static bool GetPersonById(int ID, ref string NationalNo, ref string FirstName, ref string SecondName,
            ref string ThirdName,
            ref string LastName,
            ref string Email,
            ref string Phone,
            ref string Address,
            ref DateTime DateOfBirth,
            ref int CountryID,
            ref string ImagePath, ref int Gendor)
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
                    ThirdName = (reader["ThirdName"] != DBNull.Value) ? (string)reader["ThirdName"] : "";
                    LastName = (string)reader["LastName"];
                    Email = reader["Email"] == DBNull.Value ? "" : (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    Address = (string)reader["Address"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    ImagePath = (reader["ImagePath"] != DBNull.Value) ? (string)reader["ImagePath"] : "";
                    CountryID = (int)reader["NationalityCountryID"];
                    Gendor = (byte)reader["Gendor"];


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

            string query = @"SELECT People.PersonID, People.NationalNo,
              People.FirstName, People.SecondName, People.ThirdName, People.LastName,
			  People.DateOfBirth, People.Gendor,  
				  CASE
                  WHEN People.Gendor = 0 THEN 'Male'

                  ELSE 'Female'

                  END as GendorCaption ,
			  People.Address, People.Phone, People.Email, 
              People.NationalityCountryID, Countries.CountryName, People.ImagePath
              FROM            People INNER JOIN
                         Countries ON People.NationalityCountryID = Countries.CountryID
                ORDER BY People.FirstName";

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

        public static bool Find(string nationalNo)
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
                connection.Close();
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
            DataTable dt = new DataTable();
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

        public static int AddNewPerson(string NationalNo, string FirstName, string SecondName,
             string ThirdName,
             string LastName,
             string Email,
             string Phone,
             string Address,
             DateTime DateOfBirth,
             int CountryID,
             string ImagePath, int Gendor)
        {
            int ID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO [dbo].[People]
   ([NationalNo],[FirstName],[SecondName],[ThirdName],[LastName],[DateOfBirth],[Gendor],[Address],[Phone],[Email],[NationalityCountryID],[ImagePath])
VALUES
   (@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName,@DateOfBirth,@Gendor,@Address,@Phone,@Email,@NationalityCountryID,@ImagePath);
SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@SecondName", SecondName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            cmd.Parameters.AddWithValue("@Gendor", Gendor);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            cmd.Parameters.AddWithValue("@NationalityCountryID", CountryID);

            if (string.IsNullOrEmpty(ThirdName))
                cmd.Parameters.AddWithValue("@ThirdName", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ThirdName", ThirdName);

            if (string.IsNullOrEmpty(Email))
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Email", Email);

            if (string.IsNullOrEmpty(ImagePath))
                cmd.Parameters.AddWithValue("@ImagePath", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ImagePath", ImagePath);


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

        public static bool UpdatePerson(int personId, string nationalNo, string firstName, string secondName, string thirdName, string lastName, string email, string phone, string address, DateTime dateOfBirth, int countryID, string imagePath, int gendor)
        {
            int rowsAffected = 0;

            string query = @"
                UPDATE People
                SET NationalNo = @NationalNo,
                    FirstName = @FirstName,
                    SecondName = @SecondName,
                    ThirdName = @ThirdName,
                    LastName = @LastName,
                    Email = @Email,
                    Phone = @Phone,
                    Address = @Address,
                    DateOfBirth = @DateOfBirth,
                    NationalityCountryID = @NationalityCountryID,
                    ImagePath = @ImagePath,
                    Gendor = @Gendor
                WHERE PersonID = @PersonID;";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", personId);
            command.Parameters.AddWithValue("@NationalNo", nationalNo);
            command.Parameters.AddWithValue("@FirstName", firstName);
            command.Parameters.AddWithValue("@SecondName", secondName);
            command.Parameters.AddWithValue("@LastName", lastName);
            command.Parameters.AddWithValue("@Phone", phone);
            command.Parameters.AddWithValue("@Address", address);
            command.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
            command.Parameters.AddWithValue("@NationalityCountryID", countryID);
            command.Parameters.AddWithValue("@Gendor", gendor);

            // Nullable fields
            if (string.IsNullOrWhiteSpace(thirdName))
                command.Parameters.AddWithValue("@ThirdName", DBNull.Value);
            else
                command.Parameters.AddWithValue("@ThirdName", thirdName);

            if (string.IsNullOrWhiteSpace(email))
                command.Parameters.AddWithValue("@Email", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Email", email);

            if (string.IsNullOrWhiteSpace(imagePath))
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
            else
                command.Parameters.AddWithValue("@ImagePath", imagePath);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception)
            {
                connection.Close();
                return false;
            }


            return (rowsAffected > 0);
        }

        public static bool DeletPerson(int ID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"DELETE FROM People
                                  WHERE PersonID = @PersonID ;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", ID);
            int numberOfRowAffected=0;

            try
            {
                connection.Open();
                numberOfRowAffected = command.ExecuteNonQuery();

                connection.Close();
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }

            return  numberOfRowAffected > 0;
        }

        public static bool GetPersonByNationalNo(string nationalNo, ref int id, ref string firstName, ref string secondName, ref string thirdName, ref string lastName, ref string email, ref string phone, ref string address, ref DateTime dateOfBirth, ref int countryID, ref string imagePath, ref int gendor)
        {
            SqlConnection connection = new SqlConnection(DVLD_DataAccess.clsDataAccessSettings.ConnectionString);

            string query = @"select * from People Where NationalNo = @NationalNo;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("NationalNo", nationalNo);


            bool isFound = false;

            try
            {

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    id = (int)reader["PersonID"];
                    firstName = (string)reader["FirstName"];
                    secondName = (string)reader["SecondName"];
                    thirdName = (reader["ThirdName"] != DBNull.Value) ? (string)reader["ThirdName"] : "";
                    lastName = (string)reader["LastName"];
                    email = reader["Email"] == DBNull.Value ? "" : (string)reader["Email"];
                    phone = (string)reader["Phone"];
                    address = (string)reader["Address"];
                    dateOfBirth = (DateTime)reader["DateOfBirth"];
                    imagePath = (reader["ImagePath"] != DBNull.Value) ? (string)reader["ImagePath"] : "";
                    countryID = (int)reader["NationalityCountryID"];
                    gendor = (byte)reader["Gendor"];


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
