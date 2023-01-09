namespace postMaking
{
    partial class Usersdashboard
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
            this.ChangePasswordbtn = new System.Windows.Forms.Button();
            this.reenterednewpasswordtxt = new System.Windows.Forms.TextBox();
            this.enterdnewpasswordtxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.ShowpasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // ChangePasswordbtn
            // 
            this.ChangePasswordbtn.Location = new System.Drawing.Point(105, 128);
            this.ChangePasswordbtn.Name = "ChangePasswordbtn";
            this.ChangePasswordbtn.Size = new System.Drawing.Size(75, 23);
            this.ChangePasswordbtn.TabIndex = 0;
            this.ChangePasswordbtn.Text = "Change";
            this.ChangePasswordbtn.UseVisualStyleBackColor = true;
            this.ChangePasswordbtn.Click += new System.EventHandler(this.ChangePasswordbtn_Click);
            // 
            // reenterednewpasswordtxt
            // 
            this.reenterednewpasswordtxt.Location = new System.Drawing.Point(166, 68);
            this.reenterednewpasswordtxt.Name = "reenterednewpasswordtxt";
            this.reenterednewpasswordtxt.PasswordChar = '*';
            this.reenterednewpasswordtxt.Size = new System.Drawing.Size(100, 20);
            this.reenterednewpasswordtxt.TabIndex = 1;
            // 
            // enterdnewpasswordtxt
            // 
            this.enterdnewpasswordtxt.Location = new System.Drawing.Point(166, 40);
            this.enterdnewpasswordtxt.Name = "enterdnewpasswordtxt";
            this.enterdnewpasswordtxt.PasswordChar = '*';
            this.enterdnewpasswordtxt.Size = new System.Drawing.Size(100, 20);
            this.enterdnewpasswordtxt.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(83, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Change Your Password";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Enter Your New Password ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Re-Enter Your New Password";
            // 
            // ShowpasswordCheckBox
            // 
            this.ShowpasswordCheckBox.AutoSize = true;
            this.ShowpasswordCheckBox.Location = new System.Drawing.Point(15, 101);
            this.ShowpasswordCheckBox.Name = "ShowpasswordCheckBox";
            this.ShowpasswordCheckBox.Size = new System.Drawing.Size(102, 17);
            this.ShowpasswordCheckBox.TabIndex = 6;
            this.ShowpasswordCheckBox.Text = "Show Password";
            this.ShowpasswordCheckBox.UseVisualStyleBackColor = true;
            this.ShowpasswordCheckBox.CheckedChanged += new System.EventHandler(this.ShowpasswordCheckBox_CheckedChanged);
            // 
            // Usersdashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(308, 163);
            this.Controls.Add(this.ShowpasswordCheckBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.enterdnewpasswordtxt);
            this.Controls.Add(this.reenterednewpasswordtxt);
            this.Controls.Add(this.ChangePasswordbtn);
            this.Name = "Usersdashboard";
            this.Text = "Usersdashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ChangePasswordbtn;
        private System.Windows.Forms.TextBox reenterednewpasswordtxt;
        private System.Windows.Forms.TextBox enterdnewpasswordtxt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox ShowpasswordCheckBox;
    }
}