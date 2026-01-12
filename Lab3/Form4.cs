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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab3
{
    public partial class Form4 : Form
    {
        public string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\USERS\\EVSTI\\DOCUMENTS\\IOKGF_MEMBERS2.MDF;Integrated Security=True;Connect Timeout=30";
        private Form _form3;
        public Form4(Form form3)
        {
            InitializeComponent();
            _form3 = form3;
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            _form3.Show();
            this.Close();
        }

        private void btn_AddUser_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(conStr);

            con.Open();

            if (con.State == System.Data.ConnectionState.Open)
            {
                string q = "insert into Members([member id], [last name], [first name], [age], [rank], [rank value], [sensei], [dojo])" +
                  " values('" + tb_MemberID.Text.ToString() + "','" + tb_LastName.Text.ToString() + "','" + tb_FirstName.Text.ToString() + "','" +
                  int.Parse(tb_Age.Text) + "','" + cb_Rank.Text + "','" + int.Parse(cb_RankValue.Text) + "','" + cb_Sensei.Text + "','" + tb_Dojo.Text + "') ";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Connection was successful!");
            }

            con.Close();
        }
    }
}
