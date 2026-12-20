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
    public partial class frmScheduleTest : Form
    {
        public enum enCreationMode { FirstTimeSchedule = 0, RetakeTestSchedule = 1 }
        private enCreationMode _CreationMode = enCreationMode.FirstTimeSchedule;
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode = enMode.AddNew;

        private int _LocalAppID = -1;
        private int _TestTypeID = -1;
        private int _AppointmentID = -1;
        private clsLocalDrivingLicense _LocalDrivingLicenseApplication;
        private clsTestAppointment _TestAppointment;
        private string _TestTypeTitle;

        public frmScheduleTest()
        {
            InitializeComponent();
        }

        public frmScheduleTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            InitializeComponent();
            _LocalAppID = LocalDrivingLicenseApplicationID;
            _TestTypeID = TestTypeID;
            _AppointmentID = -1;
            _Mode = enMode.AddNew;
        }

        public frmScheduleTest(int LocalDrivingLicenseApplicationID, int TestTypeID, int AppointmentID)
        {
            InitializeComponent();
            _LocalAppID = LocalDrivingLicenseApplicationID;
            _TestTypeID = TestTypeID;
            _AppointmentID = AppointmentID;
            _Mode = enMode.Update;
        }


        private void Form20_Load(object sender, EventArgs e)
        {
            _LoadTestTypeInfo();

            _LocalDrivingLicenseApplication = clsLocalDrivingLicense.FindByLocalAppID(_LocalAppID);
            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No Local Driving License Application found with ID = " + _LocalAppID,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }


            string TestTypeTitle = clsTestTypes.Find(_TestTypeID)._TestTypeTitle;
            int totalPreviousAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(
                _LocalAppID, TestTypeTitle).Rows.Count;

            if (_Mode == enMode.AddNew)
            {

                if (_LocalDrivingLicenseApplication.DoesAttendTestType(_TestTypeID))
                {
 
                    _CreationMode = enCreationMode.RetakeTestSchedule;
                    lblTestTitle.Text = "Schedule Retake Test";
                    gbRetakeTestInfo.Enabled = true;

                   
                    decimal retakeAppFees = clsApplicationType.Find((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees;
                    lblAppFees.Text = retakeAppFees.ToString();
                    lblRTestAppID.Text = "N/A";
                    decimal.TryParse(lblFees.Text, out decimal baseTestFees);
                    lblTotalFees.Text = (baseTestFees + retakeAppFees).ToString();
                }
                else
                {
                    
                    _CreationMode = enCreationMode.FirstTimeSchedule;
                    lblTestTitle.Text = "Schedule Test";
                    gbRetakeTestInfo.Enabled = false;
                    lblAppFees.Text = "0";
                    lblRTestAppID.Text = "N/A";
                    lblTotalFees.Text = lblFees.Text;
                }
           
            }

            
            lblDLAppID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();

            clsLicenseClass licenseClass = clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID);
            lblDClass.Text = licenseClass != null ? licenseClass.ClassName : "[????]";

            

            clsPerson person = clsPerson.Find(_LocalDrivingLicenseApplication.ApplicantPersonID);
            lblName.Text = person != null ? person.FirstName + " " + person.SecondName + " " + person.ThirdName : "[????]";

            
            lblTrial.Text = totalPreviousAppointments.ToString();

            if (_Mode == enMode.AddNew)
            {
                lblFees.Text = clsTestTypes.Find(_TestTypeID)._TestTypeFees.ToString("0.##"); 
                dtpAppointmentDate.MinDate = DateTime.Now;
                dtpAppointmentDate.Value = DateTime.Now;

                _TestAppointment = new clsTestAppointment();
            }
            else
            {
                _TestAppointment = clsTestAppointment.Find(_AppointmentID);
                if (_TestAppointment == null)
                {
                    MessageBox.Show("No Appointment found with ID = " + _AppointmentID,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                
                if (_TestAppointment.IsLocked)
                {
                    dtpAppointmentDate.Enabled = false;
                    btnSave.Enabled = false;
                    MessageBox.Show("Appointment is locked because the person already took the test.",
                        "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                
                dtpAppointmentDate.MinDate = _TestAppointment.AppointmentDate < DateTime.Now
                    ? _TestAppointment.AppointmentDate
                    : DateTime.Now;
                dtpAppointmentDate.Value = _TestAppointment.AppointmentDate;
                lblFees.Text = _TestAppointment.PaidFees.ToString("0.##");

                _CreationMode = _TestAppointment.RetakeTestApplicationID != -1
                    ? enCreationMode.RetakeTestSchedule
                    : enCreationMode.FirstTimeSchedule;
            }

            _LoadRetakeTestInfo();
        }

        private void _LoadTestTypeInfo()
        {
            clsTestTypes testType = clsTestTypes.Find(_TestTypeID);
            if (testType != null)
            {
                lblTestTitle.Text = testType._TestTypeTitle; 
                this.Text = testType._TestTypeTitle;
            }

        }

        private void _LoadRetakeTestInfo()
        {
            decimal testFees = Convert.ToDecimal(lblFees.Text);

            if (_CreationMode == enCreationMode.RetakeTestSchedule)
            {
                gbRetakeTestInfo.Enabled = true;

                
                clsApplicationType retakeAppType = clsApplicationType.Find(7);
                decimal retakeFees = retakeAppType != null ? retakeAppType.ApplicationFees : 0m;

                lblAppFees.Text = retakeFees.ToString("0.##");
                lblRTestAppID.Text = _TestAppointment.RetakeTestApplicationID != -1
                    ? _TestAppointment.RetakeTestApplicationID.ToString()
                    : "N/A";
                lblTotalFees.Text = (testFees + retakeFees).ToString("0.##");
            }
            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblAppFees.Text = "0";
                lblRTestAppID.Text = "N/A";
                lblTotalFees.Text = testFees.ToString("0.##");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private bool _HandleRetakeApplication()
        {
            
            if (_Mode == enMode.AddNew && _CreationMode == enCreationMode.RetakeTestSchedule && _TestAppointment.RetakeTestApplicationID == -1)
            {

                clsApplication retakeApplication = new clsApplication();
                retakeApplication.ApplicantPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID; 
                retakeApplication.ApplicationDate = DateTime.Now;
                retakeApplication.ApplicationTypeID = 8;
                retakeApplication.ApplicationStatus = clsApplication.enApplicationStatus.New; 
                retakeApplication.LastStatusDate = DateTime.Now;
                retakeApplication.PaidFees = Convert.ToDecimal(lblAppFees.Text);
                retakeApplication.CreatedByUserID = clsGlobal.CurrentUser._UserID; 

                if (!retakeApplication.SaveAddApp())
                {
                    //_TestAppointment.RetakeTestApplicationID = retakeApplication.ApplicationID;
                    MessageBox.Show("Failed to create Retake Test Application.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                _TestAppointment.RetakeTestApplicationID = retakeApplication.ApplicationID;
                lblRTestAppID.Text = retakeApplication.ApplicationID.ToString();
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeApplication())
                return;

            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalAppID;
            _TestAppointment.AppointmentDate = dtpAppointmentDate.Value;
            _TestAppointment.PaidFees = Convert.ToDecimal(lblFees.Text);
            _TestAppointment.CreatedByUserID = clsGlobal.CurrentUser._UserID; 


            bool isSaved = (_Mode == enMode.AddNew)
                ? _TestAppointment.SaveAdd()
                : _TestAppointment.SaveUpdate();


            if (isSaved)
            {
                _Mode = enMode.Update;
                lblRTestAppID.Text = _TestAppointment.RetakeTestApplicationID.ToString();
                MessageBox.Show("Appointment Saved Successfully.",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
               
                this.Close();

            }
            else
            {
                MessageBox.Show("Error: Data is not saved successfully.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}
