using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace postMaking
{
    public partial class ConnectionString : Form
    {
        public string connectionstringp ;
        public ConnectionString()
        {
            InitializeComponent();
        }

        private void Connectbtn_Click(object sender, EventArgs e)
        {
            string connectionstring = string.Format("DataSource={0};Initial Catalog = {1};User ID = {2}; Password = {3};", SeverComboBox.Text, DBtxt.Text, UserNametxt.Text, Passwordtxt.Text);
            try
            {
                SQLhelper h1 = new SQLhelper(connectionstring);
                if (h1.isconnection)
                {
                    MessageBox.Show("connection test succeeded");
                    connectionstring = connectionstringp;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message ,"message" , MessageBoxButtons.OK , MessageBoxIcon.Error);;
            }
        }

        private void ConnectionString_Load(object sender, EventArgs e)
        {
            SeverComboBox.Items.Add(".");
            SeverComboBox.Items.Add("(local)");
            SeverComboBox.Items.Add(@".\SQLEXPRESS");
            SeverComboBox.Items.Add(string.Format(@"{0}\SQLEXPRESS", Environment.MachineName));
            SeverComboBox.SelectedIndex = 3;

        }
    }
}
