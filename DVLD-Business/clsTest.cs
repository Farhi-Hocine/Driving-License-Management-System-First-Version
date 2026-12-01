
using DVLD_DataAccess;
using System;
using System.Data;

namespace DVLD_Business
{
    public class clsTest
    {
        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode = enMode.AddNew;

        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }


        // Default Constructor
        public clsTest()
        {
            TestID = -1;
            TestAppointmentID = -1;
            TestResult = false;
            Notes = null;
            CreatedByUserID = -1;

            _Mode = enMode.AddNew;
        }


        // Parameterized Constructor
        public clsTest(
            int testID,
            int testAppointmentID,
            bool testResult,
            string notes,
            int createdByUserID)
        {
            TestID = testID;
            TestAppointmentID = testAppointmentID;
            TestResult = testResult;
            Notes = notes;
            CreatedByUserID = createdByUserID;

            _Mode = enMode.Update;
        }


        // Save
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:

                    if (_AddNewTest())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }

                    return false;


                case enMode.Update:

                    return _UpdateTest();


                default:
                    return false;
            }
        }


        // Add New Test
        private bool _AddNewTest()
        {
            TestID = clsTestData.AddNewTest(
                TestAppointmentID,
                TestResult,
                Notes,
                CreatedByUserID
            );

            return TestID != -1;
        }


        // Update Test
        private bool _UpdateTest()
        {
            return clsTestData.UpdateTest(
                TestID,
                TestAppointmentID,
                TestResult,
                Notes,
                CreatedByUserID
            );
        }


        // Find Test By ID
        public static clsTest Find(int testID)
        {
            int testAppointmentID = -1;
            bool testResult = false;
            string notes = null;
            int createdByUserID = -1;

            if (clsTestData.GetTestInfoByID(
                testID,
                ref testAppointmentID,
                ref testResult,
                ref notes,
                ref createdByUserID))
            {
                return new clsTest(
                    testID,
                    testAppointmentID,
                    testResult,
                    notes,
                    createdByUserID
                );
            }

            return null;
        }


        // Get All Tests
        public static DataTable GetAllTests()
        {
            return clsTestData.GetAllTests();
        }


        // Delete Test
        public static bool DeleteTest(int testID)
        {
            return clsTestData.DeleteTest(testID);
        }

        public static clsTest FindByTestAppointmentID(int TestAppointmentID)
        {
            int testID = -1;
            bool testResult = false;
            string notes = null;
            int createdByUserID = -1;

            if (clsTestData.GetTestInfoByTestAppointmentID(
                TestAppointmentID,
                ref testID,
                ref testResult,
                ref notes,
                ref createdByUserID))
            {
                return new clsTest(
                    testID,
                    TestAppointmentID,
                    testResult,
                    notes,
                    createdByUserID
                );
            }

            return null;
        }
    }
}
