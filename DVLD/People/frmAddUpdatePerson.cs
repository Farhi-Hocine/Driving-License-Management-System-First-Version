using DVLD.Globla_Classes;
using DVLD_Business;
using DVLD_Business.People;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.IO;
using System.Net.Mail;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class frmAddUpdatePerson : Form
    {

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        int _ID;
        clsPerson _Person;
        static DataTable Countries = clsPerson.GetCountries();

        public frmAddUpdatePerson(int PersonID)
        {
            InitializeComponent();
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

        private void _ResetDefaultValues()
        {
            InitializeDtpOfBirth();
            InitializeCbCountries();
            dlgSetImage.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";

        }

        private void InitializeCbCountries()
        {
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

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult res = dlgSetImage.ShowDialog();
            dlgSetImage.RestoreDirectory = true;

            if (res == DialogResult.OK)
            {
                string imagePath = dlgSetImage.FileName;
                pbPersonImage.ImageLocation = imagePath;

            }
        }

        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if (_Mode == enMode.AddNew)
            {
                _Person = new clsPerson();
                lblTitle.Text = "Add New Person";
                return;
            }
            _Person = clsPerson.Find(_ID);

            if (_Person == null)
            {
                MessageBox.Show("Person Not found ","",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblTitle.Text = "Update Person";

            _LoadData();
        }

        private void _LoadData()
        {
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

        private bool _HandlePersonImage()
        {

            //this procedure will handle the person image,
            //it will take care of deleting the old image from the folder
            //in case the image changed. and it will rename the new image with guid and 
            // place it in the images folder.


            //_Person.ImagePath contains the old Image, we check if it changed then we copy the new image
            if (_Person.ImagePath != pbPersonImage.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    //first we delete the old image from the folder in case there is any.

                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (IOException)
                    {
                        // We could not delete the file.
                        //log it later   
                    }
                }

                if (pbPersonImage.ImageLocation != null)
                {
                    //then we copy the new image to the image folder after we rename it
                    string SourceImageFile = pbPersonImage.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pbPersonImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            if (!_HandlePersonImage())
                return;
            _FillPersonOject();



            if (_Person.Save())
            {
                lblPersonID.Text = _Person.PersonId.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "Update Person";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Trigger the event to send data back to the caller form.
                PersonInfoBack?.Invoke(_Person);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }


        private void RemoveOldImageAndCopyNewImage(string OldImagePath)
        {

            if (!string.IsNullOrEmpty(_Person.ImagePath))
                File.Copy(pbPersonImage.ImageLocation, _Person.ImagePath);
            
            if (!string.IsNullOrEmpty(OldImagePath))
                File.Delete(OldImagePath);
 

        }

        private void _FillPersonOject()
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

        private bool IsValidInput(Control ctrl)
        {
            return (ctrl.Text != string.Empty) && !(string.IsNullOrWhiteSpace(ctrl.Text));
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rbMale_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(pbPersonImage.ImageLocation))
                pbPersonImage.Image = Properties.Resources.Male_512;

        }

        private void rbFemale_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(pbPersonImage.ImageLocation))
                pbPersonImage.Image = Properties.Resources.Female_512;
        }

        private void TextBoxValidating(object sender, CancelEventArgs e)
        {

            TextBox TxtBox = ((TextBox)sender);

            if (string.IsNullOrEmpty(TxtBox.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(TxtBox, "This field is required!");
            }
            else
                errorProvider1.SetError(TxtBox, null);

        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {

            if (!clsValidation.ValidateEmail(txtEmail.Text.Trim()) && !string.IsNullOrEmpty(txtEmail.Text.Trim()))
            {
                e.Cancel= true;
                errorProvider1.SetError(txtEmail, "Email is Not valid");
            }
            else
                errorProvider1.SetError (txtEmail, null);
        }


    }
}
