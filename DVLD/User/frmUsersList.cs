using DVLD_Business.Users;
using System;
using System.CodeDom.Compiler;
using System.Data;
using System.Windows.Forms;

namespace DVLD.User
{
    public partial class frmUsersList : Form
    {
        static private DataTable _AllUsers = clsUser.GetAllUsers();
        private string ColumnName;
        public frmUsersList()
        {
            InitializeComponent();
        }

        private void frmUsersList_Load(object sender, EventArgs e)
        {
            dgvUsers.DataSource = _AllUsers;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            _DisplayTxtBoxOrCbBox();

            ColumnName = _GetColumnName();
        }

        //Get the column name from the cbFilterBy and modify it to match the name of the data table column
        private string _GetColumnName()
        {
            return cbFilterBy.Text.Replace(" ", "");
        }

        private void _DisplayTxtBoxOrCbBox()
        {
            _AllUsers.DefaultView.RowFilter = "";

            if (cbFilterBy.Text == "None")
            {
                txtFilterValue.Visible = false;
                cbIsActive.Visible = false;
                return;
            }
            if (cbFilterBy.Text == "Is Active")
            {
                txtFilterValue.Clear();
                txtFilterValue.Visible = false;
                cbIsActive.Visible = true;
                return;
            }

            txtFilterValue.Clear();
            cbIsActive.Visible = false;
            txtFilterValue.Visible = true;


        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            _AllUsers.DefaultView.RowFilter = _CreateFilter();
        }

        private string _CreateFilter()
        {
            
            if (txtFilterValue.Visible)
            {
                if (ColumnName == "None" || string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
                    return string.Empty;

                if (ColumnName == "PersonID" || ColumnName == "UserID")
                    return string.Format("[{0}] = {1}", ColumnName, txtFilterValue.Text.Trim());

                return string.Format("[{0}] LIKE '{1}%'", ColumnName, txtFilterValue.Text.Trim());
            }

            //cbIsActive is visible



            if (cbIsActive.Text != "All")
                return string.Format("[{0}] = {1}", ColumnName, cbIsActive.Text == "Yes");

            return string.Empty;

        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            _AllUsers.DefaultView.RowFilter = _CreateFilter();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();

            //Refresh Data
            _AllUsers = clsUser.GetAllUsers();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedUserID = (int)dgvUsers.SelectedRows[0].Cells[0].Value;
            frmAddUpdateUser frmUpdate = new frmAddUpdateUser(selectedUserID);

            frmUpdate.ShowDialog();

            //Refresh Data
            _AllUsers = clsUser.GetAllUsers();
            dgvUsers.DataSource = _AllUsers;
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // show user deatails
            frmShowUserDetails frmUserDetails = new frmShowUserDetails((int)dgvUsers.SelectedRows[0].Cells[0].Value);
            frmUserDetails.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUser = new frmAddUpdateUser();
            frmAddUser.ShowDialog();
            //Refresh Data
            _AllUsers = clsUser.GetAllUsers();
            dgvUsers.DataSource = _AllUsers;
        }

        private void ChangePasswordtoolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            frmChangePassword frmChangePassword = new frmChangePassword(Convert.ToInt32(dgvUsers.SelectedRows[0].Cells[0].Value));
            frmChangePassword.ShowDialog();
            //Refresh
            _AllUsers = clsUser.GetAllUsers();
            dgvUsers.DataSource = _AllUsers;
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult response = MessageBox.Show($"Do you Want To remove this User : {dgvUsers.SelectedRows[0].Cells[2].Value} with ID = {dgvUsers.SelectedRows[0].Cells[0].Value}",
                "Be Carfull",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
            if (response == DialogResult.Yes)
            {
                if (clsUser.DeleteUser(Convert.ToInt32(dgvUsers.SelectedRows[0].Cells[0].Value)))
                {
                    MessageBox.Show("Deletion Successfully", "Person Deleted");
                    //Refesh Data
                    _AllUsers = clsUser.GetAllUsers();
                    dgvUsers.DataSource = _AllUsers;
                }
                else
                    MessageBox.Show("Person is not deleted", "This User Has Related Data",MessageBoxButtons.OK,MessageBoxIcon.Error);

            }

        }
    }
}
