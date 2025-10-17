using LibrarySystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class EBook : LibraryItem
    {
        public double FileSizeMB { get; set; }

        public EBook(int id, string title, double fileSize)
            : base(id, title)
        {
            FileSizeMB = fileSize;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"EBook: {Title}, Size: {FileSizeMB}MB");
        }
    }
}
