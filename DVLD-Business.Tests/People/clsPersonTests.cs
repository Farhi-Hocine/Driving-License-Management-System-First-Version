using Microsoft.VisualStudio.TestTools.UnitTesting;
using DVLD_Business.People;

namespace DVLD_Business.Tests.People
{
    [TestClass]
    public class clsPersonTests
    {
        [TestMethod]
        public void Find_WhenPersonExists_ShouldReturnCorrectPerson()
        {
            // Arrange
            int personID = 1;

            // Act
            clsPerson person = clsPerson.Find(personID);

            // Assert
            Assert.IsNotNull(person);
        }

        [TestMethod]

        public void Find_WhenPersonNotExists_ShouldReturnNull()
        {
            // Arrange
            int personID = 2;

            // Act
            clsPerson person = clsPerson.Find(personID);

            // Assert
            Assert.IsNull(person);
        }

    }
}