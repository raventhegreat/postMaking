namespace postMaking
{
    partial class ForgotPasswordform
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
            this.EnterUserName = new System.Windows.Forms.Button();
            this.UserNametxt = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // EnterUserName
            // 
            this.EnterUserName.Location = new System.Drawing.Point(26, 72);
            this.EnterUserName.Name = "EnterUserName";
            this.EnterUserName.Size = new System.Drawing.Size(124, 23);
            this.EnterUserName.TabIndex = 0;
            this.EnterUserName.Text = "verify the Username";
            this.EnterUserName.UseVisualStyleBackColor = true;
            this.EnterUserName.Click += new System.EventHandler(this.button1_Click);
            // 
            // UserNametxt
            // 
            this.UserNametxt.Location = new System.Drawing.Point(35, 28);
            this.UserNametxt.Name = "UserNametxt";
            this.UserNametxt.Size = new System.Drawing.Size(100, 20);
            this.UserNametxt.TabIndex = 1;
            // 
            // ForgotPasswordform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(162, 107);
            this.Controls.Add(this.UserNametxt);
            this.Controls.Add(this.EnterUserName);
            this.Name = "ForgotPasswordform";
            this.ShowIcon = false;
            this.Text = "ForgotPasswordform";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button EnterUserName;
        private System.Windows.Forms.TextBox UserNametxt;
    }
}