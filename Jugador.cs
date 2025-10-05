using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen1
{

    namespace JuegoCombateConsola
    {
        public class Jugador
        {
            public int Vida { get; private set; }
            private int ATQJugador;

            public Jugador(int vida, int DMGj)
            {
                Vida = vida;
                ATQJugador = DMGj;
            }

            public void RecibirDmg(int cantidad)
            {
                Vida -= cantidad;
                if (Vida < 0)
                    Vida = 0;
            }

            public int Atacar()
            {
                return ATQJugador;
            }

            public bool EstaVivo()
            {
                return Vida > 0;
            }
        }
    }
}