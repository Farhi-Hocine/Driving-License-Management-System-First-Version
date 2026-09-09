using System;
using System.Windows.Forms;
using DVLD.People;

namespace DVLD
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This is a test message.");
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmShowPeopleList = new frmShowPeopleList();
            frmShowPeopleList.ShowDialog();
        }
    }
}
