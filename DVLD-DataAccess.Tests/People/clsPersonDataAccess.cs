using Microsoft.VisualStudio.TestTools.UnitTesting;
using DVLD_DataAccess.People;

namespace DVLD_DataAccess.Tests.People
{
    [TestClass]
    public sealed class clsPersonDataAccess
    {
        [TestMethod]
        public void GetPersonById_WhenPersonExists_ShouldReturnTrue()
        {
            // Arrange
            int personID = 1;

            string nationalNo = "";
            string firstName = "";
            string secondName = "";
            string thirdName = "";
            string lastName = "";
            string email = "";
            string phone = "";
            string address = "";
            DateTime dateOfBirth = DateTime.Now;
            int countryID = -1;
            string imagePath = "";

            // Act
            bool result = DVLD_DataAccess.People.clsPersonDataAccess.GetPersonById(
                personID,
                ref nationalNo,
                ref firstName,
                ref secondName,
                ref thirdName,
                ref lastName,
                ref email,
                ref phone,
                ref address,
                ref dateOfBirth,
                ref countryID,
                ref imagePath);

            // Assert
            Assert.IsTrue(result);
        }
    }
}
