using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace juegoNacional
{
    public partial class FormCharly : Form
    {
        Charly charly = new Charly();
        Random random = new Random();

        public FormCharly()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            charly.Cantar();
        }

        private void FormCharly_Load(object sender, EventArgs e)
        {

            charly.Edad = "71";
            label9.Text = charly.Edad;

            label10.Text = "Romper pianos";

            charly.Actitud = "Rebelde";
            label12.Text = charly.Actitud;

            System.Media.SoundPlayer simpleSound = new System.Media.SoundPlayer(Properties.Resources.ResourceManager.GetStream("Charly"));
            simpleSound.Play();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            charly.Hablar();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            charly.tocarPiano();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Form f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Form Fpelear = new Pelea();
            Fpelear.Show();
            this.Hide();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            charly.Defensa();
        }
    }
}
