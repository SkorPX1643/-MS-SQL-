using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3
{
    public partial class Edit_Database : Form
    {
        private Form2 _form2;
        public Edit_Database(Form2 form2)
        {
            InitializeComponent();
            _form2 = form2;
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            _form2.Show();
            this.Close();
        }

        private void btn_Add_User_Click(object sender, EventArgs e)
        {
            Form form4 = new Form4(this);
            form4.Show();
            this.Hide();
        }

        private void btn_Edit_Users_Click(object sender, EventArgs e)
        {
            Form form7 = new Form7(this);
            form7.Show();
            this.Hide();
        }
    }
}
