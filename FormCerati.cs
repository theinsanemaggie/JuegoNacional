using System.Runtime.InteropServices;

namespace juegoNacional
{
    public partial class FormCerati : Form
    {
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        Cerati cerati = new Cerati();
        Random random = new Random();
        public FormCerati()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void FormCerati_Load(object sender, EventArgs e)
        {

            cerati.Edad = "55";
            label9.Text = cerati.Edad;

            label10.Text = "Cenizas de rosas";

            cerati.Actitud = "Bastante vago";
            label12.Text = cerati.Actitud;



            System.Media.SoundPlayer simpleSound = new System.Media.SoundPlayer(Properties.Resources.ResourceManager.GetStream("Cerati"));
            simpleSound.Play();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            cerati.Hablar();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            cerati.tocarGuitarra();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cerati.Cantar();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {

            Form Fpelear = new Pelea();
            Fpelear.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            cerati.Defensa();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button7_Click(object sender, EventArgs e)
        {


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox17_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
