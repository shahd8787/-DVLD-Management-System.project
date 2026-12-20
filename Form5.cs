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
    public partial class frmShowDetails : Form
    {
        private int _PersonID;
        public frmShowDetails(int personID)
        {
            InitializeComponent();
            _PersonID = personID;
        }

        private void showPersonDetails1_Load(object sender, EventArgs e)
        {
            showPersonDetails1._LoadDate(_PersonID);
            
        }

        private void frmShowDetails_Load(object sender, EventArgs e)
        {

        }
    }
}
