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
    public partial class frmAddNewUser : Form
    {
        private int _PersonID;
        private clsUser _user = new clsUser();
        public frmAddNewUser()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            tabPage2.Enabled = false;
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void ctslPersonCardWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if(ctslPersonCardWithFilter1._PersonID != -1)
            {
                tabPage2.Enabled = true;
                btnSave.Enabled = true;
            }
            else
            {
                MessageBox.Show("Please Select a Person First", "Error");
                tabPage2.Enabled = false;
                btnSave.Enabled = false;
            }
        }



        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid or mess! ",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _user._PersonID = ctslPersonCardWithFilter1.PersonID;
            _user.UserName = txtUserName.Text.Trim();

            if(txtPassword.Text == txtConPassword.Text)
            {
               _user.Password = txtPassword.Text.Trim();
            }
            else
            {
                MessageBox.Show("Password dose not match", "Error");
            }    
            

           if(chxIsActive.Checked)
           {
                _user.IsActive = true;
           }
            else
                _user.IsActive = false;



            try
            {
                if (_user.SaveAdd())
                {
                    lblUserID.Text = _user._UserID.ToString();
                    MessageBox.Show("Data Saved Successfully ", "Saved", MessageBoxButtons.OK);

                    btnSave.Enabled = false;
                }

                else

                    MessageBox.Show("Error: Data was not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }



        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
    }
}
