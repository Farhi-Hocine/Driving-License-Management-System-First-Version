using DVLD.Properties;
using DVLD_Buisness;
using DVLD_Business;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD.Tests
{
    public partial class frmListTestAppointments : Form
    {
        clsTestType _TestType = null;
        int _LDApplicationID = -1;
        DataTable _AllTestAppointments = null;
        public frmListTestAppointments(int lDApplicationID, clsTestType.enTestType testType = clsTestType.enTestType.VisionTest)
        {
            InitializeComponent();
            _TestType = clsTestType.Find(testType);
            _LDApplicationID = lDApplicationID;

            //Enhance UI
            dgvLicenseTestAppointments.AutoGenerateColumns = false;
        }

        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadImageAndTitle();
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LDApplicationID);

            _AllTestAppointments = clsTestAppointment.GetAllAppointmentWithApplicationIDAndTestType(_LDApplicationID, _TestType.ID);
            dgvLicenseTestAppointments.DataSource = _AllTestAppointments;



        }

        private void _LoadImageAndTitle()
        {
            //Choose Image
            switch (_TestType.ID)
            {
                case clsTestType.enTestType.VisionTest:
                    pbTestTypeImage.Image = Resources.Vision_512;
                    lblTitle.Text = "Vision Test";
                    break;

                case clsTestType.enTestType.WrittenTest:
                    pbTestTypeImage.Image = Resources.Written_Test_512;
                    lblTitle.Text = "Written Test";
                    break;

                case clsTestType.enTestType.StreetTest:
                    pbTestTypeImage.Image = Resources.driving_test_512;
                    lblTitle.Text = "Driving Test";
                    break;

                default:
                    pbTestTypeImage.Image = null;
                    break;
            }
        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            // Add new test appointment
            frmScheduleTest frm = new frmScheduleTest(_LDApplicationID,_TestType.ID);
            frm.ShowDialog();
        }
    }
}
