using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
    using System;

class Desenvolvedor : Funcionario, IRelatorio
{
    public override double CalcularSalario()
    {
        return SalarioBase * 1.10;
    }

    public void ExibirRelatorio()
    {
        Console.WriteLine("Desenvolvedor: " + Nome);
        Console.WriteLine("Salário Final: " + CalcularSalario());
    }
}
}