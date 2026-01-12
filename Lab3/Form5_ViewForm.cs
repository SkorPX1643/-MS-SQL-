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
    public partial class Form5_ViewForm : Form
    {
        private Form2 _form2;

        public string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\USERS\\EVSTI\\DOCUMENTS\\IOKGF_MEMBERS2.MDF;Integrated Security=True;Connect Timeout=30";
        public SqlDataAdapter membersDataTable;
        public Form5_ViewForm(Form2 form2)
        {
            InitializeComponent();
            _form2 = form2;
        }
        private void Form5_ViewForm_Load_1(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "igokfg_membersDataSet.Memebers". При необходимости она может быть перемещена или удалена.
            this.memebersTableAdapter.Fill(this.igokfg_membersDataSet.Memebers);
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();
                    string query = "SELECT * FROM [Members]";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dtGV1.DataSource = dt;
                    con.Close();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Ошибка базы данных: " + ex.Message, "Ошибка...", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            _form2.Show();
            this.Close();
        }

        private void btn_Query_Click(object sender, EventArgs e)
        {
            Form form6 = new Form6(this);
            form6.Show();
            this.Hide();
        }
    }
}
