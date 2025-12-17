using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace juegoNacional
{
    public partial class Contenedor : Form
    {
        
        public Contenedor()
        {
            InitializeComponent();
        }

        public void form1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        public void spinettaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSpinetta spinetta = new FormSpinetta();
            spinetta.Show();
            this.Hide();
        }

        private void charlyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCharly charly = new FormCharly();
            charly.Show();
            this.Hide();
        }

        private void ceratiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCerati cerati = new FormCerati();
            cerati.Show();
            this.Hide();
        }

        private void indioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormIndio indio = new FormIndio();
            indio.Show();
            this.Hide();
        }

        private void peleaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Pelea pelea = new Pelea();
            pelea.MdiParent = this;
            pelea.Show();

        }

        private void jugarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            Form f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form Finstruc = new Instrucciones();
            Finstruc.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form FLogin = new LogIn();
            FLogin.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            //minimizar
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            //cerrar
            Application.Exit();
        }

        private void Contenedor_MouseDown(object sender, MouseEventArgs e)
        {
        
        }
    }
}
