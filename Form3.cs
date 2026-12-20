using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Business_Layer;
using static DVLD_Business_Layer.clsDVLDBusinessLayer;
using static DVLD_Business_Layer.clsDVLDBusinessLayer.clsPerson;

namespace Driving___Vehicle_License_Department___DVLD__.project
{
    public partial class frmAddNewPerson : Form
    {
        public frmAddNewPerson()
        {
            InitializeComponent();
        }

        private clsPerson _Person = new clsPerson();
        private void _FillCountriesInComoboBox()
        {
            /*DataTable dtCountries = clsDVLDBusinessLayer.clsPerson.GetAllCountries();

            foreach (DataRow row in dtCountries.Rows)
            {

                cbCountry.Items.Add(row["CountryName"]);

            }*/

            DataTable dtCountries = clsPerson.GetAllCountries();
            cbCountry.DataSource = dtCountries;
            cbCountry.DisplayMember = "CountryName";
            cbCountry.ValueMember = "CountryID";

        }

        private void _SetInitialValues()
        {

            lblPersonID.Text = "N/A";
            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            rbMale.Checked = true;
            rbFemale.Checked = true;
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";

            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;

            
            //if (cbCountry.Items.Count > 0)
            //    cbCountry.SelectedIndex = cbCountry.FindString("Jordan") != -1 ? cbCountry.FindString("Jordan") : 0;

            pbPersonImage.Image = Properties.Resources.man_icon_e_01;
            llRemoveimage.Visible = false;
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void frmAddNewPerson_Load(object sender, EventArgs e)
        {
            _FillCountriesInComoboBox();

            _SetInitialValues();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void rbMale_CheckedChanged_1(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
            {
                pbPersonImage.Image = Properties.Resources.man_icon_e_01;
            }

        }
        private void rbFemale_CheckedChanged_1(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
            {
                pbPersonImage.Image = Properties.Resources.woman_icon_01;
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid or mess! ",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!rbFemale.Checked && !rbMale.Checked)
            {
                MessageBox.Show("Some fields are not valid or mess! ",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.Gendor = rbMale.Checked ? (byte)0 : (byte)1;
            _Person.NationalityCountryID = Convert.ToInt32(cbCountry.SelectedValue);

            if (pbPersonImage.ImageLocation != null)
                _Person.ImagePath = pbPersonImage.ImageLocation;
            else
                _Person.ImagePath = "";


            try
            {
                if (_Person.SaveAdd())
                {
                    lblPersonID.Text = _Person._PersonID.ToString();
                    MessageBox.Show("Data Saved Successfully " ,"Saved", MessageBoxButtons.OK);

                    if (pbPersonImage.ImageLocation != null)
                    {
                        string SourceImageFile = pbPersonImage.ImageLocation.ToString();
                        if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                        {
                            _Person.ImagePath = SourceImageFile;
                        }
                        else
                        {
                            MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        _Person.ImagePath = "";
                    }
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

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "NationalNo shouldn`t be empty");
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, "");
            }

            
            
            if (txtNationalNo.Text.Trim() != _Person.NationalNo && clsPerson.isPersonExist(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "this NationalNo is already uesd");
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, "");
            }
            
        }

        

        private void txtNationalNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFirstName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFirstName_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtFirstName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFirstName, "txtFirstName shouldn`t be empty");
                return;
            }
            else
            {
                errorProvider1.SetError(txtFirstName, "");
            }

        }

        private void txtSecondName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSecondName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSecondName, "txtSecondName shouldn`t be empty");
                return;
            }
            else
            {
                errorProvider1.SetError(txtSecondName, "");
            }
        }

        private void txtLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtLastName, "txtLastName shouldn`t be empty");
                return;
            }
            else
            {
                errorProvider1.SetError(txtLastName, "");
            }
        }

        private void dtpDateOfBirth_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtpDateOfBirth_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(dtpDateOfBirth.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(dtpDateOfBirth, "dtpDateOfBirth shouldn`t be empty");
                return;
            }
            else
            {
                errorProvider1.SetError(dtpDateOfBirth, "");
            }
        }

        private void rbFemale_Validating(object sender, CancelEventArgs e)
        {
            
        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, "txtPhone shouldn`t be empty");
                return;
            }
            else
            {
                errorProvider1.SetError(txtPhone, "");
            }
        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAddress, "txtAddress shouldn`t be empty");
                return;
            }
            else
            {
                errorProvider1.SetError(txtAddress, "");
            }
        }

        private void cbCountry_Validating(object sender, CancelEventArgs e)
        {
            if(cbCountry.SelectedIndex == -1)
            {
                e.Cancel = true;
                errorProvider1.SetError(cbCountry, "cbCountry shouldn`t be empty");
                return;
            }
        }

        private void pbPersonImage_Click(object sender, EventArgs e)
        {

        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pbPersonImage.Load(openFileDialog1.FileName);
                llRemoveimage.Visible = true;
            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;
            pbPersonImage.Image = null;
            llRemoveimage.Visible = false;
        }

        private void llSetimage_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pbPersonImage.Load(openFileDialog1.FileName);
                llRemoveimage.Visible = true;
            }
        }
    }
}
