using System.Data;


namespace DVLD_DataAccess.Tests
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
            bool result = People.clsPersonDataAccess.GetPersonById(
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

        [TestMethod]
        public void GetAllPeople_ResultIsNotNull()
        {
            // Arrange

            // Act

            DataTable dt = People.clsPersonDataAccess.GetAllPeople();

            // Assert
            Assert.IsNotNull(dt);
        }

        [TestMethod]
        public void GetAllPeople_HasRows()
        {
            // Arrange

            // Act

            DataTable dt = People.clsPersonDataAccess.GetAllPeople();

            // Assert
            Assert.IsTrue(dt.Rows.Count > 0);
        }

        [TestMethod]
        public void GetAllPeople_ContainsExpectedColumns()
        {
            // Act
            DataTable dt = People.clsPersonDataAccess.GetAllPeople();

            // Assert
            Assert.IsTrue(dt.Columns.Contains("PersonID"));
            Assert.IsTrue(dt.Columns.Contains("NationalNo"));
            Assert.IsTrue(dt.Columns.Contains("FirstName"));
            Assert.IsTrue(dt.Columns.Contains("SecondName"));
            Assert.IsTrue(dt.Columns.Contains("ThirdName"));
            Assert.IsTrue(dt.Columns.Contains("LastName"));
        }

        [TestMethod]
        public void GetColumnsNameFromPeopleTable_IsNotEmpty()
        {
            // Act
            string[] arr = People.clsPersonDataAccess.GetColumnsNameFromPeopleTable();

            // Assert
            Assert.IsTrue(arr.Length > 0);

        }

        [TestMethod]
        public void IsPersonExists_ShouldReturnTrue()
        {
            string NatationalNo = "n4";
            // Act
            bool Exist = People.clsPersonDataAccess.IsPersonExists(NatationalNo);
            // Assert
            Assert.IsTrue(Exist);

        }

        [TestMethod]
        public void IsPersonExists_ShouldReturnFalse()
        {
            string NatationalNo = "N";
            // Act
            bool Exist = People.clsPersonDataAccess.IsPersonExists(NatationalNo);
            // Assert
            Assert.IsFalse(Exist);

        }

        [TestMethod]
        public void GetAllCountries_ShouldNotBeEmpty()
        {
            // Act
            string[] Countries = People.clsPersonDataAccess.GetAllCountries();
            // Assert
            Assert.IsNotNull(Countries);
            Assert.IsTrue(Countries.Count() >0);

        }

    }
}
