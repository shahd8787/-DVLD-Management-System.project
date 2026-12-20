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
    public partial class frmManageTestType : Form
    {
        DataTable dtTestTypes = clsTestTypes.GetAllTestTypes();
        public frmManageTestType()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void _RefreshTestTypesList()
        {
            int Record = 0;

            dtTestTypes = clsTestTypes.GetAllTestTypes();
            dgvTestTypes.DataSource = dtTestTypes;

            Record = dtTestTypes.Rows.Count;
            lblRecords.Text = Record.ToString();


            if (dgvTestTypes.Rows.Count > 0)
            {

                dgvTestTypes.Columns["TestTypeID"].HeaderText = "Test Types ID";
                dgvTestTypes.Columns["TestTypeTitle"].HeaderText = "Test Type Title";
                dgvTestTypes.Columns["TestTypeDescription"].HeaderText = "Test Type Description";
                dgvTestTypes.Columns["TestTypeFees"].HeaderText = "Test Type Fees";


            }
        }

        private void Form13_Load(object sender, EventArgs e)
        {
            _RefreshTestTypesList();
        }

        private void cmsTestTypes_Opening(object sender, CancelEventArgs e)
        {

        }

        private void tsmUpdate_Click(object sender, EventArgs e)
        {
            if (dgvTestTypes.CurrentRow != null)
            {
                int TestTypeId = (int)dgvTestTypes.CurrentRow.Cells["TestTypeID"].Value;

                frmUpdateTestType frm = new frmUpdateTestType(TestTypeId);
                frm.ShowDialog();
            }

        }

        private void dgvTestTypes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
