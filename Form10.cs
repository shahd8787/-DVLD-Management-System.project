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
    public partial class frmChangePasswod : Form
    {
        private int UserID = -1;
        public frmChangePasswod(int userID)
        {
            InitializeComponent();
            UserID = userID;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(ctslChangePassword1.SaveChange())
            {
                MessageBox.Show("Change Done Successfully", "Save Change");
            }
            else
            {
                MessageBox.Show("Password Dose Not Change ", "Save Change");
            }
        }

        private void frmChangePasswod_Load(object sender, EventArgs e)
        {
            ctslChangePassword1.LoadData(UserID);
        }
    }
}
