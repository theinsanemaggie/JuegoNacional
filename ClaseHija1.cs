using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace juegoNacional
{
    public class ClaseHija1:Personaje
    {
    
        private string actitud;

        public string Actitud { get => actitud; set => actitud = value; }

        public virtual void Defensa()
        {
            MessageBox.Show("El músico se defiende!");
        }
    }
}
