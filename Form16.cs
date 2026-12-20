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
    public partial class frmLocalDriving : Form
    {
        DataTable dtLocal = clsLocalDrivingLicense.GetAllLocalDrivingLicenseApplications();
        public frmLocalDriving()
        {
            InitializeComponent();
        }

        private void Form16_Load(object sender, EventArgs e)
        {
            _RefreshLocalList();
        }

        private void _RefreshLocalList()
        {
            int Record = 0;

            dtLocal = clsLocalDrivingLicense.GetAllLocalDrivingLicenseApplications();
            dgvLocalDriving.DataSource = dtLocal;

            Record = dgvLocalDriving.Rows.Count;
            lblRecords.Text = Record.ToString();


            if (dgvLocalDriving.Rows.Count > 0)
            {

                dgvLocalDriving.Columns["LocalDrivingLicenseApplicationID"].HeaderText = "L.D.L.AppID";
                dgvLocalDriving.Columns["ClassName"].HeaderText = "Driving Class";
                dgvLocalDriving.Columns["NationalNo"].HeaderText = "National No";
                dgvLocalDriving.Columns["FullName"].HeaderText = "Full Name";
                dgvLocalDriving.Columns["ApplicationDate"].HeaderText = "Application Date";
                dgvLocalDriving.Columns["PassedTestCount"].HeaderText = "Passed Tests";
                dgvLocalDriving.Columns["Status"].HeaderText = "Status";


            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbLocalDriving_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbLocalDriving.Text == "None" || cbLocalDriving.SelectedIndex == 0)
            {
                txtFilterValue.Visible = false;
                txtFilterValue.Text = "";
                dtLocal.DefaultView.RowFilter = "";
            }

            else
            {
                txtFilterValue.Visible = true;
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            if (string.IsNullOrWhiteSpace(txtFilterValue.Text.Trim()))
            {
                dtLocal.DefaultView.RowFilter = "";
                lblRecords.Text = dgvLocalDriving.Rows.Count.ToString();
                return;
            }

            switch (cbLocalDriving.Text)
            {

                case "L.D.L.AppID":
                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;
                case "National No":
                    FilterColumn = "NationalNo";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Status":
                    FilterColumn = "Status";
                    break;

                default:
                    FilterColumn = "";
                    break;
            }


            if (string.IsNullOrWhiteSpace(txtFilterValue.Text.Trim()) || FilterColumn == "")
            {
                dtLocal.DefaultView.RowFilter = "";
                return;
            }


            if (FilterColumn == "LocalDrivingLicenseApplicationID" || FilterColumn == "PassedTestCount")
            {
                if (int.TryParse(txtFilterValue.Text.Trim(), out int EnteredValue))
                {
                    dtLocal.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, EnteredValue);
                }
                else
                {
                    dtLocal.DefaultView.RowFilter = "";
                }
            }


            else
            {
                string safeText = txtFilterValue.Text.Trim().Replace("'", "''");
                dtLocal.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, safeText);
            }

            lblRecords.Text = dgvLocalDriving.Rows.Count.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicense frm = new frmNewLocalDrivingLicense();
            frm.ShowDialog();
            _RefreshLocalList();

        }

        private void tsmUpdate_Click(object sender, EventArgs e)
        {
            int LocalID = (int)dgvLocalDriving.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            clsLocalDrivingLicense app = clsLocalDrivingLicense.FindByLocalAppID(LocalID);

            if (app != null)
            {
                if (MessageBox.Show("Are sure you want to cancel the application", "cancel", MessageBoxButtons.OK, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (app.Cancel())
                    {
                        MessageBox.Show("Application cancelled successfully", "cancel", MessageBoxButtons.OK);
                        _RefreshLocalList();
                    }

                }
                else
                {
                    MessageBox.Show("Application could not cancel ", "Error", MessageBoxButtons.OK);
                    return;
                }
                    
            }
            



        }

        private void tsmSendEmail_Click(object sender, EventArgs e)
        {

        }

        private void tsmPhoneCall_Click(object sender, EventArgs e)
        {
            int LocalID = (int)dgvLocalDriving.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;


            frmIssueDriveLicense frm = new frmIssueDriveLicense(LocalID);
            frm.ShowDialog();

            _RefreshLocalList();
        }

        private void tsmDelete_Click(object sender, EventArgs e)
        {
            int LocalID = (int)dgvLocalDriving.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            clsLocalDrivingLicense app = clsLocalDrivingLicense.FindByLocalAppID(LocalID);


            MessageBox.Show("Are sure you want to delete the application", "cancel", MessageBoxButtons.OK, MessageBoxIcon.Question);

            if (app.Delete(LocalID))
            {
                MessageBox.Show("Application Deleted Succesfully");

               
            }
            _RefreshLocalList();

        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            int LocalID = (int)dgvLocalDriving.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;


            frmUpdateLocal frm = new frmUpdateLocal(LocalID);
            frm.ShowDialog();
            _RefreshLocalList();

        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvLocalDriving.CurrentRow == null)
                return;

            int LocalID = (int)dgvLocalDriving.CurrentRow.Cells[0].Value;

            frmVisionTestAppointments frm = new frmVisionTestAppointments(
        LocalID, 1);
            frm.ShowDialog();

           
            _RefreshLocalList();

        }

        private void cmsLocal_Opening(object sender, CancelEventArgs e)
        {
            if (dgvLocalDriving.CurrentRow == null)

            {
                e.Cancel = true;
                return;
            }

            int localDrivingLicenseApplicationID = (int)dgvLocalDriving.CurrentRow.Cells[0].Value;

            
            bool passedVisionTest = clsTest.DoesPassTestType(localDrivingLicenseApplicationID, 1);
            bool passedWrittenTest = clsTest.DoesPassTestType(localDrivingLicenseApplicationID, 2);
            bool passedStreetTest = clsTest.DoesPassTestType(localDrivingLicenseApplicationID, 3);

            
            scheduleVisionTestToolStripMenuItem.Enabled = !passedVisionTest;
            scheduleWrittenTestToolStripMenuItem.Enabled = passedVisionTest && !passedWrittenTest;
            scheduleStreetTsetToolStripMenuItem.Enabled = passedVisionTest && passedWrittenTest && !passedStreetTest;

            int LocalDrivingLicenseApplicationID = (int)dgvLocalDriving.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicense LocalDrivingLicenseApplication = clsLocalDrivingLicense.FindByLocalAppID(LocalDrivingLicenseApplicationID);

            int TotalPassedTests = (int)dgvLocalDriving.CurrentRow.Cells[5].Value;

            
            bool LicenseExists = LocalDrivingLicenseApplication.IsLicenseIssueed();

            
            tsmPhoneCall.Enabled = (TotalPassedTests == 3) && !LicenseExists;

            
            showLicenseToolStripMenuItem.Enabled = LicenseExists;

             
            tsmEdit.Enabled = !LicenseExists && (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);
            tsmDelete.Enabled = !LicenseExists && (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);
            tsmUpdate.Enabled = !LicenseExists && (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvLocalDriving.CurrentRow == null)
                return;

            int localDrivingLicenseApplicationID = (int)dgvLocalDriving.CurrentRow.Cells[0].Value;

            frmVisionTestAppointments frm = new frmVisionTestAppointments(
                localDrivingLicenseApplicationID, 2);
            frm.ShowDialog();

            _RefreshLocalList();

        }

        private void scheduleStreetTsetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvLocalDriving.CurrentRow == null)
                return;

            int localDrivingLicenseApplicationID = (int)dgvLocalDriving.CurrentRow.Cells[0].Value;

            frmVisionTestAppointments frm = new frmVisionTestAppointments(
                localDrivingLicenseApplicationID, 3);
            frm.ShowDialog();

            _RefreshLocalList();
        }

        private void tsmShowAppDetails_Click(object sender, EventArgs e)
        {
            int localDrivingLicenseApplicationID = (int)dgvLocalDriving.CurrentRow.Cells[0].Value;


            clsLocalDrivingLicense local = clsLocalDrivingLicense.FindByLocalAppID(localDrivingLicenseApplicationID);

            if (local != null)
            {
                frmAppilcationInfo frm = new frmAppilcationInfo(local.LocalDrivingLicenseApplicationID);
                frm.ShowDialog();
            }
            else
                return;
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDriving.CurrentRow.Cells[0].Value;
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

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showPersonLicenseHistoryToolStripMenuItem.Enabled = false;

            int LocalDrivingLicenseApplicationID = (int)dgvLocalDriving.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicense local = clsLocalDrivingLicense.FindByLocalAppID(LocalDrivingLicenseApplicationID);


            if (local != null)
            {
                frmLicenseHistory frm = new frmLicenseHistory(local.ApplicantPersonID);
                frm.ShowDialog();
            }
            else
                return;

            

        }
    }
}
