using DVLD.Globla_Classes;
using DVLD_Business.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Login
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }



        private void btnLogin_Click(object sender, EventArgs e)
        {
            bool Cancel = false;
            txtUserName.Text = "user4";
            txtPassword.Text = "1234";
            if (txtUserName.Text.Trim() == "")
            {
                Cancel = true;
                errorProvider1.SetError(txtUserName, "This field is required");
            }
            else
                errorProvider1.SetError(txtUserName, null);


            if (txtPassword.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPassword, "This field is required");
                Cancel = true;

            }
            else
                errorProvider1.SetError(txtPassword, null);


            if (Cancel)
                return;

            if (!clsUser.DoesUserExist(txtUserName.Text.Trim()))
            {
                errorProvider1.SetError(txtUserName, "This UserName does not exist !");
                return;
            }else
                errorProvider1.SetError(txtUserName, null);

            clsUser _User = clsUser.Find(txtUserName.Text.Trim(), txtPassword.Text.Trim());

            if (_User != null)
            {
                errorProvider1.SetError(txtPassword, null);
                if (_User.IsActive)
                {
                    clsGlobal.CurrentUser = _User;
                    this.Hide();
                    frmMain frm = new frmMain(this);
                    frm.ShowDialog();
                }else
                    MessageBox.Show("Contact your manager to give you access", "Access Denied Your Account is inacif ",MessageBoxButtons.OK,MessageBoxIcon.Stop);

            }
            else
                errorProvider1.SetError(txtPassword, "Incorrect PassWord !!!");

        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {

        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtPassword.Text.Trim() == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "This field is required");
            }
            else
                errorProvider1.SetError(txtPassword, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

   
    }
}
