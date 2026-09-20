using DVLD.Global;
using DVLD_Business;
using DVLD_Business.People;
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
    public partial class frmShowPersonDetails : Form
    {
        clsPerson _Person;

        public frmShowPersonDetails(clsPerson Person)
        {
            InitializeComponent();
            _Person = Person;
        }

        private void frmShowPersonDetails_Load(object sender, EventArgs e)
        {

        }

        private void uctrlShowPersonDetails1_Load(object sender, EventArgs e)
        {

            

            if (uctrlShowPersonDetails1.LoadPerson(_Person))
                uctrlShowPersonDetails1.EditLink.Enabled = true;
            else
                MessageBox.Show("Person Not Found ", "",MessageBoxButtons.OK, MessageBoxIcon.Error);
            
              
        }

    }
}
