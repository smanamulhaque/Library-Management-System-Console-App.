using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System_Console_App_
{
    internal class Book : LibraryItem
    {
        public string Author { get; set; }
        public Book(string title, int ItemId, bool IsAvailable, string author ) : base(title, ItemId, IsAvailable)
        {
            Author = author;
        }
        
        public override void DisplayInfo()
        {
            Console.WriteLine($"ItemId : {ItemId}, Title : {Title} , Available : {IsAvailable},Author : {Author}");
        }
            
    }
}

