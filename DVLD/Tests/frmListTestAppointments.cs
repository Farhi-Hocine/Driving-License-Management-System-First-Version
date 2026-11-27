using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Tests
{
    public partial class frmListTestAppointments : Form
    {
        public frmListTestAppointments()
        {
            InitializeComponent();
        }

        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {

        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            frmScheduleTest frm = new frmScheduleTest();
            frm.ShowDialog();
        }
    }
}
