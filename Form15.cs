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
    public partial class frmNewLocalDrivingLicense : Form
    {
        private int PersonID  ;
        private string _UserName = clsGlobal.CurrentUser.UserName;
        private int _UserID = clsGlobal.CurrentUser._UserID;
        private clsLocalDrivingLicense _LocalDrivingLicenseApplication;

        public frmNewLocalDrivingLicense()
        {
            InitializeComponent();
        }

        private void _FillLicenseClassesInComboBox()
        {
            DataTable dtLicenseClasses = clsLicenseClass.GetAllLicenseClasses();

            cbLicenseClass.Items.Clear();
            foreach (DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"].ToString());
            }

            if (cbLicenseClass.Items.Count > 0)
            {
                cbLicenseClass.SelectedIndex = 0;
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void _ResetDefaultValues()
        {
            _FillLicenseClassesInComboBox();

            _LocalDrivingLicenseApplication = new clsLocalDrivingLicense();

            tabPage2.Enabled = false;
            btnSave.Enabled = false;

            lblApplicationDate.Text = DateTime.Now.ToShortDateString();

            lblAppFees.Text = "15";

            lblUserName.Text = _UserName;
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void frmNewLocalDrivingLicense_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (ctslPersonCardWithFilter1._PersonID != -1)
            {
                tabPage2.Enabled = true;
                btnSave.Enabled = true;
            }
            else
            {
                MessageBox.Show("Please Select a Person First", "Error");
                tabPage2.Enabled = false;
                btnSave.Enabled = false;
            }
        }

        private bool _ValidateBusinessRules(clsLicenseClass selectedLicenseClass)
        {
            
            clsPerson person = clsPerson.Find(ctslPersonCardWithFilter1._PersonID);
            if (person != null)
            {
                int applicantAge = DateTime.Now.Year - person.DateOfBirth.Year;
                if (person.DateOfBirth.Date > DateTime.Now.AddYears(-applicantAge))
                {
                    applicantAge--;
                }

                if (applicantAge < selectedLicenseClass.MinimumAllowedAge)
                {
                    MessageBox.Show($"Person is not old enough for this license class. Minimum allowed age is {selectedLicenseClass.MinimumAllowedAge} years.",
                        "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }


            int activeApplicationID = clsLocalDrivingLicense.GetActiveOrCompletedApplicationID(
            ctslPersonCardWithFilter1._PersonID, selectedLicenseClass.LicenseClassID);

            if (activeApplicationID != -1)
            {
                MessageBox.Show($"Choose another License Class, the selected Person Already have an active application for the selected class with id={activeApplicationID}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ctslPersonCardWithFilter1._PersonID == -1)
            {
                MessageBox.Show("Please select a person first.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
 
            }

            clsLicenseClass selectedLicenseClass = clsLicenseClass.Find(cbLicenseClass.Text);
            if (selectedLicenseClass == null)
            {
                MessageBox.Show("Please select a valid license class.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_ValidateBusinessRules(selectedLicenseClass))
            {
                return;
            }

            _LocalDrivingLicenseApplication.ApplicantPersonID = ctslPersonCardWithFilter1._PersonID;
            _LocalDrivingLicenseApplication.ApplicationDate = DateTime.Now;
            _LocalDrivingLicenseApplication.ApplicationTypeID = 1;
            _LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
            _LocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;
            _LocalDrivingLicenseApplication.PaidFees = Convert.ToDecimal(lblAppFees.Text);
            _LocalDrivingLicenseApplication.CreatedByUserID = _UserID;
            _LocalDrivingLicenseApplication.LicenseClassID = selectedLicenseClass.LicenseClassID;

            if (_LocalDrivingLicenseApplication.SaveAddLocal())
            {
                lblApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
                btnSave.Enabled = false;

                MessageBox.Show("Data Saved Successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("ID", _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString());
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
    
}
