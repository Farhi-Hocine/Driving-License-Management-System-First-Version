using DVLD_Business.People;
using System;
using System.Data;
using System.Windows.Forms;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace DVLD.People
{
    public partial class frmAddUpdatePerson : Form
    {
        public frmAddUpdatePerson()
        {
            InitializeComponent();
            InitializeDtpOfBirth();
            InitializeCbCountries();


        }

        private void InitializeCbCountries()
        {
            DataTable Countries = clsPerson.GetCountries();
            cbCountry.DataSource = Countries;
            cbCountry.DisplayMember = "CountryName";
            cbCountry.ValueMember = "CountryID";
            cbCountry.SelectedValue = 3;

        }

        private void InitializeDtpOfBirth()
        {
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
        }

        private void txtNationalNoValidation()
        {
            if (clsPerson.IsPersonExists(txtNationalNo.Text))
            {
                errorProvider1.SetError(txtNationalNo, "Person With this NationalNo already Exist");
                txtNationalNo.Focus();
            }
            else
            {
                errorProvider1.Clear();
            }

        }
        private void txtNationalNo_Leave(object sender, EventArgs e)
        {
            txtNationalNoValidation();
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMale.Checked)
                pbPersonImage.Image = Properties.Resources.Male_512;

        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFemale.Checked)
                pbPersonImage.Image = Properties.Resources.Female_512;
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (!IsValidEmail())
                ShowEmailError();
            else
                ClearEmailError();

        }

        private void ClearEmailError()
        {
            errorProvider1.Clear();
        }

        private void ShowEmailError()
        {
            errorProvider1.SetError(txtEmail, "Email not valid");
            txtEmail.Focus();

        }

        private bool IsValidEmail()
        {

            EmailAddressAttribute EMailValidator = new EmailAddressAttribute();
            bool isValid = (txtEmail.Text == string.Empty) ? true : EMailValidator.IsValid(txtEmail.Text);

            return isValid;
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            ClearEmailError();
        }

        private void txtPhone_Leave(object sender, EventArgs e)
        {
            if (!IsValidPhone())
                ShowPhoneError();
            else
                ClearPhoneError();
        }

        private void ClearPhoneError()
        {
            errorProvider1.Clear();

        }

        private void ShowPhoneError()
        {
            errorProvider1.SetError(txtPhone, "Phone Number invalid");
            txtPhone.Focus();
        }

        private bool IsValidPhone()
        {
            PhoneAttribute PhoneValidator = new PhoneAttribute();

            bool isValid = PhoneValidator.IsValid(txtPhone.Text);
            return isValid;
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            ClearPhoneError();
        }
    }
}
