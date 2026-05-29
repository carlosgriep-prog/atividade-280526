using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
   using System;

class Gerente : Funcionario, IRelatorio
{
    public override double CalcularSalario()
    {
        return SalarioBase * 1.20;
    }

    public void ExibirRelatorio()
    {
        Console.WriteLine("Gerente: " + Nome);
        Console.WriteLine("Salário Final: " + CalcularSalario());
    }
}
}