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
    public partial class frmScheduleTest : Form
    {
        enum enMode { enAddNew =0,enUpdate=1};
        enMode _Mode;
        int _LDApplicationID;
        clsTestType.enTestType _TestTypeID;
        int _TestAppointmentID;

        /// <summary>
        /// Use this for AddNew mode
        /// </summary>
        /// <param name="LDApplicationID">LocalDrivingApplicationID</param>
        /// <param name="TestTypeID">Test Type</param>
        public frmScheduleTest(int LDApplicationID, clsTestType.enTestType TestTypeID)
        {
            InitializeComponent();
            _Mode = enMode.enAddNew;
            _LDApplicationID = LDApplicationID;
            _TestTypeID = TestTypeID;

            ctrlScheduleTest1.LoadTestAppointmentInfo(_LDApplicationID, _TestTypeID);
        }

        /// <summary>
        /// Use this constructor in update mode
        /// </summary>
        public frmScheduleTest(int TestAppointmentID)
        {
            InitializeComponent();
            _Mode = enMode.enUpdate;
            _TestAppointmentID = TestAppointmentID;
            ctrlScheduleTest1.LoadTestAppointmentInfo(_TestAppointmentID);

        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {

        }
    }
}
