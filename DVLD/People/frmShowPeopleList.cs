using DVLD.Global;
using DVLD_Business.People;
using System;
using System.Data;
using System.Windows.Forms;


namespace DVLD.People
{
    public partial class frmShowPeopleList : Form
    {

        private static DataTable peopleData = clsPerson.GetAllPeople();
        DataView dv = new DataView(peopleData);


        public frmShowPeopleList()
        {
            InitializeComponent();

            _LoadDgvPeopleWithData();
            _SetUpCbFilterOptions();
            lblRecordsCount.Text = peopleData.Rows.Count.ToString();
        }

        private void _LoadDgvPeopleWithData()
        {
            
            dgvPeople.DataSource = peopleData;

        }
        private void _SetUpCbFilterOptions()
        {

            cbFilterBy.DataSource = clsPerson.GetColumnsNameFromPeopleTable();
            cbFilterBy.SelectedIndex = 0;
        }


        private void frmShowPeopleList_Load_1(object sender, EventArgs e)
        {

        }

        private void dgvPeople_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtFilterValue.Visible = (cbFilterBy.SelectedIndex == 0) ? false : true;
            txtFilterValue.Text = string.Empty;

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            string Filter = CreateFilter();


            if (Filter == string.Empty)
            {
                dgvPeople.DataSource = peopleData;
            }
            else
            {
                try
                {
                    dv.RowFilter = Filter;
                    dgvPeople.DataSource = dv;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }
        }
        private string CreateFilter()
        {
            string Filter = "";
            string column = cbFilterBy.SelectedItem.ToString();
            string value = txtFilterValue.Text;
            if (!string.IsNullOrEmpty(value))
            {
                if (cbFilterBy.SelectedIndex == 1 || cbFilterBy.SelectedIndex == 7)
                    Filter = $"{cbFilterBy.SelectedItem} = {value}";
                else
                    Filter = $"{cbFilterBy.SelectedItem} = '{value}'";
            }

            return Filter;
        }
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 1 || cbFilterBy.SelectedIndex == 7)
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(-1);
            frm.ShowDialog();
            peopleData = clsPerson.GetAllPeople();
            _LoadDgvPeopleWithData();
        }

        private void tsmiAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(-1);
            frm.ShowDialog();
            peopleData = clsPerson.GetAllPeople();
            _LoadDgvPeopleWithData();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvPeople.SelectedRows.Count > 0)
            {
                int selectedPersonID = (int)dgvPeople.SelectedRows[0].Cells[0].Value;
                frmAddUpdatePerson frm = new frmAddUpdatePerson(selectedPersonID);
                frm.ShowDialog();
                peopleData = clsPerson.GetAllPeople();
                _LoadDgvPeopleWithData();
            }

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvPeople.SelectedRows.Count > 0)
            {
                int selectedPersonID = (int)dgvPeople.SelectedRows[0].Cells[0].Value;
                DialogResult result = MessageBox.Show($"Are you sure to delet the person with \n ID ={selectedPersonID} ?", "Delete Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

                if (result == DialogResult.Yes)
                {

                    if (clsPerson.DeletePerson(selectedPersonID))
                    {
                        MessageBox.Show( "Successful Delete");
                        peopleData = clsPerson.GetAllPeople();
                        _LoadDgvPeopleWithData();
                    }
                    else
                    {
                        MessageBox.Show("Person Can not be deleted because there are linked data to him !","",MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }

            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvPeople.SelectedRows.Count > 0)
            {
                int selectedPersonID = (int)dgvPeople.SelectedRows[0].Cells[0].Value;
                frmShowPersonDetails frm = new frmShowPersonDetails(clsPerson.Find(selectedPersonID));
                frm.ShowDialog();

                peopleData = clsPerson.GetAllPeople();
                _LoadDgvPeopleWithData();

            }
        }
    }
}
