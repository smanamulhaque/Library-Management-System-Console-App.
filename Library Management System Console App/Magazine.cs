using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System_Console_App_
{
    internal class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public Magazine(string title, int ItemId, bool IsAvailable,int IssueNumber ) : base(title, ItemId, IsAvailable)
        {
            this.IssueNumber = IssueNumber;

        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"ItemId : {ItemId},Title : {Title}, Available : {IsAvailable}, IssueNumber : {IssueNumber}"); 
        }
    }
}
