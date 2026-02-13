using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chome5
{
    public class Violin : MusicalInstrument
    {
        // Конструктор
        public Violin() : base(
            "Скрипка",
            "Струнно-смичковий інструмент високого регістру. Має 4 струни.",
            "Виникла в Італії в XVI столітті."
        )
        { }

        // Метод Sound
        public override void Sound()
        {
            Console.WriteLine("Звук скрипки: Ві-і-і-і-і...");
        }
    }
}
