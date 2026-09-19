using DVLD_Business;
using DVLD_Business.People;
using System;
using System.Windows.Forms;


namespace DVLD.Global
{
    public partial class uctrlShowPersonDetails : UserControl
    {
        int _PersonID;
        clsPerson _Person;
        public uctrlShowPersonDetails()
        {
            InitializeComponent();

        }
       

        internal void LoadPerson(int ID)
        {
            _PersonID = ID;
            _Person = clsPerson.Find(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show($"Person Not Found with ID ={_PersonID} ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                FillTheFormDetails();
            }
        }
        private void uctrlShowPersonDetails_Load(object sender, EventArgs e)
        {
            
        }

        private void FillTheFormDetails()
        {
            lblPersonID.Text = _PersonID.ToString();
            lblFullName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.LastName;
            lblNationalNo.Text = _Person.NationalNo;
            lblGendor.Text = _Person.Gendor == 0 ? "Male" : "Female";
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            lblPhone.Text = _Person.Phone;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToString();
            lblCountry.Text = clsCountry.FindCountry(_Person.CountryID).CountryName;
            if (string.IsNullOrEmpty(_Person.ImagePath))
                pbPersonImage.Image = _Person.Gendor == 0 ? Properties.Resources.Male_512 : Properties.Resources.Female_512;
            else
                pbPersonImage.ImageLocation = _Person.ImagePath;

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
