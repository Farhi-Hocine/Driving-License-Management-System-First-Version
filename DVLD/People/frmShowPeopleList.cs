using DVLD_Business.People;
using System;
using System.Windows.Forms;


namespace DVLD.People
{
    public partial class frmShowPeopleList : Form
    {
        public frmShowPeopleList()
        {
            InitializeComponent();
            dgvPeople.DataSource = clsPerson.GetAllPeople();

        }

        private void frmShowPeopleList_Load(object sender, EventArgs e)
        {

        }


        private void frmShowPeopleList_Load_1(object sender, EventArgs e)
        {

        }
    }
}
