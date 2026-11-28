using DVLD.Properties;
using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Tests
{
    public partial class frmListTestAppointments : Form
    {
        clsTestType _TestType = null;
        int _LDApplicationID = -1;
        public frmListTestAppointments(int lDApplicationID, clsTestType.enTestType testType = clsTestType.enTestType.VisionTest)
        {
            InitializeComponent();
            _TestType = clsTestType.Find(testType);
            _LDApplicationID = lDApplicationID;
        }

        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadImageAndTitle();
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LDApplicationID);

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
            frmScheduleTest frm = new frmScheduleTest();
            frm.ShowDialog();
        }
    }
}
