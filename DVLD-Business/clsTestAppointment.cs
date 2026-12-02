
using DVLD_Buisness;
using DVLD_DataAccess;
using System;
using System.Data;

namespace DVLD_Business
{
    public class clsTestAppointment
    {
        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode = enMode.AddNew;

        public int TestAppointmentID { get; set; }
        public clsTestType.enTestType TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int? RetakeTestApplicationID { get; set; }

        public clsTestType TestType()
        {
            return clsTestType.Find(TestTypeID);
        }
        public clsApplication RetakeTestApplicationInfo
        {
            get { return ((RetakeTestApplicationID == null) ? null : clsApplication.Find((int)RetakeTestApplicationID)); }
        }

        public clsLocalDrivingLicenseApplication LDApplicationInfo()
        {
            return clsLocalDrivingLicenseApplication.FindByID(LocalDrivingLicenseApplicationID);
        }



        // Default Constructor
        public clsTestAppointment()
        {
            TestAppointmentID = -1;
            TestTypeID = 0;
            LocalDrivingLicenseApplicationID = -1;
            AppointmentDate = DateTime.Now;
            PaidFees = 0;
            CreatedByUserID = -1;
            IsLocked = false;
            RetakeTestApplicationID = null;

            _Mode = enMode.AddNew;
        }


        // Parameterized Constructor
        public clsTestAppointment(
            int testAppointmentID,
            clsTestType.enTestType testTypeID,
            int localDrivingLicenseApplicationID,
            DateTime appointmentDate,
            decimal paidFees,
            int createdByUserID,
            bool isLocked,
            int? retakeTestApplicationID)
        {
            TestAppointmentID = testAppointmentID;
            TestTypeID = testTypeID;
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            AppointmentDate = appointmentDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;
            IsLocked = isLocked;
            RetakeTestApplicationID = retakeTestApplicationID;

            _Mode = enMode.Update;
        }


        // Save
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:

                    if (_AddNewTestAppointment())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }

                    return false;


                case enMode.Update:

                    return _UpdateTestAppointment();


                default:
                    return false;
            }
        }


        // Add New Test Appointment
        private bool _AddNewTestAppointment()
        {
            TestAppointmentID =
                clsTestAppointmentData.AddNewTestAppointment(
                    (int)TestTypeID,
                    LocalDrivingLicenseApplicationID,
                    AppointmentDate,
                    PaidFees,
                    CreatedByUserID,
                    IsLocked,
                    RetakeTestApplicationID
                );

            return TestAppointmentID != -1;
        }


        // Update Test Appointment
        private bool _UpdateTestAppointment()
        {
            return clsTestAppointmentData.UpdateTestAppointment(
                TestAppointmentID,
               (int)TestTypeID,
                LocalDrivingLicenseApplicationID,
                AppointmentDate,
                PaidFees,
                CreatedByUserID,
                IsLocked,
                RetakeTestApplicationID
            );
        }


        // Find By ID
        public static clsTestAppointment Find(int testAppointmentID)
        {
            int testTypeID = 0;
            int localDrivingLicenseApplicationID = -1;
            DateTime appointmentDate = DateTime.Now;
            decimal paidFees = 0;
            int createdByUserID = -1;
            bool isLocked = false;
            int? retakeTestApplicationID = null;

            if (clsTestAppointmentData.GetTestAppointmentInfoByID(
                testAppointmentID,
                ref testTypeID,
                ref localDrivingLicenseApplicationID,
                ref appointmentDate,
                ref paidFees,
                ref createdByUserID,
                ref isLocked,
                ref retakeTestApplicationID))
            {
                return new clsTestAppointment(
                    testAppointmentID,
                    (clsTestType.enTestType)testTypeID,
                    localDrivingLicenseApplicationID,
                    appointmentDate,
                    paidFees,
                    createdByUserID,
                    isLocked,
                    retakeTestApplicationID
                );
            }

            return null;
        }


        // Get All Appointments
        public static DataTable GetAllTestAppointments()
        {
            return clsTestAppointmentData.GetAllTestAppointments();
        }


        // Get All Appointments By Application ID And Test Type
        public static DataTable GetAllAppointmentWithApplicationIDAndTestType(
            int LDApplicationID,
            clsTestType.enTestType TestType)
        {
            return clsTestAppointmentData
                .GetAllAppointmentWithApplicationIDAndTestType(
                    LDApplicationID,
                    (int)TestType
                );
        }


        // Delete Appointment
        public static bool DeleteTestAppointment(int testAppointmentID)
        {
            return clsTestAppointmentData.DeleteTestAppointment(
                testAppointmentID
            );
        }

        public static bool DoesApplicantAlreadyTakeATest(int lDApplicationID, clsTestType.enTestType testType)
        {
            return clsTestAppointmentData.DoesApplicantTookATest(lDApplicationID, (int)testType);
        }

        /// <summary>
        /// Get the last testAppointment scheduled in this Local Driving Application according to test type
        /// </summary>
        public static clsTestAppointment GetLastScheduledTestAppointment(int lDApplicationID, clsTestType.enTestType testTypeID)
        {
            int testAppointmentID = -1;
            DateTime appointmentDate = DateTime.Now;
            decimal paidFees = 0;
            int createdByUserID = -1;
            bool isLocked = false;
            int? retakeTestApplicationID = null;
            if (clsTestAppointmentData.GetLastScheduledTestAppointment(lDApplicationID, (int)testTypeID,
                ref testAppointmentID,
                ref appointmentDate,
                ref paidFees,
                ref createdByUserID
                , ref isLocked,
                ref retakeTestApplicationID))
            {
                return new clsTestAppointment(testAppointmentID, testTypeID, lDApplicationID, appointmentDate,
                    paidFees, createdByUserID, isLocked, retakeTestApplicationID);
            }
            else
                return null;

        }

        /// <summary>
        /// change the status IsLocked to true 
        /// </summary>
        public bool Lock()
        {
            return clsTestAppointmentData.Lock(TestAppointmentID);
        }
    }
}
