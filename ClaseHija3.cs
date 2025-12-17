using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace juegoNacional
{
    public class ClaseHija3:ClaseHija1
    {
        private string piano;

        public string Piano { get => piano; set => piano = value; }

        public virtual void tocarPiano()
        {
            System.Media.SoundPlayer simpleSound = new System.Media.SoundPlayer(Properties.Resources.ResourceManager.GetStream("Piano___Promesas_sobre_el_videt"));
            simpleSound.Play();
            MessageBox.Show("¡Por favor, no hagas promesas sobre el bidet! Charly toca una bella melodía en piano");
            simpleSound.Stop();
        }

    }
}
