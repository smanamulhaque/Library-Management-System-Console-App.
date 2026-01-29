using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System_Console_App_
{
    internal class LibraryItem
    {
        public  string Title { get; set; }
        public int ItemId { get; set; } 
        public bool IsAvailable { get; set; }

        public LibraryItem(String title, int ItemId, bool IsAvailable)
        {
            this.Title = title;
            this.ItemId = ItemId;
            this.IsAvailable = IsAvailable;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID : {ItemId} , Title : {Title}, Available : {IsAvailable}");
        }

    }
}
