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

namespace DVLD.Tests.Controls
{
    public partial class ctrlSecheduledTest : UserControl
    {
        public string TestID
        {
            set { lblTestID.Text = value; }
        }
         
        public ctrlSecheduledTest()
        {
            InitializeComponent();
        }

        public void LoadTestInfo(clsTestAppointment testAppointment)
        {
            clsLocalDrivingLicenseApplication localApp = testAppointment.LDApplicationInfo();
            lblLocalDrivingLicenseAppID.Text = localApp.LocalLicenseApplicationID.ToString();
            lblDrivingClass.Text = localApp.LicenseClassInfo.ClassName;
            lblFullName.Text = localApp.ApplicantFullName;
            lblTrial.Text = "1";
            lblDate.Text = testAppointment.AppointmentDate.ToString("dd/MM/yyyy");
            lblFees.Text = testAppointment.PaidFees.ToString();

        }

        public void LoadTestInfo(int testAppointmentID)
        {
            LoadTestInfo(clsTestAppointment.Find(testAppointmentID));
        }

        private void ctrlSecheduledTest_Load(object sender, EventArgs e)
        {

        }

        private void ctrlSecheduledTest_Load_1(object sender, EventArgs e)
        {

        }
    }
}
