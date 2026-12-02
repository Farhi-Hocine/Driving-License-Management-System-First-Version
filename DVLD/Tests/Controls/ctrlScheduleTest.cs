using DVLD.Globla_Classes;
using DVLD.Properties;
using DVLD_Buisness;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business.clsApplication;

namespace DVLD.Tests.Controls
{
    public partial class ctrlScheduleTest : UserControl
    {
        enum enMode { enAddNew = 0, enUpdate = 1 };
        enMode _Mode;

        clsTestType.enTestType _TestTypeID;
        clsTestType _TestType;
        int _TestAppointmentID;
        clsTestAppointment _TestAppointment;

        int _LDApplicationID;
        clsLocalDrivingLicenseApplication _LDApplication;

        bool _IsFirstTest;
        clsApplication _RetakeTestApplication;

        public ctrlScheduleTest()
        {
            InitializeComponent();

        }

        /// <summary>
        /// Load Test Appointment Data (LDA) in AddNew Mode
        /// </summary>
        public void LoadTestAppointmentInfo(int LDApplicationID, clsTestType.enTestType TestTypeID)
        {

            _Mode = enMode.enAddNew;
            _TestTypeID = TestTypeID;
            _TestType = clsTestType.Find(_TestTypeID);
            _LDApplicationID = LDApplicationID;
            _LDApplication = clsLocalDrivingLicenseApplication.FindByID(_LDApplicationID);
            _IsFirstTest = !clsTestAppointment.DoesApplicantAlreadyTakeATest(LDApplicationID, TestTypeID);

            dtpTestDate.Value = DateTime.Now;
            dtpTestDate.MinDate = DateTime.Now;

            _LoadImageAndTitle();
            _LoadLDApplicationInfo();
        }

        /// <summary>
        /// Load Test Appointment Data for the Update Mode.
        /// </summary>
        public void LoadTestAppointmentInfo(int TestAppointmentID)
        {
            _Mode = enMode.enUpdate;
            _TestAppointmentID = TestAppointmentID;
            _TestAppointment = clsTestAppointment.Find(TestAppointmentID);

            _TestTypeID = _TestAppointment.TestTypeID;
            _TestType = clsTestType.Find(_TestTypeID);
            _LDApplicationID = _TestAppointment.LocalDrivingLicenseApplicationID;
            _LDApplication = clsLocalDrivingLicenseApplication.FindByID(_LDApplicationID);
            _RetakeTestApplication = _TestAppointment.RetakeTestApplicationInfo;
            _IsFirstTest = (_RetakeTestApplication == null);

            dtpTestDate.Value = _TestAppointment.AppointmentDate;

            _LoadImageAndTitle();
            _LoadLDApplicationInfo();
        }


        private void _LoadLDApplicationInfo()
        {
            lblLocalDrivingLicenseAppID.Text = _LDApplicationID.ToString();
            lblDrivingClass.Text = _LDApplication.LicenseClassInfo.ClassName;
            lblFullName.Text = _LDApplication.ApplicantFullName;
            lblFees.Text = _TestType.Fees.ToString();

            if (_IsFirstTest)
            {
                gbRetakeTestInfo.Enabled = false;
                return;
            }

            gbRetakeTestInfo.Enabled = true;
            _LoadRetakeTestApplicationInfo();

        }

        private void _LoadRetakeTestApplicationInfo()
        {
            lblRetakeAppFees.Text = (_RetakeTestApplication!=null? _RetakeTestApplication.PaidFees.ToString():
                clsApplicationType.Find((int)clsApplicationType.enTypes.enRetakeTest).Fees.ToString());
            if (_Mode == enMode.enUpdate)
                lblRetakeTestAppID.Text = _RetakeTestApplication.ApplicationID.ToString();

            lblTotalFees.Text = ((_RetakeTestApplication != null ? _RetakeTestApplication.PaidFees :
                clsApplicationType.Find((int)clsApplicationType.enTypes.enRetakeTest).Fees) + _TestType.Fees).ToString();

        }

        private void _LoadImageAndTitle()
        {
            //Choose Image
            lblTrial.Text = "1";
            lblTitle.Text = (_IsFirstTest ? "Schedule Test" : "Schedule Retake Test");
            switch (_TestTypeID)
            {
                case clsTestType.enTestType.VisionTest:
                    pbTestTypeImage.Image = Resources.Vision_512;
                    gbTestType.Text = "Vision Test";
                    break;

                case clsTestType.enTestType.WrittenTest:
                    pbTestTypeImage.Image = Resources.Written_Test_512;
                    gbTestType.Text = "Written Test";

                    break;

                case clsTestType.enTestType.StreetTest:
                    pbTestTypeImage.Image = Resources.driving_test_512;
                    gbTestType.Text = "Driving Test";

                    break;

                default:
                    pbTestTypeImage.Image = null;
                    break;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeApplication())
                return;

            if (_Mode == enMode.enAddNew)
                _TestAppointment = new clsTestAppointment();

            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LDApplicationID;
            _TestAppointment.AppointmentDate = dtpTestDate.Value;
            _TestAppointment.PaidFees = _TestType.Fees;
            _TestAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _TestAppointment.IsLocked = false;
            
            _TestAppointment.RetakeTestApplicationID = _RetakeTestApplication == null ?null:(int?)_RetakeTestApplication.ApplicationID;

            if (_TestAppointment.Save())
            {
                _Mode = enMode.enUpdate;
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (_RetakeTestApplication!=null)
                    lblRetakeTestAppID.Text = _RetakeTestApplication.ApplicationID.ToString();


            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private bool _HandleRetakeApplication()
        {
            if (_Mode == enMode.enUpdate  || _IsFirstTest)
                return true;

            // add new mode
            _RetakeTestApplication = new clsApplication();
            _RetakeTestApplication.ApplicationDate = DateTime.Now;
            _RetakeTestApplication.LastStatusDate = DateTime.Now;
            _RetakeTestApplication.ApplicantPersonID = _LDApplication.ApplicantPersonID;
            _RetakeTestApplication.UserID = clsGlobal.CurrentUser.UserID;
            _RetakeTestApplication.ApplicationTypeID = (int)clsApplicationType.enTypes.enRetakeTest;
            _RetakeTestApplication.PaidFees = _TestType.Fees;

            return _RetakeTestApplication.Save();


        }

        
    }
}
