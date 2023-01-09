using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace postMaking
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void creatAnAccounnt_Click(object sender, EventArgs e)
        {
            string config = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            SqlConnection con;
            con = new SqlConnection(config);
            SqlCommand cmd;
            string username = usernametxt.Text;
            string password = passwordtxt.Text;
            string verpassword = verPasswordtxt.Text;
            string query = $"insert into UsernameandPassword values('{username}','{CreateMD5(password)}')";
            cmd = new SqlCommand(query, con);
            if (password == verpassword)
            {
                MessageBox.Show("The User Is Successfuly Created","",MessageBoxButtons.OK,MessageBoxIcon.Information);
                con.Open();
                cmd.ExecuteNonQuery();
                this.Close();
                con.Close();
            }
            else
            {
                MessageBox.Show("Both Of the Entered Passwords Should Be The Same", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private static string CreateMD5(string input)
        {

            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.Unicode.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new System.Text.StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                ;
                return sb.ToString();
            }
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (ShowPasswordCheckBox.Checked == true)
            {
                passwordtxt.PasswordChar = '\0';
                verPasswordtxt.PasswordChar = '\0';
            }
            else
            {
                passwordtxt.PasswordChar = '*';
                verPasswordtxt.PasswordChar = '*';
            }
        }
    }
}
