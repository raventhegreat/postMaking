using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

namespace postMaking
{
    public partial class postForm : Form
    {
        

        public postForm()
        {
            InitializeComponent();
            
        }
        public string adminsuser;
        public string l1pass;
        public string adminspass;
        public bool l1signed;
        public string Username;
        private string connetionString = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;

        private void postForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mainDataSet.categories' table. You can move, or remove it, as needed.
            this.categoriesTableAdapter1.Fill(this.mainDataSet.categories);
            LoginForm l1 = new LoginForm();

            SqlConnection con2 = new SqlConnection(connetionString);
            SqlCommand cmd2;
            string query1 = $"select Password from UsernameandPassword where Username = 'admin'";
            cmd2 = new SqlCommand(query1, con2);
            con2.Open();
            SqlDataReader dr = cmd2.ExecuteReader();
            while (dr.Read())
            {
                adminspass = dr[0].ToString();
            }

            if (adminsuser == "admin" && l1pass == adminspass)
            {

                adminsdashboard.Enabled = true;
                UsersDashboardbtn.Enabled = false;
                UsersDashboardbtn.Hide();

            }
            else
            {
                adminsdashboard.Enabled = false;
                adminsdashboard.Hide();
                UsersDashboardbtn.Enabled = true;
                
            }
            con2.Close();
            l1.Close();





        }
        Bitmap image;
        string base64txt;
        private void Addingbutton_Click(object sender, EventArgs e)
        {
            
            SqlConnection con = new SqlConnection(connetionString);
            SqlCommand cmd;
            con.Open();
            string comboCategoryselectedValue = comboCategory.SelectedValue.ToString();
            string titletextboxtxt = titltextbox.Text;
            string descriptiontextboxtxt = descriptiontextbox.Text;
            if (base64txt == null)
            {
                base64txt = "";
            }
            string query = $"insert into post values('{comboCategoryselectedValue.Replace("'","''")}','{titletextboxtxt.Replace("'", "''")}','{descriptiontextboxtxt.Replace("'", "''")}','{base64txt.Replace("'","''")}','{adminsuser.Replace("'","''")}')";
            cmd = new SqlCommand(query, con);
            LoginForm l1 = new LoginForm();
            


            cmd.ExecuteNonQuery();

            MessageBox.Show("Your Data Is Saved In The Data Base","", MessageBoxButtons.OK,MessageBoxIcon.Information);
            
            l1.Close();
            con.Close();
        }

        private void createANewUser_Click(object sender, EventArgs e)
        {
            SignUpForm suf = new SignUpForm();
            suf.ShowDialog();
        }

        private void ChangePassword_Click(object sender, EventArgs e)
        {
            ForgotPasswordform fpf = new ForgotPasswordform();
            fpf.ShowDialog();
        }

        private void descriptiontextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "image files(*.jpg;)|*jpg;" + "|All Files(*.*)|*.*" + "image size()";
            dialog.CheckFileExists = true;
            dialog.Multiselect = false;
            
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                image = new Bitmap(dialog.FileName);
                
                Imagepb.Image = (Image)image;
                var size = image.Size;

                
                byte[] imagearray = System.IO.File.ReadAllBytes(dialog.FileName);
                if (imagearray.Length < 30000)
                {
                    base64txt = Convert.ToBase64String(imagearray);
                }
                else
                {
                    MessageBox.Show("the file is too heavy","",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    Imagepb.Image = null;
                    base64txt = "";
                }
            }
        }

        private void DeleteImage_Click(object sender, EventArgs e)
        {
            Imagepb.Image = null;
            base64txt = "";
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            adminsdashboard admin = new adminsdashboard();
            admin.ShowDialog();
        }

        private void UsersDashboardbtn_Click(object sender, EventArgs e)
        {
            Usersdashboard ud1 = new Usersdashboard();
            ud1.username = adminsuser;
            ud1.ShowDialog();
        }
        private static long GetFileSize(string FilePath)
        {
            if (File.Exists(FilePath))
            {
                return new FileInfo(FilePath).Length;
            }
            return 0;
        }
    }
    
}
