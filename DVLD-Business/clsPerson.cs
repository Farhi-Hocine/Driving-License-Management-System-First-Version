using DVLD_DataAccess.People;
using System;
using System.Data;

namespace DVLD_Business.People
{
    public class clsPerson
    {

        public int PersonId { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { set; get; }
        public string SecondName { set; get; }
        public string ThirdName { set; get; }
        public string LastName { set; get; }
        public string Email { set; get; }
        public string Phone { set; get; }
        public string Address { set; get; }
        public DateTime DateOfBirth { set; get; }
        public string ImagePath { set; get; }
        public int CountryID { set; get; }


        //Default Constructor
        public clsPerson()
        {
            PersonId = -1;
            NationalNo = "";
            FirstName = string.Empty;
            SecondName = string.Empty;
            ThirdName = string.Empty;
            LastName = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            Address = string.Empty;
            DateOfBirth = DateTime.MinValue;
            ImagePath = string.Empty;
            CountryID = -1;
        }

        //Parameterized Constructor
        public clsPerson(int personId, string nationalNo, string firstName, string secondName, string thirdName, string lastName, string email, string phone, string address, DateTime dateOfBirth, string imagePath, int countryID)
        {
            PersonId = personId;
            NationalNo = nationalNo;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            Address = address;
            DateOfBirth = dateOfBirth;
            ImagePath = imagePath;
            CountryID = countryID;
        }
        public static clsPerson Find(int ID)
        {
            string nationalNo = "";
            string firstName = "";
            string secondName = "";
            string thirdName = "";
            string lastName = "";
            string email = "";
            string phone = "";
            string address = "";
            DateTime dateOfBirth = DateTime.Now;
            string imagePath = "";
            int countryID = -1;

            if (clsPersonDataAccess.GetPersonById(ID, ref nationalNo, ref firstName, ref secondName, ref thirdName, ref lastName,
                ref email, ref phone, ref address, ref dateOfBirth, ref countryID, ref imagePath))
            {
                return new clsPerson(ID, nationalNo, firstName, secondName, thirdName, lastName,
                    email, phone, address, dateOfBirth, imagePath, countryID);
            }
            return null;

        }

        public static DataTable GetAllPeople()
        {
            return clsPersonDataAccess.GetAllPeople();
        }
        public static string[] GetColumnsNameFromPeopleTable()
        {
            return clsPersonDataAccess.GetColumnsNameFromPeopleTable();
        }

        public static bool IsPersonExists(string nationalNo)
        {
            return clsPersonDataAccess.IsPersonExists(nationalNo);
        }

        public static string[] GetAllCountries()
        {
            return clsPersonDataAccess.GetAllCountries();
        }
        public static DataTable GetCountries()
        {
            return clsPersonDataAccess.GetCountries();
        }



    }
}
