using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business_Layer.clsDVLDBusinessLayer;

namespace Driving___Vehicle_License_Department___DVLD__.project
{
    public partial class frmUpdatePerson : Form
    {
        private int _PersonID = -1;
        private clsPerson _Person;

        
        public frmUpdatePerson(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        private void frmUpdatePerson_Load(object sender, EventArgs e)
        {
            _LoadData();
            
        }
        private void _FillCountriesInComboBox()
        {
            DataTable dtCountries = clsPerson.GetAllCountries();
            cbCountry.DataSource = dtCountries;
            cbCountry.DisplayMember = "CountryName";
            cbCountry.ValueMember = "CountryID";
        }

        
        private void _LoadData()
        {
            _FillCountriesInComboBox();


            pbPersonImage.Image = Properties.Resources.man_icon_e_01;
            _Person = clsPerson.Find(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show("No Person with ID = " + _PersonID, "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }
            if (!string.IsNullOrEmpty(_Person.ImagePath) && File.Exists(_Person.ImagePath))
            {
                pbPersonImage.ImageLocation = _Person.ImagePath;
                llRemoveimage.Visible = true;
            }
            else
            {
                pbPersonImage.ImageLocation = null;
                pbPersonImage.Image = null;
                llRemoveimage.Visible = false;
            }

            lblPersonID.Text = _Person._PersonID.ToString();
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtNationalNo.Text = _Person.NationalNo;
            txtPhone.Text = _Person.Phone;
            txtEmail.Text = _Person.Email;
            txtAddress.Text = _Person.Address;
            dtpDateOfBirth.Value = _Person.DateOfBirth;

            if (_Person.Gendor == 0)
                rbMale.Checked = true;
            else
                rbFemale.Checked = true;

            cbCountry.SelectedValue = _Person.NationalityCountryID;

            /*if (_Person.ImagePath != "")
            {
                pbPersonImage.ImageLocation = _Person.ImagePath;
                llRemoveImage.Visible = true;
            }
            else
            {
                pbPersonImage.Image = (_Person.Gendor == 0) ? Properties.Resources.Male_User : Properties.Resources.Female_User;
                llRemoveImage.Visible = false;
            }*/
        }

      
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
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
            //_Person.ImagePath = (pbPersonImage.ImageLocation != null) ? pbPersonImage.ImageLocation : "";

            try
            {
                if (_Person.SaveUpdate())
                {
                    if (!_HandlePersonImage())
                        return;
                    btnSave.Enabled = false;
                    _Person.ImagePath = pbPersonImage.ImageLocation ?? "";

                    MessageBox.Show("Data Updated Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    llRemoveimage.Enabled = false;
                    llSetimage.Enabled = false;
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

        private bool _HandlePersonImage()
{
    if (_Person.ImagePath != pbPersonImage.ImageLocation)
    {
        if (!string.IsNullOrEmpty(_Person.ImagePath) && File.Exists(_Person.ImagePath))
        {
            try
            {
                File.Delete(_Person.ImagePath);
            }
            catch (IOException) { }
        }

        if (pbPersonImage.ImageLocation != null)
        {
            string SourceImageFile = pbPersonImage.ImageLocation.ToString();
            if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
            {
                pbPersonImage.ImageLocation = SourceImageFile;
                return true;
            }
            else
            {
                MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
    return true;
}

        private void llSetimage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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

        private void llRemoveimage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;
            pbPersonImage.Image = null;
            llRemoveimage.Visible = false;
        }
    }

}
