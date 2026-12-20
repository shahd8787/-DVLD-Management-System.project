using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Business_Layer;
using static DVLD_Business_Layer.clsDVLDBusinessLayer;

namespace Driving___Vehicle_License_Department___DVLD__.project
{
    public partial class ctslPersonCardWithFilter : UserControl
    {
        public int _PersonID = -1;
        public clsPerson _Person;

        public int PersonID
        {
            get { return _PersonID; }
        }


        public ctslPersonCardWithFilter()
        {
            InitializeComponent();
        }

        public void _FillPersonInfo()
        {
            _PersonID = _Person._PersonID;

            if (_PersonID == -1)
            {
                return;
            }


                string FullName = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;

            lblPersonID.Text = _Person._PersonID.ToString();
            lblName.Text = FullName;

            lblNationalNo.Text = _Person.NationalNo;
            lblPhone.Text = _Person.Phone;
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();

            if (_Person.Gendor == 0)
                lblGendor.Text = "Male";
            else
                lblGendor.Text = "Female";


            clsCountry country = clsCountry.Find(_Person.NationalityCountryID);

            if (country != null)
            {
                lblCountry.Text = country.CountryName;
            }

        }

        public void _EnableFilterBy()
        {
            txtFilterValue.Enabled = false;
            btnAdd.Enabled = false;
            btnFind.Enabled = false;
        }
        public void _LoadDate(int PersonID)
        {
            if(this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            _PersonID = PersonID;
            _Person = clsPerson.Find(_PersonID);

            string ImagePath = _Person.ImagePath;

            if (!string.IsNullOrEmpty(ImagePath) && System.IO.File.Exists(ImagePath))
            {
                pbPersonImage.ImageLocation = ImagePath;
            }
            else
            {
                pbPersonImage.ImageLocation = null;
                pbPersonImage.Image = null;
            }

            if (_Person == null)
            {
                MessageBox.Show("No Person with PersonID " + _PersonID.ToString(), "Error");
            }
            _FillPersonInfo();

        }
        private void FindPerson()
        {

            if (string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
            {
                MessageBox.Show("Please enter a value to search.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int personID = -1;

            if (cbFilterby.Text == "PersonID")
            {
                if (int.TryParse(txtFilterValue.Text.Trim(), out personID))
                {
                    _LoadDate(personID);
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else if (cbFilterby.Text == "National No." || cbFilterby.Text == "National No")
            {
                clsPerson person = clsPerson.Find(txtFilterValue.Text.Trim());
                if (person != null)
                {
                    _LoadDate(person._PersonID);
                }
                else
                {
                    MessageBox.Show("No person found with this National No.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void ctslPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            FindPerson();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddNewPerson frm9 = new frmAddNewPerson();
            frm9.ShowDialog();
        }
    }
}
