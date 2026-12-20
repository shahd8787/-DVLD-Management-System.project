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
    public partial class frmInternationalLicenseApplication : Form
    {
        private int _DriverID;
        private int _LicenseID;
        private DataTable _dtInternationalLicenseApplications;
        public frmInternationalLicenseApplication()
        {
            InitializeComponent();
        }

        private void tsmShowAppDetails_Click(object sender, EventArgs e)
        {
            _DriverID = (int)dgvInternational.CurrentRow.Cells["DriverID"].Value;

            clsDriver driver = clsDriver.FindByDriverID(_DriverID);


            frmShowDetails frm = new frmShowDetails(driver._PersonID);
            frm.ShowDialog();
        }

        private void Form27_Load(object sender, EventArgs e)
        {
            _dtInternationalLicenseApplications = clsInternationalLicense.GetAllInternationalLicenses();
            cbFilterBy.SelectedIndex = 0;

            dgvInternational.DataSource = _dtInternationalLicenseApplications;
            lblRecords.Text = dgvInternational.Rows.Count.ToString();

            if (dgvInternational.Rows.Count > 0)
            {
                dgvInternational.Columns[0].HeaderText = "Int.License ID";
                dgvInternational.Columns[0].Width = 130;

                dgvInternational.Columns[1].HeaderText = "Application ID";
                dgvInternational.Columns[1].Width = 130;

                dgvInternational.Columns[2].HeaderText = "Driver ID";
                dgvInternational.Columns[2].Width = 110;

                dgvInternational.Columns[3].HeaderText = "L.License ID";
                dgvInternational.Columns[3].Width = 120;

                dgvInternational.Columns[4].HeaderText = "Issue Date";
                dgvInternational.Columns[4].Width = 170;

                dgvInternational.Columns[5].HeaderText = "Expiration Date";
                dgvInternational.Columns[5].Width = 170;

                dgvInternational.Columns[6].HeaderText = "Is Active";
                dgvInternational.Columns[6].Width = 100;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicense frm = new frmNewInternationalLicense();
            frm.ShowDialog();

            
            Form27_Load(null, null);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "Is Active")
            {
                txtFilterValue.Visible = false;
                //cbIsActive.Visible = true;
                //cbIsActive.Focus();
                //cbIsActive.SelectedIndex = 0;
            }
            else
            {
                txtFilterValue.Visible = (cbFilterBy.Text != "None");
                //cbIsActive.Visible = false;
                txtFilterValue.Enabled = (cbFilterBy.Text != "None");
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "International License ID":
                    FilterColumn = "InternationalLicenseID";
                    break;
                case "Application ID":
                    FilterColumn = "ApplicationID";
                    break;
                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;
                case "Local License ID":
                    FilterColumn = "IssuedUsingLocalLicenseID";
                    break;
                default:
                    FilterColumn = "None";
                    break;


            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtInternationalLicenseApplications.DefaultView.RowFilter = "";
                lblRecords.Text = dgvInternational.Rows.Count.ToString();
                return;
            }

            _dtInternationalLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            lblRecords.Text = dgvInternational.Rows.Count.ToString();


        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = (int)dgvInternational.CurrentRow.Cells[0].Value;

            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(InternationalLicenseID);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DriverID = (int)dgvInternational.CurrentRow.Cells[2].Value;

            clsDriver Driver = clsDriver.FindByDriverID(DriverID);


            if (Driver != null)
            {
                frmLicenseHistory frm = new frmLicenseHistory(Driver._PersonID);
                frm.ShowDialog();
            }
            else
                return;
        }
    }
}
