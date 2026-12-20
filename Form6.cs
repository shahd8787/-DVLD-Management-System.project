using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Business_Layer;
using static DVLD_Business_Layer.clsDVLDBusinessLayer;

namespace Driving___Vehicle_License_Department___DVLD__.project
{
    public partial class frmManageUsers : Form
    {
        DataTable dtUser = clsUser.GetAllUser();
        clsPerson person;
        string UserName = clsGlobal.CurrentUser.UserName;
        int UserID = clsGlobal.CurrentUser._UserID;

        public frmManageUsers()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            _RefreshUserList();
            txtFilterValue.Visible = false;
            cbIsActive.Visible = false;
        }


        private void _RefreshUserList()
        {
            int Record = 0;

            dtUser = clsUser.GetAllUser();
            dgvUser.DataSource = dtUser;

            Record = dgvUser.Rows.Count;
            lblRecords.Text = Record.ToString();


            if (dgvUser.Rows.Count > 0)
            {

                dgvUser.Columns["UserID"].HeaderText = "User ID";
                dgvUser.Columns["PersonID"].HeaderText = "Person ID";
                dgvUser.Columns["UserName"].HeaderText = "User Name";
                dgvUser.Columns["FullName"].HeaderText = "Full Name";
                dgvUser.Columns["IsActive"].HeaderText = "Is Active";


            }
        }

        private void dgvUser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "UserID":
                    FilterColumn = "UserID";
                    break;

                case "UserName":
                    FilterColumn = "UserName";
                    break;

                case "FullName":
                    FilterColumn = "FullName";
                    break;

                case "Password":
                    FilterColumn = "Password";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                dtUser.DefaultView.RowFilter = "";
                lblRecords.Text = dgvUser.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "UserID" || FilterColumn == "PersonID")
            {
                dtUser.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                dtUser.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }

            lblRecords.Text = dgvUser.Rows.Count.ToString();

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbFilterBy.Text == "None")
            {
                txtFilterValue.Visible = false;
                cbIsActive.Visible = false;
                dtUser.DefaultView.RowFilter = "";
                lblRecords.Text = dgvUser.Rows.Count.ToString();
            }
            else if (cbFilterBy.Text == "IsActive")
            {
                txtFilterValue.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.SelectedIndex = 0;
                cbIsActive.Focus();
            }
            else
            {
                txtFilterValue.Visible = true;
                cbIsActive.Visible = false;

                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string SelectedValue = cbIsActive.Text;

            switch (SelectedValue)
            {
                case "All":
                    dtUser.DefaultView.RowFilter = "";
                    break;
                case "Yes":
                    dtUser.DefaultView.RowFilter = "[IsActive] = 1";
                    break;
                case "No":
                    dtUser.DefaultView.RowFilter = "[IsActive] = 0";
                    break;

            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "User ID" || cbFilterBy.Text == "Person ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddNewUser frm11 = new frmAddNewUser();
            frm11.ShowDialog();
            _RefreshUserList();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void tsmAddNew_Click(object sender, EventArgs e)
        {
            frmAddNewUser tsm = new frmAddNewUser();
            tsm.ShowDialog();

            _RefreshUserList();
        }

        private void tsmUpdate_Click(object sender, EventArgs e)
        {

            if (dgvUser.CurrentRow != null)
            {
                int userId = (int)dgvUser.CurrentRow.Cells["UserID"].Value;
                frmUpdateUser frm = new frmUpdateUser(userId);
                frm.ShowDialog();

                _RefreshUserList();
            }
        }

        private void tsmDelete_Click(object sender, EventArgs e)
        {
            int userID = (int)dgvUser.CurrentRow.Cells["UserID"].Value;
            if (clsUser.DeleteUser(userID))
            {
                MessageBox.Show("PersonID Deleted Succesfully");

                _RefreshUserList();
            }

        }

        private void tsmShowDetails_Click(object sender, EventArgs e)
        {
            int userID = (int)dgvUser.CurrentRow.Cells["UserID"].Value;
            
            frmUserDetails frm13 = new frmUserDetails(userID);
            frm13.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int userID = (int)dgvUser.CurrentRow.Cells["UserID"].Value;

            frmChangePasswod frm8 = new frmChangePasswod(userID);
            frm8.ShowDialog();
        }
    }
}
