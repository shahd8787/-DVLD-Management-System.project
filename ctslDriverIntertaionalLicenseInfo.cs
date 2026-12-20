using DVLD_Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business_Layer.clsDVLDBusinessLayer;

namespace Driving___Vehicle_License_Department___DVLD__.project
{
    public partial class ctslDriverIntertaionalLicenseInfo : UserControl
    {
        private int _InternationalLicenseID = -1;
        private clsInternationalLicense _InternationalLicense;
        public ctslDriverIntertaionalLicenseInfo()
        {
            InitializeComponent();
        }

        private void ctslDriverIntertaionalLicenseInfo_Load(object sender, EventArgs e)
        {

        }
        public int InternationalLicenseID
        {
            get { return _InternationalLicenseID; }
        }

        public void LoadInfo(int InternationalLicenseID)
        {
            _InternationalLicenseID = InternationalLicenseID;
            _InternationalLicense = clsInternationalLicense.Find(_InternationalLicenseID);

            if (_InternationalLicense == null)
            {
                MessageBox.Show("Could not find International License ID = " + _InternationalLicenseID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
                return;
            }

            lblIntLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
            lblIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";
            lblLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lblDriverID.Text = _InternationalLicense.DriverID.ToString();
            lblIssueDate.Text = _InternationalLicense.IssueDate.ToString("dd/MMM/yyyy");
            lblExpirationDate.Text = _InternationalLicense.ExpirationDate.ToString("dd/MMM/yyyy");

            
            clsDriver driver = clsDriver.FindByDriverID(_InternationalLicense.DriverID);
            if (driver != null)
            {
                clsPerson person = clsPerson.Find(driver._PersonID);
                if (person != null)
                {
                    lblName.Text = person.FirstName + " " + person.SecondName + " " + person.ThirdName + " " + person.LastName;
                    lblNationalNo.Text = person.NationalNo;
                    lblGendor.Text = person.Gendor == 0 ? "Male" : "Female";
                    lblDateOfBirth.Text = person.DateOfBirth.ToString("dd/MMM/yyyy");

                    


                    _LoadPersonImage(person);
                }
            }



        }

        private void _LoadPersonImage(clsPerson person)
        {
            if (person == null) return;

            string ImagePath = person.ImagePath;

            if (!string.IsNullOrEmpty(ImagePath) && File.Exists(ImagePath))
            {
                pbPersonImage.ImageLocation = ImagePath;
            }
            else
            {
                
                pbPersonImage.Image = (person.Gendor == 0) ? Properties.Resources.man_icon_e_01 : Properties.Resources.woman_icon_01;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
    
}
