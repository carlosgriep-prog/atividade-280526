using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
 abstract class PessoaSistema
{
    public string Nome;
    public string Email;

    public abstract void ExibirPermissao();
}
}