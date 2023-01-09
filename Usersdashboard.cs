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
    public partial class Usersdashboard : Form
    {
        public Usersdashboard()
        {
            InitializeComponent();
        }
        public string username;
        private void ChangePasswordbtn_Click(object sender, EventArgs e)
        {
            string enteredpassword = enterdnewpasswordtxt.Text;
            string reenteredpassword = reenterednewpasswordtxt.Text;
            string config = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            SqlConnection con = new SqlConnection(config);
            SqlCommand cmd;
            string query = $"Update UsernameandPassword set Password = '{CreateMD5(enteredpassword)}' where Username = '{username}'";
            if (enteredpassword == reenteredpassword)
            {
                con.Open();
                cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Password is sucsssfuly changed", "" , MessageBoxButtons.OK,MessageBoxIcon.Asterisk);
                this.Close();
            }
            else
            {
                MessageBox.Show("Both of your entered Passwords should be the same", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void ShowpasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (ShowpasswordCheckBox.Checked == true)
            {
                enterdnewpasswordtxt.PasswordChar = '\0';
                reenterednewpasswordtxt.PasswordChar = '\0';
            }
            else
            {
                enterdnewpasswordtxt.PasswordChar = '*';
                reenterednewpasswordtxt.PasswordChar = '*';
            }
        }
    }
}
