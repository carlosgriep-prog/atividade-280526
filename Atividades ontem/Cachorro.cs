using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
class Cachorro : Animal, IComportamento
{
    public override void EmitirSom()
    {
        Console.WriteLine("Au Au");
    }

    public void Comer()
    {
        Console.WriteLine("Cachorro comendo");
    }

    public void Dormir()
    {
        Console.WriteLine("Cachorro dormindo");
    }
}
}