using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chome5
{
    public class MusicalInstrument
    {
        // Властивості
        public string Name { get; set; }
        public string Description { get; set; }
        public string HistoryText { get; set; }

        // Конструктор
        public MusicalInstrument(string name, string description, string history)
        {
            Name = name;
            Description = description;
            HistoryText = history;
        }

        // Метод Sound
        public virtual void Sound()
        {
            Console.WriteLine("Інструмент видає звук");
        }

        // Метод Show
        public void Show()
        {
            Console.WriteLine($"Назва: {Name}");
        }

        // Метод Desc
        public void Desc()
        {
            Console.WriteLine($"Опис: {Description}");
        }

        // Метод History
        public void History()
        {
            Console.WriteLine($"Історія: {HistoryText}");
        }
    }
}
