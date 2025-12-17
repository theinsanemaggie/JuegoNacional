using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace juegoNacional
{
    public class Charly:ClaseHija3
    {
        public override void Defensa()
        {
            MessageBox.Show("¡Charly usa su habilidad para romper pianos para defenderse! No recibe daño este turno");
        }
        public override void Hablar()
        {

            Random random = new Random();

            string[] frases = new string[] {
            "Vos no sos lindo (Charly)",
            "Ponganse a laburar (Charly)",
            "Mucha envidia (Charly)",
            "Como Mercedes Sosa (charly)",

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
        public override void tocarPiano()
        {
            base.tocarPiano();
        }
        public override void Cantar() 
        {
            Random random = new Random();


            string[] canciones = new string[] {
            "Promesas sobre el bidet",
            "Nos siguen pegando abajo",
            "No voy en tren",
            "Demoliendo Hoteles",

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
