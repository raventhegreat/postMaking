namespace postMaking
{
    partial class PasswordChangingForm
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
            this.ChangePassword = new System.Windows.Forms.Button();
            this.newPassword = new System.Windows.Forms.TextBox();
            this.nwpassword = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.newPasswordverification = new System.Windows.Forms.TextBox();
            this.ShowPasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // ChangePassword
            // 
            this.ChangePassword.Location = new System.Drawing.Point(43, 104);
            this.ChangePassword.Name = "ChangePassword";
            this.ChangePassword.Size = new System.Drawing.Size(124, 23);
            this.ChangePassword.TabIndex = 0;
            this.ChangePassword.Text = "Change the Password";
            this.ChangePassword.UseVisualStyleBackColor = true;
            this.ChangePassword.Click += new System.EventHandler(this.ChangePassword_Click);
            // 
            // newPassword
            // 
            this.newPassword.Location = new System.Drawing.Point(96, 20);
            this.newPassword.Name = "newPassword";
            this.newPassword.PasswordChar = '*';
            this.newPassword.Size = new System.Drawing.Size(100, 20);
            this.newPassword.TabIndex = 1;
            // 
            // nwpassword
            // 
            this.nwpassword.AutoSize = true;
            this.nwpassword.Location = new System.Drawing.Point(12, 20);
            this.nwpassword.Name = "nwpassword";
            this.nwpassword.Size = new System.Drawing.Size(78, 13);
            this.nwpassword.TabIndex = 2;
            this.nwpassword.Text = "New Password";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "re-enter ";
            // 
            // newPasswordverification
            // 
            this.newPasswordverification.Location = new System.Drawing.Point(96, 46);
            this.newPasswordverification.Name = "newPasswordverification";
            this.newPasswordverification.PasswordChar = '*';
            this.newPasswordverification.Size = new System.Drawing.Size(100, 20);
            this.newPasswordverification.TabIndex = 4;
            // 
            // ShowPasswordCheckBox
            // 
            this.ShowPasswordCheckBox.AutoSize = true;
            this.ShowPasswordCheckBox.Location = new System.Drawing.Point(15, 72);
            this.ShowPasswordCheckBox.Name = "ShowPasswordCheckBox";
            this.ShowPasswordCheckBox.Size = new System.Drawing.Size(102, 17);
            this.ShowPasswordCheckBox.TabIndex = 5;
            this.ShowPasswordCheckBox.Text = "Show Password";
            this.ShowPasswordCheckBox.UseVisualStyleBackColor = true;
            this.ShowPasswordCheckBox.CheckedChanged += new System.EventHandler(this.ShowPasswordCheckBox_CheckedChanged);
            // 
            // PasswordChangingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(216, 139);
            this.Controls.Add(this.ShowPasswordCheckBox);
            this.Controls.Add(this.newPasswordverification);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nwpassword);
            this.Controls.Add(this.newPassword);
            this.Controls.Add(this.ChangePassword);
            this.Location = new System.Drawing.Point(500, 500);
            this.Name = "PasswordChangingForm";
            this.ShowIcon = false;
            this.Text = "PasswordChangingForm";
            this.Load += new System.EventHandler(this.PasswordChangingForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ChangePassword;
        private System.Windows.Forms.TextBox newPassword;
        private System.Windows.Forms.Label nwpassword;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox newPasswordverification;
        private System.Windows.Forms.CheckBox ShowPasswordCheckBox;
    }
}