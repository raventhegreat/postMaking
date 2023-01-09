namespace postMaking
{
    partial class connectionST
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
            this.Savethecsbtn = new System.Windows.Forms.Button();
            this.Connectionstringtxt = new System.Windows.Forms.TextBox();
            this.connectiostringlabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Savethecsbtn
            // 
            this.Savethecsbtn.Location = new System.Drawing.Point(119, 46);
            this.Savethecsbtn.Name = "Savethecsbtn";
            this.Savethecsbtn.Size = new System.Drawing.Size(75, 23);
            this.Savethecsbtn.TabIndex = 0;
            this.Savethecsbtn.Text = "Save";
            this.Savethecsbtn.UseVisualStyleBackColor = true;
            this.Savethecsbtn.Click += new System.EventHandler(this.Savethecsbtn_Click);
            // 
            // Connectionstringtxt
            // 
            this.Connectionstringtxt.Location = new System.Drawing.Point(97, 6);
            this.Connectionstringtxt.Name = "Connectionstringtxt";
            this.Connectionstringtxt.Size = new System.Drawing.Size(213, 20);
            this.Connectionstringtxt.TabIndex = 1;
            // 
            // connectiostringlabel
            // 
            this.connectiostringlabel.AutoSize = true;
            this.connectiostringlabel.Location = new System.Drawing.Point(3, 9);
            this.connectiostringlabel.Name = "connectiostringlabel";
            this.connectiostringlabel.Size = new System.Drawing.Size(88, 13);
            this.connectiostringlabel.TabIndex = 2;
            this.connectiostringlabel.Text = "ConnectionString";
            // 
            // connectionST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(325, 81);
            this.Controls.Add(this.connectiostringlabel);
            this.Controls.Add(this.Connectionstringtxt);
            this.Controls.Add(this.Savethecsbtn);
            this.Name = "connectionST";
            this.ShowIcon = false;
            this.Text = "ConnectionString";
            this.Load += new System.EventHandler(this.connectionST_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Savethecsbtn;
        private System.Windows.Forms.TextBox Connectionstringtxt;
        private System.Windows.Forms.Label connectiostringlabel;
    }
}