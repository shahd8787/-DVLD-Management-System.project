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
    public partial class frmUpdateLocal : Form
    {
        private int _LocalID = -1;
        private clsLocalDrivingLicense _Local;
        
        public frmUpdateLocal(int LocalID)
        {
            InitializeComponent();
            _LocalID = LocalID;
        }

        private void frmUpdateLocal_Load(object sender, EventArgs e)
        {
            btnNext.Visible = false;
            _LoadData();
        }

        private void _FillLicenseClassesInComboBox()
        {
            DataTable dtLicenseClass = clsLicenseClass.GetAllLicenseClasses();

            cbLicenseClass.DataSource = dtLicenseClass;
            cbLicenseClass.DisplayMember = "ClassName";
            cbLicenseClass.ValueMember = "LicenseClassID";
            
        }


        private void _LoadData()
        {

            _FillLicenseClassesInComboBox();

            _Local = clsLocalDrivingLicense.FindByLocalAppID(_LocalID);

            if (_Local == null)
            {
                MessageBox.Show("No Local Application ID with ID = " + _LocalID, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            lblApplicationID.Text = _Local.LocalDrivingLicenseApplicationID.ToString();
            lblApplicationDate.Text = _Local.ApplicationDate.ToShortDateString();
            lblAppFees.Text = _Local.PaidFees.ToString();
            cbLicenseClass.SelectedValue = _Local.LicenseClassID;



            clsUser user = clsUser.Find(_Local.CreatedByUserID);
            lblUserName.Text = user != null ? user.UserName : "";


            
            ctslPersonCardWithFilter1._LoadDate(_Local.ApplicantPersonID);
            ctslPersonCardWithFilter1._EnableFilterBy();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _Local.LicenseClassID = (int)cbLicenseClass.SelectedValue ;

            try
            {
                if (_Local.SaveUpdateLocal())
                {
                    
                    MessageBox.Show("Data Updated Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSave.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Error: Data was not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "SQL / Code Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
