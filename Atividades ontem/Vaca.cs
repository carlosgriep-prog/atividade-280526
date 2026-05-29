using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{

class Vaca : Animal, IComportamento
{
    public override void EmitirSom()
    {
        Console.WriteLine("Muuuu");
    }

    public void Comer()
    {
        Console.WriteLine("Vaca comendo");
    }

    public void Dormir()
    {
        Console.WriteLine("Vaca dormindo");
    }
}
}