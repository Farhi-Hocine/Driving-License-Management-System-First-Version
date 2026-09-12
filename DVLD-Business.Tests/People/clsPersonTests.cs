using DVLD_Business.People;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Data;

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

        [TestMethod]
        public void GetAllPeople_HasRows()
        {
            // Arrange

            // Act

            DataTable dt = DVLD_DataAccess.People.clsPersonDataAccess.GetAllPeople();

            // Assert
            Assert.IsTrue(dt.Rows.Count > 0);
        }

        [TestMethod]
        public void GetAllPeople_ContainsExpectedColumns()
        {
            // Act
            DataTable dt = DVLD_DataAccess.People.clsPersonDataAccess.GetAllPeople();

            // Assert
            Assert.IsTrue(dt.Columns.Contains("PersonID"));
            Assert.IsTrue(dt.Columns.Contains("NationalNo"));
            Assert.IsTrue(dt.Columns.Contains("FirstName"));
            Assert.IsTrue(dt.Columns.Contains("SecondName"));
            Assert.IsTrue(dt.Columns.Contains("ThirdName"));
            Assert.IsTrue(dt.Columns.Contains("LastName"));
        }

    }
}