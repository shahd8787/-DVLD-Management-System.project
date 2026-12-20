namespace Driving___Vehicle_License_Department___DVLD__.project
{
    partial class frmUserDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ctslUserInfoDetails1 = new Driving___Vehicle_License_Department___DVLD__.project.ctslUserInfoDetails();
            this.SuspendLayout();
            // 
            // ctslUserInfoDetails1
            // 
            this.ctslUserInfoDetails1.Location = new System.Drawing.Point(4, 1);
            this.ctslUserInfoDetails1.Name = "ctslUserInfoDetails1";
            this.ctslUserInfoDetails1.Size = new System.Drawing.Size(890, 617);
            this.ctslUserInfoDetails1.TabIndex = 0;
            // 
            // frmUserDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 619);
            this.Controls.Add(this.ctslUserInfoDetails1);
            this.Name = "frmUserDetails";
            this.Text = "User Details";
            this.Load += new System.EventHandler(this.frmUserDetails_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ctslUserInfoDetails ctslUserInfoDetails1;
    }
}