
using DVLD_DataAccess;
using System;
using System.ComponentModel;
using System.Data;

namespace DVLD_Business
{
    public class clsLicense
    {
        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode = enMode.AddNew;
        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 };



        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClass { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public enIssueReason IssueReason { get; set; }
        public int? CreatedByUserID { get; set; }

        public clsDriver DriverInfo { get; }
        public string IssueReasonText
        {
            get
            {

                switch (IssueReason)
                {
                    case enIssueReason.FirstTime:
                        return "First Time";
                    case enIssueReason.Renew:
                        return "Renew";
                    case enIssueReason.DamagedReplacement:
                        return "Replacement for Damaged";
                    case enIssueReason.LostReplacement:
                        return "Replacement for Lost";
                    default:
                        return "First Time";
                }

            }
        }

        public clsLicenseClasses LicenseClassInfo { get; }


        // Default Constructor
        public clsLicense()
        {
            LicenseID = -1;
            ApplicationID = -1;
            DriverID = -1;
            LicenseClass = -1;
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now;
            Notes = null;
            PaidFees = 0;
            IsActive = true;
            IssueReason = 0;
            CreatedByUserID = null;
            DriverInfo = null;
            LicenseClassInfo = null;

            _Mode = enMode.AddNew;
        }


        // Parameterized Constructor
        public clsLicense(
            int licenseID,
            int applicationID,
            int driverID,
            int licenseClass,
            DateTime issueDate,
            DateTime expirationDate,
            string notes,
            decimal paidFees,
            bool isActive,
            enIssueReason issueReason,
            int? createdByUserID)
        {
            LicenseID = licenseID;
            ApplicationID = applicationID;
            DriverID = driverID;
            LicenseClass = licenseClass;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            IsActive = isActive;
            IssueReason = issueReason;
            CreatedByUserID = createdByUserID;

            DriverInfo = clsDriver.Find(DriverID);
            LicenseClassInfo = clsLicenseClasses.Find(LicenseClass); ;

            _Mode = enMode.Update;
        }


        // Save
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:

                    if (_AddNewLicense())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }

                    return false;

                case enMode.Update:

                    return _UpdateLicense();

                default:
                    return false;
            }
        }


        // Add New License
        private bool _AddNewLicense()
        {
            LicenseID = clsLicenseData.AddNewLicense(
                ApplicationID,
                DriverID,
                LicenseClass,
                IssueDate,
                ExpirationDate,
                Notes,
                PaidFees,
                IsActive,
                (byte)IssueReason,
                CreatedByUserID
            );

            return LicenseID != -1;
        }


        // Update License
        private bool _UpdateLicense()
        {
            return clsLicenseData.UpdateLicense(
                LicenseID,
                ApplicationID,
                DriverID,
                LicenseClass,
                IssueDate,
                ExpirationDate,
                Notes,
                PaidFees,
                IsActive,
                (byte)IssueReason,
                CreatedByUserID
            );
        }


        // Find License By ID
        public static clsLicense Find(int licenseID)
        {
            int applicationID = -1;
            int driverID = -1;
            int licenseClass = -1;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            string notes = null;
            decimal paidFees = 0;
            bool isActive = false;
            byte issueReason = 0;
            int? createdByUserID = null;

            if (clsLicenseData.GetLicenseInfoByID(
                licenseID,
                ref applicationID,
                ref driverID,
                ref licenseClass,
                ref issueDate,
                ref expirationDate,
                ref notes,
                ref paidFees,
                ref isActive,
                ref issueReason,
                ref createdByUserID))
            {
                return new clsLicense(
                    licenseID,
                    applicationID,
                    driverID,
                    licenseClass,
                    issueDate,
                    expirationDate,
                    notes,
                    paidFees,
                    isActive,
                    (enIssueReason)issueReason,
                    createdByUserID
                );
            }

            return null;
        }


        // Get All Licenses
        public static DataTable GetAllLicenses()
        {
            return clsLicenseData.GetAllLicenses();
        }


        // Delete License
        public static bool DeleteLicense(int licenseID)
        {
            return clsLicenseData.DeleteLicense(licenseID);
        }


        // Find License By ApplicationID
        public static clsLicense FindByApplicationID(int applicationID)
        {
            int licenseID = -1;
            int driverID = -1;
            int licenseClass = -1;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            string notes = null;
            decimal paidFees = 0;
            bool isActive = false;
            byte issueReason = 0;
            int? createdByUserID = null;

            if (clsLicenseData.GetLicenseInfoByApplicationID(
                applicationID,
                ref licenseID,
                ref driverID,
                ref licenseClass,
                ref issueDate,
                ref expirationDate,
                ref notes,
                ref paidFees,
                ref isActive,
                ref issueReason,
                ref createdByUserID))
            {
                return new clsLicense(
                    licenseID,
                    applicationID,
                    driverID,
                    licenseClass,
                    issueDate,
                    expirationDate,
                    notes,
                    paidFees,
                    isActive,
                    (enIssueReason)issueReason,
                    createdByUserID
                );
            }

            return null;
        }

        public bool IssueLicense(int LDApplicationID,int UserID, string note)
        {
            if (_Mode == enMode.Update)
                return false;

            clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByID(LDApplicationID);

            ApplicationID = _LocalDrivingLicenseApplication.ApplicationID;
            LicenseClass = _LocalDrivingLicenseApplication.LicenseClassID;
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now.AddYears(_LocalDrivingLicenseApplication.LicenseClassInfo.DefaultValidityLength);
            Notes = note;
            PaidFees = _LocalDrivingLicenseApplication.PaidFees;
            IsActive = true;
            IssueReason = clsLicense.enIssueReason.FirstTime;
            CreatedByUserID = UserID;


            if (!clsDriver.IsThisPersonADriver(_LocalDrivingLicenseApplication.ApplicantPersonID))
            {
                // Add New Driver
                clsDriver NewDriver = new clsDriver();
                NewDriver.PersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
                NewDriver.CreatedByUserID = UserID;
                NewDriver.CreatedDate = DateTime.Now;
                if (NewDriver.Save())
                {
                    DriverID = NewDriver.DriverID;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                DriverID = clsDriver.FindByPersonID(_LocalDrivingLicenseApplication.ApplicantPersonID).DriverID;
            }

            if (!this.Save())
                return false;

            // Change the status of the application
            _LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            _LocalDrivingLicenseApplication.Save();
            return true;


        }
    }
}
