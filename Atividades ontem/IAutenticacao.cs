using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
   interface IAutenticacao
{
    bool Login(string usuario, string senha);
}
}