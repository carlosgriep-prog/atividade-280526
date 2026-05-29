using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
    abstract class Veiculo
    {
        public string Marca;
        public string Modelo;
        public int VelocidadeAtual = 0;

        public abstract void Acelerar();

        public void Frear()
        {
            VelocidadeAtual -= 10;

            if (VelocidadeAtual < 0)
            {
                VelocidadeAtual = 0;
            }

            Console.WriteLine("Velocidade: " + VelocidadeAtual);
        }
    }
}