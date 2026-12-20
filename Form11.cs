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
    public partial class frmApplicationTypes : Form
    {
        DataTable dtApplicationTypes = clsApplicationTypes.GetAllApplicationTypes();
        public frmApplicationTypes()
        {
            InitializeComponent();
        }

        private void Form11_Load(object sender, EventArgs e)
        {
            _RefreshApplicationTypesList();
        }

        private void _RefreshApplicationTypesList()
        {
            int Record = 0;

            dtApplicationTypes = clsApplicationTypes.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = dtApplicationTypes;

            Record = dtApplicationTypes.Rows.Count;
            lblRecords.Text = Record.ToString();


            if (dgvApplicationTypes.Rows.Count > 0)
            {

                dgvApplicationTypes.Columns["ApplicationTypeID"].HeaderText = "Application Types ID";
                dgvApplicationTypes.Columns["ApplicationTypeTitle"].HeaderText = "Application Type Title";
                dgvApplicationTypes.Columns["ApplicationFees"].HeaderText = "ApplicationFees";


            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tsmUpdate_Click(object sender, EventArgs e)
        {
            if (dgvApplicationTypes.CurrentRow != null)
            {
                int ApplicationTypeId = (int)dgvApplicationTypes.CurrentRow.Cells["ApplicationTypeID"].Value;

                frmUpdateAppliction frm = new frmUpdateAppliction(ApplicationTypeId);
                frm.ShowDialog();
            }

            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void cmsApplicationTypes_Opening(object sender, CancelEventArgs e)
        {

        }

        private void dgvApplicationTypes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
