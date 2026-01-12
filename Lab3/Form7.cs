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
    public partial class Form7 : Form
    {
        public static string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\USERS\\EVSTI\\DOCUMENTS\\IOKGF_MEMBERS2.MDF;Integrated Security=True;Connect Timeout=30";
        public SqlDataAdapter membersTableAdapte;
        public static SqlConnection con = new SqlConnection(conStr);
        public static SqlDataAdapter adapt = new SqlDataAdapter("select * from Members", con);
        SqlCommand cmd;
        Edit_Database _form3;
        public Form7(Edit_Database form3)
        {
            InitializeComponent();
            _form3 = form3;
        }
        private void Form7_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "igokfg_membersDataSet.Memebers". При необходимости она может быть перемещена или удалена.
            this.memebersTableAdapter.Fill(this.igokfg_membersDataSet.Memebers);

            SqlConnection con = new SqlConnection(conStr);
            con.Open();
            DataTable dt = new DataTable();
            SqlDataAdapter adapt = new SqlDataAdapter("select * from Members", con);
            adapt.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            this.Close();
            _form3.Show();
        }

        private void DisplayData()
        {
            con.Open();
            DataTable dt = new DataTable();
            adapt = new SqlDataAdapter("select * from Members", con);
            adapt.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void ClearData()
        {
            tb_MemberID.Text = "";
            tb_LastName.Text = "";
            tb_FirstName.Text = "";
            tb_Age.Text = "";
            cb_Rank.Text = "";
            cb_RankValue.Text = "";
            cb_Sensei.Text = "";
            tb_Dojo.Text = "";
        }

        private void btn_Insert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_MemberID.Text) || string.IsNullOrWhiteSpace(tb_LastName.Text) ||
                string.IsNullOrWhiteSpace(tb_FirstName.Text) || string.IsNullOrWhiteSpace(tb_Age.Text))
            {
                MessageBox.Show("Please Provide Details!");
                return;
            }

            string query = @"
    INSERT INTO Members([member id], [last name], [first name], [age], [rank], [rank value], [sensei], [dojo])
    VALUES(@member_id, @last_name, @first_name, @age, @rank, @rank_value, @sensei, @dojo)";

            try
            {
                using (SqlConnection c = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand(query, c))
                {
                    cmd.Parameters.AddWithValue("@member_id", int.Parse(tb_MemberID.Text.Trim()));
                    cmd.Parameters.AddWithValue("@last_name", tb_LastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@first_name", tb_FirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@age", int.Parse(tb_Age.Text.Trim()));
                    cmd.Parameters.AddWithValue("@rank", cb_Rank.Text.Trim());
                    cmd.Parameters.AddWithValue("@rank_value", int.Parse(cb_RankValue.Text.Trim()));
                    cmd.Parameters.AddWithValue("@sensei", cb_Sensei.Text.Trim());
                    cmd.Parameters.AddWithValue("@dojo", tb_Dojo.Text.Trim());

                    c.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show($"Inserted: {rows} row(s).");
                }

                DisplayData();
                ClearData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting record: " + ex.Message);
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tb_MemberID.Text, out int memberId))
            {
                MessageBox.Show("Please enter a valid Member ID.");
                return;
            }

            string query = @"
    UPDATE Members SET
      [last name] = @last_name,
      [first name] = @first_name,
      [age] = @age,
      [rank] = @rank,
      [rank value] = @rank_value,
      [sensei] = @sensei,
      [dojo] = @dojo
    WHERE [member id] = @member_id";

            try
            {
                using (SqlConnection c = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand(query, c))
                {
                    cmd.Parameters.AddWithValue("@member_id", memberId);
                    cmd.Parameters.AddWithValue("@last_name", tb_LastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@first_name", tb_FirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@age", int.Parse(tb_Age.Text.Trim()));
                    cmd.Parameters.AddWithValue("@rank", cb_Rank.Text.Trim());
                    cmd.Parameters.AddWithValue("@rank_value", int.Parse(cb_RankValue.Text.Trim()));
                    cmd.Parameters.AddWithValue("@sensei", cb_Sensei.Text.Trim());
                    cmd.Parameters.AddWithValue("@dojo", tb_Dojo.Text.Trim());

                    c.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show($"Updated: {rows} row(s).");
                }

                DisplayData();
                ClearData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message);
            }
        }


        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tb_MemberID.Text, out int memberId))
            {
                MessageBox.Show("Please enter a valid Member ID.");
                return;
            }

            string query = "DELETE FROM Members WHERE [member id] = @member_id";

            try
            {
                using (SqlConnection c = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand(query, c))
                {
                    cmd.Parameters.AddWithValue("@member_id", memberId);
                    c.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Record Deleted Successfully!" : "No record found with this ID.");
                }

                DisplayData();
                ClearData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message);
            }
        }

    }
}
