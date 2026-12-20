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
    public partial class frmMainForm : Form
    {
        string UserName = clsGlobal.CurrentUser.UserName;
        int UserID = clsGlobal.CurrentUser._UserID;
        public frmMainForm()
        {
            InitializeComponent();

        }

        private void mtsApplication_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPeopleManagement frm = new FrmPeopleManagement();
            frm.ShowDialog();
        }

        

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void accountSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageUsers frm6 = new frmManageUsers();
            frm6.ShowDialog();
        }

        private void frmMainForm_Load(object sender, EventArgs e)
        {

            lblCurrentUser.Text = UserName;

            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;
            label1.FlatStyle = FlatStyle.Standard;

            lblCurrentUser.Parent = pictureBox1;
            lblCurrentUser.BackColor = Color.Transparent;
            lblCurrentUser.FlatStyle = FlatStyle.Standard;

        }

        private void tsmSignOut_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();

            frmLogin frm8 = new frmLogin();
            frm8.ShowDialog();

            UserID = 0;
            UserName = "";
        }

        private void tsmCurrentUserInfo_Click(object sender, EventArgs e)
        {

            frmUserDetails frm12 = new frmUserDetails(UserID);
            frm12.ShowDialog();

        }

        private void tsmChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePasswod frm8 = new frmChangePasswod(UserID);
            frm8.ShowDialog();
        }

        private void manageApplictionTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmApplicationTypes frm = new frmApplicationTypes();
            frm.ShowDialog();   
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageTestType frm = new frmManageTestType();
            frm.ShowDialog();
        }

        private void localDrivingLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDriving frm12 = new frmLocalDriving();
            frm12.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicense frm = new frmNewLocalDrivingLicense();
            frm.ShowDialog();

        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageDriver frm6 = new frmManageDriver();
            frm6.ShowDialog();

        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicense frm = new frmNewInternationalLicense();
            frm.ShowDialog();
        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInternationalLicenseApplication frm = new frmInternationalLicenseApplication();
            frm.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLicenseApplication frm = new frmRenewLicenseApplication();
            frm.ShowDialog();
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicen frm = new frmReplaceLostOrDamagedLicen();
            frm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicense frm = new frmNewLocalDrivingLicense();
            frm.ShowDialog();
        }

        private void manageDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainedLicenses frm = new frmDetainedLicenses();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
            
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
        }
    }
}