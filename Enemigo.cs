using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen1
{
    public class Enemigo
    {
        public int Vida { get; private set; }
        private int Danio;

        public Enemigo(int vida, int danio)
        {
            Vida = vida;
            Danio = danio;
        }

        public void RecibirDanio(int cantidad)
        {
            Vida -= cantidad;
            if (Vida < 0)
                Vida = 0;
        }

        public int Atacar()
        {
            return Danio;
        }

        public bool EstaVivo()
        {
            return Vida > 0;
        }
    }
}