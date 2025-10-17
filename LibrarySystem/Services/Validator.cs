using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Services
{
    public static class Validator
    {
        public static bool ValidateTitle(string title)
        {
            return !string.IsNullOrWhiteSpace(title);
        }

        public static int TotalItems { get; private set; }

        public static void IncrementItemCount() => TotalItems++;
    }
}
