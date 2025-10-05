using Examen1;
using Examen1.JuegoCombateConsola;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoCombateConsola
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuarJuego = true;

            while (continuarJuego)
            {
                Console.Clear();
                Console.WriteLine("Bienvenido al juego de combate por turnos");

                // Crear jugador
                Console.WriteLine("Crea tu personaje:");
                int vidaJugador = LeerValor("Vida (máximo 100): ", 1, 100);
                int ATQJugador = LeerValor("Daño (máximo 100): ", 1, 100);

                Jugador jugador = new Jugador(vidaJugador, ATQJugador);

                // Crear enemigos
                Console.Write("¿Cuántos enemigos quieres enfrentar?: ");
                int cantidadEnemigos = int.Parse(Console.ReadLine());

                List<Enemigo> enemigos = new List<Enemigo>();

                for (int i = 0; i < cantidadEnemigos; i++)
                {
                    Console.WriteLine($"Configura al enemigo #{i + 1}");
                    int vida = LeerValor("Vida (máximo 100): ", 1, 100);
                    int dmg = LeerValor("Daño (máximo 100): ", 1, 100);
                    enemigos.Add(new Enemigo(vida, dmg));
                }

                // Comienza el combate
                while (jugador.EstaVivo() && enemigos.Exists(e => e.EstaVivo()))
                {
                    Console.WriteLine("--- Turno del Jugador ---");
                    MostrarEstadoJugador(jugador);
                    MostrarEnemigos(enemigos);

                    int indiceAtaque = SeleccionarEnemigo(enemigos);

                    if (indiceAtaque != -1)
                    {
                        Enemigo objetivo = enemigos[indiceAtaque];
                        objetivo.RecibirDanio(jugador.Atacar());

                        if (!objetivo.EstaVivo())
                            Console.WriteLine($"Enemigo #{indiceAtaque + 1} ha sido derrotado.");
                    }

                    // Enemigos vivos atacan
                    Enemigo atacante = SeleccionarEnemigoAleatorio(enemigos);
                    if (atacante != null)
                    {
                        int dmg = atacante.Atacar();
                        jugador.RecibirDmg(dmg);
                        Console.WriteLine($"Enemigo te ataca y te causa {dmg} de daño.");
                    }
                }

                // Resultado del juego
                if (!jugador.EstaVivo())
                    Console.WriteLine("Fin de la partida...");
                else
                    Console.WriteLine("¡Has derrotado a todos los enemigos! ¡Victoria!");

                // Reiniciar
                Console.Write("¿Quieres jugar otra vez? (si/no): ");
                string respuesta = Console.ReadLine().ToLower();
                continuarJuego = respuesta == "si";
            }

            Console.WriteLine("Gracias por jugar. ¡Hasta la próxima!");
        }

        static int LeerValor(string mensaje, int min, int max)
        {
            int valor;
            do
            {
                Console.Write(mensaje);
            } while (!int.TryParse(Console.ReadLine(), out valor) || valor < min || valor > max);
            return valor;
        }

        static void MostrarEnemigos(List<Enemigo> enemigos)
        {
            Console.WriteLine("Lista de enemigos:");
            for (int i = 0; i < enemigos.Count; i++)
            {
                string estado = enemigos[i].EstaVivo() ? $"Vivo (Vida: {enemigos[i].Vida})" : "Muerto";
                Console.WriteLine($"[{i + 1}] Enemigo #{i + 1} - {estado}");
            }
        }

        static void MostrarEstadoJugador(Jugador jugador)
        {
            Console.WriteLine($"Tu vida: {jugador.Vida}");
        }

        static int SeleccionarEnemigo(List<Enemigo> enemigos)
        {
            int indice;
            do
            {
                Console.Write("Elige el número del enemigo a atacar: ");
            } while (!int.TryParse(Console.ReadLine(), out indice) || indice < 1 || indice > enemigos.Count || !enemigos[indice - 1].EstaVivo());

            return indice - 1;
        }

        static Enemigo SeleccionarEnemigoAleatorio(List<Enemigo> enemigos)
        {
            List<Enemigo> vivos = enemigos.FindAll(e => e.EstaVivo());
            if (vivos.Count == 0) return null;

            Random rnd = new Random();
            return vivos[rnd.Next(vivos.Count)];
        }
    }
}
