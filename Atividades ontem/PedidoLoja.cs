using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
 using System;

class PedidoLoja : Pedido
{
    public override void FinalizarPedido()
    {
        Console.WriteLine("Pedido da loja finalizado");
    }
}
}