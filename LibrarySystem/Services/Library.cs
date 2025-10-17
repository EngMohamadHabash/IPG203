using LibrarySystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Services
{
    public class Library
    {
        private readonly List<LibraryItem> items = new();

        public void AddItem(LibraryItem item)
        {
            if (Validator.ValidateTitle(item.Title))
            {
                items.Add(item);
                Validator.IncrementItemCount();
                item.OnItemUnavailable += HandleItemUnavailable;
            }
            else
            {
                Console.WriteLine("Invalid item title. Item not added.");
            }
        }

        private void HandleItemUnavailable(LibraryItem item)
        {
            Console.WriteLine($"[Event Triggered] {item.Title} has been borrowed and is now unavailable!");
        }

        public void ShowAllItems()
        {
            Console.WriteLine("\nLibrary Inventory:");
            foreach (var item in items)
                item.DisplayInfo();
        }
    }
}
