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
        int _PersonID = 0;
        clsPerson _Person;

        public frmShowPersonDetails(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        private void frmShowPersonDetails_Load(object sender, EventArgs e)
        {

        }

        private void uctrlShowPersonDetails1_Load(object sender, EventArgs e)
        {
            uctrlShowPersonDetails1.LoadPerson(_PersonID);
        }

    }
}
