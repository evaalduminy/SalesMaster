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

namespace Final_progect_KH.Users
{
    public partial class newuser : Form
    {
        public newuser()
        {
            InitializeComponent();
        }

        public string Username { get; private set; }
        public string Password { get; private set; }
        public Image UserImage { get; private set; }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            User newUser = new User();
            newUser.Username = textuser.Text;
            newUser.Password = textpass.Text;
            newUser.UserImage = pictureBox1.Image;

            DataStorage.Users.Add(newUser);
            MessageBox.Show("تم حفظ المستخدم بنجاح");

        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {

            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;";
            if (open.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = new Bitmap(open.FileName);
            }

        }
    }
}
