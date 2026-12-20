using DVLD_Business_Layer;
using System;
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
using System.Windows.Forms;
using static DVLD_Business_Layer.clsDVLDBusinessLayer;


namespace Driving___Vehicle_License_Department___DVLD__.project
{
    public partial class ctslDriverLicenseInfo : UserControl
    {
        private int _LicenseID = -1;
        private clsLicense _License;

        public int LicenseID { get { return _LicenseID; } }
        public clsLicense SelectedLicenseInfo { get { return _License; } }

        public ctslDriverLicenseInfo()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage(clsPerson person)
        {
            

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;
            if (!string.IsNullOrEmpty(ImagePath) && File.Exists(ImagePath))
            {
                pbPersonImage.ImageLocation = ImagePath;
            }
            else
            {
                
                pbPersonImage.Image = (_License.DriverInfo.PersonInfo.Gendor == 0) ? Properties.Resources.man_icon_e_01 : Properties.Resources.woman_icon_01;
            }
        }
        private void ctslDriverLicenseInfo_Load(object sender, EventArgs e)
        {

        }

        public void LoadInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.Find(_LicenseID);

            if (_License == null)
            {
                MessageBox.Show("Could not find License ID = " + _LicenseID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }

            clsDriver driver = clsDriver.FindByDriverID(_License.DriverID);

            if(driver != null)
            {
                clsPerson person = clsPerson.Find(driver._PersonID);

                if (person != null)
                {

                    lblName.Text = person.FirstName + " " + _License.DriverInfo.PersonInfo.SecondName + " " + _License.DriverInfo.PersonInfo.ThirdName;
                    lblNationalNo.Text = person.NationalNo;
                    lblGendor.Text = person.Gendor == 0 ? "Male" : "Female";
                    lblDateOfBirth.Text = person.DateOfBirth.ToString("dd/MMM/yyyy");

                    _LoadPersonImage(person);

                }
            }
            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

            if (!string.IsNullOrEmpty(ImagePath) && System.IO.File.Exists(ImagePath))
            {
                pbPersonImage.ImageLocation = ImagePath;
            }
            else
            {
                pbPersonImage.ImageLocation = null;
                pbPersonImage.Image = null;
            }

            lblLicenseID.Text = _License.LicenseID.ToString();
            lblIsActive.Text = _License.IsActive ? "Yes" : "No";
            lblIsDetained.Text = _License.IsDetained ? "Yes" : "No";
            lblClass.Text = _License.LicenseClassIfo.ClassName;
            
            lblDriverID.Text = _License.DriverID.ToString();
            lblIssueDate.Text = _License.IssueDate.ToString("dd/MMM/yyyy");
            lblExpirationDate.Text = _License.ExpirationDate.ToString("dd/MMM/yyyy");
            lblIssueReson.Text = _License.IssueReasonText;
            lblNotes.Text = string.IsNullOrEmpty(_License.Notes) ? "No Notes" : _License.Notes;

            
        }
    }
}
