using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova_POO
{
    public class Carro : Veiculo 
    {
        public override void Ligar()
        {
            Console.WriteLine("O carro está ligado.");
        }
        public override void Buzinar(string buzina)
        {
            Console.WriteLine($"O carro buzinou: {buzina}");
        }
    }
}