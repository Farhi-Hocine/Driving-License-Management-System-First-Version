
using DVLD_Business.People;
using DVLD_DataAccess;
using System;
using System.Data;

namespace DVLD_Business
{
    public class clsDriver
    {
        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode = enMode.AddNew;

        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }

        public clsPerson PersonInfo { get; set; }


        // Default Constructor
        public clsDriver()
        {
            DriverID = -1;
            PersonID = -1;
            CreatedByUserID = -1;
            CreatedDate = DateTime.Now;
            PersonInfo = null;

            _Mode = enMode.AddNew;
        }


        // Parameterized Constructor
        public clsDriver(
            int driverID,
            int personID,
            int createdByUserID,
            DateTime createdDate)
        {
            DriverID = driverID;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            CreatedDate = createdDate;
            PersonInfo = clsPerson.Find(PersonID);

            _Mode = enMode.Update;
        }


        // Save
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:

                    if (_AddNewDriver())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }

                    return false;

                case enMode.Update:

                    return _UpdateDriver();

                default:
                    return false;
            }
        }


        // Add New Driver
        private bool _AddNewDriver()
        {
            DriverID = clsDriverData.AddNewDriver(
                PersonID,
                CreatedByUserID,
                CreatedDate
            );

            return DriverID != -1;
        }


        // Update Driver
        private bool _UpdateDriver()
        {
            return clsDriverData.UpdateDriver(
                DriverID,
                PersonID,
                CreatedByUserID,
                CreatedDate
            );
        }


        // Find Driver By ID
        public static clsDriver Find(int driverID)
        {
            int personID = -1;
            int createdByUserID = -1;
            DateTime createdDate = DateTime.Now;

            if (clsDriverData.GetDriverInfoByID(
                driverID,
                ref personID,
                ref createdByUserID,
                ref createdDate))
            {
                return new clsDriver(
                    driverID,
                    personID,
                    createdByUserID,
                    createdDate
                );
            }

            return null;
        }


        // Get All Drivers
        public static DataTable GetAllDrivers()
        {
            return clsDriverData.GetAllDrivers();
        }


        // Delete Driver
        public static bool DeleteDriver(int driverID)
        {
            return clsDriverData.DeleteDriver(driverID);
        }

        // Find Driver By PersonID
        public static clsDriver FindByPersonID(int personID)
        {
            int driverID = -1;
            int createdByUserID = -1;
            DateTime createdDate = DateTime.Now;

            if (clsDriverData.GetDriverInfoByPersonID(
                personID,
                ref driverID,
                ref createdByUserID,
                ref createdDate))
            {
                return new clsDriver(
                    driverID,
                    personID,
                    createdByUserID,
                    createdDate
                );
            }

            return null;
        }

        public static bool IsThisPersonADriver(int PersonID)
        {
            return FindByPersonID(PersonID) != null;
        }

    }
}
