using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace postMaking
{
    public partial class connectionST : Form
    {
        public string postmakingconfigvar;
        public connectionST()
        {
            InitializeComponent();
        }
        
        private void connectionST_Load(object sender, EventArgs e)
        {

        }

        private void Savethecsbtn_Click(object sender, EventArgs e)
        {
            System.Configuration.Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.ConnectionStrings.ConnectionStrings.Remove("postmakingconfig");
            config.Save(ConfigurationSaveMode.Modified);
            string csName = "postmakingconfig";
            string cs = Connectionstringtxt.Text;
            ConnectionStringSettings csSettings = new ConnectionStringSettings(csName, cs, "System.Data.SqlClient");
            ConnectionStringsSection csSection = config.ConnectionStrings;
            csSection.ConnectionStrings.Add(csSettings);
            config.Save(ConfigurationSaveMode.Modified);
            MessageBox.Show(ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString);
            postmakingconfigvar = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            
            this.Close();
        }
    }
}
