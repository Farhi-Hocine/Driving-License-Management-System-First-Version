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

namespace DVLD.User
{
    public partial class frmAddUpdateUser : Form
    {
        enum enMode { AddNew = 0, Update = 1 };
        clsUser _User;
        enMode _Mode;

        public frmAddUpdateUser(int UserID = -1)
        {
            InitializeComponent();
            if (UserID == -1)
                _Mode = enMode.AddNew;
            else
            {
                _LoadUserInfo(UserID);
                _Mode = enMode.Update;

            }
        }

        private void _LoadUserInfo(int userID)
        {
            _User = clsUser.Find(userID);
            if (_User == null)
            {
                MessageBox.Show($"User with ID {userID} not found");
                return;
            }

            ctrlPersonDetailsWithFilter1.FilterEnabled = false;
            ctrlPersonDetailsWithFilter1.SelecectedPerson = _User.Person;
            // Fill the form with Person Information
            ctrlPersonDetailsWithFilter1.LoadPersonInfo();
            //Fill the form with User Info
            lblUserID.Text = userID.ToString();
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.PassWord;
            txtConfirmPassword.Text = _User.PassWord;
            chkIsActive.Checked = _User.IsActive;


        }

        private void ctrlPersonDetailsWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void tcUserInfo_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (ctrlPersonDetailsWithFilter1.SelecectedPerson == null && e.TabPageIndex == 1)
            {
                MessageBox.Show("You Must Select a person");
                e.Cancel = true;
            }
            else
            {
                btnSaveNext.Text = "Save";

            }




        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {

        }

        private void btnSaveNext_Click(object sender, EventArgs e)
        {
            // Click on Next button
            if (tcUserInfo.SelectedIndex == 0)
            {
                tcUserInfo.SelectTab(1);

            }
            else //Click on Save Button
            {
                if (!this.ValidateChildren())
                {
                    MessageBox.Show("Il ya des Erreurs");
                    return;
                }

                // Fill the user Inforamtion
                if (_Mode ==enMode.AddNew)
                {
                    _User = new clsUser();
                }

                _User.Person = ctrlPersonDetailsWithFilter1.SelecectedPerson;
                _User.UserName = txtUserName.Text;
                _User.PassWord = txtPassword.Text;
                _User.IsActive = chkIsActive.Checked;



                //Add User 
                if (_User.Save())
                {
                    lblUserID.Text = _User.UserID.ToString();
                    _Mode = enMode.Update;
                    MessageBox.Show("Save Successfully");
                }


            }

        }

        private void txtBox_Validating(object sender, CancelEventArgs e)
        {
            TextBox txtbox = (TextBox)sender;
            if (string.IsNullOrEmpty(txtbox.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbox, "This Field is required");
            }
            else
            {
                errorProvider1.SetError(txtPassword, null);

                if (txtbox.Name == txtUserName.Name)
                {
                    // Check whether we are on update mode and the userName is not modified
                   
                    if (clsUser.DoesUserExist(txtbox.Text))
                    {
                        if (_Mode ==enMode.Update)
                        {
                            if (_User.UserName.ToString()!=txtbox.Text)
                            {
                                errorProvider1.SetError(txtbox, "This UserName is already exist , Try Another");
                                e.Cancel = true;
                            }
                        }
                        else
                        {
                            errorProvider1.SetError(txtbox, "This UserName is already exist , Try Another");
                            e.Cancel = true;
                        }

                    }
                    else
                    {
                        
                        errorProvider1.SetError(txtbox, null);
                    }

                }
                // Check whether the confirm password and password are the same.
                if (txtbox.Name == txtConfirmPassword.Name)
                {
                    if (txtPassword.Text != txtConfirmPassword.Text)
                    {
                        errorProvider1.SetError(txtConfirmPassword, "Confirm Password is not the same");
                        e.Cancel = true;
                    }
                    else
                    {
                        errorProvider1.SetError(txtConfirmPassword, null);
                    }
                }

            }




        }
    }
}
