using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
  abstract class Funcionario
{
    public string Nome;
    public double SalarioBase;

    public abstract double CalcularSalario();
}
}