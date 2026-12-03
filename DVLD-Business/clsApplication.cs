using DVLD_Business.People;
using System;
using System.Data;
using DVLD_DataAccess;
using DVLD_Buisness;

namespace DVLD_Business
{
    public class clsApplication
    {
        public enum enMode
        {
            AddNew = 0,
            Update = 1
        }

        public enum enApplicationStatus
        {
            New = 1,
            Cancelled = 2,
            Completed = 3
        }

        protected enMode _Mode = enMode.AddNew;

        public int ApplicationID { get; private set; }

        public DateTime ApplicationDate { get; set; }
        public DateTime LastStatusDate { get; set; }

        public int ApplicantPersonID { get; set; }
        public int UserID { get; set; }

        public int ApplicationTypeID { get; set; }

        public enApplicationStatus ApplicationStatus { get; set; }
        public string StatusText
        {
            get
            {

                switch (ApplicationStatus)
                {
                    case enApplicationStatus.New:
                        return "New";
                    case enApplicationStatus.Cancelled:
                        return "Cancelled";
                    case enApplicationStatus.Completed:
                        return "Completed";
                    default:
                        return "Unknown";
                }
            }

        }

        public decimal PaidFees { get; set; }

        public clsPerson ApplicantPersonInfo { get; set; }
        public clsApplicationType ApplicationType { get; set; }

        public string ApplicantFullName
        {
            get
            {
                return string.Format("{0} {1} {2}", ApplicantPersonInfo.FirstName, ApplicantPersonInfo.SecondName, ApplicantPersonInfo.LastName);
            }
        }

        public clsLicense LicenseInfo
        {
            get { return _GetLicenseByApplicationID(); } 
        }

      

        // Default Constructor
        public clsApplication()
        {
            ApplicationID = -1;
            ApplicationDate = DateTime.MinValue;
            LastStatusDate = DateTime.MinValue;
            ApplicantPersonID = -1;
            UserID = -1;
            ApplicationTypeID = -1;
            ApplicationStatus = enApplicationStatus.New;
            PaidFees = 0;
            ApplicantPersonInfo = null;
            ApplicationType = null;

            _Mode = enMode.AddNew;
        }


        // Parameterized Constructor
        public clsApplication(
            int applicationID,
            DateTime applicationDate,
            DateTime lastStatusDate,
            int applicantPersonID,
            int applicationTypeID,
            enApplicationStatus applicationStatus,
            decimal paidFees,
            int userID)
        {
            ApplicationID = applicationID;
            ApplicationDate = applicationDate;
            LastStatusDate = lastStatusDate;
            ApplicantPersonID = applicantPersonID;
            ApplicationTypeID = applicationTypeID;
            ApplicationStatus = applicationStatus;
            PaidFees = paidFees;
            UserID = userID;
            ApplicantPersonInfo = clsPerson.Find(ApplicantPersonID);
            ApplicationType = clsApplicationType.Find(applicationTypeID);

            _Mode = enMode.Update;
        }


        // Save Application
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:

                    if (_AddNewApplication())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }

                    return false;

                case enMode.Update:

                    return _UpdateApplication();

                default:

                    return false;
            }
        }


        // Add New Application
        private bool _AddNewApplication()
        {
            ApplicationID =
                clsApplicationData.AddNewApplication(
                    DateTime.Now,
                    ApplicantPersonID,
                    ApplicationTypeID,
                    (byte)ApplicationStatus,
                    PaidFees,
                    UserID);

            return ApplicationID != -1;
        }


        // Update Application
        private bool _UpdateApplication()
        {
            return clsApplicationData.UpdateApplication(
                ApplicationID,
                ApplicantPersonID,
                ApplicationTypeID,
                (byte)ApplicationStatus,
                PaidFees);
        }


        // Find Application By ID
        public static clsApplication Find(int applicationID)
        {
            DateTime applicationDate = DateTime.MinValue;
            DateTime lastStatusDate = DateTime.MinValue;
            int applicantPersonID = -1;
            int userID = -1;
            int applicationTypeID = -1;
            byte applicationStatus = 0;
            decimal paidFees = 0;

            if (clsApplicationData.GetApplicationByID(
                applicationID,
                ref applicationDate,
                ref lastStatusDate,
                ref applicantPersonID,
                ref applicationTypeID,
                ref applicationStatus,
                ref paidFees,
                ref userID))
            {
                return new clsApplication(
                    applicationID,
                    applicationDate,
                    lastStatusDate,
                    applicantPersonID,
                    applicationTypeID,
                    (enApplicationStatus)applicationStatus,
                    paidFees,
                    userID);
            }

            return null;
        }


        // Find Applicant By National Number
        public static clsPerson FindApplicant(string nationalNo)
        {
            return clsPerson.Find(nationalNo);
        }


        // Get All Applications
        public static DataTable GetAllApplications()
        {
            return clsApplicationData.GetAllApplications();
        }


        // Cancel Application
        public bool Cancel()
        {
            if (_Mode == enMode.AddNew)
                return false;

            ApplicationStatus = enApplicationStatus.Cancelled;

            return Save();
        }


        // Delete Application
        protected bool _DeleteApplication()
        {
            if (clsApplicationData.DeleteApplication(ApplicationID))
            {
                ApplicationID = -1;
                ApplicationDate = DateTime.Now;
                LastStatusDate = DateTime.MinValue;
                ApplicantPersonID = -1;
                UserID = -1;
                ApplicationTypeID = -1;
                ApplicationStatus = enApplicationStatus.New;
                PaidFees = 0;
                ApplicantPersonInfo = null;
                return true;
            }
            return false;

        }

        public static int DoesApplicantHaveActiveApplOfSameClass(int PersonID, int ApplicationClassID)
        {
            return clsApplicationData.DoesApplicantHaveActiveApplOfSameClass(PersonID, ApplicationClassID);
        }

        private clsLicense _GetLicenseByApplicationID()
        {
            return clsLicense.FindByApplicationID(ApplicationID);
        }

        public bool IsLicenseIssued()
        {
            return _GetLicenseByApplicationID() != null;
        }

    }
}
