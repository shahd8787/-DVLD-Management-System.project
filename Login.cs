using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Driving___Vehicle_License_Department___DVLD__.project.Properties;
using DVLD_Business_Layer;

namespace Driving___Vehicle_License_Department___DVLD__.project
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            clsUser CurrentUser = clsUser.FindUser(txtUserName.Text, txtPassword.Text);

            if (txtUserName.Text == "" && txtPassword.Text == "")
            {
                MessageBox.Show("Please Enter your Information", "Error");
                return; 
            }

            if(CurrentUser != null)
            {
                if(!CurrentUser.IsActive)
                {
                    MessageBox.Show("Your Account is not Active","Erorr");
                }

                clsGlobal.CurrentUser = CurrentUser;

                this.Hide();   

                frmMainForm frm1 = new frmMainForm();
                frm1.ShowDialog();

                this.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Invalid UserName / Password ", "Wrong");
                txtPassword.Focus();
                txtPassword.Clear();
            }
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("hh:mm tt | dddd, MMMM dd");
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            lblTime.Parent = pictureBox1;
            lblTime.BackColor = Color.Transparent;
            lblTime.FlatStyle = FlatStyle.Standard;


            lblTime.Text = DateTime.Now.ToString("hh:mm tt | dddd, MMMM dd");

         
            txtPassword.PasswordChar = '*';

            if(txtPassword.Text == "")
            {
                btnShow.Image = null;
            }

            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtPassword.PasswordChar == '*')
            {
                btnShow.Image = Properties.Resources.icons8_hide_24;
                txtPassword.PasswordChar = '\0';

            }
            else
            {
                btnShow.Image = Properties.Resources.icons8_eye_24__1_;
                txtPassword.PasswordChar = '*';
            }
            
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            if (txtPassword.Text != "")
            {
                btnShow.Image = Properties.Resources.icons8_eye_24__1_;
            }
        }
    }
}
