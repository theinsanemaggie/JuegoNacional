using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace juegoNacional
{
    public partial class LogIn : Form
    {
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);
        public LogIn()
        {
            InitializeComponent();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void txtuser_Enter(object sender, EventArgs e)
        {
            if (txtuser.Text == "Usuario")
            {
                txtuser.Text = "";
                txtuser.ForeColor = Color.Black;
            }

        }

        private void txtuser_Leave(object sender, EventArgs e)
        {
            if (txtuser.Text == "")
            {
                txtuser.Text = "Usuario";
                txtuser.ForeColor = Color.Black;
            }

        }

        private void txtpass_Enter(object sender, EventArgs e)
        {
            if (txtpass.Text == "Contraseña")
            {
                txtpass.Text = "";
                txtpass.ForeColor = Color.Black;
                txtpass.UseSystemPasswordChar = true;
            }

        }

        private void txtuser_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpass_Leave(object sender, EventArgs e)
        {
            if (txtpass.Text == "")
            {
                txtpass.Text = "Contraseña";
                txtpass.ForeColor = Color.Black;
                txtpass.UseSystemPasswordChar = false;
            }

        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LogIn_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void pictureBox15_BackColorChanged(object sender, EventArgs e)
        {

        }

        private void butacceder_Click(object sender, EventArgs e)
        {
            int flag; //bandera
            flag = 0;

            string Login, Password; //variables de texto 
            Login = txtuser.Text.Trim(); //quita espacios 
            Password = txtpass.Text.TrimEnd(); //quita espacios  

            Form Fconte = new Contenedor();

            if (Login == "Magalí" && Password == "Amato")
            {
                MessageBox.Show("Bienvenido al sistema");

                Fconte.Show();
                this.Hide();
            }
            else
            { flag++; }

            if (Login == "Mayra" && Password == "Machuca")
            {
                MessageBox.Show("Bienvenido al sistema");

                Fconte.Show();
                this.Hide();
            }
            else
            { flag++; }

            if (Login == "Thiago" && Password == "Dominguez")
            {
                MessageBox.Show("Bienvenido al sistema");

                Fconte.Show();
                this.Hide();
            }
            else
            { flag++; }

            if (Login == "Rodrigo" && Password == "Blanco")
            {
                MessageBox.Show("Bienvenido al sistema");

                Fconte.Show();
                this.Hide();
            }
            else
            { flag++; }

            if (Login == "Graciela" && Password == "Rodriguez")
            {
                MessageBox.Show("Bienvenido al sistema");

                Fconte.Show();
                this.Hide();
            }
            else
            { flag++; }

            if (flag == 5)
            { MessageBox.Show("Usuario o contraseña incorrectos, intente nuevamente"); }
        }
    }
}
