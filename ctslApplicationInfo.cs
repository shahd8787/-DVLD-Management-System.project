using DVLD_Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business_Layer.clsDVLDBusinessLayer;

namespace Driving___Vehicle_License_Department___DVLD__.project
{
    public partial class ctslApplicationInfo : UserControl
    {
        public int _LocalDrivingLicenseApplicationID = -1;
        public int _ApplicationID = -1;
        public int _ApplicantPersonID = -1;
        public int _LicenseID = -1;
        public clsLocalDrivingLicense _LocalApplication; 

        public int LocalDrivingLicenseApplicationID
        {
            get { return _LocalDrivingLicenseApplicationID; }
        }

        public int ApplicationID
        {
            get { return _ApplicationID; }
        }

        public int ApplicationLicensePersonID
        {
            get { return _ApplicantPersonID; }
        }

        public int LicnseID
        {
            get { return _LicenseID; }
        }

        public ctslApplicationInfo()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfo(int localDrivingLicenseApplicationID)
        {
           
            _LocalApplication = clsLocalDrivingLicense.FindByLocalAppID(localDrivingLicenseApplicationID);

            if (_LocalApplication == null)
            {
                MessageBox.Show($"No Local Driving License Application found with ID = {localDrivingLicenseApplicationID}",
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            clsPerson person = clsPerson.Find(_LocalApplication.ApplicantPersonID);
            string ImagePath = person.ImagePath;

            if (!string.IsNullOrEmpty(ImagePath) && System.IO.File.Exists(ImagePath))
            {
                pbPersonImage.ImageLocation = ImagePath;
            }
            else
            {
                pbPersonImage.ImageLocation = null;
                pbPersonImage.Image = null;
            }

            _FillApplicationInfo();
        }

        private void _FillApplicationInfo()
        {
            _LocalDrivingLicenseApplicationID = _LocalApplication.LocalDrivingLicenseApplicationID;
            _ApplicationID = _LocalApplication.ApplicationID;
            _ApplicantPersonID = _LocalApplication.ApplicantPersonID;

            _LicenseID = clsLicense.GetActiveLicenseIDByApplicationID(_ApplicationID);
            llShowLicenseInfo.Enabled = (_LicenseID != -1);


            lblDLAppID.Text = _LocalDrivingLicenseApplicationID.ToString();

            clsLicenseClass licenseClass = clsLicenseClass.Find(_LocalApplication.LicenseClassID);
            lblAppliedLicense.Text = licenseClass != null ? licenseClass.ClassName : "[????]";

            int passedTests = clsLocalDrivingLicense.GetPassedTestsCount(_LocalDrivingLicenseApplicationID);
            lblPassedTest.Text = $"{passedTests}/3";

            
            lblID.Text = _ApplicationID.ToString();
            lblStatus.Text = _LocalApplication.StatusText; 
            lblFees.Text = _LocalApplication.PaidFees.ToString("0.00");

            clsApplicationType appType = clsApplicationType.Find(_LocalApplication.ApplicationTypeID);
            lblType.Text = appType != null ? appType.ApplicationTypeTitle : "[????]";

            clsPerson person = clsPerson.Find(_ApplicantPersonID);
            lblApplicant.Text = person != null ? person.FirstName + " " + person.SecondName + " " + person.ThirdName : "[????]";

            lblDate.Text = _LocalApplication.ApplicationDate.ToShortDateString();
            lblStaDate.Text = _LocalApplication.LastStatusDate.ToShortDateString();

            clsUser createdByUser = clsUser.Find(_LocalApplication.CreatedByUserID);
            lblCreateBy.Text = createdByUser != null ? createdByUser.UserName : "[????]";
        }


        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void ctslApplicationInfo_Load(object sender, EventArgs e)
        {

        }

        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_ApplicantPersonID == -1)
                return;

            
            frmShowDetails frm = new frmShowDetails(_ApplicantPersonID);
            frm.ShowDialog();

            
            clsPerson person = clsPerson.Find(_ApplicantPersonID);
            if (person != null)
            {
                lblApplicant.Text = person.FirstName + "" + person.SecondName + "" + person.ThirdName;
            }
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            int LicenseID = clsLocalDrivingLicense.FindByLocalAppID(LocalDrivingLicenseApplicationID).GetActiveLicenseID();

            if (LicenseID != -1)
            {
                frmDriverLicenseInfo frm = new frmDriverLicenseInfo(LicenseID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No License Found!", "No License", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
