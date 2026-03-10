using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova_POO
{
    public class Moto : Veiculo
    {
        public override void Ligar()
        {
            Console.WriteLine("A moto está ligada.");
        }

        public override void Buzinar(string buzina)
        {
            Console.WriteLine($"A moto buzinou: {buzina}");
        }
    }
}