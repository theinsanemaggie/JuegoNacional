using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace juegoNacional
{
  
    public class Spinetta:ClaseHija2
    {
        public override void Defensa()
        {
            MessageBox.Show("¡Spinetta usa el aillo del capitán Beto para defenderse! No recibe daño este turno");
        }
        public override void Hablar()
        {
            Random random = new Random();

            string[] frases = new string[] {
            "esta gente es una Biblia (flaco)",
            "ni en pedo (flaco)",
            "no nos acostumbremos (flaco)",
            "yeah! (flaco)",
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
            System.Media.SoundPlayer simpleSound = new System.Media.SoundPlayer(Properties.Resources.ResourceManager.GetStream("Solo_Post_Crucifixion"));
            simpleSound.Play();
            MessageBox.Show("¡Abrázame, madre del dolor! Spinetta está haciendo un solo");
            simpleSound.Stop();
        }
        public override void Cantar()
        {
            

            Random random = new Random();

            string[] canciones = new string[] {
            "Bajan",
            "Muchacha ojos de papel",
            "Post crucifixion",
            "Seguir viviendo sin tu amor",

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
