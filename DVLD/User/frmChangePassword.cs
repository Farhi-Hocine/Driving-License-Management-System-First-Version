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

namespace DVLD.User
{
    public partial class frmChangePassword : Form
    {
        clsUser _User;
        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _User = clsUser.Find(UserID);
            if (_User == null)
            {
                MessageBox.Show($"Error When Loading the User Info with ID {UserID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

            ctrlUserCard1.LoadUserInfor(_User);
        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtCurrentPassword.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, "This Field Is Required");

            }
            else
            {
                errorProvider1.SetError(txtCurrentPassword, null);
                //Check if the Current Password is correct
                if (txtCurrentPassword.Text.Trim() != _User.PassWord)
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtCurrentPassword, "The Current Password is wrong !");
                }else
                    errorProvider1.SetError(txtCurrentPassword, null);

            }
        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtNewPassword.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNewPassword, "This Field Is Required");

            }
            else
                errorProvider1.SetError(txtNewPassword, null);


        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtConfirmPassword.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "This Field Is Required");

            }
            else
            {

                errorProvider1.SetError(txtConfirmPassword, null);
                if (txtConfirmPassword.Text.Trim() != txtNewPassword.Text.Trim())
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtConfirmPassword, "Current Password does not match New Password");
                }else
                    errorProvider1.SetError(txtConfirmPassword, null);

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Error","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Fill the User object with new password
            _User.PassWord = txtNewPassword.Text.Trim();

            if (_User.Save())
            {
                MessageBox.Show("The PassWord was changed successefully", "The Password is changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }else
                MessageBox.Show("The PassWord was not changed", "The Password is not changed", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }
    }
}
