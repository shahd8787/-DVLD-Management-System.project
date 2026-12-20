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
    public partial class frmUpdateTestType : Form
    {
        private int _TestTypeID = -1;
        private clsTestTypes _TestType;
        public frmUpdateTestType(int TestTypeID)
        {
            _TestTypeID = TestTypeID;
            InitializeComponent();
        }

        private void frmUpdateTestType_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void _LoadData()
        {

            _TestType = clsTestTypes.Find(_TestTypeID);

            if (_TestType == null)
            {
                MessageBox.Show("No Test Type with ID = " + _TestTypeID, "Test Type Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }


            lblApplicationTypesID.Text = _TestTypeID.ToString();
            txtTitle.Text = _TestType._TestTypeTitle;
            txtDescription.Text = _TestType._TestTypeDescription;
            txtFees.Text = _TestType._TestTypeFees.ToString();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _TestType._TestTypeTitle = txtTitle.Text.Trim();
            _TestType._TestTypeDescription = txtTitle.Text.Trim();
            _TestType._TestTypeFees = Convert.ToDecimal(txtFees.Text.Trim());

            try
            {
                if (_TestType.SaveUpdate())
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
