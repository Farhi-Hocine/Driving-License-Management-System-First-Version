using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications.Local_Driving_License
{
    public partial class frmAddUpdateLocalDrivingLicesnseApplication : Form
    {
        enum enMode { AddNew , Update}
        enMode _Mode = enMode.AddNew;
        int _ApplicationID;
        
        public frmAddUpdateLocalDrivingLicesnseApplication(int ApplicationID=-1)
        {
            InitializeComponent();
            _ApplicationID = ApplicationID;

            if (_ApplicationID ==-1)
            {
                _Mode = enMode.AddNew;
            }else
            {
                _Mode = enMode.Update;
            }
        }

        private void btnApplicationInfoNext_Click(object sender, EventArgs e)
        {

            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"];
                return;
            }


            //incase of add new mode.
            if (ctrlPersonCardWithFilter1.SelecectedPerson != null)
            {

                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"];

            }

            else

            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
            }

        }

        private void frmAddUpdateLocalDrivingLicesnseApplication_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                ctrlPersonCardWithFilter1.LoadPersonInfo();
            }
        }
    }
}
