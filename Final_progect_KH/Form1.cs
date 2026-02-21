using Final_progect_KH.clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_progect_KH
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBoxPassword.Text;

            var user = DataStorage.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                mainform main = new mainform();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("بيانات الدخول غير صحيحة");
            }

        }
    }
}
