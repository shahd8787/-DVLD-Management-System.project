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
    public partial class frmAppilcationInfo : Form
    {
        private int _LocalDrivingLicenseApplicationID;
        public frmAppilcationInfo(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        private void Form22_Load(object sender, EventArgs e)
        {
            ctslApplicationInfo2.LoadApplicationInfo(_LocalDrivingLicenseApplicationID);
        }

        private void ctslApplicationInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
