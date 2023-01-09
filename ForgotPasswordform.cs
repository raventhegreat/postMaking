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
    public partial class ForgotPasswordform : Form
    {
        
        public ForgotPasswordform()
        {
            InitializeComponent();
        }
        public string inputedusername;
        private void button1_Click(object sender, EventArgs e)
        {
            string inputedusername1 = UserNametxt.Text;
            string config = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            SqlConnection con = new SqlConnection(config);
            string UsernameQuary = $"select Username from UsernameandPassword where Username = '{inputedusername1}'";
            SqlCommand cmdForUsername = new SqlCommand(UsernameQuary, con);
            con.Open();
            SqlDataReader drUsername = cmdForUsername.ExecuteReader();
            while (drUsername.Read())
            {
                string inputedusername = drUsername[0].ToString();
                if (inputedusername1 == inputedusername)
                {
                    
                    PasswordChangingForm pcf1 = new PasswordChangingForm();
                    pcf1.username = inputedusername;
                    
                    pcf1.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("This Username Does Not Exist","",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }

            }
            con.Close();
        }
    }
}
