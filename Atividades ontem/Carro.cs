using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem{
class Carro : Veiculo, Buzina
{
    public override void Acelerar()
    {
        VelocidadeAtual += 10;

        Console.WriteLine("Carro acelerou: " + VelocidadeAtual);
    }

    public void Buzinar()
    {
        Console.WriteLine("Carro: Biiiii");
    }
}
}