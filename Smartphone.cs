using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Abstraindo_Celular_com_POO
{
    public abstract class Smartphone
    {
        public string Numero;
        private string Modelo { get; set; }
        private string IMEI { get; set; }
        private int Memoria { get; set; }

        public Smartphone(string numero, string modelo, string imei, int memoria)
        {
            Numero = numero;
            Modelo = modelo;
            IMEI = imei;
            Memoria = memoria;
        }

        public void ligar()
        {
            Console.WriteLine("Estou ligando");
        }

        public void receberLigacao()
        {
            Console.WriteLine("Estão me ligando");
        }

        public abstract void instalarAplicativo(string nome);
    }
}