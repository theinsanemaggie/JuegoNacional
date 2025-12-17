using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace juegoNacional
{
    public class Indio:ClaseHija1
    {
        public override void Defensa()
        {
            MessageBox.Show("¡El Indio usa su habilidad para hacer pogo para defenderse! No recibe daño este turno");
        }
        public override void Hablar()
        {

            Random random = new Random();

            string[] frases = new string[] {
            "Textos poéticos (Indio)",
            "trabajar de esa manera (indio)",
            "tengo concepto (indio)",
            "la gente cree (indio)",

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
        public void hacerPogo()
        {
            System.Media.SoundPlayer simpleSound = new System.Media.SoundPlayer(Properties.Resources.ResourceManager.GetStream("El pogo más grande del mundo"));
            simpleSound.Play();
            MessageBox.Show("¡Se viene el pogo más grande del mundo! El Indio está haciendo pogo");
            simpleSound.Stop();
        }

        public override void Cantar()
        {

            Random random = new Random();

            string[] canciones = new string[] {
            "Un ángel para tu soledad",
            "jijiji",
            "Queso Ruso",
            "El pibe de los astilleros",

                            };

            string cancionSeleccionada = canciones[random.Next(0, canciones.Length)];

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
