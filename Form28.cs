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
    public partial class frmLicenseHistory : Form
    {
        private int _PersonID = -1;
        private clsDriver _Driver;
        public frmLicenseHistory(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        private void Form28_Load(object sender, EventArgs e)
        {
            ctslPersonCardWithFilter1._LoadDate(_PersonID);
            ctslPersonCardWithFilter1._EnableFilterBy();


            _Driver = clsDriver.FindByPersonID(_PersonID);

            if (_Driver == null)
            {
                MessageBox.Show("there is no Driver related with this person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _LoadLocalLicenses();
            _LoadInternationalLicenses();
        }

        private void _LoadInternationalLicenses()
        {
            DataTable dtInternational = clsDriver.GetInternationalLicenses(_Driver._DriverID);
            dgvInternationalLicensesHistory.DataSource = dtInternational;
            lblRecords.Text = dgvInternationalLicensesHistory.Rows.Count.ToString();

            if (dgvInternationalLicensesHistory.Rows.Count > 0)
            {
                dgvInternationalLicensesHistory.Columns[0].HeaderText = "Int.License ID";
                

                dgvInternationalLicensesHistory.Columns[1].HeaderText = "Application ID";
                

                dgvInternationalLicensesHistory.Columns[2].HeaderText = "L.License ID";
                

                dgvInternationalLicensesHistory.Columns[3].HeaderText = "Issue Date";
                

                dgvInternationalLicensesHistory.Columns[4].HeaderText = "Expiration Date";
                

                dgvInternationalLicensesHistory.Columns[5].HeaderText = "Is Active";
                
            }
        }
        private void _LoadLocalLicenses()
        {

            //MessageBox.Show("driverID = " + _Driver._DriverID + " | row " + clsDriver.GetLicenses(_Driver._DriverID).Rows.Count);

            DataTable dtLocal = clsDriver.GetLicenses(_Driver._DriverID);
            dgvLocalLicensesHistory.DataSource = dtLocal;
            lblRecords.Text = dgvLocalLicensesHistory.Rows.Count.ToString();

            if (dgvLocalLicensesHistory.Rows.Count > 0)
            {
                dgvLocalLicensesHistory.Columns[0].HeaderText = "Lic.ID";
                dgvLocalLicensesHistory.Columns[0].Width = 110;

                dgvLocalLicensesHistory.Columns[1].HeaderText = "App.ID";
                dgvLocalLicensesHistory.Columns[1].Width = 110;

                dgvLocalLicensesHistory.Columns[2].HeaderText = "Class Name";
                dgvLocalLicensesHistory.Columns[2].Width = 270;

                dgvLocalLicensesHistory.Columns[3].HeaderText = "Issue Date";
                dgvLocalLicensesHistory.Columns[3].Width = 170;

                dgvLocalLicensesHistory.Columns[4].HeaderText = "Expiration Date";
                dgvLocalLicensesHistory.Columns[4].Width = 170;

                dgvLocalLicensesHistory.Columns[5].HeaderText = "Is Active";
                dgvLocalLicensesHistory.Columns[5].Width = 110;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctslPersonCardWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
