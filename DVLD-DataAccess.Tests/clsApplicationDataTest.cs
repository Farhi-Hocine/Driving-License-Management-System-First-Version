namespace DVLD_DataAccess.Tests;

[TestClass]
public class clsApplicationDataTest
{
    [TestClass]
    public class ApplicationDataTests
    {
        [TestMethod]
        public void GetApplicationByID_ExistingID_ReturnsTrueAndApplicationData()
        {
            // Arrange
            int applicationID = 110;

            DateTime applicationDate = DateTime.MinValue;
            int applicantPersonID = -1;
            int applicationTypeID = -1;
            byte applicationStatus = 0;
            decimal paidFees = -1;
            int userID = -1;

            // Act
            bool isFound = clsApplicationData.GetApplicationByID(
                applicationID,
                ref applicationDate,
                ref applicantPersonID,
                ref applicationTypeID,
                ref applicationStatus,
                ref paidFees,
                ref userID);

            // Assert
            Assert.IsTrue(isFound, "The application should exist.");

            Assert.AreNotEqual(
                DateTime.MinValue,
                applicationDate,
                "The application date should be populated.");

            Assert.IsTrue(
                applicantPersonID > 0,
                "The applicant person ID should be valid.");

            Assert.IsTrue(
                applicationTypeID > 0,
                "The application type ID should be valid.");

            Assert.IsTrue(
                applicationStatus > 0,
                "The application status should be populated.");

            Assert.IsTrue(
                paidFees >= 0,
                "The paid fees should be non-negative.");

            Assert.IsTrue(
                userID > 0,
                "The created-by user ID should be valid.");
        }


        [TestMethod]
        public void GetApplicationByID_NonExistingID_ReturnsFalse()
        {
            // Arrange
            int applicationID = -1;

            DateTime applicationDate = DateTime.MinValue;
            int applicantPersonID = -1;
            int applicationTypeID = -1;
            byte applicationStatus = 0;
            decimal paidFees = -1;
            int userID = -1;

            // Act
            bool isFound = clsApplicationData.GetApplicationByID(
                applicationID,
                ref applicationDate,
                ref applicantPersonID,
                ref applicationTypeID,
                ref applicationStatus,
                ref paidFees,
                ref userID);

            // Assert
            Assert.IsFalse(
                isFound,
                "The method should return false for a nonexistent application.");
        }


        [TestMethod]
        public void GetApplicationByID_ExistingID_UpdatesAllRefParameters()
        {
            // Arrange
            int applicationID = 111;

            DateTime applicationDate = DateTime.MinValue;
            int applicantPersonID = 0;
            int applicationTypeID = 0;
            byte applicationStatus = 0;
            decimal paidFees = 0;
            int userID = 0;

            // Act
            bool isFound = clsApplicationData.GetApplicationByID(
                applicationID,
                ref applicationDate,
                ref applicantPersonID,
                ref applicationTypeID,
                ref applicationStatus,
                ref paidFees,
                ref userID);

            // Assert
            Assert.IsTrue(isFound);

            Assert.AreNotEqual(DateTime.MinValue, applicationDate);
            Assert.AreNotEqual(0, applicantPersonID);
            Assert.AreNotEqual(0, applicationTypeID);
            Assert.AreNotEqual(0, applicationStatus);
            Assert.AreNotEqual(0, userID);
        }

        //--------------------------------------------------------------------


        [TestMethod]
        public void AddNewApplication_ShouldReturnNewID_AndPersistData()
        {
            // Arrange
            DateTime applicationDate = DateTime.Now;
            int applicantPersonID = 1; // Ensure this is a valid PersonID in your test DB
            int applicationTypeID = 1; // Ensure this is a valid ApplicationTypeID in your test DB
            int applicationStatus = 1; // Use a valid status
            decimal paidFees = 100.50m;
            int userID = 1; // Ensure this is a valid UserID in your test DB

            // Act
            int newId = DVLD_DataAccess.clsApplicationData.AddNewApplication(
                applicationDate,
                applicantPersonID,
                applicationTypeID,
                applicationStatus,
                paidFees,
                userID);

            // Assert
            Assert.IsTrue(newId > 0, "AddNewApplication should return a positive new ID.");

            // Verify the inserted record
            DateTime dbApplicationDate = DateTime.MinValue;
            int dbApplicantPersonID = -1;
            int dbApplicationTypeID = -1;
            byte dbApplicationStatus = 0;
            decimal dbPaidFees = -1;
            int dbUserID = -1;

            bool found = DVLD_DataAccess.clsApplicationData.GetApplicationByID(
                newId,
                ref dbApplicationDate,
                ref dbApplicantPersonID,
                ref dbApplicationTypeID,
                ref dbApplicationStatus,
                ref dbPaidFees,
                ref dbUserID);

            Assert.IsTrue(found, "Inserted application was not found.");
            Assert.AreEqual(applicantPersonID, dbApplicantPersonID, "ApplicantPersonID mismatch.");
            Assert.AreEqual(applicationTypeID, dbApplicationTypeID, "ApplicationTypeID mismatch.");
            Assert.AreEqual((byte)applicationStatus, dbApplicationStatus, "ApplicationStatus mismatch.");
            Assert.AreEqual(paidFees, dbPaidFees, "PaidFees mismatch.");
            Assert.AreEqual(userID, dbUserID, "UserID mismatch.");

            // Optional: Clean up (delete the inserted application)
            bool deleted = DVLD_DataAccess.clsApplicationData.DeleteApplication(newId);
            Assert.IsTrue(deleted, "Cleanup failed: could not delete test application.");
        }

        [TestMethod]
        public void UpdateApplication_ShouldUpdateFieldsAndReturnTrue()
        {
            // Arrange: Insert a new application to update
            DateTime originalDate = DateTime.Now.AddDays(-2);
            int applicantPersonID = 1; // Use a valid PersonID in your test DB
            int applicationTypeID = 1; // Use a valid ApplicationTypeID
            int applicationStatus = 1;
            decimal paidFees = 50.00m;
            int userID = 1; // Use a valid UserID

            int applicationID = DVLD_DataAccess.clsApplicationData.AddNewApplication(
                originalDate,
                applicantPersonID,
                applicationTypeID,
                applicationStatus,
                paidFees,
                userID);

            Assert.IsTrue(applicationID > 0, "Failed to insert application for update test.");

            try
            {
                // Act: Update the application
                DateTime newDate = DateTime.Now;
                int newApplicantPersonID = applicantPersonID;
                int newApplicationTypeID = applicationTypeID;
                int newApplicationStatus = 2;
                decimal newPaidFees = 75.25m;

                bool updated = DVLD_DataAccess.clsApplicationData.UpdateApplication(
                    applicationID,
                    newApplicantPersonID,
                    newApplicationTypeID,
                    newApplicationStatus,
                    newPaidFees);

                // Assert: Update should succeed
                Assert.IsTrue(updated, "UpdateApplication should return true for existing record.");

                // Verify: Fetch and check updated fields
                DateTime dbApplicationDate = DateTime.MinValue;
                int dbApplicantPersonID = -1;
                int dbApplicationTypeID = -1;
                byte dbApplicationStatus = 0;
                decimal dbPaidFees = -1;
                int dbUserID = -1;

                bool found = DVLD_DataAccess.clsApplicationData.GetApplicationByID(
                    applicationID,
                    ref dbApplicationDate,
                    ref dbApplicantPersonID,
                    ref dbApplicationTypeID,
                    ref dbApplicationStatus,
                    ref dbPaidFees,
                    ref dbUserID);

                Assert.IsTrue(found, "Updated application was not found.");
                Assert.AreEqual(newApplicantPersonID, dbApplicantPersonID, "ApplicantPersonID was not updated.");
                Assert.AreEqual(newApplicationTypeID, dbApplicationTypeID, "ApplicationTypeID was not updated.");
                Assert.AreEqual((byte)newApplicationStatus, dbApplicationStatus, "ApplicationStatus was not updated.");
                Assert.AreEqual(newPaidFees, dbPaidFees, "PaidFees was not updated.");
            }
            finally
            {
                // Cleanup: Remove the test record
                bool deleted = DVLD_DataAccess.clsApplicationData.DeleteApplication(applicationID);
                Assert.IsTrue(deleted, "Cleanup failed: could not delete test application.");
            }
        }
    }
}

