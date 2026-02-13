using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chome5
{
    public class Trombone : MusicalInstrument
    {
        // Конструктор
        public Trombone() : base(
            "Тромбон",
            "Мідний духовий інструмент басово-тенорового регістру. Головна особливість — куліса.",
            "Виник у XV столітті. Спочатку називався 'сакбут'."
        )
        { }

        // Метод Sound
        public override void Sound()
        {
            Console.WriteLine("Звук тромбона: Ту-ту-ту-у-у-у...");
        }
    }
}
