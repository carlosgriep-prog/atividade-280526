using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_ontem
{
class Gato : Animal, IComportamento
{
    public override void EmitirSom()
   {
        Console.WriteLine("Miau");
    }

    public void Comer()
    {
        Console.WriteLine("Gato comendo");
    }

    public void Dormir()
    {
        Console.WriteLine("Gato dormindo");
    }
}
}