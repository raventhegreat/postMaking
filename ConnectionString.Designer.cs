namespace postMaking
{
    partial class ConnectionString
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
            this.SeverComboBox = new System.Windows.Forms.ComboBox();
            this.Connectbtn = new System.Windows.Forms.Button();
            this.ServerLabel = new System.Windows.Forms.Label();
            this.DBtxt = new System.Windows.Forms.TextBox();
            this.DBLabel = new System.Windows.Forms.Label();
            this.UserNameLabel = new System.Windows.Forms.Label();
            this.PasswordLabel = new System.Windows.Forms.Label();
            this.UserNametxt = new System.Windows.Forms.TextBox();
            this.Passwordtxt = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // SeverComboBox
            // 
            this.SeverComboBox.FormattingEnabled = true;
            this.SeverComboBox.Location = new System.Drawing.Point(91, 12);
            this.SeverComboBox.Name = "SeverComboBox";
            this.SeverComboBox.Size = new System.Drawing.Size(192, 21);
            this.SeverComboBox.TabIndex = 0;
            // 
            // Connectbtn
            // 
            this.Connectbtn.Location = new System.Drawing.Point(112, 149);
            this.Connectbtn.Name = "Connectbtn";
            this.Connectbtn.Size = new System.Drawing.Size(75, 23);
            this.Connectbtn.TabIndex = 1;
            this.Connectbtn.Text = "Connect";
            this.Connectbtn.UseVisualStyleBackColor = true;
            this.Connectbtn.Click += new System.EventHandler(this.Connectbtn_Click);
            // 
            // ServerLabel
            // 
            this.ServerLabel.AutoSize = true;
            this.ServerLabel.Location = new System.Drawing.Point(12, 15);
            this.ServerLabel.Name = "ServerLabel";
            this.ServerLabel.Size = new System.Drawing.Size(38, 13);
            this.ServerLabel.TabIndex = 2;
            this.ServerLabel.Text = "Server";
            // 
            // DBtxt
            // 
            this.DBtxt.Location = new System.Drawing.Point(91, 41);
            this.DBtxt.Name = "DBtxt";
            this.DBtxt.Size = new System.Drawing.Size(192, 20);
            this.DBtxt.TabIndex = 3;
            // 
            // DBLabel
            // 
            this.DBLabel.AutoSize = true;
            this.DBLabel.Location = new System.Drawing.Point(12, 44);
            this.DBLabel.Name = "DBLabel";
            this.DBLabel.Size = new System.Drawing.Size(57, 13);
            this.DBLabel.TabIndex = 4;
            this.DBLabel.Text = "Data Base";
            // 
            // UserNameLabel
            // 
            this.UserNameLabel.AutoSize = true;
            this.UserNameLabel.Location = new System.Drawing.Point(12, 70);
            this.UserNameLabel.Name = "UserNameLabel";
            this.UserNameLabel.Size = new System.Drawing.Size(55, 13);
            this.UserNameLabel.TabIndex = 5;
            this.UserNameLabel.Text = "Username";
            // 
            // PasswordLabel
            // 
            this.PasswordLabel.AutoSize = true;
            this.PasswordLabel.Location = new System.Drawing.Point(12, 96);
            this.PasswordLabel.Name = "PasswordLabel";
            this.PasswordLabel.Size = new System.Drawing.Size(53, 13);
            this.PasswordLabel.TabIndex = 6;
            this.PasswordLabel.Text = "Password";
            // 
            // UserNametxt
            // 
            this.UserNametxt.Location = new System.Drawing.Point(91, 67);
            this.UserNametxt.Name = "UserNametxt";
            this.UserNametxt.Size = new System.Drawing.Size(192, 20);
            this.UserNametxt.TabIndex = 7;
            // 
            // Passwordtxt
            // 
            this.Passwordtxt.Location = new System.Drawing.Point(91, 93);
            this.Passwordtxt.Name = "Passwordtxt";
            this.Passwordtxt.Size = new System.Drawing.Size(192, 20);
            this.Passwordtxt.TabIndex = 8;
            // 
            // ConnectionString
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(295, 207);
            this.Controls.Add(this.Passwordtxt);
            this.Controls.Add(this.UserNametxt);
            this.Controls.Add(this.PasswordLabel);
            this.Controls.Add(this.UserNameLabel);
            this.Controls.Add(this.DBLabel);
            this.Controls.Add(this.DBtxt);
            this.Controls.Add(this.ServerLabel);
            this.Controls.Add(this.Connectbtn);
            this.Controls.Add(this.SeverComboBox);
            this.Name = "ConnectionString";
            this.ShowIcon = false;
            this.Text = "ConnectionString";
            this.Load += new System.EventHandler(this.ConnectionString_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox SeverComboBox;
        private System.Windows.Forms.Button Connectbtn;
        private System.Windows.Forms.Label ServerLabel;
        private System.Windows.Forms.TextBox DBtxt;
        private System.Windows.Forms.Label DBLabel;
        private System.Windows.Forms.Label UserNameLabel;
        private System.Windows.Forms.Label PasswordLabel;
        private System.Windows.Forms.TextBox UserNametxt;
        private System.Windows.Forms.TextBox Passwordtxt;
    }
}