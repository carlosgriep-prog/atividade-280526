using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{

class Pix : IPagamento
{
    public void Pagar(double valor)
    {
        Console.WriteLine("Pagamento via PIX: R$ " + valor);
    }
}
}