using EXAM_EF;
using EXAM_EF.Service;

namespace EXAM_EF
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var context = new BookShopDbContext();

            var service = new ServiceBookShop(context);
            Console.Write("Login: ");
            string login = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();
            var user = service.Login(login, password);
            if (user == null)
            {
                Console.WriteLine("Wrong login or password");
                return;
            }
            Console.WriteLine($"Welcome, {user.Login}!");
            Console.WriteLine();
            //=======================================
            var books = service.GetAllBooks().ToList();
            Console.WriteLine("All books: ");
            foreach (var book in books)
            {
                Console.WriteLine($"\t ->" + book);
            }
            Console.WriteLine();
            //=======================================
            var horrorBooks = service.GetAllBooks()
                .Where(b => b.Genre == "Horror")
                .ToList();
            Console.WriteLine("Horror books: ");
            foreach (var book in horrorBooks)
            {
                Console.WriteLine($"\t ->" + book);
            }
            Console.WriteLine();
            //=======================================
            var kingBooks = service.GetAllBooks()
                .Where(b => b.Author.StartsWith("Stephen"))
                .ToList();
            Console.WriteLine("Stephen King books: ");
            foreach (var book in kingBooks)
            {
                Console.WriteLine($"\t ->" + book);
            }
            Console.WriteLine();
            //=======================================
            var expensiveBook = service.GetAllBooks()
                .OrderByDescending(b => b.Price)
                .FirstOrDefault();
            Console.WriteLine($"Most expensive book: {expensiveBook}");
            Console.WriteLine();
            //=======================================
            var avgPrice = service.GetAllBooks()
                .Average(b => b.Price);
            Console.WriteLine($"Average price: {avgPrice}");
            Console.WriteLine();
            //=======================================
            var sequelBooks = service.GetAllBooks()
                .Where(b => b.IsSequel == true)
                .ToList();
            Console.WriteLine("Sequel books: ");
            foreach (var book in sequelBooks)
            {
                Console.WriteLine($"\t ->" + book);
            }
            Console.WriteLine();
            //=======================================
            var newBooks = service.GetAllBooks()
                .Where(b => b.Year >= 2024)
                .ToList();
            Console.WriteLine("New books: ");
            foreach (var book in newBooks)
            {
                Console.WriteLine($"\t ->" + book);
            }
            Console.WriteLine();
            //=======================================
            var avgPages = service.GetAllBooks()
                .Average(b => b.Pages);
            Console.WriteLine($"Average pages: {avgPages}");
            Console.WriteLine();
            //=======================================
            var fantasyBooks = service.GetAllBooks()
                .Where(b => b.Genre == "Fantasy")
                .ToList();
            Console.WriteLine("Fantasy books: ");
            foreach (var book in fantasyBooks)
            {
                Console.WriteLine($"\t ->" + book);
            }
            Console.WriteLine();
            //=======================================
            var cheapBooks = service.GetAllBooks()
                .Where(b => b.Price < 600)
                .ToList();
            Console.WriteLine("Cheap books: ");
            foreach (var book in cheapBooks)
            {
                Console.WriteLine($"\t ->" + book);
            }
            //=======================================
            service.SellBook(1);
            Console.WriteLine("Book with id 1 sold");
            Console.WriteLine();
            //=======================================
            service.WriteOffBook(2);
            Console.WriteLine("Book with id 2 written off");
            Console.WriteLine();
            //=======================================
            service.DiscountGenre("Fantasy", 10);
            Console.WriteLine("Fantasy books discount 10%");
            Console.WriteLine();
            //=======================================
            service.ReserveBook(3, "Maria");
            Console.WriteLine("Book reserved for Maria");
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}