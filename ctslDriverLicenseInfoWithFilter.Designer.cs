namespace Driving___Vehicle_License_Department___DVLD__.project
{
    partial class ctslDriverLicenseInfoWithFilter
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtLicenseID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbFilter = new System.Windows.Forms.GroupBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.ctslDriverLicenseInfo1 = new Driving___Vehicle_License_Department___DVLD__.project.ctslDriverLicenseInfo();
            this.gbFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtLicenseID
            // 
            this.txtLicenseID.Location = new System.Drawing.Point(166, 64);
            this.txtLicenseID.Name = "txtLicenseID";
            this.txtLicenseID.Size = new System.Drawing.Size(275, 26);
            this.txtLicenseID.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(16, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "License ID";
            // 
            // gbFilter
            // 
            this.gbFilter.Controls.Add(this.label1);
            this.gbFilter.Controls.Add(this.btnFind);
            this.gbFilter.Location = new System.Drawing.Point(33, 25);
            this.gbFilter.Name = "gbFilter";
            this.gbFilter.Size = new System.Drawing.Size(909, 92);
            this.gbFilter.TabIndex = 124;
            this.gbFilter.TabStop = false;
            this.gbFilter.Text = "Filter";
            // 
            // btnFind
            // 
            this.btnFind.Image = global::Driving___Vehicle_License_Department___DVLD__.project.Properties.Resources.icons8_find_user_male_24;
            this.btnFind.Location = new System.Drawing.Point(442, 37);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(35, 31);
            this.btnFind.TabIndex = 123;
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // ctslDriverLicenseInfo1
            // 
            this.ctslDriverLicenseInfo1.Location = new System.Drawing.Point(20, 123);
            this.ctslDriverLicenseInfo1.Name = "ctslDriverLicenseInfo1";
            this.ctslDriverLicenseInfo1.Size = new System.Drawing.Size(955, 421);
            this.ctslDriverLicenseInfo1.TabIndex = 0;
            this.ctslDriverLicenseInfo1.Load += new System.EventHandler(this.ctslDriverLicenseInfo1_Load);
            // 
            // ctslDriverLicenseInfoWithFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtLicenseID);
            this.Controls.Add(this.ctslDriverLicenseInfo1);
            this.Controls.Add(this.gbFilter);
            this.Name = "ctslDriverLicenseInfoWithFilter";
            this.Size = new System.Drawing.Size(987, 532);
            this.Load += new System.EventHandler(this.ctslDriverLicenseInfoWithFilter_Load);
            this.gbFilter.ResumeLayout(false);
            this.gbFilter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctslDriverLicenseInfo ctslDriverLicenseInfo1;
        private System.Windows.Forms.TextBox txtLicenseID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.GroupBox gbFilter;
    }
}
