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

namespace Driving___Vehicle_License_Department___DVLD__.project
{
    public partial class frmVisionTestAppointments : Form
    {
        private DataTable _dtLicenseTestAppointments;
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestTypes.enTestType _TestType = clsTestTypes.enTestType.VisionTest;
        private int _TestTypeID = 1;

        public frmVisionTestAppointments(int localDrivingLicenseApplicationID,int testTypeID )
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            _TestTypeID = testTypeID;
            _TestType = (clsTestTypes.enTestType)testTypeID;
        }

        private void _LoadTestTypeTitleAndImage()
        {
            switch (_TestType)
            {
                case clsTestTypes.enTestType.VisionTest:
                    this.Text = "Vision Test Appointments";
                    lblTitle.Text = "Vision Test Appointments";
                    pbTestImage.Image = Properties.Resources.DVLD_icons_done_8_01; 
                    break;

                case clsTestTypes.enTestType.WrittenTest:
                    this.Text = "Written Test Appointments";
                    lblTitle.Text = "Written Test Appointments";
                    pbTestImage.Image = Properties.Resources.DVLD_icons_done_00_01; 
                    break;

                case clsTestTypes.enTestType.StreetTest:
                    this.Text = "Street Test Appointments";
                    lblTitle.Text = "Street Test Appointments";
                    pbTestImage.Image = Properties.Resources.DVLD_icons_done_33_01;
                    break;
            }
        }

        private void frmVisionTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadTestTypeTitleAndImage();
            ctslApplicationInfo3.LoadApplicationInfo(_LocalDrivingLicenseApplicationID);
            _RefreshAppointmentsList();

        }

        


        private void _RefreshAppointmentsList()
        {
            /*_dtLicenseTestAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(
                _LocalDrivingLicenseApplicationID, _GetTestTypeTitle());

            dgvLicenseTestAppointments.DataSource = _dtLicenseTestAppointments;
            lblRecords.Text = dgvLicenseTestAppointments.Rows.Count.ToString();

            if (dgvLicenseTestAppointments.Rows.Count > 0)
            {
                if (dgvLicenseTestAppointments.Columns.Contains("TestAppointmentID"))
                    dgvLicenseTestAppointments.Columns["TestAppointmentID"].HeaderText = "Appointment ID";

                if (dgvLicenseTestAppointments.Columns.Contains("AppointmentDate"))
                    dgvLicenseTestAppointments.Columns["AppointmentDate"].HeaderText = "Appointment Date";

                if (dgvLicenseTestAppointments.Columns.Contains("PaidFees"))
                    dgvLicenseTestAppointments.Columns["PaidFees"].HeaderText = "Paid Fees";

                if (dgvLicenseTestAppointments.Columns.Contains("IsLocked"))
                    dgvLicenseTestAppointments.Columns["IsLocked"].HeaderText = "Is Locked";
            }*/

            int Record = 0;

            string TestTypeTitle = clsTestTypes.Find(_TestTypeID)._TestTypeTitle;

            _dtLicenseTestAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseApplicationID, TestTypeTitle);

            dgvLicenseTestAppointments.DataSource = _dtLicenseTestAppointments;

            Record = dgvLicenseTestAppointments.Rows.Count;
            lblRecords.Text = Record.ToString();


            if (dgvLicenseTestAppointments.Rows.Count > 0)
            {

                dgvLicenseTestAppointments.Columns["TestAppointmentID"].HeaderText = "Appointment ID";
                dgvLicenseTestAppointments.Columns["AppointmentDate"].HeaderText = "Appointment Date";
                dgvLicenseTestAppointments.Columns["PaidFees"].HeaderText = "Paid Fees";
                dgvLicenseTestAppointments.Columns["IsLocked"].HeaderText = "Is Locked";


            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicense localApp =
            clsLocalDrivingLicense.FindByLocalAppID(_LocalDrivingLicenseApplicationID);

            if (localApp == null)
            {
                MessageBox.Show("No Local Driving License Application found.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (localApp.IsThereAnActiveScheduledTest((int)_TestType))
            {
                MessageBox.Show("Person Already have an active appointment for this test, You cannot add new appointment",
                    "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (localApp.DoesPassTestType((int)_TestType))
            {
                MessageBox.Show("This person already passed this test before, you can only retake faild test",
                    "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestTypeID);
            frm.ShowDialog();
            _RefreshAppointmentsList();
        }

        private void ctslApplicationInfo3_Load(object sender, EventArgs e)
        {

        }

        private void tsmDelete_Click(object sender, EventArgs e)
        {

            if (dgvLicenseTestAppointments.CurrentRow == null)
                return;

            int testAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;
            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, (int)_TestType, testAppointmentID);
            frm.ShowDialog();
            _RefreshAppointmentsList();
        }

        private void tsmUpdate_Click(object sender, EventArgs e)
        {
            if (dgvLicenseTestAppointments.CurrentRow == null)
                return;

            int testAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;
            frmTakeTest frm = new frmTakeTest(_LocalDrivingLicenseApplicationID, testAppointmentID);
            frm.ShowDialog();

            _RefreshAppointmentsList();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvLicenseTestAppointments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
