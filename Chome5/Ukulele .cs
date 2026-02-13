using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chome5
{
    public class Ukulele : MusicalInstrument
    {
        // Конструктор
        public Ukulele() : base(
            "Укулеле",
            "Гавайська чотириструнна гітара маленького розміру. Буває сопрано, концертна, тенор та баритон.",
            "Виникла у XIX столітті на Гаваях."
        )
        { }

        // Метод Sound
        public override void Sound()
        {
            Console.WriteLine("Звук укулеле: Дзінь-дзелень-дзелень...");
        }
    }
}
