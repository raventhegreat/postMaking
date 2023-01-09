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
using System.Data.SqlTypes;

namespace postMaking
{
    public partial class LoginForm : Form
    {
        public string Username;
        public string password;
        public bool signed;
        bool UsernameIsCorrect;
        bool PasswordIsCorrect;
        int failedlogin = 0;
        int count;
        string countl;
       
        public LoginForm()
        {
            InitializeComponent();
            
        }


        private void Loginbutton_Click(object sender, EventArgs e)
        {
            
            
            string inputedusername = Usernametxt.Text;
            string inputedpassword = CreateMD5(passwordtxt.Text);
            string config = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            SqlConnection con;
            con = new SqlConnection(config);
            string UsernameQuary = $"select Username from UsernameandPassword where Username = '{inputedusername}';";
            string PasswordQuary = $"select Password from Usernameandpassword where Username = '{inputedusername}';";


            SqlCommand cmdForUsername = new SqlCommand(UsernameQuary, con);
            SqlCommand cmdForPassword = new SqlCommand(PasswordQuary, con);

            con.Open();

            SqlDataReader drUsername = cmdForUsername.ExecuteReader();
            while (drUsername.Read())
            {
                Username = drUsername[0].ToString();
                if (inputedusername == Username)
                {
                    UsernameIsCorrect = true;
                    
                }
                else
                {
                    UsernameIsCorrect = false;
                    MessageBox.Show(Username);
                }
            }
            drUsername.Close();
            
            
            SqlDataReader drPassword = cmdForPassword.ExecuteReader();
            while (drPassword.Read())
            {
                 password = drPassword[0].ToString();
                if (inputedpassword.Trim() == password.Trim())
                {
                    PasswordIsCorrect = true;
                    

                }
                else
                {
                    PasswordIsCorrect = false;
                }
            }
            drPassword.Close();
            if (UsernameIsCorrect == true && PasswordIsCorrect == true)
            {
                signed = true;
                MessageBox.Show("Welcome","",MessageBoxButtons.OK,MessageBoxIcon.Information);
                postForm ad = new postForm();
                Usersdashboard ud1 = new Usersdashboard();
                ud1.username = Username;
                ad.adminsuser = Username;
                ad.l1pass = password;
                ad.l1signed = signed;

                ad.ShowDialog();
                

            }
            else
            {
                MessageBox.Show("Username Or Password Is Wrong","",MessageBoxButtons.OK,MessageBoxIcon.Error);
                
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
                return sb.ToString();
            }
        }
        private void showPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            
            if (showPasswordCheckBox.Checked == true)
            {
                passwordtxt.PasswordChar = '\0';
            }
            else
            {
                passwordtxt.PasswordChar = '*';
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            
        }
    }
}
