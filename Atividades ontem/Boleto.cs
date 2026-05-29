using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{


    class Boleto : IPagamento
    {
        public void Pagar(double valor)
        {
            Console.WriteLine("Pagamento com boleto: R$ " + valor);
        }
    }
}
