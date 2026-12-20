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
    public partial class frmUpdateAppliction : Form
    {
        private int _ApplicationTypeID = -1;
        private clsApplicationTypes _ApplicationType;
        public frmUpdateAppliction(int ApplicationTypeID)
        {
            InitializeComponent();
            _ApplicationTypeID = ApplicationTypeID;
        }

        private void Form12_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void _LoadData()
        {

            _ApplicationType = clsApplicationTypes.Find(_ApplicationTypeID);

            if (_ApplicationType == null)
            {
                MessageBox.Show("No Application with ID = " + _ApplicationTypeID, "Application Type Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }


            lblApplicationTypesID.Text = _ApplicationTypeID.ToString();
            txtTitle.Text = _ApplicationType._ApplicationTypeTitle.ToString();
            txtFees.Text = _ApplicationType._ApplicationFees.ToString();


        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _ApplicationType._ApplicationTypeTitle = txtTitle.Text.Trim();
            _ApplicationType._ApplicationFees = Convert.ToDecimal(txtFees.Text.Trim());

            try
            {
                if (_ApplicationType.SaveUpdate())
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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }

}
