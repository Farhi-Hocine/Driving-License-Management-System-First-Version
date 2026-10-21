using DVLD_Business.People;
using DVLD_DataAccess;
using System.Data;

namespace DVLD_Business.Users
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode = enMode.AddNew;

        public int UserID { get; set; }
        public clsPerson Person { get;set; }
        public string UserName { get; set; }
        public string PassWord { get; set; }
        public bool IsActive { get; set; }

        // Default Constructor
        public clsUser()
        {
            UserID = -1;
            Person = new clsPerson();
            Person = null;
            UserName = string.Empty;
            PassWord = string.Empty;
            IsActive = true;

            _Mode = enMode.AddNew;
        }

        // Parameterized Constructor
        public clsUser(int userID, int personID, string userName,
                       string passWord, bool isActive)
        {
            UserID = userID;
            UserName = userName;
            PassWord = passWord;
            IsActive = isActive;
            Person = clsPerson.Find(personID);
            _Mode = enMode.Update;
        }

        // Save: Add or Update
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateUser();

                default:
                    return false;
            }
        }

        private bool _AddNewUser()
        {
            UserID = clsUserData.AddNewUser(
                Person.PersonId, UserName, PassWord, IsActive);

            return UserID != -1;
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(
                UserID, Person.PersonId, UserName, PassWord, IsActive);
        }

        // Find by User ID
        public static clsUser Find(int userID)
        {
            int personID = -1;
            string userName = string.Empty;
            string passWord = string.Empty;
            bool isActive = false;

            bool isFound = clsUserData.GetUserByID(
                userID,
                ref personID,
                ref userName,
                ref passWord,
                ref isActive);

            if (isFound)
            {
                return new clsUser(
                    userID, personID, userName, passWord, isActive);
            }

            return null;
        }

        // Find by credentials
        public static clsUser Find(string userName, string passWord)
        {
            int userID = -1;
            int personID = -1;
            bool isActive = false;

            bool isFound = clsUserData.GetUserByUsernameAndPassword(
                userName,
                passWord,
                ref userID,
                ref personID,
                ref isActive);

            if (isFound)
            {
                return new clsUser(
                    userID, personID, userName, passWord, isActive);
            }

            return null;
        }

        // Get all users
        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        // Delete user
        public static bool DeleteUser(int userID)
        {
            return clsUserData.DeleteUser(userID);
        }

        public static bool DoesUserExist(string UserName)
        {
            return clsUserData.DoesUserExist(UserName);
        }

        public static bool ConfirmUserNameAndPassword(string UserName, string Password)
        {
            return clsUserData.ConfirmUserNameAndPassWord(UserName,Password);

        }
    }
}