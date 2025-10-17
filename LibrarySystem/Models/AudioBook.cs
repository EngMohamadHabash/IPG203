using LibrarySystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class AudioBook : LibraryItem
    {
        public double DurationHours { get; set; }

        public AudioBook(int id, string title, double duration)
            : base(id, title)
        {
            DurationHours = duration;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"AudioBook: {Title}, Duration: {DurationHours}h");
        }
    }
}
