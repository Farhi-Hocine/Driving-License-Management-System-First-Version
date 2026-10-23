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


    }
}

