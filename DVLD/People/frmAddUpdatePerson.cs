using DVLD_Business.People;
using System;
using System.Data;
using System.Windows.Forms;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using System.IO;

namespace DVLD.People
{
    public partial class frmAddUpdatePerson : Form
    {

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        int _ID;
        clsPerson _Person;
        public frmAddUpdatePerson(int PersonID)
        {
            InitializeComponent();
            ModifyUI();

            _ID = PersonID;
            if (PersonID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;


        }

        // Declare a delegate
        public delegate void PersonInfoBackEvenHandler(clsPerson _Person);

        //Event
        public event PersonInfoBackEvenHandler PersonInfoBack;

        private void ModifyUI()
        {
            InitializeDtpOfBirth();
            InitializeCbCountries();
            dlgSetImage.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";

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
                errorProvider1.SetError(txtNationalNo,null);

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

            bool isValid = PhoneValidator.IsValid(txtPhone.Text) || (txtPhone.Text == string.Empty);
            return isValid;
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            ClearPhoneError();
        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult res = dlgSetImage.ShowDialog();
            if (res == DialogResult.OK)
            {

                string imagePath = dlgSetImage.FileName;
                pbPersonImage.ImageLocation = imagePath;

            }
        }

        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew)
            {
                _Person = new clsPerson();
                lblTitle.Text = "Add New Person";
                return;
            }
            _Person = clsPerson.Find(_ID);

            if (_Person == null)
            {
                MessageBox.Show("Person Not found ");
                this.Close();
                return;
            }

            FillTheForm();
        }

        private void FillTheForm()
        {
            lblTitle.Text = "Update Person";
            lblPersonID.Text = _Person.PersonId.ToString();
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtEmail.Text = _Person.Email;
            txtPhone.Text = _Person.Phone;
            txtAddress.Text = _Person.Address;
            txtNationalNo.Text = _Person.NationalNo;
            dtpDateOfBirth.Value = _Person.DateOfBirth;
            if (_Person.Gendor == 0)
                rbMale.Checked = true;
            else
                rbFemale.Checked = true;
            cbCountry.SelectedValue = _Person.CountryID;

            if (!string.IsNullOrEmpty(_Person.ImagePath))
                pbPersonImage.ImageLocation = _Person.ImagePath;
            else
                pbPersonImage.Image = (_Person.Gendor == 0 ? Properties.Resources.Male_512 : Properties.Resources.Female_512);


        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation =""; 
            pbPersonImage.Image = (rbMale.Checked ? Properties.Resources.Male_512 : Properties.Resources.Female_512);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CheckInformationValidation())
            {
                MessageBox.Show("There are some Mistakes in the Form","", MessageBoxButtons.OK ,MessageBoxIcon.Error);
            }else
            {
                string OldImagePath = _Person.ImagePath;
                FillPersonOject();

                if (_Person.Save())
                {
                    // Invoke 
                    PersonInfoBack?.Invoke(_Person);

                    //Copy Person Image to Image floder
                    RemoveOldImageAndCopyNewImage(OldImagePath);
                    
                    MessageBox.Show("The Person was saved successfully","",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    lblPersonID.Text = _Person.PersonId.ToString();
                    lblTitle.Text = "Update Person";
                }
                

            }


        }

        private void RemoveOldImageAndCopyNewImage(string OldImagePath)
        {

            if (!string.IsNullOrEmpty(_Person.ImagePath))
                File.Copy(pbPersonImage.ImageLocation, _Person.ImagePath);
            
            if (!string.IsNullOrEmpty(OldImagePath))
                File.Delete(OldImagePath);
 

        }

        private void FillPersonOject()
        {
            _Person.NationalNo = txtNationalNo.Text;
            _Person.FirstName = txtFirstName.Text;
            _Person.SecondName = txtSecondName.Text;
            _Person.ThirdName = txtThirdName.Text;
            _Person.LastName = txtLastName.Text;
            _Person.Email = txtEmail.Text;
            _Person.Phone = txtPhone.Text;
            _Person.Address = txtAddress.Text;
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.CountryID = (int)cbCountry.SelectedValue;
            _Person.Gendor = (rbMale.Checked ? 0 : 1);

            Guid guid = Guid.NewGuid();
            string imagePath = pbPersonImage.ImageLocation;
            string destination = "";
            if (!string.IsNullOrEmpty(imagePath))
            {
              destination = "E:\\Images\\" + guid + Path.GetExtension(imagePath);
            }
            _Person.ImagePath = destination;

        }

        private bool CheckInformationValidation()
        {
            bool isValid = true;

            if (!IsValidInput(txtFirstName))
            {
                isValid = false;
                errorProvider1.SetError(txtFirstName, "Invalid FirstName");
            }
            else
                errorProvider1.SetError(txtFirstName, null);

            if (!IsValidInput(txtSecondName))
            {
                isValid = false;
                errorProvider1.SetError(txtSecondName, "Invalid SecondName");
            }
            else
                errorProvider1.SetError(txtSecondName, null);

            if (!IsValidInput(txtLastName))
            {
                isValid = false;
                errorProvider1.SetError(txtLastName, "Invalid LastName");
            }else
                errorProvider1.SetError(txtLastName, null);

            if (!IsValidInput(txtAddress))
            {
                isValid = false;
                errorProvider1.SetError(txtAddress, "Invalid Address");
            }else
                errorProvider1.SetError(txtAddress, null);

            if (!IsValidInput(txtPhone))
            {
                isValid = false;
                errorProvider1.SetError(txtPhone, "Invalid Phone Number");
            }else
                errorProvider1.SetError(txtPhone, null);

            if (!IsValidInput(txtNationalNo))
            {
                isValid = false;
                errorProvider1.SetError(txtNationalNo, "This Field is required");
            }else
                errorProvider1.SetError(txtNationalNo, null);

            return isValid;

        }

        private bool IsValidInput(Control ctrl)
        {
            return (ctrl.Text != string.Empty) && !(string.IsNullOrWhiteSpace(ctrl.Text));
        }

        private void txtFirstName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
