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
    public partial class ctslDriverLicenseInfoWithFilter : UserControl
    {
        public event Action<int> OnLicenseSelected;
        private int _LicenseID = -1;
        private clsLicense _License;

        public int LicenseID { get { return ctslDriverLicenseInfo1.LicenseID; } }
        public clsLicense SelectedLicenseInfo { get { return ctslDriverLicenseInfo1.SelectedLicenseInfo; } }

        public bool FilterEnabled
        {
            get { return gbFilter.Enabled; }
            set { gbFilter.Enabled = value; }
        }

        public void LoadInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.Find(_LicenseID);
            ctslDriverLicenseInfo1.LoadInfo(_LicenseID);
        }
        public ctslDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
        }

        private void ctslDriverLicenseInfoWithFilter_Load(object sender, EventArgs e)
        {

        }

        public void LoadLicenseInfo(int LicenseID)
        {
            txtLicenseID.Text = LicenseID.ToString();
            ctslDriverLicenseInfo1.LoadInfo(LicenseID);
            _LicenseID = ctslDriverLicenseInfo1.LicenseID;

            if (OnLicenseSelected != null && FilterEnabled)
                OnLicenseSelected(_LicenseID);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLicenseID.Text)) return;
            _LicenseID = int.Parse(txtLicenseID.Text.Trim());
            LoadLicenseInfo(_LicenseID);
        }

        public void txtLicenseIDFocus()
        {
            txtLicenseID.Focus();
        }

        private void ctslDriverLicenseInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
