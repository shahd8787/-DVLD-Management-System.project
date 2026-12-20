using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Business_Layer;
using static DVLD_Business_Layer.clsDVLDBusinessLayer;

namespace Driving___Vehicle_License_Department___DVLD__.project
{
    public partial class showPersonDetails1 : UserControl
    {

        public int _PersonID = -1;
        public clsPerson _Person;

        public int PersonID
        {
            get { return _PersonID; }
        }

        public showPersonDetails1()
        {
            InitializeComponent();
        }

        public void _LoadDate(int PersonID)
        {

            _PersonID = PersonID;
            _Person = clsPerson.Find(_PersonID);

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

            if (!string.IsNullOrEmpty(_Person.ImagePath) && File.Exists(_Person.ImagePath))
            {
                pictureBox11.ImageLocation = _Person.ImagePath;
            }
            else
            {
                pictureBox11.ImageLocation = null;
                pictureBox11.Image = null;
            }


            clsCountry country = clsCountry.Find(_Person.NationalityCountryID);

            if (country != null)
            {
                lblCountry.Text = country.CountryName;
            }
           


        }

        private void ShowPersonDetails_Load(object sender, EventArgs e)
        {

            if(this.DesignMode)
            {
                return;
            }

            if (_PersonID == -1)
            {
                return;
            }

            _LoadDate(_PersonID);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void lLEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            frmUpdatePerson frm5 = new frmUpdatePerson(_PersonID);
            frm5.ShowDialog();
            _LoadDate(_PersonID);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
