using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace juegoNacional
{
    public class Cerati:ClaseHija2
    {
        public override void Defensa()
        {
            MessageBox.Show("¡Cerati usa las cenizas de rosas para defenderse! No recibe daño este turno");
        }

        public override void Seleccionar()
        {
            string seleccionar;
            seleccionar = "Cerati";
        }
        public override void Hablar()
        {
            Random random = new Random();

            string[] frases = new string[] {
            "Soy capaz de ver 5 o 6  películas (Cerati)",
            "Me acuesto 5 o 6 de la mañana (Cerati)",
            "Porque sino nos agarrábamos a piñas (Cerati)"

                            };

            string fraseSeleccionada = frases[random.Next(0, frases.Length)];

            if (Array.Exists(frases, frase => frase == fraseSeleccionada))
            {
                try
                {
                    // Carga el recurso de la canción desde los recursos
                    System.Media.SoundPlayer simpleSound = new System.Media.SoundPlayer(Properties.Resources.ResourceManager.GetStream(fraseSeleccionada));
                    simpleSound.Play();
                    MessageBox.Show(fraseSeleccionada);
                    simpleSound.Stop();
                }
                catch (Exception ex)
                {
                    // En caso de error, muestra un mensaje
                    MessageBox.Show("Se le trabó la lengua: " + ex.Message);
                }
            }
        }
        public override void tocarGuitarra()
        {
            base.tocarGuitarra();
        }
        
        public override void Cantar()
        {
            
            
            Random random = new Random();

            string[] canciones = new string[] {
            "De música ligera",
            "En la ciudad de la furia",
            "Tratame suavemente",
            "Un misil en mi placard",

                            };

            string cancionSeleccionada = canciones[random.Next(0,canciones.Length)];
            


            if (Array.Exists(canciones, cancion => cancion == cancionSeleccionada))
            {
                try
                {
                    // Carga el recurso de la canción desde los recursos
                    System.Media.SoundPlayer simpleSound = new System.Media.SoundPlayer(Properties.Resources.ResourceManager.GetStream(cancionSeleccionada));
                    simpleSound.Play();
                   
                    MessageBox.Show("(Cantando) " + cancionSeleccionada);
                  
                    simpleSound.Stop();

                }
                catch (Exception ex)
                {
                    // En caso de error, muestra un mensaje
                    MessageBox.Show("Error al reproducir la canción: " + ex.Message);
                }
            }
        }

    }
}
