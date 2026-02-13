using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chome5
{
    public class Cello : MusicalInstrument
    {
        // Конструктор
        public Cello() : base(
            "Віолончель",
            "Струнно-смичковий музичний інструмент басово-тенорового регістру. Більша за скрипку, менша за контрабас.",
            "З'явилася на початку XVI століття в Італії."
        )
        { }

        // Метод Sound
        public override void Sound()
        {
            Console.WriteLine("Звук віолончелі: У-у-у-м-м-м...");
        }
    }
}
