using DVLD_DataAccess.People;
using System;
using System.Data;

namespace DVLD_Business.People
{
    public class clsPerson
    {

        public enum enMode { AddNew = 0, Update = 1 };
        enMode _Mode = enMode.AddNew;
        public int PersonId { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { set; get; }
        public string SecondName { set; get; }
        public string ThirdName { set; get; }
        public string LastName { set; get; }
        public int Gendor { set; get; }
        public string Email { set; get; }
        public string Phone { set; get; }
        public string Address { set; get; }
        public DateTime DateOfBirth { set; get; }
        public string ImagePath { set; get; }
        public int CountryID { set; get; }
        public clsCountry CountryInfo;


        public string FullName
        {
            get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; }

        }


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
            Gendor = 0;

            _Mode = enMode.AddNew;

        }

        //Parameterized Constructor
        public clsPerson(int personId, string nationalNo, string firstName, string secondName, string thirdName, string lastName, string email, string phone, string address, DateTime dateOfBirth, string imagePath, int countryID, int gendor)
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
            CountryInfo = clsCountry.FindCountry(CountryID);
            Gendor = gendor;
            _Mode = enMode.Update;

        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    if (_UpdatePerson())
                    {
                        return true;
                    }
                    else
                        return false;

                default: return false;

            }

        }

        private bool _UpdatePerson()
        {
            bool isUpdated = clsPersonData.UpdatePerson(PersonId, NationalNo, FirstName, SecondName, ThirdName, LastName, Email
                            , Phone, Address, DateOfBirth, CountryID, ImagePath, Gendor);


            return isUpdated;
        }

        private bool _AddNewPerson()
        {
            PersonId = clsPersonData.AddNewPerson(NationalNo, FirstName, SecondName, ThirdName, LastName, Email
              , Phone, Address, DateOfBirth, CountryID, ImagePath, Gendor);
            return PersonId != -1;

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
            int countryID = -1, gendor = 0;

            if (clsPersonData.GetPersonById(ID, ref nationalNo, ref firstName, ref secondName, ref thirdName, ref lastName,
                ref email, ref phone, ref address, ref dateOfBirth, ref countryID, ref imagePath, ref gendor))
            {
                return new clsPerson(ID, nationalNo, firstName, secondName, thirdName, lastName,
                    email, phone, address, dateOfBirth, imagePath, countryID, gendor);
            }
            return null;

        }
        public static clsPerson Find(string NationalNo)
        {
            int ID = -1;
            string firstName = "";
            string secondName = "";
            string thirdName = "";
            string lastName = "";
            string email = "";
            string phone = "";
            string address = "";
            DateTime dateOfBirth = DateTime.Now;
            string imagePath = "";
            int countryID = -1, gendor = 0;

            if (clsPersonData.GetPersonByNationalNo(NationalNo, ref ID, ref firstName, ref secondName, ref thirdName, ref lastName,
                ref email, ref phone, ref address, ref dateOfBirth, ref countryID, ref imagePath, ref gendor))
            {
                return new clsPerson(ID, NationalNo, firstName, secondName, thirdName, lastName,
                    email, phone, address, dateOfBirth, imagePath, countryID, gendor);
            }
            return null;

        }

        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }
        public static string[] GetColumnsNameFromPeopleTable()
        {
            return clsPersonData.GetColumnsNameFromPeopleTable();
        }

        public static bool IsPersonExists(string nationalNo)
        {
            return clsPersonData.Find(nationalNo);
        }

        public static string[] GetAllCountries()
        {
            return clsPersonData.GetAllCountries();
        }
        public static DataTable GetCountries()
        {
            return clsPersonData.GetCountries();
        }

        public static bool DeletePerson(int ID)
        {

            return clsPersonData.DeletPerson(ID);
        }



    }
}
