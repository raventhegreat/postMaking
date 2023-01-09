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
    public partial class PasswordChangingForm : Form
    {
        public PasswordChangingForm()
        {
            InitializeComponent();
        }
      
        public string username;

        
        private void ChangePassword_Click(object sender, EventArgs e)
        {
            
            string config = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            ForgotPasswordform fpf1 = new ForgotPasswordform();
            
            
            string newpassword =  CreateMD5(newPassword.Text.Trim());
            string newpasswordver = CreateMD5(newPasswordverification.Text.Trim());
            
            SqlConnection con = new SqlConnection(config);
            SqlCommand cmd;
            string quary = $"update UsernameandPassword set Password = '{newpassword}' where Username = '{username}'";
            cmd = new SqlCommand(quary, con);
            con.Open();
            if (newpassword == newpasswordver)
            {
                MessageBox.Show("Password Is Successfuly Changed","",MessageBoxButtons.OK,MessageBoxIcon.Information);
                cmd.ExecuteNonQuery();
                this.Close();
            }
            else
            {
                MessageBox.Show("Both Of The Passwords Should Be The Same!","",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

            con.Close();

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
                return sb.ToString();
            }
        }

        private void PasswordChangingForm_Load(object sender, EventArgs e)
        {
            ForgotPasswordform fpf1 = new ForgotPasswordform();
            fpf1.Close();
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (ShowPasswordCheckBox.Checked == true)
            {
                newPassword.PasswordChar = '\0';
                newPasswordverification.PasswordChar = '\0';
            }
            else
            {
                newPassword.PasswordChar = '*';
                newPasswordverification.PasswordChar = '*';
            }
        }
    }
}
