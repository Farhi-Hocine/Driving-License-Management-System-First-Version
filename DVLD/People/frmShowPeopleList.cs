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
            cbFilterBy.DataSource = clsPerson.GetColumnsNameFromPeopleTable();

        }

        private void frmShowPeopleList_Load(object sender, EventArgs e)
        {

        }


        private void frmShowPeopleList_Load_1(object sender, EventArgs e)
        {

        }

        private void dgvPeople_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
