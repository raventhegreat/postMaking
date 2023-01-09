namespace postMaking
{
    partial class postForm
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
            this.components = new System.ComponentModel.Container();
            this.Addingbutton = new System.Windows.Forms.Button();
            this.categoriesLabel = new System.Windows.Forms.Label();
            this.titleTextBox = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.comboCategory = new System.Windows.Forms.ComboBox();
            this.categoriesBindingSource4 = new System.Windows.Forms.BindingSource(this.components);
            this.mainDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mainDataSet = new postMaking.mainDataSet();
            this.postMakingDataSet = new postMaking.postMakingDataSet();
            this.titltextbox = new System.Windows.Forms.TextBox();
            this.descriptiontextbox = new System.Windows.Forms.TextBox();
            this.postBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.categoriesTableAdapter = new postMaking.postMakingDataSetTableAdapters.categoriesTableAdapter();
            this.postBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.postTableAdapter = new postMaking.postMakingDataSetTableAdapters.postTableAdapter();
            this.categoriesBindingSource3 = new System.Windows.Forms.BindingSource(this.components);
            this.postMakingDataSet1 = new postMaking.postMakingDataSet1();
            this.postBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.postTableAdapter1 = new postMaking.postMakingDataSet1TableAdapters.postTableAdapter();
            this.categoriesTableAdapter1 = new postMaking.mainDataSetTableAdapters.categoriesTableAdapter();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.Imagepb = new System.Windows.Forms.PictureBox();
            this.ImageBrowser = new System.Windows.Forms.Button();
            this.DeleteImage = new System.Windows.Forms.Button();
            this.adminsdashboard = new System.Windows.Forms.Button();
            this.UsersDashboardbtn = new System.Windows.Forms.Button();
            this.categoriesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.categoriesBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.postMakingDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.postBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.postBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.postMakingDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.postBindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Imagepb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // Addingbutton
            // 
            this.Addingbutton.Location = new System.Drawing.Point(141, 494);
            this.Addingbutton.Name = "Addingbutton";
            this.Addingbutton.Size = new System.Drawing.Size(93, 43);
            this.Addingbutton.TabIndex = 0;
            this.Addingbutton.Text = "Add to Database";
            this.Addingbutton.UseVisualStyleBackColor = true;
            this.Addingbutton.Click += new System.EventHandler(this.Addingbutton_Click);
            // 
            // categoriesLabel
            // 
            this.categoriesLabel.AutoSize = true;
            this.categoriesLabel.Location = new System.Drawing.Point(9, 34);
            this.categoriesLabel.Name = "categoriesLabel";
            this.categoriesLabel.Size = new System.Drawing.Size(57, 13);
            this.categoriesLabel.TabIndex = 1;
            this.categoriesLabel.Text = "Categories";
            // 
            // titleTextBox
            // 
            this.titleTextBox.AutoSize = true;
            this.titleTextBox.Location = new System.Drawing.Point(12, 63);
            this.titleTextBox.Name = "titleTextBox";
            this.titleTextBox.Size = new System.Drawing.Size(27, 13);
            this.titleTextBox.TabIndex = 2;
            this.titleTextBox.Text = "Title";
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(9, 144);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(60, 13);
            this.descriptionLabel.TabIndex = 3;
            this.descriptionLabel.Text = "Description";
            // 
            // comboCategory
            // 
            this.comboCategory.DataSource = this.categoriesBindingSource1;
            this.comboCategory.DisplayMember = "title";
            this.comboCategory.FormattingEnabled = true;
            this.comboCategory.Location = new System.Drawing.Point(72, 26);
            this.comboCategory.Name = "comboCategory";
            this.comboCategory.Size = new System.Drawing.Size(112, 21);
            this.comboCategory.TabIndex = 4;
            this.comboCategory.ValueMember = "id";
            // 
            // categoriesBindingSource4
            // 
            this.categoriesBindingSource4.DataMember = "categories";
            this.categoriesBindingSource4.DataSource = this.mainDataSetBindingSource;
            // 
            // mainDataSetBindingSource
            // 
            this.mainDataSetBindingSource.DataSource = this.mainDataSet;
            this.mainDataSetBindingSource.Position = 0;
            // 
            // mainDataSet
            // 
            this.mainDataSet.DataSetName = "mainDataSet";
            this.mainDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // postMakingDataSet
            // 
            this.postMakingDataSet.DataSetName = "postMakingDataSet";
            this.postMakingDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // titltextbox
            // 
            this.titltextbox.Location = new System.Drawing.Point(72, 60);
            this.titltextbox.Name = "titltextbox";
            this.titltextbox.Size = new System.Drawing.Size(112, 20);
            this.titltextbox.TabIndex = 5;
            // 
            // descriptiontextbox
            // 
            this.descriptiontextbox.Location = new System.Drawing.Point(12, 160);
            this.descriptiontextbox.Multiline = true;
            this.descriptiontextbox.Name = "descriptiontextbox";
            this.descriptiontextbox.Size = new System.Drawing.Size(367, 328);
            this.descriptiontextbox.TabIndex = 6;
            this.descriptiontextbox.TextChanged += new System.EventHandler(this.descriptiontextbox_TextChanged);
            // 
            // postBindingSource
            // 
            this.postBindingSource.DataMember = "post";
            // 
            // categoriesTableAdapter
            // 
            this.categoriesTableAdapter.ClearBeforeFill = true;
            // 
            // postBindingSource1
            // 
            this.postBindingSource1.DataMember = "post";
            this.postBindingSource1.DataSource = this.postMakingDataSet;
            // 
            // postTableAdapter
            // 
            this.postTableAdapter.ClearBeforeFill = true;
            // 
            // categoriesBindingSource3
            // 
            this.categoriesBindingSource3.DataMember = "categories";
            this.categoriesBindingSource3.DataSource = this.postMakingDataSet;
            // 
            // postMakingDataSet1
            // 
            this.postMakingDataSet1.DataSetName = "postMakingDataSet1";
            this.postMakingDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // postBindingSource2
            // 
            this.postBindingSource2.DataMember = "post";
            this.postBindingSource2.DataSource = this.postMakingDataSet1;
            // 
            // postTableAdapter1
            // 
            this.postTableAdapter1.ClearBeforeFill = true;
            // 
            // categoriesTableAdapter1
            // 
            this.categoriesTableAdapter1.ClearBeforeFill = true;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Imagepb
            // 
            this.Imagepb.Location = new System.Drawing.Point(190, 26);
            this.Imagepb.Name = "Imagepb";
            this.Imagepb.Size = new System.Drawing.Size(192, 102);
            this.Imagepb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Imagepb.TabIndex = 9;
            this.Imagepb.TabStop = false;
            // 
            // ImageBrowser
            // 
            this.ImageBrowser.Location = new System.Drawing.Point(250, 134);
            this.ImageBrowser.Name = "ImageBrowser";
            this.ImageBrowser.Size = new System.Drawing.Size(129, 23);
            this.ImageBrowser.TabIndex = 10;
            this.ImageBrowser.Text = "Browse For An Image";
            this.ImageBrowser.UseVisualStyleBackColor = true;
            this.ImageBrowser.Click += new System.EventHandler(this.button1_Click);
            // 
            // DeleteImage
            // 
            this.DeleteImage.Location = new System.Drawing.Point(190, 134);
            this.DeleteImage.Name = "DeleteImage";
            this.DeleteImage.Size = new System.Drawing.Size(54, 23);
            this.DeleteImage.TabIndex = 11;
            this.DeleteImage.Text = "Delete";
            this.DeleteImage.UseVisualStyleBackColor = true;
            this.DeleteImage.Click += new System.EventHandler(this.DeleteImage_Click);
            // 
            // adminsdashboard
            // 
            this.adminsdashboard.Location = new System.Drawing.Point(-6, -3);
            this.adminsdashboard.Name = "adminsdashboard";
            this.adminsdashboard.Size = new System.Drawing.Size(124, 23);
            this.adminsdashboard.TabIndex = 12;
            this.adminsdashboard.Text = "Admin\'s Dashboard";
            this.adminsdashboard.UseVisualStyleBackColor = true;
            this.adminsdashboard.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // UsersDashboardbtn
            // 
            this.UsersDashboardbtn.Location = new System.Drawing.Point(115, -3);
            this.UsersDashboardbtn.Name = "UsersDashboardbtn";
            this.UsersDashboardbtn.Size = new System.Drawing.Size(110, 23);
            this.UsersDashboardbtn.TabIndex = 13;
            this.UsersDashboardbtn.Text = "Users Dashboard";
            this.UsersDashboardbtn.UseVisualStyleBackColor = true;
            this.UsersDashboardbtn.Click += new System.EventHandler(this.UsersDashboardbtn_Click);
            // 
            // categoriesBindingSource
            // 
            this.categoriesBindingSource.DataMember = "categories";
            this.categoriesBindingSource.DataSource = this.mainDataSetBindingSource;
            // 
            // categoriesBindingSource1
            // 
            this.categoriesBindingSource1.DataMember = "categories";
            this.categoriesBindingSource1.DataSource = this.mainDataSetBindingSource;
            // 
            // postForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(385, 540);
            this.Controls.Add(this.UsersDashboardbtn);
            this.Controls.Add(this.adminsdashboard);
            this.Controls.Add(this.DeleteImage);
            this.Controls.Add(this.ImageBrowser);
            this.Controls.Add(this.Imagepb);
            this.Controls.Add(this.descriptiontextbox);
            this.Controls.Add(this.titltextbox);
            this.Controls.Add(this.comboCategory);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.titleTextBox);
            this.Controls.Add(this.categoriesLabel);
            this.Controls.Add(this.Addingbutton);
            this.Name = "postForm";
            this.ShowIcon = false;
            this.Text = "New Post ";
            this.Load += new System.EventHandler(this.postForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.postMakingDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.postBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.postBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.postMakingDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.postBindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Imagepb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Addingbutton;
        private System.Windows.Forms.Label categoriesLabel;
        private System.Windows.Forms.Label titleTextBox;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.ComboBox comboCategory;
        private System.Windows.Forms.TextBox titltextbox;
        private System.Windows.Forms.TextBox descriptiontextbox;
        private System.Windows.Forms.BindingSource postBindingSource;
        private postMakingDataSet postMakingDataSet;
        private postMakingDataSetTableAdapters.categoriesTableAdapter categoriesTableAdapter;
        private System.Windows.Forms.BindingSource postBindingSource1;
        private postMakingDataSetTableAdapters.postTableAdapter postTableAdapter;
        private System.Windows.Forms.BindingSource categoriesBindingSource3;
        private postMakingDataSet1 postMakingDataSet1;
        private System.Windows.Forms.BindingSource postBindingSource2;
        private postMakingDataSet1TableAdapters.postTableAdapter postTableAdapter1;
        private System.Windows.Forms.BindingSource mainDataSetBindingSource;
        private mainDataSet mainDataSet;
        private System.Windows.Forms.BindingSource categoriesBindingSource4;
        private mainDataSetTableAdapters.categoriesTableAdapter categoriesTableAdapter1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.PictureBox Imagepb;
        private System.Windows.Forms.Button ImageBrowser;
        private System.Windows.Forms.Button DeleteImage;
        private System.Windows.Forms.Button adminsdashboard;
        private System.Windows.Forms.Button UsersDashboardbtn;
        private System.Windows.Forms.BindingSource categoriesBindingSource;
        private System.Windows.Forms.BindingSource categoriesBindingSource1;
    }
}

