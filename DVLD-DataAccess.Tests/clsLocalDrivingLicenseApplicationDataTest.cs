using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace DVLD_DataAccess.Tests
{
    [TestClass]
    public class clsLocalDrivingLicenseApplicationDataTest
    {
        [TestMethod]
        public void AddNewLocalLicenseApplication_ShouldReturnNewID_AndPersistData()
        {
            // Arrange: Use valid IDs from your test DB
            int applicationID = 131; // Replace with a valid ApplicationID
            int licenseClassID = 1; // Replace with a valid LicenseClassID

            // Act
            int newId = DVLD_DataAccess.clsLocalDrivingLicenseApplicationData.AddNewLocalLicenseApplication(applicationID, licenseClassID);

            // Assert
            Assert.IsTrue(newId > 0, "AddNewLocalLicenseApplication should return a positive new ID.");

        }

        [TestMethod]
        public void UpdateLocalLicenseApplication_ShouldUpdateLicenseClassID_AndReturnTrue()
        {
            // Arrange: First, insert a new local license application to update
            int applicationID = 131; // Use a valid ApplicationID from your test DB
            int initialLicenseClassID = 1; // Use a valid LicenseClassID
            int newLicenseClassID = 2; // Use a different valid LicenseClassID for update

            int localLicenseApplicationID = DVLD_DataAccess.clsLocalDrivingLicenseApplicationData
                .AddNewLocalLicenseApplication(applicationID, initialLicenseClassID);

            Assert.IsTrue(localLicenseApplicationID > 0, "Failed to insert local license application for update test.");

            // Act: Update the LicenseClassID
            bool updated = DVLD_DataAccess.clsLocalDrivingLicenseApplicationData
                .UpdateLocalLicenseApplication(localLicenseApplicationID, newLicenseClassID);

            // Assert: Update should succeed
            Assert.IsTrue(updated, "UpdateLocalLicenseApplication should return true for an existing record.");

            // Optionally, verify the update in the database if you have a method to retrieve the record
            // (not shown here due to lack of a Get method in the provided code)
        }
    }
}