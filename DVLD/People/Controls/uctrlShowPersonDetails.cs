using DVLD.People;
using DVLD_Business;
using DVLD_Business.People;
using System;
using System.Windows.Forms;


namespace DVLD.Global
{
    public partial class uctrlShowPersonDetails : UserControl
    {
 
        clsPerson _Person;

        public clsPerson SelectedPersonInfo => _Person;

        public uctrlShowPersonDetails()
        {
            InitializeComponent();

        }

        public LinkLabel EditLink
        {
            get { return llEditPersonInfo; }
        }
       

        internal bool LoadPerson(clsPerson Person)
        {

            _Person = Person;

            if (_Person == null)
            {
                MessageBox.Show($"Person Not Found with ID ={Person.PersonId} ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetToDefaultValues();
                return false;
            }
            else
            {
                FillTheFormDetails();
                return true;
            }
        }

        public void ResetToDefaultValues()
        {
            lblCountry.Text = "[????]";
            lblPhone.Text = "[????]";
            lblDateOfBirth.Text = "[????]";
            lblGendor.Text = "[????]";
            lblAddress.Text = "[????]";
            lblEmail.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblFullName.Text = "[????]";
            lblPersonID.Text = "[????]";
            pbPersonImage.Image = Properties.Resources.Male_512;
            _Person = null;

        }

        private void uctrlShowPersonDetails_Load(object sender, EventArgs e)
        {
            
        }

        private void FillTheFormDetails()
        {
            lblPersonID.Text = _Person.PersonId.ToString();
            lblFullName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.LastName;
            lblNationalNo.Text = _Person.NationalNo;
            lblGendor.Text = _Person.Gendor == 0 ? "Male" : "Female";
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            lblPhone.Text = _Person.Phone;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToString("dd /mm /yyyy");
            lblCountry.Text = clsCountry.FindCountry(_Person.CountryID).CountryName;
            if (string.IsNullOrEmpty(_Person.ImagePath))
                pbPersonImage.Image = _Person.Gendor == 0 ? Properties.Resources.Male_512 : Properties.Resources.Female_512;
            else
                pbPersonImage.ImageLocation = _Person.ImagePath;

        }


        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(_Person.PersonId);
            frm.PersonInfoBack += Frm_PersonInfoBack;
            frm.ShowDialog();

        }

        private void Frm_PersonInfoBack(clsPerson Person)
        {
           _Person = Person;
            LoadPerson(_Person);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
