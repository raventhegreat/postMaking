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
    public partial class adminsdashboard : Form
    {
        public adminsdashboard()
        {
            InitializeComponent();
        }

        private void adminsdashboard_Load(object sender, EventArgs e)
        {
            
            this.usernameandPasswordTableAdapter.Fill(this.uandp.UsernameandPassword);
            this.postTableAdapter2.Fill(this.postforgridview.post);
            this.categoriesTableAdapter.Fill(this.mainDataSet.categories);

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string config = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            SqlConnection con = new SqlConnection(config);
            SqlCommand cmd3;
            int idfordeleteing = int.Parse(idfordeletingtxt.Text);
            string query = $"delete from categories where id = {idfordeleteing}";
            cmd3 = new SqlCommand(query, con);
            con.Open();
            cmd3.ExecuteNonQuery();
            MessageBox.Show("Data is deleted","", MessageBoxButtons.OK, MessageBoxIcon.Information);
            idfordeletingtxt.Text = null;
            con.Close();
            dataGridView1.Refresh();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string config = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            SqlConnection con = new SqlConnection(config);
            SqlCommand cmd1;
            string data = addtocategoriestxt.Text.ToString();
            string query = $"insert into categories values('{data.Replace("'","''")}')";
            cmd1 = new SqlCommand(query, con);
            con.Open();
            cmd1.ExecuteNonQuery();
            MessageBox.Show("Data Is Added To Data Base", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            addtocategoriestxt.Text = null;
            con.Close();
            dataGridView1.Refresh();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string config = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            SqlConnection con = new SqlConnection(config);
            SqlCommand cmd2;
            string newdata = newvalueforeditingtxt.Text.ToString();
            int idformediting = int.Parse(idforeditingtxt.Text);
            string query = $"update categories set title = '{newdata}' where id = {idformediting}";
            cmd2 = new SqlCommand(query, con);
            con.Open();
            cmd2.ExecuteNonQuery();
            MessageBox.Show("Data is updated", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            newvalueforeditingtxt.Text = null;
            idforeditingtxt.Text = null;
            con.Close();
            dataGridView1.Refresh();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            dataGridView1 = new DataGridView();
            dataGridView1.Refresh();
            dataGridView1.Update();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string config = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            SqlConnection con = new SqlConnection(config);
            SqlCommand cmd2;
            string collumnname = collumnnameforposteditingtxt.Text;
            string newdata = newvalueforposteditingtxt.Text.ToString();
            int idforpostediting = int.Parse(idforposteditingtxt.Text);
            string query = $"update post set {collumnname} = '{newdata}' where id = {idforpostediting}";
            cmd2 = new SqlCommand(query, con);
            con.Open();
            cmd2.ExecuteNonQuery();
            MessageBox.Show("Data is updated", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            collumnnameforposteditingtxt.Text = null;
            idforposteditingtxt.Text = null;
            newvalueforposteditingtxt.Text = null;
            con.Close();
            dataGridView1.Refresh();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string config = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            SqlConnection con = new SqlConnection(config);
            SqlCommand cmd2;
            int idforpostdeleteing = int.Parse(idfordeletingfromposttxt.Text);
            string query = $"delete from post where id = {idforpostdeleteing}";
            cmd2 = new SqlCommand(query, con);
            con.Open();
            cmd2.ExecuteNonQuery();
            MessageBox.Show("Data is deleted", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            idfordeletingfromposttxt.Text = null;
            con.Close();
            dataGridView1.Refresh();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            string config = ConfigurationManager.ConnectionStrings["postmakingconfig"].ConnectionString;
            SqlConnection con = new SqlConnection(config);
            SqlCommand cmd2;
            string usernameforuserdeleteing = usernameforuserdeletingtxt.Text;
            string query = $"delete from UsernameandPassword where Username = '{usernameforuserdeleteing}'";
            cmd2 = new SqlCommand(query, con);
            con.Open();
            cmd2.ExecuteNonQuery();
            MessageBox.Show("user is deleted", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            usernameforuserdeletingtxt.Text = null;
            con.Close();
            dataGridView1.Refresh();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ForgotPasswordform fpf = new ForgotPasswordform();
            fpf.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            SignUpForm suf = new SignUpForm();
            suf.ShowDialog();
        }
    }
}
