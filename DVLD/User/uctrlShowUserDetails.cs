using DVLD.Global;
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
    public partial class uctrlShowUserDetails : UserControl
    {
        clsUser _User;
        public uctrlShowUserDetails()
        {
            InitializeComponent();
        }
        public void LoadUserInfor(clsUser User)
        {
            _User = User;
            if (_User != null)
                _FillTheCardWithInfo();
        }
        private void uctrlShowUserDetails_Load(object sender, EventArgs e)
        {




        }

        private void _FillTheCardWithInfo()
        {
            //Load Personal information
            ctrlPersonCard1.LoadPerson(_User.Person);
            //Load Login Info
            lblUserID.Text = _User.UserID.ToString();
            lblUserName.Text = _User.UserName.ToString();
            lblIsActive.Text = _User.IsActive ? "Yes" : "No";
        }
    }
}
