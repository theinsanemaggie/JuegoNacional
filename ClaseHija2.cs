using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace juegoNacional
{
    public class ClaseHija2:ClaseHija1
    {
        private string guitarrista;
        public string Guitarrista { get => guitarrista; set => guitarrista = value; }

        public virtual void tocarGuitarra()
        {
            System.Media.SoundPlayer simpleSound = new System.Media.SoundPlayer(Properties.Resources.ResourceManager.GetStream("Solo_De_musica_ligera"));
            simpleSound.Play();
            MessageBox.Show("De aquel amoor... Cerati está tocando la guitarra");
            simpleSound.Stop();
        }
    }
}
