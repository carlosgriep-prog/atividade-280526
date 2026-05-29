using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
class Moto : Veiculo, Buzina
{
    public override void Acelerar()
    {
        VelocidadeAtual += 15;

        Console.WriteLine("Moto acelerou: " + VelocidadeAtual);
    }

    public void Buzinar()
    {
        Console.WriteLine("Moto: Fon Fon");
    }
}
}