using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
   abstract class Pedido
{
    public int Numero;
    public double ValorTotal;

    public abstract void FinalizarPedido();
}
}