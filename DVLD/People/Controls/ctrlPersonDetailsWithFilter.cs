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
        int _PersonID =-1;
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

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if the pressed key is Enter (character code 13)
            if (e.KeyChar == (char)13)
                btnFind.PerformClick();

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

            if (_Person != null)
            {
                _PersonID = _Person.PersonId;
                uctrlShowPersonDetails1.LoadPerson(_Person);
                uctrlShowPersonDetails1.EditLink.Enabled = true;
            }
            else
            {
                MessageBox.Show("Person Not Found");
                uctrlShowPersonDetails1.ResetToDefaultValues();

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

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            
            frmAddUpdatePerson frm = new frmAddUpdatePerson(-1);
            frm.PersonInfoBack += Frm_PersonInfoBack;
            frm.ShowDialog();
        }

        private void Frm_PersonInfoBack(clsPerson _Person)
        {
            uctrlShowPersonDetails1.LoadPerson(_Person);
            _PersonID = _Person.PersonId;
            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Text = _Person.PersonId.ToString();
            uctrlShowPersonDetails1.EditLink.Enabled = true;

        }

        private void ctrlPersonDetailsWithFilter_Load(object sender, EventArgs e)
        {

        }

        public void LoadPersonInfo()
        {
            uctrlShowPersonDetails1.LoadPerson(_Person);

            // Fill the text box of filter value
            cbFilterBy.SelectedIndex = 1;// filter By PersonID
            txtFilterValue.Text = _Person.PersonId.ToString();

        }
        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }

    }
}
