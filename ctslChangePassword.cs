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
    public partial class ctslChangePassword : UserControl
    {
        private clsUser _User;
        private string NewPassword;
        public ctslChangePassword()
        {
            InitializeComponent();
        }

        private void ctslUserInfoDetails2_Load(object sender, EventArgs e)
        {

        }

        public void LoadData(int UserID)
        {
            _User = clsUser.Find(UserID);

            if(_User == null)
            {
                MessageBox.Show("No User With ID "+ UserID , "Error");
                return;
            }

            ctslUserInfoDetails2._LoadUserInfo(_User._UserID);

        }

        public bool SaveChange()
        {
            if (txtCurrentPassword.Text.Trim() == _User.Password)
            {
                if (txtNewPassword.Text.Trim() == txtConPassword.Text.Trim())
                {
                    _User.Password = txtNewPassword.Text;
                    return _User.SaveUpdatePassword();
                }
                else
                {
                    MessageBox.Show("Password Dose Not Match", "Error");
                    return false;
                }
            }
            else
            {
                MessageBox.Show("Wrong Password", "Error");
                return false;
            }

     

        }

        private void ctslChangePassword_Load(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }
        }
    }
}
