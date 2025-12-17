using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using juegoNacional.Properties;
using System.Windows.Forms;
using System.Reflection.Emit;
using System.Xml.Linq;
using System.Runtime.InteropServices;

namespace juegoNacional
{
    public partial class Pelea : Form
    {
        //VARIABLES A USAR
        int tiempo = 120;
        int vidajugador1 = 200;
        int vidajugador2 = 200;
        int energiajugador1 = 20;
        int puntosjugador1 = 0;
        int puntosjugador2 = 0;
        int turnopersonaje = 0;
        public int patronataque;
        public int jugador;
        public int jugador2;
        public int empanadas = 2;
        public int mate = 2;
        string ataque;

        //PARA LOS NOMBRES DE LOS LABEL
        string CHARLY = "CHARLY"; //A CHARLY EN EL RANDOM LO VAMOS A REPRESENTAR CON EL NUMERO 3
        string CERATI = "CERATI"; // 0
        string INDIO = "INDIO"; // 1
        string FLACO = "SPINETTA"; // 2

        //INSTANCIAMOS CLASES
        Random random = new Random();
        Cerati cerati = new Cerati();
        Indio indio = new Indio();
        Spinetta spinetta = new Spinetta();
        Charly charly = new Charly();

        public Pelea()
        {
            InitializeComponent();
        }

        //COSAS DEL DISEÑADOR VACÍAS AGREGADAS POR ERROR
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox11_BackColorChanged(object sender, EventArgs e)
        {


        }
        //TERMINAN ACÁ

        //BOTONES DE MINIMIZAR Y CERRAR
        private void pictureBox17_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        //ACTIVA Y DESACTIVA BOTONES SEGUN QUE JUGADR ES
        public void ElegirJugador(int turnopersonaje)
        {
          
            jugador = random.Next(2);//Elige al azar qué jugador comienza el juego
            if (jugador == 0)
            {
                turnopersonaje = 1;
            }
            else if (jugador == 1)
            {
                turnopersonaje = 2;
            }
        }

        //ELEGIR QUIEN EMPIEZA LA PELEA
        private void empezarPelea()
        {
            elegirEnemigo();
            ElegirJugador(turnopersonaje);//Envía como parámetro el número de jugador 
            timer1.Start();
            label6.Text = tiempo.ToString();

            //Se inicia el tiempo de juego y se muestra el label de tiempo
            button9.Enabled = false;

            if (turnopersonaje==1)
            {
                // Habilta los botones solo si el turno es del jugador 1
                button1.Enabled = true;
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                button5.Enabled = true;
            }
            else
            {
                ataqueJ2();
            }
        }

        //ELEGIR ENEMIGO
        private void elegirEnemigo()
        {
            jugador2 = random.Next(4);
            
            if (jugador2 == 0)
            {
                pictureBox2.BackgroundImage = Resources.cerati1;
                pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
                label5.Text = CERATI; // Asignar el valor de CERATI al texto del label
                pictureBox2.Visible = true;
            }
            if (jugador2 == 1)
            {
                pictureBox2.BackgroundImage = Resources.indio1;
                pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
                label5.Text = INDIO;
                pictureBox2.Visible = true;

            }
            if (jugador2 == 2)
            {
                pictureBox2.BackgroundImage = Resources.flaco;
                pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
                label5.Text = FLACO;
                pictureBox2.Visible = true;

            }
            if (jugador2 == 3)
            {
                pictureBox2.BackgroundImage = Resources.charly1;
                pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
                label5.Text = CHARLY;
                pictureBox2.Visible = true;

            }
        }

        //COMBO BOX, IMÁGENES Y LABEL DE NOMBRE PSJE
        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                pictureBox11.BackgroundImage = Resources.cerati1;
                pictureBox11.BackgroundImageLayout = ImageLayout.Stretch;
                label1.Text = CERATI; // Asignar el valor de CERATI al texto del label
                pictureBox11.Visible = true;
            }
            if (comboBox1.SelectedIndex == 1)
            {
                pictureBox11.BackgroundImage = Resources.indio1;
                pictureBox11.BackgroundImageLayout = ImageLayout.Stretch;
                label1.Text = INDIO;
                pictureBox11.Visible = true;

            }
            if (comboBox1.SelectedIndex == 2)
            {
                pictureBox11.BackgroundImage = Resources.flaco;
                pictureBox11.BackgroundImageLayout = ImageLayout.Stretch;
                label1.Text = FLACO;
                pictureBox11.Visible = true;

            }
            if (comboBox1.SelectedIndex == 3)
            {
                pictureBox11.BackgroundImage = Resources.charly1;
                pictureBox11.BackgroundImageLayout = ImageLayout.Stretch;
                label1.Text = CHARLY;
                pictureBox11.Visible = true;

            }
        }

        //***************************ATAQUES**********************************************************************

        //NUESTRO JUGADOR, EL 1
        //ATAQUE ESPECIAL************************************
        public void AtaqueEspecialJugador1(string ataque)
        {
            turnopersonaje = 1; //1 sería verdadero
            //ESPECIAL cerati---------------------------------------------------
            if (ataque == "Especial" && comboBox1.SelectedIndex == 0)
            {
                pictureBox6.Visible = true;
                pictureBox6.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 60);
                vidajugador2 = vidajugador2 - daño;
                energiajugador1 = energiajugador1 - 10;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                cerati.tocarGuitarra();
                pictureBox6.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Falló el ataque, el enemigo no recibe daño");

                }
                if (daño == 30)
                {
                    MessageBox.Show("A Cerati se le rompió una cuerda y es muy vago como para cambiarla, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 30;
                    vidajugador2 = vidajugador2 - 30;
                    energiajugador1 = energiajugador1 - 5;
                    puntosjugador1 = puntosjugador1 + 30;
                }
                if (daño == 60)
                {
                    puntosjugador2 = puntosjugador2 - 60;
                    vidajugador2 = vidajugador2 - 60;
                    energiajugador1 = energiajugador1 - 10;
                    puntosjugador1 = puntosjugador1 + 60;
                }

            }

            //ESPECIAL indio---------------------------------------------------
            if (ataque == "Especial" && comboBox1.SelectedIndex == 1)
            {
                pictureBox6.Visible = true;
                pictureBox6.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 60);
                vidajugador2 = vidajugador2 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                indio.hacerPogo();
                pictureBox6.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Falló el ataque, el enemigo no recibe daño");

                }
                if (daño == 30)
                {
                    MessageBox.Show("Al Indio lo pisaron fuerte, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 30;
                    vidajugador2 = vidajugador2 - 30;
                    energiajugador1 = energiajugador1 - 5;
                    puntosjugador1 = puntosjugador1 + 30;
                }
                if (daño == 60)
                {
                    puntosjugador2 = puntosjugador2 - 60;
                    vidajugador2 = vidajugador2 - 60;
                    energiajugador1 = energiajugador1 - 10;
                    puntosjugador1 = puntosjugador1 + 60;

                }

            }

            //ESPECIAL spinetta---------------------------------------------------
            if (ataque == "Especial" && comboBox1.SelectedIndex == 2)
            {
                pictureBox6.Visible = true;
                pictureBox6.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 60);
                vidajugador2 = vidajugador2 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                spinetta.tocarGuitarra();
                pictureBox6.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Falló el ataque, el enemigo no recibe daño");

                }
                if (daño == 30)
                {
                    MessageBox.Show("A Spinetta se le rompió una cuerda y se pone a crepitar la hojarasca en vez de cambirla, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 30;
                    vidajugador2 = vidajugador2 - 30;
                    energiajugador1 = energiajugador1 - 5;
                    puntosjugador1 = puntosjugador1 + 30;
                }
                if (daño == 60)
                {
                    puntosjugador2 = puntosjugador2 - 60;
                    vidajugador2 = vidajugador2 - 60;
                    energiajugador1 = energiajugador1 - 10;
                    pictureBox2.BackColor = Color.Red;
                    puntosjugador1 = puntosjugador1 + 60;


                }

            }

            //ESPECIAL charly------------------------------------------------------
            if (ataque == "Especial" && comboBox1.SelectedIndex == 3)
            {
                pictureBox6.Visible = true;
                pictureBox6.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 60);
                vidajugador2 = vidajugador2 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                charly.tocarPiano();

                if (daño == 0)
                {
                    MessageBox.Show("Falló el ataque, el enemigo no recibe daño");

                }
                if (daño == 30)
                {
                    MessageBox.Show("A Charly se le ocurrió romper el piano a la mitad de la canción, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 30;
                    vidajugador2 = vidajugador2 - 30;
                    energiajugador1 = energiajugador1 - 5;
                    puntosjugador1 = puntosjugador1 + 30;
                }
                if (daño == 60)
                {
                    puntosjugador2 = puntosjugador2 - 60;
                    vidajugador2 = vidajugador2 - 60;
                    energiajugador1 = energiajugador1 - 10;
                    pictureBox2.BackColor = Color.Red;
                    puntosjugador1 = puntosjugador1 + 60;


                }

            }

        }

        //ATAQUE CANTAR *************************************
        public void AtaqueCantarJugador1(string ataque)
        {
            turnopersonaje = 1; //1 sería verdadero
            //CANTAR cerati-------------------------------------------------------------
            if (ataque == "Cantar" && comboBox1.SelectedIndex == 0)
            {
                pictureBox6.Visible = true;
                pictureBox6.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 40);
                vidajugador2 = vidajugador2 - daño;
                energiajugador1 = energiajugador1 - 2;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                cerati.Cantar();
                pictureBox6.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Al enemigo le conmovió la melodía, pero se resiste a llorar y no recibe daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("A Cerati se le secó la garganta, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 20;
                    vidajugador2 = vidajugador2 - 20;
                    energiajugador1 = energiajugador1 - 2;
                    puntosjugador1 = puntosjugador1 + 20;
                }
                if (daño == 40)
                {
                    puntosjugador2 = puntosjugador2 - 40;
                    vidajugador2 = vidajugador2 - 40;
                    energiajugador1 = energiajugador1 - 5;
                    pictureBox2.BackColor = Color.Red;
                    puntosjugador1 = puntosjugador1 + 40;

                }

            }

            //CANTAR indio------------------------------------------------------------
            if (ataque == "Cantar" && comboBox1.SelectedIndex == 1)
            {
                pictureBox6.Visible = true;
                pictureBox6.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 40);
                vidajugador2 = vidajugador2 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                indio.Cantar();
                pictureBox6.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Al enemigo le conmovió la melodía, pero se resiste a llorar y no recibe daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("Al Indio se le secó la garganta, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 20;
                    vidajugador2 = vidajugador2 - 20;
                    energiajugador1 = energiajugador1 - 2;
                    puntosjugador1 = puntosjugador1 + 20;
                }
                if (daño == 40)
                {
                    puntosjugador2 = puntosjugador2 - 40;
                    vidajugador2 = vidajugador2 - 40;
                    energiajugador1 = energiajugador1 - 5;
                    pictureBox2.BackColor = Color.Red;
                    puntosjugador1 = puntosjugador1 + 40;


                }
            }

            // CANTAR spinetta-----------------------------------------------------
            if (ataque == "Cantar" && comboBox1.SelectedIndex == 2)
            {
                pictureBox6.Visible = true;
                pictureBox6.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 40);
                vidajugador2 = vidajugador2 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                spinetta.Cantar();
                pictureBox6.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Al enemigo le conmovió la melodía, pero se resiste a llorar y no recibe daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("Al Flaco se le secó la garganta, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 20;
                    vidajugador2 = vidajugador2 - 20;
                    energiajugador1 = energiajugador1 - 2;
                    puntosjugador1 = puntosjugador1 + 20;
                }
                if (daño == 40)
                {
                    puntosjugador2 = puntosjugador2 - 40;
                    vidajugador2 = vidajugador2 - 40;
                    energiajugador1 = energiajugador1 - 5;
                    pictureBox2.BackColor = Color.Red;
                    puntosjugador1 = puntosjugador1 + 40;


                }

            }

            // CANTAR CHARLY----------------------------------------------------------
            if (ataque == "Cantar" && comboBox1.SelectedIndex == 3)
            {
                pictureBox6.Visible = true;
                pictureBox6.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 40);
                vidajugador2 = vidajugador2 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                charly.Cantar();

                if (daño == 0)
                {
                    MessageBox.Show("Al enemigo le conmovió la melodía, pero se resiste a llorar y no recibe daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("Al Flaco se le secó la garganta, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 20;
                    vidajugador2 = vidajugador2 - 20;
                    energiajugador1 = energiajugador1 - 2;
                    puntosjugador1 = puntosjugador1 + 20;
                    puntosjugador1 = puntosjugador1 + 20;
                }
                if (daño == 40)
                {
                    puntosjugador2 = puntosjugador2 - 10;
                    vidajugador2 = vidajugador2 - 40;
                    energiajugador1 = energiajugador1 - 5;
                    pictureBox2.BackColor = Color.Red;
                    puntosjugador1 = puntosjugador1 + 40;

                }

            }

        }

        //ATAQUE HABLAR**************************************
        public void AtaqueHablarJugador1(string ataque)
        {
            turnopersonaje = 1; //1 sería verdadero
            //HABLAR cerati--------------------------------------------------
            if (ataque == "Hablar" && comboBox1.SelectedIndex == 0)
            {
                pictureBox4.Visible = true;
                pictureBox4.BackgroundImage = Resources.blabla;

                int daño = random.Next(0, 20);
                vidajugador2 = vidajugador2 - daño;
                energiajugador1 = energiajugador1 - 2;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                cerati.Hablar();
                pictureBox4.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Al enemigo le conmovieron esas palabras, pero se resiste a llorar y no recibe daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("Cerati se mordió la lengua, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 10;
                    vidajugador2 = vidajugador2 - 10;
                    energiajugador1 = energiajugador1 - 1;
                    puntosjugador1 = puntosjugador1 + 10;
                    puntosjugador1 = puntosjugador1 + 10;
                }
                if (daño == 20)
                {

                    puntosjugador2 = puntosjugador2 - 20;
                    vidajugador2 = vidajugador2 - 20;
                    energiajugador1 = energiajugador1 - 2;
                    pictureBox2.BackColor = Color.Red;
                    puntosjugador1 = puntosjugador1 + 20;


                }
            }

            //HABLAR indio-------------------------------------------------
            if (ataque == "Hablar" && comboBox1.SelectedIndex == 1)
            {
                pictureBox4.Visible = true;
                pictureBox4.BackgroundImage = Resources.blabla;

                int daño = random.Next(0, 20);
                vidajugador2 = vidajugador2 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                indio.Hablar();
                pictureBox4.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Al enemigo le conmovieron esas palabras, pero se resiste a llorar y no recibe daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("El Indio se mordió la lengua, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 10;
                    vidajugador2 = vidajugador2 - 10;
                    energiajugador1 = energiajugador1 - 1;
                    puntosjugador1 = puntosjugador1 + 10;
                    puntosjugador1 = puntosjugador1 + 10;
                }
                if (daño == 20)
                {
                    puntosjugador2 = puntosjugador2 - 10;
                    vidajugador2 = vidajugador2 - 20;
                    energiajugador1 = energiajugador1 - 2;
                    pictureBox2.BackColor = Color.Red;
                    puntosjugador1 = puntosjugador1 + 20;

                }

            }

            //HABLAR spinetta-------------------------------------------------------------------
            if (ataque == "Hablar" && comboBox1.SelectedIndex == 2)
            {
                pictureBox4.Visible = true;
                pictureBox4.BackgroundImage = Resources.blabla;

                int daño = random.Next(0, 20);
                vidajugador2 = vidajugador2 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                spinetta.Hablar();
                pictureBox4.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Al enemigo le conmovieron esas palabras, pero se resiste a llorar y no recibe daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("Spinetta se mordió la lengua, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 10;
                    vidajugador2 = vidajugador2 - 10;
                    energiajugador1 = energiajugador1 - 1;
                    puntosjugador1 = puntosjugador1 + 10;
                    puntosjugador1 = puntosjugador1 + 10;
                }
                if (daño == 20)
                {
                    puntosjugador2 = puntosjugador2 - 10;
                    vidajugador2 = vidajugador2 - 20;
                    energiajugador1 = energiajugador1 - 2;
                    pictureBox2.BackColor = Color.Red;
                    puntosjugador1 = puntosjugador1 + 10;

                }

            }

            //charly------------------------------------------------------
            if (ataque == "Hablar" && comboBox1.SelectedIndex == 3)
            {
                pictureBox4.Visible = true;
                pictureBox4.BackgroundImage = Resources.blabla;

                int daño = random.Next(0, 20);
                vidajugador2 = vidajugador2 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                charly.Hablar();

                if (daño == 0)
                {
                    MessageBox.Show("Al enemigo le conmovieron esas palabras, pero se resiste a llorar y no recibe daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("Charly se mordió la lengua, el ataque vale por la mitad");
                    puntosjugador2 = puntosjugador2 - 10;
                    vidajugador2 = vidajugador2 - 10;
                    energiajugador1 = energiajugador1 - 1;
                    puntosjugador1 = puntosjugador1 + 10;
                    puntosjugador1 = puntosjugador1 + 10;
                }
                if (daño == 20)
                {
                    puntosjugador2 = puntosjugador2 - 10;
                    vidajugador2 = vidajugador2 - 20;
                    energiajugador1 = energiajugador1 - 2;
                    pictureBox2.BackColor = Color.Red;
                    puntosjugador1 = puntosjugador1 + 20;

                }

            }

        }
        //TERMINAN LOS ATAQUES DEL JUGADOR 1

        //ATAQUEs JUGADOR 2
        //ATAQUE HABLAR**************************************
        private void ataqueHablarJ2()
        {
            //HABLAR cerati--------------------------------------------------
            if (ataque == "Hablar" && jugador2 == 0)
            {
                pictureBox5.Visible = true;
                pictureBox5.BackgroundImage = Resources.blabla;

                int daño = random.Next(0, 20);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                cerati.Hablar();
                pictureBox5.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Te conmovieron esas palabras, pero resististe y no recibiste daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("Cerati se mordió la lengua, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 10;
                    vidajugador1 = vidajugador1 - 10;

                    puntosjugador2 = puntosjugador2 + 10;
                    puntosjugador2 = puntosjugador2 + 10;
                }
                if (daño == 20)
                {

                    puntosjugador1 = puntosjugador1 - 20;
                    vidajugador1 = vidajugador1 - 20;

                    puntosjugador2 = puntosjugador2 + 20;


                }
            }

            //HABLAR indio--------------------------------------------------
            if (ataque == "Hablar" && jugador2 == 1)
            {
                pictureBox5.Visible = true;
                pictureBox5.BackgroundImage = Resources.blabla;

                int daño = random.Next(0, 20);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                indio.Hablar();
                pictureBox5.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Te conmovieron esas palabras, pero resististe y no recibiste daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("El Indio se mordió la lengua, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 10;
                    vidajugador1 = vidajugador1 - 10;

                    puntosjugador2 = puntosjugador2 + 10;
                    puntosjugador2 = puntosjugador2 + 10;
                }
                if (daño == 20)
                {

                    puntosjugador1 = puntosjugador1 - 20;
                    vidajugador1 = vidajugador1 - 20;

                    puntosjugador2 = puntosjugador2 + 20;


                }
            }
            //HABLAR flaco--------------------------------------------------
            if (ataque == "Hablar" && jugador2 == 2)
            {
                pictureBox5.Visible = true;
                pictureBox5.BackgroundImage = Resources.blabla;

                int daño = random.Next(0, 20);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                spinetta.Hablar();
                pictureBox5.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Te conmovieron esas palabras, pero resististe y no recibiste daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("El Flaco se mordió la lengua, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 10;
                    vidajugador1 = vidajugador1 - 10;

                    puntosjugador2 = puntosjugador2 + 10;
                    puntosjugador2 = puntosjugador2 + 10;
                }
                if (daño == 20)
                {

                    puntosjugador1 = puntosjugador1 - 20;
                    vidajugador1 = vidajugador1 - 20;

                    puntosjugador2 = puntosjugador2 + 20;


                }
            }
            //HABLAR charly--------------------------------------------------
            if (ataque == "Hablar" && jugador2 == 3)
            {
                pictureBox5.Visible = true;
                pictureBox5.BackgroundImage = Resources.blabla;

                int daño = random.Next(0, 20);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                charly.Hablar();
                pictureBox5.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Te conmovieron esas palabras, pero resististe y no recibiste daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("Charly se mordió la lengua, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 10;
                    vidajugador1 = vidajugador1 - 10;

                    puntosjugador2 = puntosjugador2 + 10;
                    puntosjugador2 = puntosjugador2 + 10;
                }
                if (daño == 20)
                {

                    puntosjugador1 = puntosjugador1 - 20;
                    vidajugador1 = vidajugador1 - 20;

                    puntosjugador2 = puntosjugador2 + 20;


                }
            }
        }

        //ATAQUE CANTAR *************************************
        private void ataqueCantarJ2()
        {
            //CANTAR cerati-------------------------------------------------------------
            if (ataque == "Cantar" && jugador2 == 0)
            {
                pictureBox7.Visible = true;
                pictureBox7.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 40);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                cerati.Cantar();
                pictureBox7.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Te conmovió esa melodía, pero resististe a llorar y no recibiste daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("A Cerati se le secó la garganta, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 20;
                    vidajugador1 = vidajugador1 - 20;

                    puntosjugador2 = puntosjugador2 + 20;
                }
                if (daño == 40)
                {
                    puntosjugador1 = puntosjugador1 - 40;
                    vidajugador1 = vidajugador1 - 40;

                    puntosjugador2 = puntosjugador2 + 40;

                }

            }
            //CANTAR indio-------------------------------------------------------------
            if (ataque == "Cantar" && jugador2 == 1)
            {
                pictureBox7.Visible = true;
                pictureBox7.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 40);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                indio.Cantar();
                pictureBox7.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Te conmovió esa melodía, pero resististe a llorar y no recibiste daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("Al Indio se le secó la garganta, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 20;
                    vidajugador1 = vidajugador1 - 20;

                    puntosjugador2 = puntosjugador2 + 20;
                }
                if (daño == 40)
                {
                    puntosjugador1 = puntosjugador1 - 40;
                    vidajugador1 = vidajugador1 - 40;

                    puntosjugador2 = puntosjugador2 + 40;

                }

            }
            //CANTAR flaco-------------------------------------------------------------
            if (ataque == "Cantar" && jugador2 == 2)
            {
                pictureBox7.Visible = true;
                pictureBox7.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 40);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                spinetta.Cantar();
                pictureBox7.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Te conmovió esa melodía, pero resististe a llorar y no recibiste daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("Al Indio se le secó la garganta, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 20;
                    vidajugador1 = vidajugador1 - 20;

                    puntosjugador2 = puntosjugador2 + 20;
                }
                if (daño == 40)
                {
                    puntosjugador1 = puntosjugador1 - 40;
                    vidajugador1 = vidajugador1 - 40;

                    puntosjugador2 = puntosjugador2 + 40;

                }

            }
            //CANTAR charly-------------------------------------------------------------
            if (ataque == "Cantar" && jugador2 == 3)
            {
                pictureBox7.Visible = true;
                pictureBox7.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 40);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                charly.Cantar();
                pictureBox7.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Te conmovió esa melodía, pero resististe a llorar y no recibiste daño");

                }
                if (daño == 20)
                {
                    MessageBox.Show("A Charly se le secó la garganta, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 20;
                    vidajugador1 = vidajugador1 - 20;

                    puntosjugador2 = puntosjugador2 + 20;
                }
                if (daño == 40)
                {
                    puntosjugador1 = puntosjugador1 - 40;
                    vidajugador1 = vidajugador1 - 40;

                    puntosjugador2 = puntosjugador2 + 40;

                }

            }
        }

        //ATAQUE ESPECIAL ***********************************
        private void ataqueEspecialJ2()
        {
            //ESPECIAL cerati---------------------------------------------------
            if (ataque == "Especial" && jugador2 == 0)
            {
                pictureBox7.Visible = true;
                pictureBox7.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 60);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                cerati.tocarGuitarra();
                pictureBox7.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Falló el ataque, el enemigo no recibe daño");

                }
                if (daño == 30)
                {
                    MessageBox.Show("A Cerati se le rompió una cuerda y es muy vago como para cambiarla, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 30;
                    vidajugador1 = vidajugador1 - 30;

                    puntosjugador2 = puntosjugador2 + 30;
                }
                if (daño == 60)
                {
                    puntosjugador1 = puntosjugador1 - 60;
                    vidajugador1 = vidajugador1 - 60;

                    puntosjugador2 = puntosjugador2 + 60;
                }

            }

            //ESPECIAL INDIO---------------------------------------------------
            if (ataque == "Especial" && jugador2 == 1)
            {
                pictureBox7.Visible = true;
                pictureBox7.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 60);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                indio.hacerPogo();
                pictureBox7.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Falló el ataque, el enemigo no recibe daño");

                }
                if (daño == 30)
                {
                    MessageBox.Show("Al Indio lo pisaron fuerte, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 30;
                    vidajugador1 = vidajugador1 - 30;

                    puntosjugador2 = puntosjugador2 + 30;
                }
                if (daño == 60)
                {
                    puntosjugador1 = puntosjugador1 - 60;
                    vidajugador1 = vidajugador1 - 60;

                    puntosjugador2 = puntosjugador2 + 60;
                }

            }
            //ESPECIAL flaco---------------------------------------------------
            if (ataque == "Especial" && jugador2 == 2)
            {
                pictureBox7.Visible = true;
                pictureBox7.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 60);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                spinetta.tocarGuitarra();
                pictureBox7.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Falló el ataque, el enemigo no recibe daño");

                }
                if (daño == 30)
                {
                    MessageBox.Show("A Spinetta se le rompió una cuerda y se pone a crepitar la hojarasca en vez de cambirla, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 30;
                    vidajugador1 = vidajugador1 - 30;

                    puntosjugador2 = puntosjugador2 + 30;
                }
                if (daño == 60)
                {
                    puntosjugador1 = puntosjugador1 - 60;
                    vidajugador1 = vidajugador1 - 60;

                    puntosjugador2 = puntosjugador2 + 60;
                }

            }

            //ESPECIAL charly---------------------------------------------------
            if (ataque == "Especial" && jugador2 == 3)
            {
                pictureBox7.Visible = true;
                pictureBox7.BackgroundImage = Resources.notas_musicales;

                int daño = random.Next(0, 60);
                vidajugador1 = vidajugador1 - daño;
                ActualizarLabelJ1();
                ActualizarLabelJ2();
                charly.tocarPiano();
                pictureBox7.Visible = false;

                if (daño == 0)
                {
                    MessageBox.Show("Falló el ataque, el enemigo no recibe daño");

                }
                if (daño == 30)
                {
                    MessageBox.Show("A Charly se le ocurrió romper el piano a la mitad de la canción, el ataque vale por la mitad");
                    puntosjugador1 = puntosjugador1 - 30;
                    vidajugador1 = vidajugador1 - 30;

                    puntosjugador2 = puntosjugador2 + 30;
                }
                if (daño == 60)
                {
                    puntosjugador1 = puntosjugador1 - 60;
                    vidajugador1 = vidajugador1 - 60;

                    puntosjugador2 = puntosjugador2 + 60;
                }

            }
        }
        //TERMINAN LOS ATAQUES DEL JUGADOR 2

        //TOMAR MATE Y COMER EMPANADAS **********************

        private void comerEmpanadas()
        {
            int limite = 2;
            if (limite <= 2)
            {
                energiajugador1 = energiajugador1 + 10;
                vidajugador1 = vidajugador1 + 50;
                limite = limite - 1;
                if (limite == 1)
                {
                    label4.Text = "1/2";
                }
                if (limite == 0)
                {
                    label4.Text = "0/2";
                }
                MessageBox.Show("El músico agarra una empanada, carga 10 de energía y recupera 50 de vida");
            }

            if (limite == 0)
            {
                MessageBox.Show("Te ganó la gula y te comiste todas las empanadas, no podés cargar más vida");
            }
            ActualizarLabelJ1();
        }

        public void tomarMate()
        {
            int limite2 = 2;
            if (limite2 <= 2)
            {
                energiajugador1 = energiajugador1 + 5;
                limite2 = limite2 - 1;
                if (limite2 == 1)
                {
                    label3.Text = "1/2";
                }
                if (limite2 == 0)
                {
                    label3.Text = "0/2";
                }
                MessageBox.Show("El músico se toma un matecito amargo antes de seguir y recupera 5 de energía");

            }

            if (limite2 == 0)
            {
                MessageBox.Show("Te bajaste el termo, no podés tomar más mate");
            }
            ActualizarLabelJ1();
        }

        //ATAQUE AUTOMÁTICO DEL J2
        private void ataqueJ2()
        {
            patronataque = random.Next(3);
            if (patronataque == 0)
            {
                //hablar
                ataqueHablarJ2();
            }
            if (patronataque == 1)
            {
                //CANTAR    
                ataqueCantarJ2();
            }
            if (patronataque == 2)
            {
                //ESPECIAL
                ataqueEspecialJ2();
            }
            limpiartaque();
        }

        //BOTÓN HABLAR
        private void button1_Click_1(object sender, EventArgs e)
        {
            ataque = "Hablar";
            AtaqueHablarJugador1(ataque);
            pictureBox2.BackColor = Color.Red;
            limpiartaque();
        }

        //LOAD
        private void Pelea_Load(object sender, EventArgs e)
        {
            pictureBox4.Visible = false;
            pictureBox6.Visible = false;
            pictureBox7.Visible = false;
            pictureBox5.Visible = false;
            label9.Text = vidajugador1.ToString();
            label10.Text = energiajugador1.ToString();
            label11.Text = vidajugador2.ToString();

            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;

            ActualizarLabelJ1();
            ActualizarLabelJ2();
        }

        //ACTUALIZAR LABEL
        private void ActualizarLabelJ1()
        {
            pictureBox11.BackColor = Color.Transparent;
            label9.Text = vidajugador1.ToString();
            label10.Text = energiajugador1.ToString();
        }

        private void ActualizarLabelJ2()
        {
            pictureBox2.BackColor = Color.Transparent;
            label11.Text = vidajugador2.ToString();
        }

        //BOTON CANTAR
        private void button2_Click(object sender, EventArgs e)
        {
            ataque = "Cantar";
            AtaqueCantarJugador1(ataque);
    
            limpiartaque();
        }

        //BOTON ATQUE ESPECIAL
        private void button3_Click(object sender, EventArgs e)
        {
            ataque = "Especial";
            AtaqueEspecialJugador1(ataque);
            limpiartaque();
        }

        //COSAS DEL DISEÑADOR VACÍAS AGREGADAS POR ERROR
        private void Pelea_Paint(object sender, PaintEventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {
        }
        //TERMINAN ACA

        //TOMAR MATE
        private void button4_Click(object sender, EventArgs e)
        {
            pictureBox3.BackgroundImage = Resources.mate;
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Visible = true;
            tomarMate();
            pictureBox3.Visible = false;
        }
        //COMER EMPANADAS
        private void button5_Click(object sender, EventArgs e)
        {
            pictureBox3.BackgroundImage = Resources.empanadita;
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Visible = true;
            comerEmpanadas();
            pictureBox3.Visible = false;
        }

        //TIMER
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (tiempo == 0)
            {
                timer1.Stop();
                if (puntosjugador1 < puntosjugador2)
                {
                    MessageBox.Show("¡Uh,mal ahí! El enemigo gana con " + puntosjugador2 + " punto y tu músico pierde con " + puntosjugador1 + " puntos");
                }
                else
                {
                    MessageBox.Show("¡Felicidades! Ganaste con " + puntosjugador1 + " puntos y tu enemigo perdió con " + puntosjugador2 + " puntos");
                }
                puntosjugador1 = 0;
                puntosjugador2 = 0;
            }
            else
            {
                tiempo = tiempo - 1;
                label6.Text = tiempo.ToString();
            }
        }

        //Limpiar ataque
        public void limpiartaque()
        {

            if (turnopersonaje == 1)
            {
                turnopersonaje = 2;

            }
            else 
            {
                turnopersonaje = 1;

            }

            if (turnopersonaje==1)
            {
                button1.Enabled = true;
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                button5.Enabled = true;

            }
            else
            {
                ataqueJ2(); 
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            empezarPelea();
        }
    }
}
