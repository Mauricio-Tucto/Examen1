using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen1
{
    public class FOE
    {
        public int Vida { get; private set; }
        private int ATQfoe;

        public FOE(int vida, int dmgFOE)
        {
            Vida = vida;
            ATQfoe = dmgFOE;
        }

        public void Recibirdmg(int cantidad)
        {
            Vida -= cantidad;
            if (Vida < 0)
                Vida = 0;
        }

        public int Atacar()
        {
            return ATQfoe;
        }

        public bool EstaVivo()
        {
            return Vida > 0;
        }
    }
}