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
    public partial class Form2 : Form
    {
        private Form1 _form1;
        public Form2(Form1 form1)
        {
            InitializeComponent();
            _form1 = form1;
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            Form form3 = new Edit_Database(this);
            form3.Show();
            this.Hide();
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            _form1.Show();
            this.Close();
        }

        private void btn_View_Click(object sender, EventArgs e)
        {
            Form form5_ViewForm = new Form5_ViewForm(this);
            form5_ViewForm.Show();
            this.Hide();
        }
    }
}
