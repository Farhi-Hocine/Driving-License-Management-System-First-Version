using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class frmShowPeopleList : Form
    {
        public frmShowPeopleList()
        {
            InitializeComponent();
        }

        private void frmShowPeopleList_Load(object sender, EventArgs e)
        {

        }

        private void dgvPeople_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmShowPeopleList_Load_1(object sender, EventArgs e)
        {
            MessageBox.Show("This is a test message.");
        }
    }
}
