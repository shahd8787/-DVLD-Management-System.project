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
    public partial class ctslUserInfoDetails : UserControl
    {
        private clsUser _User ;

        public ctslUserInfoDetails()
        {
            InitializeComponent();
        }

        private void showPersonDetails11_Load(object sender, EventArgs e)
        {

        }

        public void _LoadUserInfo(int UserId)
        {
            _User = clsUser.Find(UserId);

            if (_User == null)
            {
                return;
            }

            lblUserID.Text = _User._UserID.ToString();
            lblUserName.Text = _User.UserName.ToString();

            if (_User.IsActive == true)
            {
                lblActive.Text = "Yes";
            }
            else
            {
                lblActive.Text = "No";
            }


            showPersonDetails11._LoadDate(_User._PersonID);
           

        }

       
        private void ctslUserInfoDetails_Load(object sender, EventArgs e)
        {
            if(DesignMode)
            {
                return;
            }

        }
    }
}
