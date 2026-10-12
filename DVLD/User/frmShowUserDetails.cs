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
    public partial class frmShowUserDetails : Form
    {
        clsUser _User;
        public frmShowUserDetails(int UserID)
        {
            InitializeComponent();
            _User = clsUser.Find(UserID);
            if (_User==null)
            {
                MessageBox.Show($"Error When Loading the User Info with ID {UserID}","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close();
            }

            uctrlShowUserDetails1.LoadUserInfor(_User);
        }

        private void frmShowUserDetails_Load(object sender, EventArgs e)
        {

        }

       
    }
}
