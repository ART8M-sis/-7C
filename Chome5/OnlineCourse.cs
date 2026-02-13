using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chome5
{
    public class OnlineCourse : Course
    {
        public string Platform { get; set; }

        public OnlineCourse(string name, int duration, string platform)
            : base(name, duration)
        {
            Platform = platform;
        }

        public override string ToString()
        {
            return $"Онлайн-курс: {Name} | Тривалість: {Duration} год. | Платформа: {Platform}";
        }
    }
}
