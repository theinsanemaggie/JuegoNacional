using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace juegoNacional
{
    public class Personaje
    {
        private string nombre;
        private string apellido;
        private string edad;
        private string personajeseleccionado;

        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public string Edad { get => edad; set => edad = value; }
        public string Personajeseleccionado { get => personajeseleccionado; set => personajeseleccionado = value; }

        public virtual void Seleccionar()
        {
            string seleccionar;
            seleccionar = nombre;
        }
        public virtual void Cantar()
        {
            Random random = new Random();

            string[] canciones = new string[] {
            "himno",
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
                }
                catch (Exception ex)
                {
                    // En caso de error, muestra un mensaje
                    MessageBox.Show("Error al reproducir la canción: " + ex.Message);
                }
            }
        }

        public virtual void Hablar()
        {
            MessageBox.Show("Hola");
        }
    }
}
