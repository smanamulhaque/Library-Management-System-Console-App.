using Library_Management_System_Console_App_;
namespace Library_Management_System_Console_App_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book Book1 = new Book("Machine Learning", 1, true, "Nazmul Hasan");
            Book Book2 = new Book("Deep Learning", 2, false, "Anamul Haque");
            Magazine magazine = new Magazine("Daily Star", 1, true, 101);

            Console.WriteLine("Library Items:\n");
            Book1.DisplayInfo();
            Book2.DisplayInfo();
            magazine.DisplayInfo();

            Console.WriteLine("\nBorroing Book1...\n");
            Book1.IsAvailable = false;
            Book1.DisplayInfo();

        }
    }
}