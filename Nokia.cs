using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Abstraindo_Celular_com_POO
{
    public class Nokia : Smartphone
    {
        public Nokia(string numero, string modelo, string imei, int memoria) : base(numero, modelo, imei, memoria)
        {

        }

        public override void instalarAplicativo(string nome)
        {
            Console.WriteLine($"Instalando {nome} app com Nokia");
        }
    }
}