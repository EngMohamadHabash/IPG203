using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibrarySystem.Interfaces;

namespace LibrarySystem.Interfaces
{
    
    
        public abstract class LibraryItem : ILibraryOperations
        {
            private readonly int id;
            private string title;
            private bool isAvailable;

            public int Id => id;
            public string Title
            {
                get => title;
                set => title = value;
            }
            public bool IsAvailable
            {
                get => isAvailable;
                protected set => isAvailable = value;
            }

            protected LibraryItem(int id, string title)
            {
                this.id = id;
                this.title = title;
                this.isAvailable = true;
            }

            public abstract void DisplayInfo();

            public virtual void BorrowItem()
            {
                if (IsAvailable)
                {
                    IsAvailable = false;
                    OnItemUnavailable?.Invoke(this);
                }
                else
                {
                    Console.WriteLine($"{Title} is not available.");
                }
            }

            public virtual void ReturnItem()
            {
                IsAvailable = true;
                Console.WriteLine($"{Title} returned successfully.");
            }

            // Delegate & Event
            public delegate void ItemUnavailableHandler(LibraryItem item);
            public event ItemUnavailableHandler? OnItemUnavailable;
        }
    }

