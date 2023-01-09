namespace postMaking
{
    partial class LoginForm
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
            this.Usernametextbox = new System.Windows.Forms.Label();
            this.passwordTextbox = new System.Windows.Forms.Label();
            this.Loginbutton = new System.Windows.Forms.Button();
            this.Usernametxt = new System.Windows.Forms.TextBox();
            this.passwordtxt = new System.Windows.Forms.TextBox();
            this.showPasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.timerlabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Usernametextbox
            // 
            this.Usernametextbox.AutoSize = true;
            this.Usernametextbox.Location = new System.Drawing.Point(12, 15);
            this.Usernametextbox.Name = "Usernametextbox";
            this.Usernametextbox.Size = new System.Drawing.Size(57, 13);
            this.Usernametextbox.TabIndex = 0;
            this.Usernametextbox.Text = "UserName";
            // 
            // passwordTextbox
            // 
            this.passwordTextbox.AutoSize = true;
            this.passwordTextbox.Location = new System.Drawing.Point(12, 41);
            this.passwordTextbox.Name = "passwordTextbox";
            this.passwordTextbox.Size = new System.Drawing.Size(53, 13);
            this.passwordTextbox.TabIndex = 1;
            this.passwordTextbox.Text = "Password";
            // 
            // Loginbutton
            // 
            this.Loginbutton.Location = new System.Drawing.Point(56, 85);
            this.Loginbutton.Name = "Loginbutton";
            this.Loginbutton.Size = new System.Drawing.Size(75, 23);
            this.Loginbutton.TabIndex = 2;
            this.Loginbutton.Text = "Sign In";
            this.Loginbutton.UseVisualStyleBackColor = true;
            this.Loginbutton.Click += new System.EventHandler(this.Loginbutton_Click);
            // 
            // Usernametxt
            // 
            this.Usernametxt.Location = new System.Drawing.Point(80, 12);
            this.Usernametxt.Name = "Usernametxt";
            this.Usernametxt.Size = new System.Drawing.Size(100, 20);
            this.Usernametxt.TabIndex = 3;
            // 
            // passwordtxt
            // 
            this.passwordtxt.Location = new System.Drawing.Point(80, 38);
            this.passwordtxt.Name = "passwordtxt";
            this.passwordtxt.PasswordChar = '*';
            this.passwordtxt.Size = new System.Drawing.Size(100, 20);
            this.passwordtxt.TabIndex = 4;
            // 
            // showPasswordCheckBox
            // 
            this.showPasswordCheckBox.AutoSize = true;
            this.showPasswordCheckBox.Location = new System.Drawing.Point(15, 62);
            this.showPasswordCheckBox.Name = "showPasswordCheckBox";
            this.showPasswordCheckBox.Size = new System.Drawing.Size(102, 17);
            this.showPasswordCheckBox.TabIndex = 5;
            this.showPasswordCheckBox.Text = "Show Password";
            this.showPasswordCheckBox.UseVisualStyleBackColor = true;
            this.showPasswordCheckBox.CheckedChanged += new System.EventHandler(this.showPasswordCheckBox_CheckedChanged);
            // 
            // timerlabel
            // 
            this.timerlabel.AutoSize = true;
            this.timerlabel.Location = new System.Drawing.Point(123, 66);
            this.timerlabel.Name = "timerlabel";
            this.timerlabel.Size = new System.Drawing.Size(0, 13);
            this.timerlabel.TabIndex = 6;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(189, 111);
            this.Controls.Add(this.timerlabel);
            this.Controls.Add(this.showPasswordCheckBox);
            this.Controls.Add(this.passwordtxt);
            this.Controls.Add(this.Usernametxt);
            this.Controls.Add(this.Loginbutton);
            this.Controls.Add(this.passwordTextbox);
            this.Controls.Add(this.Usernametextbox);
            this.Name = "LoginForm";
            this.ShowIcon = false;
            this.Text = "LoginForm";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Usernametextbox;
        private System.Windows.Forms.Label passwordTextbox;
        private System.Windows.Forms.Button Loginbutton;
        private System.Windows.Forms.TextBox Usernametxt;
        private System.Windows.Forms.TextBox passwordtxt;
        private System.Windows.Forms.CheckBox showPasswordCheckBox;
        private System.Windows.Forms.Label timerlabel;
    }
}