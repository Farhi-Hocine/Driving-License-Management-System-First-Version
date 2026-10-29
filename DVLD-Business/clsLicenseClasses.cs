using DVLD_DataAccess;
using System;
using System.Data;

namespace DVLD_Business
{
    public class clsLicenseClasses
    {
        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public int MinimumAllowedAge { get; set; }
        public int DefaultValidityLength { get; set; }
        public decimal ClassFees { get; set; }

        // Default Constructor
        public clsLicenseClasses()
        {
            LicenseClassID = -1;
            ClassName = string.Empty;
            ClassDescription = string.Empty;
            MinimumAllowedAge = 0;
            DefaultValidityLength = 0;
            ClassFees = 0;
        }

        // Parameterized Constructor
        public clsLicenseClasses(
            int licenseClassID,
            string className,
            string classDescription,
            int minimumAllowedAge,
            int defaultValidityLength,
            decimal classFees)
        {
            LicenseClassID = licenseClassID;
            ClassName = className;
            ClassDescription = classDescription;
            MinimumAllowedAge = minimumAllowedAge;
            DefaultValidityLength = defaultValidityLength;
            ClassFees = classFees;
        }

        // Find License Class by ID
        public static clsLicenseClasses Find(int licenseClassID)
        {
            string className = string.Empty;
            string classDescription = string.Empty;
            int minimumAllowedAge = 0;
            int defaultValidityLength = 0;
            decimal classFees = 0;

            bool isFound = clsLicenseClassesData.GetLicenseClassByID(
                licenseClassID,
                ref className,
                ref classDescription,
                ref minimumAllowedAge,
                ref defaultValidityLength,
                ref classFees);

            if (isFound)
            {
                return new clsLicenseClasses(
                    licenseClassID,
                    className,
                    classDescription,
                    minimumAllowedAge,
                    defaultValidityLength,
                    classFees);
            }

            return null;
        }

        // Get All License Classes
        public static DataTable GetAllLicenseClasses()
        {
            return clsLicenseClassesData.GetAllLicenseClasses();
        }
    }
}
