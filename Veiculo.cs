using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace prova_POO
{
    public abstract class Veiculo
    {
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public int Ano { get; set; }

        public virtual void Ligar()
        {
            Console.WriteLine("O veículo está ligado.");
        }

        public void Desligar()
        {
            Console.WriteLine("O veículo está desligado.");
        }
        public void Acelerar()
        {
            Console.WriteLine("O veículo está acelerando.");
        }

        public abstract void Buzinar(string buzina);

        
    }
} 