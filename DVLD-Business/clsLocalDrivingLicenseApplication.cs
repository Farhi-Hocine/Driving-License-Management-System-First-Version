using DVLD_Business.People;
using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {

        public int LocalLicenseApplicationID { get; set; }
        public int LicenseClassID { get; set; }

        public clsLocalDrivingLicenseApplication()
        {
            LocalLicenseApplicationID = -1;
            LicenseClassID = -1;
        }

        public clsLocalDrivingLicenseApplication(int applicationID,
            DateTime applicationDate,
            int applicantPersonID,
            int applicationTypeID,
            enApplicationStatus applicationStatus,
            decimal paidFees,
            int userID, int localLicenseApplicationID, int licenseClassID)
        {

            ApplicationID = applicationID;
            ApplicationDate = applicationDate;
            ApplicantPersonID = applicantPersonID;
            ApplicationTypeID = applicationTypeID;
            ApplicationStatus = applicationStatus;
            PaidFees = paidFees;
            UserID = userID;
            ApplicantPersonInfo = clsPerson.Find(ApplicantPersonID);
            _Mode = enMode.Update;

            LocalLicenseApplicationID = localLicenseApplicationID;
            LicenseClassID = licenseClassID;


        }



        // Save Application
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:

                    if (base.Save())
                    {
                        if (_AddNewLocalLicenseApplication())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }

                        // Delete the new application
                        _DeleteApplication();
                        _Mode = enMode.AddNew;
                        return false;
                    }

                    return false;

                case enMode.Update:

                    if (base.Save())
                    {
                        return _UpdateLocalLicenseApplication();
                    }
                    return false;


                        default:

                    return false;
            }
        }


        // Add New Application
        private bool _AddNewLocalLicenseApplication()
        {
            LocalLicenseApplicationID =
                clsLocalDrivingLicenseApplicationData.AddNewLocalLicenseApplication(ApplicationID, LicenseClassID);

            return LocalLicenseApplicationID != -1;
        }


        // Update Application
        private bool _UpdateLocalLicenseApplication()
        {
            return clsLocalDrivingLicenseApplicationData.UpdateLocalLicenseApplication(LocalLicenseApplicationID, LicenseClassID);
        }





    }
}
