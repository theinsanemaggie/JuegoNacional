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
    public partial class FormSpinetta : Form
    {
        Spinetta spinetta = new Spinetta();
        Random random = new Random();
        public FormSpinetta()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void FormSpinetta_Load(object sender, EventArgs e)
        {

            spinetta.Edad = "62";
            label9.Text = spinetta.Edad;

            label10.Text = "Anillo de Beto";

            spinetta.Actitud = "Pacifista";
            label12.Text = spinetta.Actitud;

            System.Media.SoundPlayer simpleSound = new System.Media.SoundPlayer(Properties.Resources.ResourceManager.GetStream("Spinetta"));
            simpleSound.Play();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            spinetta.Hablar();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            spinetta.Cantar();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            spinetta.tocarGuitarra();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Form Fpelear = new Pelea();
            Fpelear.Show();
            this.Hide();
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            spinetta.Defensa();
        }
    }
}
