using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using DVLD_Business.People;

namespace DVLD_Business.Tests
{
    [TestClass]
    public class clsLocalDrivingLicenseApplicationTest
    {
        private const int ValidApplicationTypeID = 1;
        private const int ValidUserID = 1;
        private const int InitialLicenseClassID = 1;
        private const int UpdatedLicenseClassID = 2;

        private clsPerson CreateTestPerson()
        {
            var person = new clsPerson
            {
                NationalNo = "TST" + Guid.NewGuid().ToString("N").Substring(0, 8),
                FirstName = "Test",
                SecondName = "Person",
                ThirdName = "",
                LastName = "Save",
                Gendor = 1,
                Email = $"test_{Guid.NewGuid():N}@example.com",
                Phone = "1234567890",
                Address = "Test Address",
                DateOfBirth = new DateTime(1990, 1, 1),
                ImagePath = null,
                CountryID = 1
            };

            Assert.IsTrue(person.Save(), "Failed to create the test person.");
            Assert.IsTrue(person.PersonId > 0, "The person ID was not assigned.");

            return person;
        }

        private clsLocalDrivingLicenseApplication CreateTestApplication(
            int applicantPersonID,
            int licenseClassID = InitialLicenseClassID)
        {
            return new clsLocalDrivingLicenseApplication
            {
                ApplicationDate = DateTime.Now,
                ApplicantPersonID = applicantPersonID,
                ApplicationTypeID = ValidApplicationTypeID,
                ApplicationStatus = clsApplication.enApplicationStatus.New,
                PaidFees = 100m,
                UserID = ValidUserID,
                LicenseClassID = licenseClassID
            };
        }

        [TestMethod]
        public void Save_AddNew_ShouldReturnTrueAndAssignIDs()
        {
            // Arrange
            var person = CreateTestPerson();
            var application = CreateTestApplication(person.PersonId);

            // Act
            bool result = application.Save();

            // Assert
            Assert.IsTrue(result, "Save should succeed when adding a new application.");
            Assert.IsTrue(
                application.ApplicationID > 0,
                "ApplicationID should be assigned after saving.");

            Assert.IsTrue(
                application.LocalLicenseApplicationID > 0,
                "LocalLicenseApplicationID should be assigned after saving.");
        }

        [TestMethod]
        public void Save_Update_ShouldReturnTrueAndUpdateLicenseClassID()
        {
            // Arrange
            var person = CreateTestPerson();
            var application = CreateTestApplication(person.PersonId);

            Assert.IsTrue(application.Save(), "Initial save failed.");

            int originalApplicationID = application.ApplicationID;
            int originalLocalApplicationID = application.LocalLicenseApplicationID;

            application.LicenseClassID = UpdatedLicenseClassID;

            // Act
            bool result = application.Save();

            // Assert
            Assert.IsTrue(result, "Save should succeed when updating the application.");

            Assert.AreEqual(
                originalApplicationID,
                application.ApplicationID,
                "ApplicationID should not change during an update.");

            Assert.AreEqual(
                originalLocalApplicationID,
                application.LocalLicenseApplicationID,
                "LocalLicenseApplicationID should not change during an update.");

            Assert.AreEqual(
                UpdatedLicenseClassID,
                application.LicenseClassID,
                "LicenseClassID should reflect the updated value.");
        }

        [TestMethod]
        public void Save_AddNew_WhenBaseSaveFails_ShouldReturnFalse()
        {
            // Arrange
            var application = new clsLocalDrivingLicenseApplication
            {
                ApplicationDate = DateTime.Now,
                ApplicantPersonID = -1,
                ApplicationTypeID = -1,
                ApplicationStatus = clsApplication.enApplicationStatus.New,
                PaidFees = 100m,
                UserID = -1,
                LicenseClassID = InitialLicenseClassID
            };

            // Act
            bool result = application.Save();

            // Assert
            Assert.IsFalse(
                result,
                "Save should return false when the base application cannot be saved.");
        }

        [TestMethod]
        public void Save_AddNew_WhenLicenseClassIDIsInvalid_ShouldNotSucceed()
        {
            // Arrange
            var person = CreateTestPerson();
            var application = CreateTestApplication(
                person.PersonId,
                licenseClassID: -1);

            // Act
            bool result = application.Save();

            // Assert
            Assert.IsFalse(
                result,
                "Save should fail when the license class ID is invalid.");
        }
    }
}
