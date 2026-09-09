using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business.People
{
    internal class clsPerson
    {

        public  int PersonId { get; set; }
        public  int NationalNo { get; set; }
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
            NationalNo = -1;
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



    }
}
