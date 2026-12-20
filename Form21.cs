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
    public partial class frmTakeTest : Form
    {

        private int _TestAppointmentID = -1;
        private int _TestID = -1;
        private clsTestAppointment _TestAppointment;
        private clsTest _Test;
        private int _LocalAppID = -1;
        private clsLocalDrivingLicense _LocalDrivingLicenseApplication;


        public frmTakeTest(int LocalDrivingLicenseApplicationID,int testAppointmentID)
        {
            InitializeComponent();
            _TestAppointmentID = testAppointmentID;
            _LocalAppID = LocalDrivingLicenseApplicationID;

        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {

            _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);

            if (_TestAppointment == null)
            {
                MessageBox.Show("No Appointment Found with ID = " + _TestAppointmentID,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }

            if (_TestAppointment.IsLocked)
            {
                btnSave.Enabled = false;
            }

            _LocalDrivingLicenseApplication = clsLocalDrivingLicense.FindByLocalAppID(_LocalAppID);
            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No Local Driving License Application found with ID = " + _LocalAppID,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }



            lblDLAppID.Text = _TestAppointment.LocalDrivingLicenseApplicationID.ToString();
            clsLicenseClass licenseClass = clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID);
            lblDClass.Text = licenseClass != null ? licenseClass.ClassName : "[????]";



            clsPerson person = clsPerson.Find(_LocalDrivingLicenseApplication.ApplicantPersonID);
            lblName.Text = person != null ? person.FirstName + " " + person.SecondName + " " + person.ThirdName : "[????]";


            lblTrial.Text = "0";
            lblDate.Text = _TestAppointment.AppointmentDate.ToString("dd/MMM/yyyy");
            lblFees.Text = _TestAppointment.PaidFees.ToString();

            _Test = clsTest.FindByTestAppointmentID(_TestAppointmentID);

            if (_Test != null)
            {
                _TestID = _Test.TestID;
                lblTestID.Text = _Test.TestID.ToString();
                rbPass.Checked = _Test.TestResult;
                rbFail.Checked = !_Test.TestResult;
                txtNotes.Text = _Test.Notes;

                rbPass.Enabled = false;
                rbFail.Enabled = false;
                txtNotes.Enabled = false;
                btnSave.Enabled = false;
            }
            
            else
            {
                _Test = new clsTest();
                lblTestID.Text = "Not Taken Yet";
                rbPass.Checked = true;
                rbPass.Enabled = true;
                rbFail.Enabled = true;
                txtNotes.Enabled = true;
                btnSave.Enabled = true;
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
            "Are you sure you want to save? After that you cannot change the Pass/Fail results after you save.",
            "Confirm",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            _Test.TestAppointmentID = _TestAppointmentID;
            _Test.TestResult = rbPass.Checked;
            _Test.Notes = txtNotes.Text.Trim();
            _Test.CreatedByUserID = clsGlobal.CurrentUser._UserID;

            if (!_Test.SaveAdd())
            {
                MessageBox.Show("Data is not saved successfully.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblTestID.Text = _Test.TestID.ToString();
            _TestAppointment.IsLocked = true;
            _TestAppointment.SaveUpdate();

            rbPass.Enabled = false;
            rbFail.Enabled = false;
            txtNotes.Enabled = false;
            btnSave.Enabled = false;

            MessageBox.Show("Data Saved Successfully.",
                "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
