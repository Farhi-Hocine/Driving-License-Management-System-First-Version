using DVLD.Globla_Classes;
using DVLD_Buisness;
using DVLD_Business;
using DVLD_Business.People;
using DVLD_Business.Users;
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
        enum enMode { AddNew, Update }
        enMode _Mode = enMode.AddNew;
        static DataTable _dtAllLicenseClasses = clsLicenseClasses.GetAllLicenseClasses();
        int _LDLApplicationID;
        clsLocalDrivingLicenseApplication _LDApplication;
        static clsApplicationType _ApplicationType = clsApplicationType.Find(1);


        public frmAddUpdateLocalDrivingLicesnseApplication(int ApplicationID = -1)
        {
            InitializeComponent();
            _LDLApplicationID = ApplicationID;

            if (_LDLApplicationID == -1)
            {
                _Mode = enMode.AddNew;
                _LDApplication = new clsLocalDrivingLicenseApplication();
            }
            else
            {
                _LDApplication = clsLocalDrivingLicenseApplication.FindByID(_LDLApplicationID);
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
            //Fill Combox with data
            _FillcmbLicenseClassesWithData();

            if (_Mode == enMode.Update)
            {
                ctrlPersonCardWithFilter1.SelecectedPerson = _LDApplication.ApplicantPersonInfo;
                ctrlPersonCardWithFilter1.LoadPersonInfo();

                _LoadApplicationInfo();
                lblTitle.Text = "Update Local License Application";

                return;
            }
            // add new mode 
            lblTitle.Text = "New Local License Application";
            lblApplicationDate.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName.ToString();
            lblFees.Text = _ApplicationType.Fees.ToString();
        }

        private void _LoadApplicationInfo()
        {
            lblLocalDrivingLicebseApplicationID.Text = _LDApplication.LocalLicenseApplicationID.ToString();
            lblApplicationDate.Text = _LDApplication.ApplicationDate.ToString("dd/MMM/yyyy");
            cbLicenseClass.SelectedValue = _LDApplication.LicenseClassID;
            lblCreatedByUser.Text = clsUser.Find(_LDApplication.UserID).UserName;
            lblFees.Text = _ApplicationType.Fees.ToString();
        }

        private void _FillcmbLicenseClassesWithData()
        {
            cbLicenseClass.DataSource = _dtAllLicenseClasses;
            cbLicenseClass.DisplayMember = "ClassName";
            cbLicenseClass.ValueMember = "LicenseClassID";
        }

        private void ctrlPersonCardWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DataRowView drv = (DataRowView)cbLicenseClass.SelectedItem;
            byte minAge = Convert.ToByte(drv[3]);
            clsPerson Applicant = ctrlPersonCardWithFilter1.SelecectedPerson;

            // Calculate the person's age
            int personAge = clsUtil.CalculateAge(
                Applicant.DateOfBirth);

            // Check the minimum age requirement
            if (personAge >= minAge)
            {
                //Check whether the applicant has another actif application of the same class
                int ApplID = clsApplication.DoesApplicantHaveActiveApplOfSameClass((int)Applicant.PersonId,
                    (int)cbLicenseClass.SelectedValue);
                if (ApplID == -1)
                {
                    if (_Mode == enMode.AddNew)
                    {
                        _LDApplication = new clsLocalDrivingLicenseApplication();
                        _FillOjectWithInfo(_LDApplication);

                        if (_LDApplication.Save())
                        {
                            MessageBox.Show("Your New Application is saved succefully .","",MessageBoxButtons.OK,MessageBoxIcon.Information);
                            lblTitle.Text = "Update Local License Application";
                            lblLocalDrivingLicebseApplicationID.Text = _LDApplication.LocalLicenseApplicationID.ToString();
                        }
                        else
                        {
                            MessageBox.Show("Your New Application is not saved", "", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }
                    }
                    else
                    {
                        // Update Mode
                        _FillOjectWithInfo(_LDApplication);

                        if (_LDApplication.Save())
                        {
                            MessageBox.Show("Your Application was updated Succesffuly", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Your Updates are not saved", "", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }


                    }
                }
                else
                {
                    DialogResult result = MessageBox.Show(
                        $"The applicant {Applicant.FirstName} {Applicant.SecondName} {Applicant.LastName} already has an active application.\n\n" +
                        $"License Class: {cbLicenseClass.Text}\n" +
                        $"Application ID: {ApplID}\n\n" +
                        "Do you want to view the application details?",
                        "Active Application Already Exists",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (result == DialogResult.Yes)
                    {
                        frmLocalDrivingLicenseApplicationInfo frm = new frmLocalDrivingLicenseApplicationInfo(ApplID);
                        frm.ShowDialog();
                    }
                }

            }
            else
            {
                MessageBox.Show(
                    $"This person is not eligible to apply for this license class.\n\n" +
                    $"Current age: {personAge} years\n" +
                    $"Minimum required age: {minAge} years\n\n" +
                    $"The applicant must be at least {minAge} years old to apply.",
                    "Minimum Age Requirement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void _FillOjectWithInfo(clsLocalDrivingLicenseApplication lDApplication)
        {
            lDApplication.ApplicationDate = DateTime.Now;
            lDApplication.ApplicantPersonID = ctrlPersonCardWithFilter1.SelecectedPerson.PersonId;
            lDApplication.UserID = clsGlobal.CurrentUser.UserID;
            lDApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
            lDApplication.ApplicationTypeID = _ApplicationType.ID;

            DataRowView drv = (DataRowView)cbLicenseClass.SelectedItem;
            lDApplication.PaidFees = _ApplicationType.Fees + (decimal)drv[5];
            lDApplication.LicenseClassID = (int)cbLicenseClass.SelectedValue;



        }

        private void cbLicenseClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = (DataRowView)cbLicenseClass.SelectedItem;

            lblClassFees.Text = drv[5].ToString();
        }
    }
}
