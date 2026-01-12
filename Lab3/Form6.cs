using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3
{
    public partial class Form6 : Form
    {
        private Form5_ViewForm _form5;
        public string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\USERS\\EVSTI\\DOCUMENTS\\IOKGF_MEMBERS2.MDF;Integrated Security=True;Connect Timeout=30";
        public Form6(Form5_ViewForm form5)
        {
            InitializeComponent();
            _form5 = form5;
        }

        private void btn_Show_Click(object sender, EventArgs e)
        {
            string SqlText;

            SqlText = "SELECT " + textBox1.Text.ToString() + " FROM Members WHERE " + textBox2.Text.ToString() + " ORDER BY " + textBox3.Text.ToString();

            SqlDataAdapter da = new SqlDataAdapter(SqlText, conStr);
            DataSet ds = new DataSet();
            da.Fill(ds, "[Members]");

            dataGridView1.DataSource = ds.Tables["[Members]"].DefaultView;
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            this.Close();
            _form5.Show();
        }
    }
}
