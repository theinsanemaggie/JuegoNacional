using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace juegoNacional
{
    public partial class FormIndio : Form
    {

        Indio indio = new Indio();
        Random random = new Random();
        public FormIndio()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void FormIndio_Load(object sender, EventArgs e)
        {
            indio.Edad = "74";
            label9.Text = indio.Edad;

            label10.Text = "Poguear";

            indio.Actitud = "Poeta";
            label12.Text = indio.Actitud;

            System.Media.SoundPlayer simpleSound = new System.Media.SoundPlayer(Properties.Resources.ResourceManager.GetStream("Indio"));
            simpleSound.Play();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            indio.Hablar();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            indio.Cantar();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void FormIndio_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            indio.hacerPogo();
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
            indio.Defensa();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button6_Click(object sender, EventArgs e)
        {
        }
    }
}
