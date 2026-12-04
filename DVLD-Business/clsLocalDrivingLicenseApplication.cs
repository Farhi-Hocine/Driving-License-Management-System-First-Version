using DVLD_Business.People;
using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_Business
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {

        public int LocalLicenseApplicationID { get;private set; }
        public int LicenseClassID { get; set; }

        public clsLicenseClasses LicenseClassInfo
        {
            get
            {
                return clsLicenseClasses.Find(LicenseClassID);

            }
        }

        public clsLocalDrivingLicenseApplication()
        {
            LocalLicenseApplicationID = -1;
            LicenseClassID = -1;
        }

        public clsLocalDrivingLicenseApplication(int applicationID,DateTime applicationDate,DateTime lastStatusDate,
            int applicantPersonID,int applicationTypeID,
            enApplicationStatus applicationStatus,decimal paidFees,
            int userID, int localLicenseApplicationID, int licenseClassID) :base( applicationID,
             applicationDate, lastStatusDate,
             applicantPersonID,
             applicationTypeID,
             applicationStatus,
             paidFees,
             userID)
        {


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

        static public clsLocalDrivingLicenseApplication FindByID(int localDrivingLicenseApplicationID)
        {

            int applicationID = -1;
            DateTime applicationDate = DateTime.MinValue;
            DateTime lastStatusDate = DateTime.MinValue;
            int applicantPersonID = -1;
            int userID = -1;
            int applicationTypeID = -1;
            byte applicationStatus = 0;
            decimal paidFees = 0;
            int licenseClassID = -1;

            if (clsLocalDrivingLicenseApplicationData.GetLocalLicenseApplicationByID(
                localDrivingLicenseApplicationID,
                ref applicationID,
                ref applicationDate,
                ref lastStatusDate,
                ref applicantPersonID,
                ref applicationTypeID,
                ref applicationStatus,
                ref paidFees,
                ref userID,
                ref licenseClassID))
            {
                return new clsLocalDrivingLicenseApplication(
                    applicationID,
                    applicationDate,
                    lastStatusDate,
                    applicantPersonID,
                    applicationTypeID,
                    (enApplicationStatus)applicationStatus,
                    paidFees,
                    userID,localDrivingLicenseApplicationID,licenseClassID);
            }

            return null;
        }

        public static clsLocalDrivingLicenseApplication FindByApplicationID(int ApplicationID)
        {
            // 
            int LocalDrivingLicenseApplicationID = -1, LicenseClassID = -1;

            bool IsFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByApplicationID
                (ApplicationID, ref LocalDrivingLicenseApplicationID, ref LicenseClassID);


            if (IsFound)
            {
                //now we find the base application
                clsApplication Application = clsApplication.Find(ApplicationID);

                //we return new object of that person with the right data
                return new clsLocalDrivingLicenseApplication(
                    );
            }
            else
                return null;


        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            return clsLocalDrivingLicenseApplicationData.GetAllLocalDrivingLicenseApplications();
        }

        public byte GetNumberOfPassedTest()
        {
            return clsApplicationData.GetNumberOfPassedTest(LocalLicenseApplicationID);
        }

        public bool CanIssueLicense()
        {
            return GetNumberOfPassedTest() == 3 && base.ApplicationStatus == enApplicationStatus.New;
        }
    }
}
