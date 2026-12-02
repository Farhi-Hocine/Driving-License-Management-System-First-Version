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

        private void _RefreshData()
        {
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
            clsTestAppointment TestAppointment = clsTestAppointment.GetLastScheduledTestAppointment(_LDApplicationID, _TestType.ID);
            if (TestAppointment!=null)
            {
                if (TestAppointment.IsLocked)
                {
                    if(!clsTest.FindByTestAppointmentID(TestAppointment.TestAppointmentID).TestResult)
                    {
                        frmScheduleTest frm = new frmScheduleTest(_LDApplicationID, _TestType.ID);
                        frm.ShowDialog();
                        _RefreshData();
                    }
                    else
                        MessageBox.Show("This person already passed this test before, you can only retake faild test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                    MessageBox.Show("Person Already have an active appointment for this test, You cannot add new appointment", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                frmScheduleTest frm = new frmScheduleTest(_LDApplicationID, _TestType.ID);
                frm.ShowDialog();
                _RefreshData();

            }


        }

        private void cmsApplications_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (dgvLicenseTestAppointments.RowCount != 0)
            {
                if((bool)dgvLicenseTestAppointments.SelectedRows[0].Cells["IsLocked"].Value)
                {
                    editToolStripMenuItem.Enabled= false;
                    takeTestToolStripMenuItem.Enabled= false;
                }
                else
                {
                    editToolStripMenuItem.Enabled = true;
                    takeTestToolStripMenuItem.Enabled = true;
                }

            }

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (dgvLicenseTestAppointments.RowCount != 0)
            {
                if ((bool)dgvLicenseTestAppointments.SelectedRows[0].Cells["IsLocked"].Value)
                {
                    MessageBox.Show("You can not edit this appointment because it is already took .");
                }
                else
                {

                    frmScheduleTest frm = new frmScheduleTest((int)dgvLicenseTestAppointments.SelectedRows[0].Cells["TestAppointmentID"].Value);
                    frm.ShowDialog();

                }

            }
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTakeTest frm = new frmTakeTest((int)dgvLicenseTestAppointments.SelectedRows[0].Cells["TestAppointmentID"].Value);
            frm.ShowDialog();
            _RefreshData();
        }
    }
}
