using System;
using  DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsCountry
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }

        clsCountry()
        {
            CountryID = 0;
            CountryName = "";
        }
        clsCountry(int id,string name)
        {
            CountryID = id;
            CountryName = name;
        }

        public static clsCountry FindCountry(int ID)
        {

            string countryname = "";

             if(clsCountryDataAccess.FindCountry( ID, ref countryname))
                return new clsCountry(ID, countryname);
            else
                return null;


        }

    }
}
