using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
 using System;

class Estagiario : Funcionario, IRelatorio
{
    public override double CalcularSalario()
    {
        return SalarioBase;
    }

    public void ExibirRelatorio()
    {
        Console.WriteLine("Estagiário: " + Nome);
        Console.WriteLine("Salário Final: " + CalcularSalario());
    }
}
}