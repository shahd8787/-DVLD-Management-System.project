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
    public partial class frmDriverLicenseInfo : Form
    {
        private int _LicenseID = -1;
        public frmDriverLicenseInfo(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
        }

        private void frmDriverLicenseInfo_Load(object sender, EventArgs e)
        {
            ctslDriverLicenseInfo1.LoadInfo(_LicenseID);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
