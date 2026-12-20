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
    public partial class frmUserDetails : Form
    {
        private int UserID = -1;

        public frmUserDetails(int userID)
        {
            InitializeComponent();
            UserID = userID;
        }

        private void frmUserDetails_Load(object sender, EventArgs e)
        {

            if(UserID != -1)
            {
                ctslUserInfoDetails1._LoadUserInfo(UserID);
            }
            else
            {
                MessageBox.Show("No User ID Specified","Error");
            }

            
        }
    }
}
