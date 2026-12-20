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
    public partial class FrmPeopleManagement : Form
    {
        DataTable dtPeople = clsPerson.GetAllPeople();
        
        public FrmPeopleManagement()
        {
            InitializeComponent();
        }

        private void FrmPeopleMangement_Load(object sender, EventArgs e)
        {
            _RefreshPeopleList();
            txtFilterValue.Visible = false;
        }

        private void dgvPeople_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void _RefreshPeopleList()
        {
            int Record = 0;

            dtPeople = clsPerson.GetAllPeople();
            dgvPeople.DataSource = dtPeople;

            Record = dgvPeople.Rows.Count;
            lblRecords.Text = Record.ToString();


            if (dgvPeople.Rows.Count > 0)
            {

                dgvPeople.Columns["PersonID"].HeaderText = "Person ID";
                dgvPeople.Columns["NationalNo"].HeaderText = "National No";
                dgvPeople.Columns["FirstName"].HeaderText = "First Name";
                dgvPeople.Columns["SecondName"].HeaderText = "Second Name";
                dgvPeople.Columns["ThirdName"].HeaderText = "Third Name";
                dgvPeople.Columns["LastName"].HeaderText = "Last Name";
                dgvPeople.Columns["Phone"].HeaderText = "Phone";
                dgvPeople.Columns["Email"].HeaderText = "Email";
                dgvPeople.Columns["Gendor"].HeaderText = "Gendor";
                dgvPeople.Columns["Nationality"].HeaderText = "Nationality";
                dgvPeople.Columns["ImagePath"].HeaderText = "ImagePath";

                

            }
        }


        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            
        }

        

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddNewPerson frm3 = new frmAddNewPerson();
            frm3.ShowDialog();
            _RefreshPeopleList();
        }

        private void cmsPeople_Opening(object sender, CancelEventArgs e)
        {

        }

        private void tsmUpdate_Click(object sender, EventArgs e)
        {
            if(dgvPeople.CurrentRow != null)
            {
                int PersonId = (int)dgvPeople.CurrentRow.Cells["PersonID"].Value;

                frmUpdatePerson frm5 = new frmUpdatePerson(PersonId);
                frm5.ShowDialog();
                _RefreshPeopleList();
            }
            
        }

        private void tsmAddNew_Click(object sender, EventArgs e)
        {
            frmAddNewPerson frm3 = new frmAddNewPerson();
            frm3.ShowDialog();

            _RefreshPeopleList();
        }

        private void tsmDelete_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvPeople.CurrentRow.Cells["PersonID"].Value;
            if(clsPerson.DeletePerson(PersonID))
            {
                MessageBox.Show("PersonID Deleted Succesfully");

                _RefreshPeopleList();
            }
        }

        private void tsmShowDetails_Click(object sender, EventArgs e)
        {
            if (dgvPeople.CurrentRow != null)
            {
                int PersonId = (int)dgvPeople.CurrentRow.Cells["PersonID"].Value;

                frmShowDetails frm7 = new frmShowDetails(PersonId);
                frm7.ShowDialog();
                
            }

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            
            if(string.IsNullOrWhiteSpace(txtFilterValue.Text.Trim()))
            {
                dtPeople.DefaultView.RowFilter = "";
                lblRecords.Text = dgvPeople.Rows.Count.ToString();
                return;
            }

            switch (cbFilterBy.Text)
            {
            
                case "PersonID":
                    FilterColumn = "PersonID";
                    break;
                case "National No":
                    FilterColumn = "NationalNo";
                    break;
                case "First Name":
                    FilterColumn = "FirstName";
                    break;
                case "Second Name":
                    FilterColumn = "SecondName";
                    break;
                case "Third Name":
                    FilterColumn = "ThirdName";
                    break;
                case "Last Name":
                    FilterColumn = "LastName";
                    break;
                case "Nationality":
                    FilterColumn = "Nationality";
                    break;
                case "Phone":
                    FilterColumn = "Phone";
                    break;
                case "Email":
                    FilterColumn = "Email";
                    break;
                case "Gendor":
                    FilterColumn = "Gendor";
                    break;
                default:
                    FilterColumn = "";
                    break;
            }
            
            
            if (string.IsNullOrWhiteSpace(txtFilterValue.Text.Trim()) || FilterColumn == "")
            {
                dtPeople.DefaultView.RowFilter = "";
                return;
            }


            if (FilterColumn == "PersonID")
            {
                if (int.TryParse(txtFilterValue.Text.Trim(), out int EnteredValue))
                {
                    dtPeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, EnteredValue);
                }
                else
                {
                    dtPeople.DefaultView.RowFilter = string.Format("[{0}] = 0", FilterColumn);
                }
            }
            
            else if (FilterColumn == "Gendor")
            {
                if (int.TryParse(txtFilterValue.Text.Trim(), out int gendorVal))
                {
                    dtPeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, gendorVal);
                }
                else
                {
                    dtPeople.DefaultView.RowFilter = string.Format("ISNULL([{0}], '') LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim().Replace("'", "''"));
                }
            }
            
            else
            {
                dtPeople.DefaultView.RowFilter = string.Format("ISNULL([{0}], '') LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim().Replace("'", "''"));
            }

            lblRecords.Text = dgvPeople.Rows.Count.ToString();


        }

        private void cbFilterBy_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            

            if (cbFilterBy.Text == "None" || cbFilterBy.SelectedIndex == 0)
            {
                txtFilterValue.Visible = false;
                txtFilterValue.Text = "";
                dtPeople.DefaultView.RowFilter = "";
            }

            else
            {
                txtFilterValue.Visible = true;
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }


        }
    }
}
