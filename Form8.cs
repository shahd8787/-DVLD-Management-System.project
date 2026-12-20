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
using static DVLD_Business_Layer.clsDVLDBusinessLayer;

namespace Driving___Vehicle_License_Department___DVLD__.project
{
    public partial class frmUpdateUser : Form
    {
        private int _UserID = -1;
        private clsUser _User;
        public frmUpdateUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            btnNext.Visible = false;
            _LoadData();
        }

        private void _LoadData()
        {


            _User = clsUser.Find(_UserID);

            if (_User == null)
            {
                MessageBox.Show("No User with ID = " + _User, "user Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            lblUserID.Text = _User._UserID.ToString();
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;
            txtConPassword.Text = _User.Password;


            chkIsActive.Checked = _User.IsActive;

            ctslPersonCardWithFilter1._LoadDate(_User._PersonID);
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


            _User.UserName = txtUserName.Text.Trim();
            _User.Password = txtPassword.Text.Trim();

            _User.IsActive = chkIsActive.Checked;


            try
            {
                if (_User.SaveUpdate())
                {
                    MessageBox.Show("Data Updated Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
