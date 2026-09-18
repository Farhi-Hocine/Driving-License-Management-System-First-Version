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
            int gendor = 0;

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
                ref imagePath,ref gendor);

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

        [TestMethod]
        public void AddNewPerson_ShouldReturnID()
        {
            // Arrange - use a reasonably unique NationalNo to avoid collisions
            string NationalNo = "TST" + Guid.NewGuid().ToString("N").Substring(0, 8);
            string FirstName = "Unit";
            string SecondName = "Test";
            string ThirdName = null; // will be stored as NULL
            string LastName = "Person";
            int Gendor = 1;
            string Email = "unittest@example.com";
            string Phone = "5551234567";
            string Address = "123 Test Ave";
            DateTime DateOfBirth = new DateTime(1990, 1, 1);
            string ImagePath = null;
            int CountryID = 1; // adjust if your Countries table uses a different seed ID

            // Act
            int newId = People.clsPersonDataAccess.AddNewPerson(
                 NationalNo,
                 FirstName,
                 SecondName,
                 ThirdName,
                 LastName,
                 Email,
                 Phone,
                 Address,
                 DateOfBirth,
                 CountryID,
                 ImagePath,
                 Gendor);

            // Assert
            Assert.IsTrue(newId > 0, $"Expected a positive new person ID, but got {newId}");

            // Verify the inserted record can be retrieved and matches key fields
            string nationalNo = "";
            string firstName = "";
            string secondName = "";
            string thirdName = "";
            string lastName = "";
            string email = "";
            string phone = "";
            string address = "";
            DateTime dateOfBirth = DateTime.MinValue;
            int countryID = -1;
            string imagePath = "";
            int gendor = 0;

            bool found = People.clsPersonDataAccess.GetPersonById(
                newId,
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
                ref imagePath,
                ref gendor);

            Assert.IsTrue(found, "Inserted person was not found by GetPersonById.");
            Assert.AreEqual(NationalNo, nationalNo);
            Assert.AreEqual(FirstName, firstName);
            Assert.AreEqual(LastName, lastName);
            Assert.AreEqual(CountryID, countryID);
        }

        [TestMethod]
        public void UpdatePerson_ShouldReturnTrue()

        {

            // Arrange - create a new person to update
            string nationalNo = "UPD" + Guid.NewGuid().ToString("N").Substring(0, 8);
            string firstName = "Before";
            string secondName = "Test";
            string thirdName = null;
            string lastName = "User";
            int gendor = 1;
            string email = "before@example.com";
            string phone = "1112223333";
            string address = "Old Address";
            DateTime dateOfBirth = new DateTime(1995, 1, 1);
            string imagePath = null;
            int countryID = 2;

            int personId = People.clsPersonDataAccess.AddNewPerson(
                nationalNo,
                firstName,
                secondName,
                thirdName,
                lastName,
                email,
                phone,
                address,
                dateOfBirth,
                countryID,
                imagePath,
                gendor);

            Assert.IsTrue(personId > 0, "Failed to create person for update test.");

            // Act - prepare updated values
            string updatedNationalNo = nationalNo; // keep same for uniqueness
            string updatedFirstName = "After";
            string updatedSecondName = "Test2";
            string updatedThirdName = "Middle";
            string updatedLastName = "UserUpdated";
            string updatedEmail = "after@example.com";
            string updatedPhone = "9998887777";
            string updatedAddress = "New Address";
            DateTime updatedDateOfBirth = new DateTime(1992, 5, 5);
            string updatedImagePath = null;
            int updatedCountryID = countryID;
            int updatedGendor = 0;

            bool updateResult = People.clsPersonDataAccess.UpdatePerson(
                personId,
                updatedNationalNo,
                updatedFirstName,
                updatedSecondName,
                updatedThirdName,
                updatedLastName,
                updatedEmail,
                updatedPhone,
                updatedAddress,
                updatedDateOfBirth,
                updatedCountryID,
                updatedImagePath,
                updatedGendor);

            // Assert update returned true
            Assert.IsTrue(updateResult, "UpdatePerson returned false.");

            // Verify the updated record
            string nat = "";
            string fn = "";
            string sn = "";
            string tn = "";
            string ln = "";
            string em = "";
            string ph = "";
            string addr = "";
            DateTime dob = DateTime.MinValue;
            int cid = -1;
            string img = "";
            int gotGendor = -1;

            bool found = People.clsPersonDataAccess.GetPersonById(
                personId,
                ref nat,
                ref fn,
                ref sn,
                ref tn,
                ref ln,
                ref em,
                ref ph,
                ref addr,
                ref dob,
                ref cid,
                ref img,
                ref gotGendor);

            Assert.IsTrue(found, "Updated person was not found.");
            Assert.AreEqual(updatedFirstName, fn, "FirstName was not updated.");
            Assert.AreEqual(updatedLastName, ln, "LastName was not updated.");
            Assert.AreEqual(updatedEmail, em, "Email was not updated.");
            Assert.AreEqual(updatedPhone, ph, "Phone was not updated.");
            Assert.AreEqual(updatedAddress, addr, "Address was not updated.");
            Assert.AreEqual(updatedDateOfBirth.Date, dob.Date, "DateOfBirth was not updated.");
            Assert.AreEqual(updatedCountryID, cid, "CountryID was not updated.");
            Assert.AreEqual(updatedGendor, gotGendor, "Gendor was not updated.");
        }



    }
}
