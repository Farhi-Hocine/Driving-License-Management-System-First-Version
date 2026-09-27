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

namespace DVLD.People.Controls
{
    public partial class ctrlPersonDetailsWithFilter : UserControl
    {

        clsPerson _Person;
        public bool FilterEnabled
        {
            get { return gbFilters.Enabled; }
            set { gbFilters.Enabled = value; }
        }

        public clsPerson SelecectedPerson
        {
            get { return uctrlShowPersonDetails1.SelectedPersonInfo; }
            set { _Person = value; }
        }


        public ctrlPersonDetailsWithFilter()
        {
            InitializeComponent();
            cbFilterBy.SelectedIndex = 0;
        }

        private void ctrlPersonDetailsWithFilter_Load(object sender, EventArgs e)
        {

        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Person ID")
                    e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);   
            
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Clear();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Error","Required Field missing",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            if (cbFilterBy.Text=="Person ID")
            {
                 
                _Person = clsPerson.Find(int.Parse(txtFilterValue.Text));
            }
            else
            {
                _Person = clsPerson.Find(txtFilterValue.Text.Trim());
            }

            if(_Person != null)
            {
                uctrlShowPersonDetails1.LoadPerson(_Person);
                uctrlShowPersonDetails1.EditLink.Enabled = true;
            }
        }

        private void txtFilterValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilterValue.Text))
            {
                e.Cancel = true;

                errorProvider1.SetError(txtFilterValue, "This Field is Required");
            }
            else
                errorProvider1.Clear();
        }
    }
}
